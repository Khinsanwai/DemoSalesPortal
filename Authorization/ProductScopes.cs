namespace DemoSalesPortal.Authorization;

/// <summary>
/// Product-related scopes from WSO2
/// </summary>
public static class ProductScopes
{
    public const string Read = "Product:Read";
    public const string List = "Product:List";
    public const string Write = "Product:Write";
    public const string Delete = "Product:Delete";

    /// <summary>
    /// All product scopes
    /// </summary>
    public static readonly string[] All = { Read, List, Write, Delete };
}
