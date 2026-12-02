using System.Net.NetworkInformation;
using Penumbra.GameData.Structs;

namespace ModFileBulkEditor.Constants;

public static class ModAuthor
{
    public static readonly string Author = "Scar";
    public static readonly string Version = "1.11.0";
    public static readonly string metaOutputJSONFile = "meta.json";
    public static readonly int ModFileVersin = 4;

    public static readonly string ModFolder = "E:\\FFXIVModsDT\\";

    public static readonly string FemaleOutputPath = $"{ModFolder}[Scar] Statues";
    public static readonly string DollOutputPath = $"{ModFolder}[Scar] Statues - Doll Add On";
    public static readonly string IceOutputPath = $"{ModFolder}[Scar] Statues - Ice Add On";
    public static readonly string KobaOutputPath = $"{ModFolder}[Scar] Statues - Koba Add On";

    public static readonly string InputPath = "E:\\ScarMods\\Statues";
    public static readonly string KobaInputPath = "E:\\ScarMods\\Statues\\Koba";

    public static readonly string CharacterShaderPath = "E:\\ScarMods\\Statues\\character.shpk";

    public static readonly string StatueModDescription = "Statues for All*!\n" +
        "Works with:\n " +
        "- Bibo, gen3 and Doll2 Based materials\n" +
        "- Tre's extra Hotdog options ( https://heliosphere.app/mod/ftaxs2xnvh7d75v2yvwf0tmsb4 )\n" +
        "- Cultist's YAS YAP ( https://heliosphere.app/mod/yenis ) \n\n" +
        "If you want to create your own mods and still reference the same textures, " +
        "the paths \"scar/texture/statue.tex\" and \"scar/texture/statue_x4.tex\" will be active in the \"Other Textures\" Option as hooks for you to use for diffuse textures, " +
        "and there is an option for custom textures.\n\n" +
        "Minor Bug:\n" +
        "If you run into shadows (example: Vanilla Small Clothes or Galatea Bustier), \n" +
        "that is unfortunately a side effect of swapping the shaders from skin to character. \n" +
        "To fix that, you will have to remove the vertex colours on the 3D model on a case by case basis. Might be better just to find an upscale somewhere, apologies.\n" +
        "In addition, face paints do not play nicely with the character shader, so please remove them and your vanilla facial tattoos (other facial features should still work though).";

    public static readonly string StatueFacelessModDescription = """
        Faceless Addition to Statues. Works with: https://xivmodarchive.com/modid/155079
        To make it work, turn off the Base statues Face/Eye models and Massaged normals.
        Relative priority:
        - Faceless: 0
        - Statue: 1
        - This Add On: 2
        """;
    public static readonly string StatueModAddOnDescription = "Hey! This is a (mostly) script generated add on to Scar's Statue Mod. You can find it [link] here, and the script to generate it [here].";
}

public static class Folders
{
    public static readonly string Models = "Model";
    public static readonly string Materials = "Material";
    public static readonly string Normals = "Normal";
    public static readonly string DollMaterials = "Doll Material";
    public static readonly string Scar = "scar";
    public static readonly string AdditionalNormals = "Normals - See Through Addon";

    public static readonly string materialGroupName = "Material";
    public static readonly string baseTexturesGroupName = "Textures";
    public static readonly string requiredFilesGroupName = "Files";

    public static readonly string Jade = "Jade";
    public static readonly string Gold = "Gold";
    public static readonly string Iron = "Iron";
    public static readonly string StoneMarble = "Stone (Marble)";
    public static readonly string StoneMatte = "Stone (Matte)";
    public static readonly string Latex = "Latex";
    public static readonly string Ice = "Ice";
    public static readonly string Hologram = "Hologram";
}

public static class ModOptions
{
    public static readonly Dictionary<int, string> PageNames = new(){ 
        { 0, "Materials and Textures" }, 
        { 1, "Required Files" } };

    public static readonly string ScarStatuePathPrefix = "scar/texture/statue";

