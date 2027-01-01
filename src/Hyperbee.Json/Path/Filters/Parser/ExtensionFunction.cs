using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Path.Filters.Parser;

// The functions of RFC 9535. The evaluator has its own implementation of them, and calls any other function.

internal enum BuiltInFunction
{
    None,
    Count,
    Length,
    Match,
    Search,
    Value
}

public abstract class ExtensionFunction
{
    private readonly MethodInfo _methodInfo;

    public CompareConstraint CompareConstraint { get; }

    internal int ArgumentCount { get; }
    internal BuiltInFunction BuiltIn { get; }

    protected ExtensionFunction( MethodInfo methodInfo, CompareConstraint compareConstraint )
        : this( methodInfo, compareConstraint, BuiltInFunction.None )
    {
    }

    private protected ExtensionFunction( MethodInfo methodInfo, CompareConstraint compareConstraint, BuiltInFunction builtIn )
    {
        _methodInfo = methodInfo;

        ArgumentCount = methodInfo.GetParameters().Length;
        CompareConstraint = compareConstraint;
        BuiltIn = builtIn;
    }

    internal IValueType Invoke( object[] arguments ) =>
        (IValueType) _methodInfo.Invoke( null, BindingFlags.DoNotWrapExceptions, null, arguments, null );

#if NETSTANDARD
    protected static MethodInfo GetMethod<T>( string methodName ) =>
#else
    protected static MethodInfo GetMethod<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods )] T>( string methodName ) =>
#endif
        typeof( T ).GetMethod( methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static );
}
