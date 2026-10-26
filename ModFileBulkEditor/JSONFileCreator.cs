using System.Text.Json;

namespace ModFileBulkEditor;

using System.Text.Json.Serialization;

public class JSONFileCreator
{
    public static readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        IncludeFields = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,

    };

    public static void WriteJSONFile<T>(string modPath, string fileName, T seralizeTarget)
    {
        var fileFullPath = Path.Combine(modPath, fileName);
        var jsonMapping = JsonSerializer.Serialize<T>(seralizeTarget, jsonSerializerOptions);
        File.WriteAllText(fileFullPath, jsonMapping);
    }
}