    public static readonly string ScarStoneTexturePath = "scar\\texture\\stone_lighter.tex";
    public static readonly string ScarStonex4TexturePath = "scar\\texture\\stone_lighter_x4.tex";
    public static readonly string ScarStoneDarkerTexturePath = "scar\\texture\\stone_darker.tex";
    public static readonly string ScarStoneDarkerx4TexturePath = "scar\\texture\\stone_darker_x4.tex";
    public static readonly string ScarGraniteTexturePath = "scar\\texture\\granite.tex";
    public static readonly string ScarGranitex4TexturePath = "scar\\texture\\granite_x4.tex";
    public static readonly string ScarCustomTexturePath = "scar\\texture\\custom.tex";
    public static readonly string ScarCustomx4TexturePath = "scar\\texture\\custom_x4.tex";
    public static readonly string SmoothNomalsTexturePath = "scar\\texture\\smooth_normal.tex";
    public static readonly string IceTexturePath = "scar\\texture\\ice.tex";
    public static readonly string WhiteTexturePath = "scar\\texture\\white.tex";
    public static readonly string BlackTexturePath = "scar\\texture\\black.tex";


    public static readonly string WhiteInGameTexturePath = "chara/common/texture/white.tex";
    public static readonly string BlackInGameTexturePath = "chara/common/texture/black.tex";

    public static readonly string[] X4TextureSubpaths = ["_fac_base", "hir_a", "_etc_", "_acc_", "_x4"];
    public static readonly string[] AccentMaterialSubpaths = ["_etc_", "_acc_", "_fac_b"];
    public static readonly string[] SmoothIgnoringSubPaths = ["/hair/", "/tail/", "/zear/", "/face/", "/eye/"];

    public static readonly Dictionary<string, List<string>> alternativePartsSplits = new() {
        {"Doll", ["doll"] },
        {"Eyes", ["_iri_", "/eye/", "fac.mdl", "eyes"] },
        {"Face", ["/face/", "face"] },
        {"Body", ["/body/", "chara/bibo_", "body"] },
        {"Hair and Ears", ["/hair/", "/zear/", "hair and ears"] },
        {"Tails", ["/tail/", "tails"] }
    };

    public static readonly string fallbackPartName = "Other";

    public static readonly string diffuseMarbleName = "Light Marble";
    public static readonly string diffuseDarkMarbleName = "Dark Marble";
    public static readonly string diffuseGraniteName = "Granite";
    public static readonly string diffuseWhiteName = "Pure White";
    public static readonly string diffuseBlackName = "Pure Black";
    public static readonly string diffuseCustomName = "Custom Texture";
    public static readonly string diffuseIceName = "Ice";

    public static readonly List<(string, string, string)> diffuseMappings = [
        (diffuseMarbleName, ScarStonex4TexturePath, ScarStoneTexturePath),
        (diffuseDarkMarbleName, ScarStoneDarkerx4TexturePath, ScarStoneDarkerTexturePath),
        (diffuseGraniteName, ScarGranitex4TexturePath, ScarGraniteTexturePath),
        (diffuseWhiteName, WhiteTexturePath, WhiteTexturePath),
        (diffuseBlackName, BlackTexturePath, BlackTexturePath),
        (diffuseCustomName, ScarCustomx4TexturePath, ScarCustomTexturePath)
        //(diffuseIceName, IceTexturePath, IceTexturePath)
    ];

    public static readonly HashSet<String> additionalDiffuseTextures = [
        "scar/texture/statue.tex",
        "scar/texture/statue_x4.tex"
    ];

    public static readonly string vanillaNormalsOptionName = "Massaged Normals";
    public static readonly string smoothNormalsOptionName = "Smooth Normals";
    public static readonly string requiredFilesOptionName = "Required Files";

    public static readonly List<string> fileSwapOptionNames = [];
    public static readonly string SmoothNormalsDescription = "For when you want your statues to have less texture.";
}

public static class MaterialOptions
{
    public static readonly HalfColor goldHalfColor = Utils.getHalfColorFromRGB(245, 200, 65);
    public static readonly HalfColor goldDarkerHalfColour = Utils.getHalfColorFromRGB(110, 86, 38);
    public static readonly HalfColor ironHalfColor = Utils.getHalfColorFromRGB(187, 187, 187);
    public static readonly HalfColor ironDarkerHalfColour = Utils.getHalfColorFromRGB(153, 153, 153);
    public static readonly HalfColor whiteHalfColor = Utils.getHalfColorFromRGB(255, 255, 255);
    public static readonly HalfColor whiteDarkerHalfColor = Utils.getHalfColorFromRGB(180, 180, 180);
    public static readonly HalfColor jadeHalfDiffuseColour = Utils.getHalfColorFromRGB(50, 131, 99);
    public static readonly HalfColor jadeHalfDarkerColour = Utils.getHalfColorFromRGB(25, 85, 85);
    public static readonly HalfColor jadeHalfSpecularColour = Utils.getHalfColorFromRGB(172, 254, 187);
    public static readonly HalfColor blackHalfColor = Utils.getHalfColorFromRGB(0, 0, 0);
    public static readonly HalfColor iceHalfColor = Utils.getHalfColorFromRGB(146, 171, 221);
    public static readonly HalfColor hologramHalfColor = Utils.getHalfColorFromRGB(0, 155, 255);

