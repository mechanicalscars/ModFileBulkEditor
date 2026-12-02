namespace ModFileBulkEditor;

using ModFileBulkEditor.Constants;

public class ModFileBulkEditorMain
{


    public static void Main(string[] args)
    {
        //CreateMod("[Scar] Statues", ModAuthor.InputPath, Folders.Materials, [Folders.Normals, Folders.Models, Folders.Scar], Mappings.additionalMaterialMappings, Folders.Normals, [Folders.Models], true);
        //CreateMod("[Scar] Statues - Koba Add On", ModAuthor.KobaInputPath, Folders.Materials, [Folders.Normals], null, Folders.Normals);
        CreateMod("[Scar] Statues - Faceless Au Ra Add On", "E:\\ScarMods\\Statues\\Faceless", Folders.Materials, [Folders.Normals], Mappings.additionalFacelessMappings, Folders.Normals, Description: ModAuthor.StatueFacelessModDescription);

        //var iceMetaFile = new Models.PenumbraMetaFile() { Name = "[Scar] Statues - Ice Addon", Author = "Scar", Version = Constants.Version };
        //CreateIceMod(iceMetaFile, Constants.InputPath, Constants.IceOutputPath, Constants.Materials, Constants.Normals, Constants.additionalMaterialMappings, Constants.additionalNormalIceMappings);
    }

    /* 
     * meta file:
     *  Groups:
     *   - [Body Part] Materials
     *   - [Body Part] Textures
     *   - [Body Part] Files
     *   - For Body & Other  Files, has smooth normals
     *   - Combining Groups
     */

    private static void CreateMod(
        string modName,
        string InputPath,
        string MaterialFolder, 
        List<string> copyFolders, 
        Dictionary<string, string>? additionalMaterialMappings = null,
        string? normalMapsName = null,
        List<string>? naiveMappingFolders = null,
        bool createDiffuseOptions = false,
        string? Description = null
        )
    {
        var outputPath = Path.Combine(ModAuthor.ModFolder, modName);
        var modCreator = new ModFileCreator(modName,
            outputPath,
            Description);

        var looseFileCopier = new LooseFileCopier(ModAuthor.CharacterShaderPath, 
            InputPath,
            outputPath);

        looseFileCopier.CovertDirectories(Convertors.Defaults, MaterialFolder);
        looseFileCopier.CopyDirectories(copyFolders);

        modCreator.CreateMaterialOptions(MaterialFolder, additionalMaterialMappings);
        modCreator.CreateRequiredOptions(MaterialFolder, naiveMappingFolders, normalMapsName);
        if (createDiffuseOptions)
        {
            modCreator.CreateDiffuseOptions();
        }
        JSONFileCreator.WriteJSONFile(outputPath, ModAuthor.metaOutputJSONFile, modCreator.metaFile);
    }
}
