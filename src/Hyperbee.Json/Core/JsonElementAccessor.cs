using System.Runtime.CompilerServices;
using System.Text.Json;
#if NETSTANDARD
using System.Reflection;
using System.Reflection.Emit;
#endif

namespace Hyperbee.Json.Core;

// A JsonElement is a document and the index of a row in the metadata of that document. Together they are the
// identity of the element: two elements can have the same content and still be in different places. The index
// also grows in document order, and the index of an element is always between its own parent's and that of the
// parent's next sibling.
//
// Neither is public, so they are read from the private fields. The fields are only read, never written. On
// .NET 10 and later the runtime binds to them directly, without reflection or generated code, so this works in
// an app that is compiled ahead of time.

internal static class JsonElementAccessor
{
    private const string IdxName = "_idx";
    private const string ParentName = "_parent";

#if NETSTANDARD
    private static readonly Func<JsonElement, int> IdxReader = CreateReader<int>( IdxName );
    private static readonly Func<JsonElement, JsonDocument> ParentReader = CreateReader<JsonDocument>( ParentName );

    public static int GetIdx( in JsonElement element ) => IdxReader( element );
    public static JsonDocument GetParent( in JsonElement element ) => ParentReader( element );

    private static Func<JsonElement, T> CreateReader<T>( string name )
    {
        var field = typeof( JsonElement ).GetField( name, BindingFlags.NonPublic | BindingFlags.Instance )
            ?? throw new MissingFieldException( nameof( JsonElement ), name );

        if ( !RuntimeFeature.IsDynamicCodeSupported )
            return element => (T) field.GetValue( element );

        var method = new DynamicMethod( $"Get{name}", typeof( T ), [typeof( JsonElement )], typeof( JsonElement ) );
        var il = method.GetILGenerator();
        il.Emit( OpCodes.Ldarg_0 );
        il.Emit( OpCodes.Ldfld, field );
        il.Emit( OpCodes.Ret );

        return (Func<JsonElement, T>) method.CreateDelegate( typeof( Func<JsonElement, T> ) );
    }
#else
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static int GetIdx( in JsonElement element ) => Idx( ref Unsafe.AsRef( in element ) );

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static JsonDocument GetParent( in JsonElement element ) => Parent( ref Unsafe.AsRef( in element ) );

    [UnsafeAccessor( UnsafeAccessorKind.Field, Name = IdxName )]
    private static extern ref int Idx( ref JsonElement element );

    [UnsafeAccessor( UnsafeAccessorKind.Field, Name = ParentName )]
    private static extern ref JsonDocument Parent( ref JsonElement element );
#endif
}
