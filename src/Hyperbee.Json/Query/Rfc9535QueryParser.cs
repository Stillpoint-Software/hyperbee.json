using System.Globalization;
using System.Text;
using System.Text.Json;
using Hyperbee.Json.Core;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path.Filters.Parser;

namespace Hyperbee.Json.Query;

// A recursive descent parser for RFC 9535 queries, and for the filters inside them.
//
// Every method starts at the current position, and leaves the position after the text that it consumed. The
// text is read once, and a string is allocated only for a name or a literal that the query keeps.
//
// https://www.rfc-editor.org/rfc/rfc9535.html#appendix-A

internal ref struct Rfc9535QueryParser
{
    private const int MaxDepth = 128; // nested filters, parentheses, functions and math
    private const long MaxInteger = 9007199254740991; // 2^53 - 1, the largest index in I-JSON

    private readonly ReadOnlySpan<char> _text;
    private readonly FunctionRegistry _functions;

    private int _pos;
    private int _depth;

    private Rfc9535QueryParser( ReadOnlySpan<char> text, FunctionRegistry functions )
    {
        _text = text;
        _functions = functions;
        _pos = 0;
        _depth = 0;
    }

    // Without a registry, the functions in a filter are not checked

    internal static JsonQuery Parse( ReadOnlySpan<char> query, FunctionRegistry functions = null )
    {
        var parser = new Rfc9535QueryParser( query, functions );

        if ( parser.Current != '$' && parser.Current != '@' ) // `@` extends the RFC
            throw parser.Error( "A query must start with `$`" );

        var result = parser.ParseQuery( out _ );

        if ( !parser.AtEnd )
            throw parser.Unexpected();

        return result;
    }

    internal static FilterExpression ParseFilter( ReadOnlySpan<char> filter, FunctionRegistry functions )
    {
        var parser = new Rfc9535QueryParser( filter, functions );
        var result = parser.ParseTest();

        if ( !parser.AtEnd )
            throw parser.Unexpected();

        return result;
    }

    // Query

    private JsonQuery ParseQuery( out bool hasBracketWhitespace )
    {
        var start = _pos;
        var segments = new List<JsonSegment>( 4 ) { GetSegment( SelectorKind.Root, Current == '$' ? "$" : "@" ) };

        hasBracketWhitespace = false;
        _pos++;

        while ( true )
        {
            var end = _pos;
            SkipWhitespace();

            if ( Current == '[' )
            {
                segments.Add( ParseBracket( ref hasBracketWhitespace ) );
                continue;
            }

            if ( !TryTake( '.' ) )
            {
                _pos = end; // the whitespace is not a part of the query
                break;
            }

            if ( TryTake( '.' ) )
            {
                segments.Add( GetSegment( SelectorKind.Descendant, ".." ) );

                if ( Current == '[' )
                {
                    segments.Add( ParseBracket( ref hasBracketWhitespace ) );
                    continue;
                }
            }

            segments.Add( TryTake( '*' )
                ? GetSegment( SelectorKind.Wildcard, "*" )
                : GetSegment( SelectorKind.Name, ParseShorthandName() )
            );
        }

        return JsonSegment.LinkSegments( _text[start.._pos], segments );
    }

    private string ParseShorthandName()
    {
        var start = _pos;

        while ( IsNameFirst( Current ) || _pos > start && CharEx.IsAsciiDigit( Current ) )
            _pos++;

        if ( _pos == start )
            throw Error( "Expected a member name" );

        return GetWellFormed( _text[start.._pos].ToString() );
    }

    private JsonSegment ParseBracket( ref bool hasWhitespace )
    {
        _pos++;

        var selectors = new List<SelectorDescriptor>( 1 );

        do
        {
            hasWhitespace |= SkipWhitespace();
            selectors.Add( ParseSelector() );
            hasWhitespace |= SkipWhitespace();
        } while ( TryTake( ',' ) );

        Expect( ']' );

        selectors.Reverse(); // the selectors are evaluated in reverse, because the results are pushed on a stack

        return new JsonSegment( [.. selectors] );
    }

    private SelectorDescriptor ParseSelector()
    {
        var start = _pos;

        switch ( Current )
        {
            case '\'':
            case '"':
                return new SelectorDescriptor { SelectorKind = SelectorKind.Name, Value = ParseString() };

            case '*':
                _pos++;
                return new SelectorDescriptor { SelectorKind = SelectorKind.Wildcard, Value = "*" };

            case '?':
                _pos++;
                var filter = ParseTest();

                return new SelectorDescriptor
                {
                    SelectorKind = SelectorKind.Filter,
                    Value = _text[start.._pos].TrimEnd().ToString(),
                    Filter = filter
                };

            default:
                return ParseIndexOrSlice();
        }
    }

    private SelectorDescriptor ParseIndexOrSlice()
    {
        var start = _pos;
        var hasIndex = TryTakeInteger();
        var end = _pos;

        SkipWhitespace();

        if ( Current != ':' )
        {
            if ( !hasIndex )
                throw Error( "Expected a selector" );

            _pos = end;
            return new SelectorDescriptor { SelectorKind = SelectorKind.Index, Value = _text[start..end].ToString() };
        }

        for ( var part = 0; part < 2 && TryTake( ':' ); part++ ) // the end, and then the step
        {
            end = _pos;
            SkipWhitespace();

            if ( !TryTakeInteger() )
                continue;

            end = _pos;
            SkipWhitespace();
        }

        _pos = end;
        return new SelectorDescriptor { SelectorKind = SelectorKind.Slice, Value = _text[start..end].ToString() };
    }

    private bool TryTakeInteger()
    {
        var start = _pos;
        var negative = TryTake( '-' );
        var digits = TakeDigits();

        if ( digits == 0 && !negative )
            return false;

        var first = negative ? start + 1 : start;
        var isValid = digits == 1 && (_text[first] != '0' || !negative) || digits > 1 && _text[first] != '0';

        if ( !isValid || !long.TryParse( _text[first.._pos], NumberStyles.None, CultureInfo.InvariantCulture, out var value ) || value > MaxInteger )
            throw Error( "Invalid integer" );

        return true;
    }

    private string ParseString()
    {
        var quote = Current;
        var start = ++_pos;
        var hasEscape = false;

        while ( Current != quote || AtEnd )
        {
            if ( AtEnd )
                throw Error( "Unterminated string" );

            if ( Current < ' ' )
                throw Error( "Control characters must be escaped in a string" );

            if ( Current == '\\' )
            {
                hasEscape = true;
                TakeEscape( quote );
                continue;
            }

            _pos++;
        }

        var value = _text[start.._pos];
        _pos++;

        return GetWellFormed( hasEscape ? Unescape( value, quote ) : value.ToString() );
    }

    private void TakeEscape( char quote )
    {
        _pos++;

        switch ( Current )
        {
            case '\'':
            case '"':
                if ( Current != quote )
                    throw Error( "Only the quote that surrounds a string can be escaped" );
                break;

            case 'b':
            case 'f':
            case 'n':
            case 'r':
            case 't':
            case '/':
            case '\\':
                break;

            case 'u':
                for ( var i = 0; i < 4; i++ )
                {
                    _pos++;

                    if ( !CharEx.IsAsciiHexDigit( Current ) )
                        throw Error( "Invalid Unicode escape sequence" );
                }
                break;

            default:
                throw Error( "Invalid escape sequence" );
        }

        _pos++;
    }

    private static string Unescape( ReadOnlySpan<char> value, char quote )
    {
        var builder = value.Length <= 256
            ? new ValueStringBuilder( stackalloc char[256] )
            : new ValueStringBuilder( value.Length );

        SpanHelper.UnescapeQuotedString( value, quote, ref builder );
        return builder.ToString(); // returns the rented buffer
    }

    // Filter, from the lowest precedence to the highest

    private FilterExpression ParseTest() => RequireTest( ParseOr() );

    private FilterExpression ParseOr()
    {
        EnterDepth();

        var left = ParseAnd();

        if ( TryTakeOperator( "||" ) )
        {
            var operands = new List<FilterExpression> { RequireTest( left ) };

            do
            {
                operands.Add( RequireTest( ParseAnd() ) );
            } while ( TryTakeOperator( "||" ) );

            left = new LogicalExpression( FilterOperator.Or, [.. operands] );
        }

        _depth--;
        return left;
    }

    private FilterExpression ParseAnd()
    {
        var left = ParseComparison();

        if ( !TryTakeOperator( "&&" ) )
            return left;

        var operands = new List<FilterExpression> { RequireTest( left ) };

        do
        {
            operands.Add( RequireTest( ParseComparison() ) );
        } while ( TryTakeOperator( "&&" ) );

        return new LogicalExpression( FilterOperator.And, [.. operands] );
    }

    private FilterExpression ParseComparison()
    {
        var left = ParseSum();

        if ( !TryTakeComparison( out var op ) )
            return left;

        RequireComparable( left );

        var right = RequireComparable( ParseSum() );

        if ( op == FilterOperator.In && right is LiteralExpression )
            throw Error( "The right side of `in` must be an array" );

        return new CompareExpression( op, left, right );
    }

    private bool TryTakeComparison( out FilterOperator op )
    {
        SkipWhitespace();
        op = default;

        switch ( Current )
        {
            case '=' when Peek( 1 ) == '=':
                op = FilterOperator.Equal;
                _pos += 2;
                return true;

            case '!' when Peek( 1 ) == '=':
                op = FilterOperator.NotEqual;
                _pos += 2;
                return true;

            case '<':
                _pos++;
                op = TryTake( '=' ) ? FilterOperator.LessThanOrEqual : FilterOperator.LessThan;
                return true;

            case '>':
                _pos++;
                op = TryTake( '=' ) ? FilterOperator.GreaterThanOrEqual : FilterOperator.GreaterThan;
                return true;

            case 'i' when IsWhitespace( Peek( -1 ) ) && Peek( 1 ) == 'n' && IsWhitespace( Peek( 2 ) ):
                op = FilterOperator.In;
                _pos += 2;
                return true;

            default:
                return false;
        }
    }

    private FilterExpression ParseSum()
    {
        var left = ParseProduct();
        var depth = _depth;

        while ( true )
        {
            FilterOperator op;

            if ( TryTakeOperator( "+" ) )
                op = FilterOperator.Add;
            else if ( TryTakeOperator( "-" ) )
                op = FilterOperator.Subtract;
            else
                break;

            EnterDepth(); // each term makes the tree deeper
            left = new MathExpression( op, RequireNumeric( left ), RequireNumeric( ParseProduct() ) );
        }

        _depth = depth;
        return left;
    }

    private FilterExpression ParseProduct()
    {
        var left = ParsePrimary();
        var depth = _depth;

        while ( true )
        {
            FilterOperator op;

            if ( TryTakeOperator( "*" ) )
                op = FilterOperator.Multiply;
            else if ( TryTakeOperator( "/" ) )
                op = FilterOperator.Divide;
            else if ( TryTakeOperator( "%" ) )
                op = FilterOperator.Modulus;
            else
                break;

            EnterDepth();
            left = new MathExpression( op, RequireNumeric( left ), RequireNumeric( ParsePrimary() ) );
        }

        _depth = depth;
        return left;
    }

    private FilterExpression ParsePrimary()
    {
        SkipWhitespace();

        switch ( Current )
        {
            case '$':
            case '@':
                var fromRoot = Current == '$';
                var query = ParseQuery( out var hasBracketWhitespace );
                return new QueryExpression( query, fromRoot, hasBracketWhitespace );

            case '\'':
            case '"':
                return new LiteralExpression( ParseString() );

            case '(':
                return ParseGroup();

            case '!':
                return ParseNot();

            case '[':
            case '{':
                return ParseJsonLiteral();

            default:
                return Current == '-' || CharEx.IsAsciiDigit( Current )
                    ? ParseNumber()
                    : ParseWord();
        }
    }

    private FilterExpression ParseGroup()
    {
        _pos++;

        var operand = ParseOr();

        SkipWhitespace();
        Expect( ')' );

        return operand is QueryExpression or LiteralExpression or JsonLiteralExpression or CallExpression
            ? new GroupExpression( operand )
            : operand;
    }

    private NotExpression ParseNot()
    {
        _pos++;
        SkipWhitespace();

        if ( Current == '!' )
            throw Error( "`!` can't be repeated" );

        return new NotExpression( RequireTest( ParsePrimary() ) );
    }

    private LiteralExpression ParseNumber()
    {
        var start = _pos;
        var isInteger = true;

        TryTake( '-' );

        var first = _pos;
        var digits = TakeDigits();
        var isValid = digits == 1 || digits > 1 && _text[first] != '0';

        if ( TryTake( '.' ) )
        {
            isInteger = false;
            isValid &= TakeDigits() > 0;
        }

        if ( Current is 'e' or 'E' )
        {
            _pos++;
            isInteger = false;

            if ( Current is '+' or '-' )
                _pos++;

            isValid &= TakeDigits() > 0;
        }

        if ( !isValid )
            throw Error( "Invalid number" );

        var number = _text[start.._pos];

        // an integer keeps all of its digits, because a double can't hold every long

        if ( isInteger && long.TryParse( number, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var integer ) )
            return new LiteralExpression( integer );

        return new LiteralExpression( double.Parse( number, NumberStyles.Float, CultureInfo.InvariantCulture ) );
    }

    private FilterExpression ParseWord() // true, false, null, or a function call
    {
        var start = _pos;

        while ( char.IsLetterOrDigit( Current ) || Current == '_' )
            _pos++;

        var word = _text[start.._pos];

        if ( word.IsEmpty )
            throw AtEnd ? Error( "Expected a value" ) : Unexpected();

        if ( Current == '(' )
            return ParseCall( word );

        switch ( word )
        {
            case "true":
                return new LiteralExpression( true );
            case "false":
                return new LiteralExpression( false );
            case "null":
                return new LiteralExpression( null );
        }

        SkipWhitespace();

        throw Current == '('
            ? Error( "Whitespace is not allowed after a function name" )
            : Error( $"Unknown literal `{word.ToString()}`" );
    }

    private CallExpression ParseCall( ReadOnlySpan<char> name )
    {
        ExtensionFunction function = null;

        if ( _functions != null )
        {
            if ( !_functions.TryGetActivator( name, out var activator ) )
                throw Error( $"Unknown function `{name.ToString()}`" );

            function = activator();
        }

        var arguments = new List<FilterExpression>( 2 );

        _pos++;
        SkipWhitespace();

        if ( Current != ')' )
        {
            do
            {
                arguments.Add( RequireArgument( function, ParseOr() ) );
                SkipWhitespace();
            } while ( TryTake( ',' ) );
        }

        Expect( ')' );

        if ( function != null && function.ArgumentCount != arguments.Count )
            throw Error( $"Function `{name.ToString()}` expects {function.ArgumentCount} arguments" );

        return new CallExpression( function, [.. arguments] );
    }

    private JsonLiteralExpression ParseJsonLiteral()
    {
        // copy the literal up to its closing bracket, and rewrite the strings, because JSON doesn't allow single
        // quotes. the JSON reader validates the rest when the filter is bound.

        var builder = new StringBuilder();
        var depth = 0;

        do
        {
            if ( AtEnd )
                throw Error( "Unterminated JSON literal" );

            switch ( Current )
            {
                case '\'':
                case '"':
                    builder.Append( '"' ).Append( JsonEncodedText.Encode( ParseString() ).ToString() ).Append( '"' );
                    continue;

                case '[':
                case '{':
                    depth++;
                    break;

                case ']':
                case '}':
                    depth--;
                    break;
            }

            builder.Append( Current );
            _pos++;
        } while ( depth > 0 );

        return new JsonLiteralExpression( builder.ToString() );
    }

    // The type rules of the RFC. They don't depend on the document, so an invalid filter is always rejected.
    //
    // https://www.rfc-editor.org/rfc/rfc9535.html#section-2.4.3

    private readonly FilterExpression RequireTest( FilterExpression expression )
    {
        return Ungroup( expression ) switch
        {
            LiteralExpression or JsonLiteralExpression => throw Error( "A literal must be compared" ),
            CallExpression call when HasConstraint( call.Function, CompareConstraint.MustCompare ) => throw Error( "The result of this function must be compared" ),
            _ => expression
        };
    }

    private readonly FilterExpression RequireComparable( FilterExpression expression )
    {
        return expression switch
        {
            GroupExpression => throw Error( "Parentheses are not allowed around a value that is compared" ),
            _ => RequireValue( expression )
        };
    }

    private readonly FilterExpression RequireNumeric( FilterExpression expression ) => RequireValue( Ungroup( expression ) );

    private readonly FilterExpression RequireValue( FilterExpression expression )
    {
        return expression switch
        {
            QueryExpression { HasBracketWhitespace: true } => throw Error( "Whitespace is not allowed inside the brackets of a query that is used as a value" ),
            QueryExpression { Query.Normalized: false } => throw Error( "Only a query that selects at most one node can be used as a value" ),
            CallExpression call when HasConstraint( call.Function, CompareConstraint.MustNotCompare ) => throw Error( "The result of this function can't be used as a value" ),
            GroupExpression or NotExpression or LogicalExpression or CompareExpression => throw Error( "The result of a test can't be used as a value" ),
            _ => expression
        };
    }

    private readonly FilterExpression RequireArgument( ExtensionFunction function, FilterExpression expression )
    {
        switch ( function?.BuiltIn )
        {
            case BuiltInFunction.Count:
            case BuiltInFunction.Value:
                return expression is QueryExpression ? expression : throw Error( "The argument of this function must be a query" );

            case BuiltInFunction.Length:
            case BuiltInFunction.Match:
            case BuiltInFunction.Search:
                return RequireValue( expression );

            default:
                return HasConstraint( function, CompareConstraint.ExpectNormalized )
                    ? RequireValue( Ungroup( expression ) )
                    : Ungroup( expression );
        }
    }

    private static bool HasConstraint( ExtensionFunction function, CompareConstraint constraint ) =>
        function != null && (function.CompareConstraint & constraint) != 0;

    private static FilterExpression Ungroup( FilterExpression expression )
    {
        while ( expression is GroupExpression group )
            expression = group.Operand;

        return expression;
    }

    // Cursor

    private readonly bool AtEnd => _pos >= _text.Length;

    private readonly char Current => Peek( 0 );

    private readonly char Peek( int offset ) => _pos + offset < _text.Length ? _text[_pos + offset] : '\0';

    private bool SkipWhitespace()
    {
        var start = _pos;

        while ( IsWhitespace( Current ) )
            _pos++;

        return _pos > start;
    }

    private bool TryTake( char value )
    {
        if ( Current != value || AtEnd )
            return false;

        _pos++;
        return true;
    }

    private bool TryTakeOperator( string value )
    {
        SkipWhitespace();

        if ( Current != value[0] || value.Length == 2 && Peek( 1 ) != value[1] )
            return false;

        _pos += value.Length;
        return true;
    }

    private int TakeDigits()
    {
        var start = _pos;

        while ( CharEx.IsAsciiDigit( Current ) )
            _pos++;

        return _pos - start;
    }

    private void Expect( char value )
    {
        if ( !TryTake( value ) )
            throw AtEnd ? Error( $"Expected `{value}`" ) : Unexpected();
    }

    private void EnterDepth()
    {
        if ( ++_depth > MaxDepth )
            throw Error( "The filter is nested too deeply" );
    }

    private static bool IsWhitespace( char value ) => value is ' ' or '\t' or '\n' or '\r';

    private static bool IsNameFirst( char value ) => value is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_' or >= '\u0080';

    private readonly string GetWellFormed( string value )
    {
        return StringEx.IsWellFormed( value )
            ? value
            : throw Error( "Unpaired surrogate" );
    }

    private static JsonSegment GetSegment( SelectorKind kind, string value ) =>
        new( [new SelectorDescriptor { SelectorKind = kind, Value = value }] );

    private readonly NotSupportedException Unexpected()
    {
        // name the whole operator, such as `=~`

        var end = _pos;

        while ( end < _text.Length && "=~<>!&|^".Contains( _text[end] ) )
            end++;

        if ( end == _pos )
            return Error( $"Unexpected character `{Current}`" );

        var token = _text[_pos..end];

        return token is "==" or "!=" or "<" or "<=" or ">" or ">=" or "&&" or "||" or "!"
            ? Error( $"Unexpected operator `{token.ToString()}`" )
            : Error( $"Unsupported operator `{token.ToString()}`" );
    }

    private readonly NotSupportedException Error( string message )
    {
        const int maxLength = 200;

        var query = _text.Length > maxLength
            ? $"{_text[..maxLength].ToString()}..."
            : _text.ToString();

        return new NotSupportedException( $"{message} at position {_pos} of `{query}`." );
    }
}