    public static readonly string CharacterPackageName = "character.shpk";

    public static readonly uint shaderTextureModeKey = 0xB616DC5A;
    public static readonly uint shaderVertexModeKey = 0xF52CCF05;
    public static readonly uint textureModeCompatability = 1611594207;
    public static readonly uint vertexModeMulti = 2815623008;

    //static readonly uint fauxWindMultiplierKey = 1611594207;
    //static readonly uint FauxWindAmplitudeKey = 2815623008;
    public static readonly uint AlphaThresholdDivisorKey = 699138595;
    public static readonly uint AlphaThresholdDivisorVertexAlphaKey = 2912215636;

    public static readonly float AlphaThreshold = 1.1f;
    public static readonly float AlphaThresholdDivsorVertexAlpha = 1.0f;

}

public static class Convertors
{
    public static readonly Dictionary<string, MaterialConvertor> Defaults = new() {
        { Folders.StoneMarble,        MaterialConvertors.TurnMaterialStoneMarble },
        { Folders.StoneMatte,         MaterialConvertors.TurnMaterialStoneMatte },
        { Folders.Gold,               MaterialConvertors.TurnMaterialGold },
        { Folders.Iron,               MaterialConvertors.TurnMaterialIron },
        { Folders.Jade,               MaterialConvertors.TurnMaterialJade },
        { Folders.Latex,              MaterialConvertors.TurnMaterialWhiteLatex },
        { Folders.Ice,                MaterialConvertors.TurnMaterialIce }
    };

    public static readonly Dictionary<string, MaterialConvertor> SeeThroughFolders = new() {
        { Folders.Hologram, MaterialConvertors.TurnMaterialHologram }
    };
}

