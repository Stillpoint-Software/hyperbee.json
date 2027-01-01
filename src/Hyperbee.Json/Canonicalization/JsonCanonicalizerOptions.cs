namespace Hyperbee.Json.Canonicalization;

/// <summary>
/// Options for <see cref="JsonCanonicalizer"/>. The default value follows RFC 8785 as published.
/// </summary>
public readonly record struct JsonCanonicalizerOptions
{
    /// <summary>
    /// Gets whether negative zero throws a <see cref="JsonCanonicalizationException"/>. The default is
    /// <see langword="false"/>, which writes it as <c>0</c>.
    /// </summary>
    /// <remarks>
    /// RFC 8785 writes <c>-0</c> as <c>0</c> (section 3.2.2.3 and appendix B), so documents that differ only in that
    /// sign have the same canonical form. Verified erratum 7920 recommends that a parser reports <c>-0</c> as an
    /// error, because code that reads the original text can still tell the two apart. Set this to follow the erratum.
    /// </remarks>
    public bool RejectNegativeZero { get; init; }
}
