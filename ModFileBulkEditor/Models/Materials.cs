namespace ModFileBulkEditor.Models;


public struct MaterialTexturePaths
{
    public HashSet<string> NormalTextures = [];
    public HashSet<string> DiffuseTextures = [];

    public MaterialTexturePaths() { }

    public readonly void UnionWith(MaterialTexturePaths paths)
    {
        NormalTextures.UnionWith(paths.NormalTextures);
        DiffuseTextures.UnionWith(paths.DiffuseTextures);
    }
}