public static class Mappings
{
        public static readonly Dictionary<string, string> additionalMaterialMappings = new() {
        { "chara/human/c0401/obj/body/b0001/material/v0001/mt_c0401b0001_a.mtrl", "chara\\human\\c0201\\obj\\body\\b0001\\material\\v0001\\mt_c0201b0001_a.mtrl" },
        { "chara/human/c1801/obj/body/b0001/material/v0001/mt_c1801b0001_a.mtrl", "chara\\human\\c0201\\obj\\body\\b0001\\material\\v0001\\mt_c0201b0001_a.mtrl" },
        { "chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_a.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_a.mtrl" },
        { "chara/human/c0401/obj/body/b0001/material/v0001/mt_c0401b0001_b.mtrl", "chara\\human\\c0201\\obj\\body\\b0001\\material\\v0001\\mt_c0201b0001_b.mtrl" },
        { "chara/human/c1801/obj/body/b0001/material/v0001/mt_c1801b0001_b.mtrl", "chara\\human\\c0201\\obj\\body\\b0001\\material\\v0001\\mt_c0201b0001_b.mtrl" },
        { "chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_b.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_b.mtrl" },
        { "chara/human/c0401/obj/body/b0001/material/v0001/mt_c0401b0001_bibo.mtrl", "chara\\human\\c0201\\obj\\body\\b0001\\material\\v0001\\mt_c0201b0001_bibo.mtrl" },
        { "chara/human/c1801/obj/body/b0001/material/v0001/mt_c1801b0001_bibo.mtrl", "chara\\human\\c0201\\obj\\body\\b0001\\material\\v0001\\mt_c0201b0001_bibo.mtrl" },
        { "chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_bibo.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_bibo.mtrl" },
        { "chara/human/c0201/obj/hair/h0052/material/v0001/mt_c0201h0052_acc_b.mtrl", "chara\\human\\c0201\\obj\\hair\\h0051\\material\\v0001\\mt_c0201h0051_acc_b.mtrl" },
        { "chara/human/c0201/obj/hair/h0053/material/v0001/mt_c0201h0053_acc_b.mtrl", "chara\\human\\c0201\\obj\\hair\\h0051\\material\\v0001\\mt_c0201h0051_acc_b.mtrl" },
        { "chara/human/c0201/obj/hair/h0052/material/v0001/mt_c0201h0052_hir_a.mtrl", "chara\\human\\c0201\\obj\\hair\\h0051\\material\\v0001\\mt_c0201h0051_hir_a.mtrl" },
        { "chara/human/c0201/obj/hair/h0053/material/v0001/mt_c0201h0053_hir_a.mtrl", "chara\\human\\c0201\\obj\\hair\\h0051\\material\\v0001\\mt_c0201h0051_hir_a.mtrl" },
        { "chara/human/c0401/obj/hair/h0061/material/v0001/mt_c0401h0061_acc_b.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_acc_b.mtrl" },
        { "chara/human/c0601/obj/hair/h0061/material/v0001/mt_c0601h0061_acc_b.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_acc_b.mtrl" },
        { "chara/human/c1001/obj/hair/h0061/material/v0001/mt_c1001h0061_acc_b.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_acc_b.mtrl" },
        { "chara/human/c1401/obj/hair/h0061/material/v0001/mt_c1401h0061_acc_b.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_acc_b.mtrl" },
        { "chara/human/c1801/obj/hair/h0061/material/v0001/mt_c1801h0061_acc_b.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_acc_b.mtrl" },
        { "chara/human/c0401/obj/hair/h0061/material/v0001/mt_c0401h0061_hir_a.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_hir_a.mtrl" },
        { "chara/human/c0601/obj/hair/h0061/material/v0001/mt_c0601h0061_hir_a.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_hir_a.mtrl" },
        { "chara/human/c1001/obj/hair/h0061/material/v0001/mt_c1001h0061_hir_a.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_hir_a.mtrl" },
        { "chara/human/c1401/obj/hair/h0061/material/v0001/mt_c1401h0061_hir_a.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_hir_a.mtrl" },
        { "chara/human/c1801/obj/hair/h0061/material/v0001/mt_c1801h0061_hir_a.mtrl", "chara\\human\\c0201\\obj\\hair\\h0061\\material\\v0001\\mt_c0201h0061_hir_a.mtrl" },
        { "chara/human/c0601/obj/hair/h0052/material/v0001/mt_c0601h0052_acc_b.mtrl", "chara\\human\\c0601\\obj\\hair\\h0051\\material\\v0001\\mt_c0601h0051_acc_b.mtrl" },
        { "chara/human/c0601/obj/hair/h0053/material/v0001/mt_c0601h0053_acc_b.mtrl", "chara\\human\\c0601\\obj\\hair\\h0051\\material\\v0001\\mt_c0601h0051_acc_b.mtrl" },
        { "chara/human/c0601/obj/hair/h0052/material/v0001/mt_c0601h0052_hir_a.mtrl", "chara\\human\\c0601\\obj\\hair\\h0051\\material\\v0001\\mt_c0601h0051_hir_a.mtrl" },
        { "chara/human/c0601/obj/hair/h0053/material/v0001/mt_c0601h0053_hir_a.mtrl", "chara\\human\\c0601\\obj\\hair\\h0051\\material\\v0001\\mt_c0601h0051_hir_a.mtrl" },
        { "chara/human/c0801/obj/face/f0002/material/mt_c0801f0002_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0801/obj/face/f0003/material/mt_c0801f0003_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0801/obj/face/f0004/material/mt_c0801f0004_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0801/obj/face/f0101/material/mt_c0801f0101_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0801/obj/face/f0102/material/mt_c0801f0102_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0801/obj/face/f0103/material/mt_c0801f0103_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0801/obj/face/f0104/material/mt_c0801f0104_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0001/material/mt_c1801f0001_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0002/material/mt_c1801f0002_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0003/material/mt_c1801f0003_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0004/material/mt_c1801f0004_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0101/material/mt_c1801f0101_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0102/material/mt_c1801f0102_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0103/material/mt_c1801f0103_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1801/obj/face/f0104/material/mt_c1801f0104_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0001/material/mt_c1401f0001_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0002/material/mt_c1401f0002_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0003/material/mt_c1401f0003_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0004/material/mt_c1401f0004_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0101/material/mt_c1401f0101_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0102/material/mt_c1401f0102_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0103/material/mt_c1401f0103_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1401/obj/face/f0104/material/mt_c1401f0104_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0201/obj/face/f0001/material/mt_c0201f0001_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0201/obj/face/f0002/material/mt_c0201f0002_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0201/obj/face/f0003/material/mt_c0201f0003_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0201/obj/face/f0004/material/mt_c0201f0004_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0401/obj/face/f0101/material/mt_c0401f0101_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0401/obj/face/f0102/material/mt_c0401f0102_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0401/obj/face/f0103/material/mt_c0401f0103_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0401/obj/face/f0104/material/mt_c0401f0104_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0001/material/mt_c0601f0001_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0002/material/mt_c0601f0002_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0003/material/mt_c0601f0003_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0004/material/mt_c0601f0004_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0104/material/mt_c0601f0104_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0103/material/mt_c0601f0103_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0102/material/mt_c0601f0102_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0601/obj/face/f0101/material/mt_c0601f0101_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0004/material/mt_c1001f0004_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0003/material/mt_c1001f0003_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0002/material/mt_c1001f0002_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0001/material/mt_c1001f0001_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0104/material/mt_c1001f0104_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0103/material/mt_c1001f0103_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0102/material/mt_c1001f0102_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1001/obj/face/f0101/material/mt_c1001f0101_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0201/obj/face/f0005/material/mt_c0201f0005_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0106/material/mt_c1601f0106_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0105/material/mt_c1601f0105_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0107/material/mt_c1601f0107_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0108/material/mt_c1601f0108_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0005/material/mt_c1601f0005_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0006/material/mt_c1601f0006_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0007/material/mt_c1601f0007_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c1601/obj/face/f0008/material/mt_c1601f0008_iri_a.mtrl", "chara\\human\\c0801\\obj\\face\\f0001\\material\\mt_c0801f0001_iri_a.mtrl" },
        { "chara/human/c0801/obj/hair/h0052/material/v0001/mt_c0801h0053_acc_b.mtrl", "chara\\human\\c0801\\obj\\hair\\h0052\\material\\v0001\\mt_c0801h0052_acc_b.mtrl" },
        { "chara/human/c0201/obj/hair/h0115/material/v0001/mt_c0201h0115_hir_a.mtrl", "chara\\human\\c0801\\obj\\hair\\h0115\\material\\v0001\\mt_c0801h0115_hir_a.mtrl" },
        { "chara/human/c1401/obj/body/b0001/material/v0001/mt_c1401b0001_a.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_a.mtrl" },
        { "chara/human/c1401/obj/body/b0001/material/v0001/mt_c1401b0001_b.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_b.mtrl" },
        { "chara/human/c1401/obj/body/b0001/material/v0001/mt_c1401b0001_bibo.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_bibo.mtrl" },
        { "chara/human/c1401/obj/face/f0101/material/mt_c1401f0101_fac_c.mtrl", "chara\\human\\c1401\\obj\\face\\f0001\\material\\mt_c1401f0001_fac_c.mtrl" },
        { "chara/human/c1401/obj/face/f0104/material/mt_c1401f0104_fac_c.mtrl", "chara\\human\\c1401\\obj\\face\\f0004\\material\\mt_c1401f0004_fac_c.mtrl" },
        { "chara/human/c1401/obj/face/f0101/material/mt_c1401f0101_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0001\\material\\mt_c1401f0001_fac_b.mtrl" },
        { "chara/human/c1401/obj/face/f0102/material/mt_c1401f0102_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0002\\material\\mt_c1401f0002_fac_b.mtrl" },
        { "chara/human/c1401/obj/face/f0103/material/mt_c1401f0103_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0003\\material\\mt_c1401f0003_fac_b.mtrl" },
        { "chara/human/c1401/obj/face/f0104/material/mt_c1401f0104_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0004\\material\\mt_c1401f0004_fac_b.mtrl" },
        { "chara/human/c1401/obj/tail/t0101/material/v0001/mt_c1401t0101_a.mtrl", "chara\\human\\c1401\\obj\\tail\\t0001\\material\\v0001\\mt_c1401t0001_a.mtrl" },
        { "chara/human/c1401/obj/tail/t0102/material/v0001/mt_c1401t0102_a.mtrl", "chara\\human\\c1401\\obj\\tail\\t0002\\material\\v0001\\mt_c1401t0002_a.mtrl" },
        { "chara/human/c1401/obj/tail/t0103/material/v0001/mt_c1401t0103_a.mtrl", "chara\\human\\c1401\\obj\\tail\\t0003\\material\\v0001\\mt_c1401t0003_a.mtrl" },
        { "chara/human/c1401/obj/tail/t0104/material/v0001/mt_c1401t0104_a.mtrl", "chara\\human\\c1401\\obj\\tail\\t0004\\material\\v0001\\mt_c1401t0004_a.mtrl" },
        { "chara/human/c1601/obj/face/f0005/material/mt_c1601f0005_fac_a.mtrl", "chara\\human\\c1601\\obj\\face\\f0105\\material\\mt_c1601f0105_fac_a.mtrl" },
        { "chara/human/c1601/obj/face/f0006/material/mt_c1601f0006_fac_a.mtrl", "chara\\human\\c1601\\obj\\face\\f0106\\material\\mt_c1601f0106_fac_a.mtrl" },
        { "chara/human/c1601/obj/face/f0007/material/mt_c1601f0007_fac_a.mtrl", "chara\\human\\c1601\\obj\\face\\f0107\\material\\mt_c1601f0107_fac_a.mtrl" },
        { "chara/human/c1601/obj/face/f0008/material/mt_c1601f0008_fac_a.mtrl", "chara\\human\\c1601\\obj\\face\\f0108\\material\\mt_c1601f0108_fac_a.mtrl" },
        { "chara/human/c1601/obj/face/f0108/material/mt_c1601f0108_fac_b.mtrl", "chara\\human\\c1601\\obj\\face\\f0008\\material\\mt_c1601f0008_fac_b.mtrl" },
        { "chara/human/c1601/obj/body/b0001/material/v0002/mt_c1601b0001_a.mtrl","chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_a.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0003/mt_c1601b0001_a.mtrl","chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_a.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0004/mt_c1601b0001_a.mtrl","chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_a.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0005/mt_c1601b0001_a.mtrl","chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_a.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0002/mt_c1601b0001_bibo.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_bibo.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0003/mt_c1601b0001_bibo.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_bibo.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0004/mt_c1601b0001_bibo.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_bibo.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0005/mt_c1601b0001_bibo.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_bibo.mtrl"},
        { "chara/human/c1601/obj/tail/t0001/material/v0002/mt_c1601t0001_a.mtrl", "chara\\human\\c1601\\obj\\tail\\t0001\\material\\v0001\\mt_c1601t0001_a.mtrl"},
        { "chara/human/c1601/obj/tail/t0001/material/v0003/mt_c1601t0001_a.mtrl", "chara\\human\\c1601\\obj\\tail\\t0001\\material\\v0001\\mt_c1601t0001_a.mtrl"},
        { "chara/human/c1601/obj/tail/t0001/material/v0004/mt_c1601t0001_a.mtrl", "chara\\human\\c1601\\obj\\tail\\t0001\\material\\v0001\\mt_c1601t0001_a.mtrl"},
        { "chara/human/c1601/obj/tail/t0001/material/v0005/mt_c1601t0001_a.mtrl", "chara\\human\\c1601\\obj\\tail\\t0001\\material\\v0001\\mt_c1601t0001_a.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0002/mt_c1601b0001_b.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_b.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0003/mt_c1601b0001_b.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_b.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0004/mt_c1601b0001_b.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_b.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0005/mt_c1601b0001_b.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_b.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0002/mt_c1601b0001_tre_trans.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_tre_trans.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0003/mt_c1601b0001_tre_trans.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_tre_trans.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0004/mt_c1601b0001_tre_trans.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_tre_trans.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0005/mt_c1601b0001_tre_trans.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_tre_trans.mtrl"},
        { "chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_tre_trans.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_tre_trans.mtrl"},
        { "chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_hotdog.mtrl", "chara\\human\\c1401\\obj\\body\\b0001\\material\\v0001\\mt_c1401b0001_hotdog.mtrl"},
        { "chara/human/c1601/obj/body/b0001/material/v0002/mt_c1601b0001_hotdog.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_hotdog.mtrl" },
        { "chara/human/c1601/obj/body/b0001/material/v0003/mt_c1601b0001_hotdog.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_hotdog.mtrl" },
        { "chara/human/c1601/obj/body/b0001/material/v0004/mt_c1601b0001_hotdog.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_hotdog.mtrl" },
        { "chara/human/c1601/obj/body/b0001/material/v0005/mt_c1601b0001_hotdog.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_hotdog.mtrl" },
        { "chara/human/c1401/obj/body/b0001/material/v0001/mt_c1401b0001_ckbra.mtrl", "chara/human/c0201/obj/body/b0001/material/v0001/mt_c0201b0001_ckbra.mtrl" },
        { "chara/human/c1401/obj/body/b0001/material/v0001/mt_c1401b0001_ckundies.mtrl", "chara/human/c0201/obj/body/b0001/material/v0001/mt_c0201b0001_ckundies.mtrl"},
        { "chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_ckbra.mtrl", "chara/human/c0201/obj/body/b0001/material/v0001/mt_c0201b0001_ckbra.mtrl" },
        { "chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_ckundies.mtrl", "chara/human/c0201/obj/body/b0001/material/v0001/mt_c0201b0001_ckundies.mtrl"},
        {"chara/human/c0201/obj/body/b0001/material/v0001/mt_c0201b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c0401/obj/body/b0001/material/v0001/mt_c0401b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c1401/obj/body/b0001/material/v0001/mt_c1401b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c1401/obj/body/b0101/material/v0001/mt_c1401b0101_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c1601/obj/body/b0001/material/v0002/mt_c1601b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c1601/obj/body/b0001/material/v0003/mt_c1601b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c1601/obj/body/b0001/material/v0004/mt_c1601b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c1601/obj/body/b0001/material/v0005/mt_c1601b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"},
        {"chara/human/c1801/obj/body/b0001/material/v0001/mt_c1801b0001_doll.mtrl", "chara\\human\\c1601\\obj\\body\\b0001\\material\\v0001\\mt_c1601b0001_DOLL.mtrl"}
     };

