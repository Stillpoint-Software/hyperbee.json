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

/// <summary>The base of a function for JSONPath filters. Register one with <see cref="Hyperbee.Json.Descriptors.FunctionRegistry"/>.</summary>
public abstract class ExtensionFunction
{
    private readonly MethodInfo _methodInfo;

    /// <summary>Says where a filter can use the function.</summary>
    public CompareConstraint CompareConstraint { get; }

    internal int ArgumentCount { get; }
    internal BuiltInFunction BuiltIn { get; }

    /// <summary>Creates the function.</summary>
    /// <param name="methodInfo">A static method that takes and returns <see cref="IValueType"/> values.</param>
    /// <param name="compareConstraint">Says where a filter can use the function.</param>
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

    /// <summary>Finds the static method that implements a function.</summary>
    /// <typeparam name="T">The type that has the method.</typeparam>
    /// <param name="methodName">The name of the method.</param>
    /// <returns>The method, or null when there is none.</returns>
#if NETSTANDARD
    protected static MethodInfo GetMethod<T>( string methodName ) =>
#else
    protected static MethodInfo GetMethod<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods )] T>( string methodName ) =>
#endif
        typeof( T ).GetMethod( methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static );
}
