using System.Text.Json;

namespace PaimonMultiplier.Common.Data.Provider;
internal sealed class LocalAssetProvider : IAssetProvider
{
    public IEnumerable<string> EnumerateAvatarConfigFiles()
    {
        return Directory.GetFiles(AssetPaths.AvatarConfig);
    }

    public JsonDocument GetFileAsJsonDocument(string fullPath)
    {
        using FileStream fileStream = new(fullPath, FileMode.Open, FileAccess.Read);
        return JsonDocument.Parse(fileStream);
    }

    public JsonDocument GetExcelTableJson(string assetName)
    {
        string filePath = AssetPaths.ExcelFile(assetName);
        using FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read);

        return JsonDocument.Parse(fileStream);
    }
}
