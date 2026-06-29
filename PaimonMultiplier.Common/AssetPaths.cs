namespace PaimonMultiplier.Common;

public static class AssetPaths
{
    private static readonly string s_basePath = AppContext.BaseDirectory;

    public static string Excel => Path.Combine(s_basePath, "assets", "excel");
    public static string AvatarConfig => Path.Combine(s_basePath, "assets", "binout", "avatar");
    public static string Security => Path.Combine(s_basePath, "assets", "security");

    public static string SecurityFile(string fileName) => Path.Combine(Security, fileName);
    public static string ExcelFile(string fileName) => Path.Combine(Excel, fileName);
}
