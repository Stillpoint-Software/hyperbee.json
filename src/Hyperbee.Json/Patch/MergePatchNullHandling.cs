namespace Hyperbee.Json.Patch;

/// <summary>
/// What <see cref="JsonMergePatch"/> does when the target document sets a property to null.
/// </summary>
/// <remarks>
/// In a merge patch, null removes a property, so a patch that sets a property to null does not exist.
/// </remarks>
public enum MergePatchNullHandling
{
    /// <summary>
    /// Throw a <see cref="JsonPatchException"/> with the location of the null. A patch that is returned always
    /// produces the exact target document.
    /// </summary>
    Throw,

    /// <summary>
    /// Treat the null property as one that is absent. Applying the patch produces the target document without it.
    /// </summary>
    Omit
}
