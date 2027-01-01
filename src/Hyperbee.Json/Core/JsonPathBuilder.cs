using System.Text.Json;

namespace Hyperbee.Json.Core;

/// <summary>
/// Finds the path of a <see cref="JsonElement"/>, as an
/// <see href="https://www.rfc-editor.org/rfc/rfc9535.html#section-2.7">RFC 9535 normalized path</see>
/// such as <c>$['store']['book'][0]['title']</c>.
/// </summary>
/// <remarks>
/// A builder remembers its position, so one builder that is used for many elements in document order is faster than
/// a new builder for each. For that reason a builder can't be used by several threads at the same time.
/// </remarks>
/// <example>
/// <code>
/// var title = document.RootElement.GetProperty( "store" ).GetProperty( "book" )[0].GetProperty( "title" );
/// var path = new JsonPathBuilder( document ).GetPath( title ); // $['store']['book'][0]['title']
/// </code>
/// </example>
public class JsonPathBuilder
{
    private JsonElementLocator _locator;

    /// <summary>
    /// Creates a builder that gives paths from the root of the document of the first element that it is used for.
    /// </summary>
    public JsonPathBuilder()
    {
    }

    /// <summary>
    /// Creates a builder that gives paths from the root of a document.
    /// </summary>
    /// <param name="rootDocument">The document that <c>$</c> stands for.</param>
    public JsonPathBuilder( JsonDocument rootDocument )
        : this( rootDocument.RootElement )
    {
    }

    /// <summary>
    /// Creates a builder that gives paths from an element.
    /// </summary>
    /// <param name="rootElement">The element that <c>$</c> stands for.</param>
    public JsonPathBuilder( JsonElement rootElement )
    {
        _locator = new JsonElementLocator( rootElement, pooled: false );
    }

    /// <summary>
    /// Gets the normalized path of an element.
    /// </summary>
    /// <param name="targetElement">The element to find.</param>
    /// <returns>The path, or <see langword="null"/> when the element is not under the root of this builder.</returns>
    public string GetPath( in JsonElement targetElement )
    {
        if ( _locator == null )
        {
            var document = JsonElementAccessor.GetParent( targetElement );

            if ( document == null )
                return null;

            _locator = new JsonElementLocator( document.RootElement, pooled: false );
        }

        return _locator.GetPath( targetElement );
    }
}
