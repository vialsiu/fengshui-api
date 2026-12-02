namespace FengShui.Client.Models;

/// <summary>
/// a kind of furniture with its size in half-squares
/// </summary>
public class FurnitureType
{
    /// <summary>its id</summary>
    public int Id { get; set; }
    /// <summary>short code, like bed</summary>
    public string? Code { get; set; }
    /// <summary>display name</summary>
    public string? Name { get; set; }
    /// <summary>width before it's turned</summary>
    public int Width { get; set; }
    /// <summary>depth before it's turned</summary>
    public int Height { get; set; }
    /// <summary>rugs are flat, qi flows over them</summary>
    public bool IsFlat { get; set; }
    /// <summary>its feng shui element</summary>
    public string? Element { get; set; }
}
