namespace ModFileBulkEditor;

using ModFileBulkEditor.Constants;

public class ModFileBulkEditorMain
{


    public static void Main(string[] args)
    {
        CreateMod("[Scar] Statues", ModAuthor.InputPath, ModAuthor.FemaleOutputPath, Folders.Materials, [Folders.Normals, Folders.Models, Folders.Scar], Mappings.additionalMaterialMappings, Folders.Normals, [Folders.Models], true);
        CreateMod("[Scar] Statues - Doll Addon", ModAuthor.InputPath, ModAuthor.DollOutputPath, Folders.DollMaterials, [Folders.Scar], Mappings.additionalDollMappings);
        CreateMod("[Scar] Statues - Koba Add On", ModAuthor.KobaInputPath, ModAuthor.KobaOutputPath, Folders.Materials, [Folders.Normals, Folders.Models, Folders.Scar], null, Folders.Normals, [Folders.Models]);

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
        string OutputPath,
        string MaterialFolder, 
        List<string> copyFolders, 
        Dictionary<string, string>? additionalMaterialMappings = null,
        string? normalMapsName = null,
        List<string>? naiveMappingFolders = null,
        bool addAdditionalDiffuse = false
        )
    {
        var modCreator = new ModFileCreator(modName,
            OutputPath);

        var looseFileCopier = new LooseFileCopier(ModAuthor.CharacterShaderPath, 
            InputPath, 
            OutputPath);

        looseFileCopier.CovertDirectories(Convertors.Defaults, MaterialFolder);
        looseFileCopier.CopyDirectories(copyFolders);

        modCreator.CreateMaterialOptions(MaterialFolder, additionalMaterialMappings);
        modCreator.CreateRequiredOptions(MaterialFolder, normalMapsName, naiveMappingFolders, addAdditionalDiffuse);
        JSONFileCreator.WriteJSONFile(OutputPath, ModAuthor.metaOutputJSONFile, modCreator.metaFile);
    }

    private static void CreateAddOnMod (
        string modName,
        string InputPath,
        string OutputPath
        )
    {
        var modCreator = new ModFileCreator(modName, OutputPath);
        var looseFileCopier = new LooseFileCopier(ModAuthor.CharacterShaderPath,
            InputPath,
            OutputPath);

        looseFileCopier.CovertDirectories(Convertors.Defaults, InputPath);

    }
}
