namespace ModFileBulkEditor.Models;

using ModFileBulkEditor.Constants;
using ModFileBulkEditor.Enums;
using System.Text.Json.Serialization;

public struct PenumbraMetaFile
{
	public int FileVersion { get; set; }
	public string Identifier { get; set; }
	public string Name { get; set; }
	public string Author { get; set; }
	public string Description { get; set; }
	public string Image { get; set; }
	public string Version { get; set; }
    public string Website { get; set; }
    public Dictionary<int, string> PageNames { get; set; }
	public List<PenumbraModGroup> Groups { get; set; }

    public PenumbraMetaFile() {
		FileVersion = ModAuthor.ModFileVersin;
        Identifier = Guid.NewGuid().ToString();
		Name = string.Empty;
        Author = ModAuthor.Author;
		Description = string.Empty;
        Version = ModAuthor.Version;
		Image = string.Empty;
        Version = string.Empty;
        Website = string.Empty;
		PageNames = [];
		Groups = [];
    }
}

public struct PenumbraModGroup {
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PenumbraModGroupType Type { get; set; }
	public string Id { get; set; }
    public string Name { get; set; }
    public int? DefaultSettings { get; set; }
    public string? ParentSetting { get; set; }
    public int? Page { get; set; }
    public int? Priority { get; set; }
    public List<PenumbraModOption> Options { get; set; }
    public List<string> Layout { get; set; }

    public PenumbraModGroup()
    {
        Id = Guid.NewGuid().ToString();
		Type = PenumbraModGroupType.Single;
		DefaultSettings = 0;
		Name = "";
		Options = [];
    }
}

public struct PenumbraModOption
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Dictionary<string, string> Files { get; set; }
    public Dictionary<string, string> FileSwaps { get; set; }
    public int? Priority { get; set; }

    public PenumbraModOption() {
		Id = Guid.NewGuid().ToString();
		Name = string.Empty;
		Description = string.Empty;
		Files = [];
		FileSwaps = [];
    }

	public readonly void Add(PenumbraModOption otherOption)
	{
		foreach ((var key, var value) in otherOption.Files)
		{
			Files[key] = value;
		}

		foreach ((var key, var value) in otherOption.FileSwaps)
		{
			FileSwaps[key] = value;
		}
	}
}
