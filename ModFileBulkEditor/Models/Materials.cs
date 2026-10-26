namespace ModFileBulkEditor.Models;


public struct MaterialTexturePaths
{
    public HashSet<string> NormalTextures = [];
    public HashSet<string> DiffuseTextures = [];
    public HashSet<string> MaskTextures = [];
    public HashSet<string> IndexTextures = [];

    public MaterialTexturePaths() { }

    public readonly void UnionWith(MaterialTexturePaths paths)
    {
        NormalTextures.UnionWith(paths.NormalTextures);
        DiffuseTextures.UnionWith(paths.DiffuseTextures);
        MaskTextures.UnionWith(paths.MaskTextures);
        IndexTextures.UnionWith(paths.IndexTextures);
    }
}
