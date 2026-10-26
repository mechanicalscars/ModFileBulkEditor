namespace ModFileBulkEditor;

using ModFileBulkEditor.Constants;

public class ModFileBulkEditorMain
{
    private static readonly List<(string, MaterialConvertor?, TextureConvertor?)> FoldersAndConvertors = [
        (Folders.StoneMarbleFolder, MaterialConvertors.TurnMaterialStoneMarble, null),
        (Folders.StoneMatteFolder, MaterialConvertors.TurnMaterialStoneMatte, null),
        (Folders.GoldFolder, MaterialConvertors.TurnMaterialGold, null),
        (Folders.IronFolder, MaterialConvertors.TurnMaterialIron, null),
        (Folders.JadeFolder, MaterialConvertors.TurnMaterialJade, null),
        (Folders.LatexFolder, MaterialConvertors.TurnMaterialWhiteLatex, null),
    ];

    private static readonly List<(string, MaterialConvertor?, TextureConvertor?)> SeeThroughFolders = [
        (Folders.IceFolder, MaterialConvertors.TurnMaterialIce, null),
        (Folders.HologramFolder, MaterialConvertors.TurnMaterialHologram, null)
    ];

    public static void Main(string[] args)
    {
        CreateMod("[Scar] Statues", ModAuthor.InputPath, ModAuthor.FemaleOutputPath, Folders.MaterialsFolder, [Folders.NormalsFolder, Folders.ModelsFolder, Folders.ScarFolder], Mappings.additionalMaterialMappings, Folders.NormalsFolder, [Folders.ModelsFolder], true);
        CreateMod("[Scar] Statues - Doll Addon", ModAuthor.InputPath, ModAuthor.DollOutputPath, Folders.DollMaterialFolder, [Folders.ScarFolder], Mappings.additionalDollMappings);

        //var iceMetaFile = new Models.PenumbraMetaFile() { Name = "[Scar] Statues - Ice Addon", Author = "Scar", Version = Constants.Version };
        //CreateIceMod(iceMetaFile, Constants.InputPath, Constants.IceOutputPath, Constants.MaterialsFolder, Constants.NormalsFolder, Constants.additionalMaterialMappings, Constants.additionalNormalIceMappings);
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
        Dictionary<string, string> additionalMaterialMappings,
        string? normalMapsFolderName = null,
        List<string>? naiveMappingFolders = null,
        bool addAdditionalDiffuse = false
        )
    {
        var modCreator = new ModFileCreator(modName,
            OutputPath);

        var looseFileCopier = new LooseFileCopier(ModAuthor.CharacterShaderPath, 
            InputPath, 
            OutputPath);

        looseFileCopier.CovertDirectories(FoldersAndConvertors, MaterialFolder);
        looseFileCopier.CopyDirectories(copyFolders);

        modCreator.CreateMaterialOptions(MaterialFolder, additionalMaterialMappings);
        modCreator.CreateRequiredOptions(MaterialFolder, normalMapsFolderName, naiveMappingFolders, addAdditionalDiffuse);
        JSONFileCreator.WriteJSONFile(OutputPath, ModAuthor.metaOutputJSONFile, modCreator.metaFile);
    }

    //private static void CreateIceMod(
    //    Models.PenumbraMetaFile metaFile,
    //    string InputPath,
    //    string outputPath,
    //    string materialsFolderName,
    //    string normalMapsFolderName,
    //    Dictionary<string, string> additionalMaterialMappings,
    //    Dictionary<string, string> additionalNormalMappings
    //    )
    //{
    //    var modCreator = new ModFileCreator(ModAuthor.CharacterShaderPath,
    //        InputPath,
    //        outputPath);

    //    modCreator.CovertDirectories(SeeThroughFolders, materialsFolderName);

    //    var normalsInputPath = Path.Combine(InputPath, normalMapsFolderName);
    //    var normalsOutputPath = Path.Combine(outputPath, normalMapsFolderName);
    //    var normalsAdditionalInputPath = Path.Combine(InputPath, Folders.AdditionalNormalsFolder);

    //    var normalsOptionOutputPath = Path.Combine(normalsOutputPath, "Ice Normals");

    //    modCreator.ConvertDirectory(normalsInputPath, normalsOptionOutputPath, null, TextureConvertors.ConvertIceTextures);
    //    modCreator.ConvertDirectory(normalsAdditionalInputPath, normalsOptionOutputPath, null, TextureConvertors.ConvertIceTextures);

    //    modCreator.WriteMetaAndDefaultFiles(metaFile);
    //    modCreator.WriteFileRedirections(materialsFolderName, additionalMaterialMappings);
    //    modCreator.WriteFileRedirections(normalMapsFolderName, additionalNormalMappings);
    //}
}