    public static readonly Dictionary<string, string> additionalFacelessMappings = new() {
        { "chara/human/c1401/obj/face/f0101/material/mt_c1401f0101_fac_a.mtrl", "chara\\human\\c1401\\obj\\face\\f0001\\material\\mt_c1401f0001_fac_a.mtrl" },
        { "chara/human/c1401/obj/face/f0101/material/mt_c1401f0101_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0001\\material\\mt_c1401f0001_fac_b.mtrl" },
        { "chara/human/c1401/obj/face/f0102/material/mt_c1401f0102_fac_a.mtrl", "chara\\human\\c1401\\obj\\face\\f0002\\material\\mt_c1401f0002_fac_a.mtrl" },
        { "chara/human/c1401/obj/face/f0102/material/mt_c1401f0102_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0002\\material\\mt_c1401f0002_fac_b.mtrl" },
        { "chara/human/c1401/obj/face/f0103/material/mt_c1401f0103_fac_a.mtrl", "chara\\human\\c1401\\obj\\face\\f0003\\material\\mt_c1401f0003_fac_a.mtrl" },
        { "chara/human/c1401/obj/face/f0103/material/mt_c1401f0103_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0003\\material\\mt_c1401f0003_fac_b.mtrl" },
        { "chara/human/c1401/obj/face/f0104/material/mt_c1401f0104_fac_a.mtrl", "chara\\human\\c1401\\obj\\face\\f0004\\material\\mt_c1401f0004_fac_a.mtrl" },
        { "chara/human/c1401/obj/face/f0104/material/mt_c1401f0104_fac_b.mtrl", "chara\\human\\c1401\\obj\\face\\f0004\\material\\mt_c1401f0004_fac_b.mtrl" }
    };

    public static readonly Dictionary<string, string> additionalNormalIceMappings = new() {
        {"chara/bibo_xaela_norm.tex", "chara\\bibo_raen_norm.tex"},
        {"chara/bibo_mid_norm.tex", "chara\\bibo_high_norm.tex"},
        {"chara/bibo_viera_norm.tex", "chara\\bibo_high_norm.tex"},
        {"chara/human/c0201/obj/body/b0001/texture//c0201b0001_norm.tex", "chara\\human\\c0401\\obj\\body\\b0001\\texture\\c0401b0001_norm.tex"},
        {"chara/human/c1801/obj/body/b0001/texture//c1801b0001_norm.tex", "chara\\human\\c0401\\obj\\body\\b0001\\texture\\c0401b0001_norm.tex"},
        {"chara/human/c0801/obj/body/b0001/texture//c0801b0001_norm.tex", "chara\\human\\c0401\\obj\\body\\b0001\\texture\\c0401b0001_norm.tex"},
        //{"chara/human/c0201/obj/body/b0001/texture//c0201b0001_norm.tex", "chara\\human\\c0401\\obj\\body\\b0001\\texture\\c0401b0001_norm.tex"},
    };

}
