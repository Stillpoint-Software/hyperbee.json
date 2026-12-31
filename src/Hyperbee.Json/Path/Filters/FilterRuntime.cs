using System.Collections.Concurrent;
using Hyperbee.Json.Path.Filters.Parser;
using Microsoft.CSharp.RuntimeBinder;

namespace Hyperbee.Json.Path.Filters;

public record FilterRuntimeContext<TNode>( TNode Current, TNode Root )
{
    private TNode _current = Current;

    public TNode Current
    {
        get => _current;
        init => _current = value;
    }

    // lets one context evaluate a filter for many nodes

    internal void SetCurrent( in TNode current ) => _current = current;
}

public sealed class FilterRuntime<TNode> : IFilterRuntime<TNode>
{
    private static readonly ConcurrentDictionary<string, Func<FilterRuntimeContext<TNode>, bool>> Compiled = new();

    public bool Evaluate( string filter, TNode current, TNode root )
    {
        return Evaluate( GetCompiled( filter ), new FilterRuntimeContext<TNode>( current, root ) );
    }

    internal static Func<FilterRuntimeContext<TNode>, bool> GetCompiled( string filter )
    {
        return Compiled.GetOrAdd( filter, static key => FilterParser<TNode>.Compile( key ) );
    }

    internal static bool Evaluate( Func<FilterRuntimeContext<TNode>, bool> compiled, FilterRuntimeContext<TNode> runtimeContext )
    {
        try
        {
            return compiled( runtimeContext );
        }
        catch ( RuntimeBinderException )
        {
            return false; // missing members should act falsy
        }
        catch ( NotSupportedException )
        {
            throw;
        }
        catch ( Exception ex )
        {
            throw new FilterCompilerException( "Error compiling filter expression.", ex );
        }
    }
}
