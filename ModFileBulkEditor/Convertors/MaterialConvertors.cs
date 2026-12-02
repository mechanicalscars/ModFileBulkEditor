using Penumbra.GameData.Files;
using Penumbra.GameData.Files.MaterialStructs;
using Penumbra.GameData.Structs;

namespace ModFileBulkEditor;

using Constants;

public delegate void MaterialConvertor(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath);

public class MaterialConvertors
{
    public static void TurnMaterialStoneMarble(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = ModOptions.AccentMaterialSubpaths.Any(s => inputFile.Name.Contains(s)) ? MaterialOptions.whiteDarkerHalfColor : MaterialOptions.whiteHalfColor;
            table[30].SpecularColor = MaterialOptions.whiteHalfColor;
            table[30].Roughness = (Half)0.25;
            table[30].Metalness = (Half)0.20;
            table[30].SheenRate = (Half)0.80;
            table[30].SheenTintRate = (Half)0.20;
            table[30].SheenAperture = (Half)5.0;
            table[30].Exposure = (Half)1.0;
        }

        File.WriteAllBytes(outputFilePath, material.Write());
    }

    public static void TurnMaterialStoneMatte(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = ModOptions.AccentMaterialSubpaths.Any(s => inputFile.Name.Contains(s)) ? MaterialOptions.whiteDarkerHalfColor : MaterialOptions.whiteHalfColor;
            table[30].SpecularColor = MaterialOptions.whiteHalfColor;
            table[30].Roughness = (Half)0.60;
            table[30].Metalness = (Half)0.10;
            table[30].SheenRate = (Half)0.20;
            table[30].SheenTintRate = (Half)0.20;
            table[30].SheenAperture = (Half)5.0;
            table[30].Exposure = (Half)1.0;
        }

        File.WriteAllBytes(outputFilePath, material.Write());
    }

    public static void TurnMaterialGold(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = ModOptions.AccentMaterialSubpaths.Any(s => inputFile.Name.Contains(s)) ? MaterialOptions.goldDarkerHalfColour : MaterialOptions.goldHalfColor;
            table[30].SpecularColor = MaterialOptions.whiteHalfColor;
            table[30].Roughness = (Half)0.15;
            table[30].Metalness = (Half)1;
            table[30].Exposure = (Half)1.0;
        }

        File.WriteAllBytes(outputFilePath, material.Write());
    }

    public static void TurnMaterialIron(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = ModOptions.AccentMaterialSubpaths.Any(s => inputFile.Name.Contains(s)) ? MaterialOptions.ironDarkerHalfColour : MaterialOptions.ironHalfColor;
            table[30].SpecularColor = MaterialOptions.whiteHalfColor;
            table[30].Roughness = (Half)0.15;
            table[30].Metalness = (Half)1;
            table[30].Exposure = (Half)1.0;
        }

        File.WriteAllBytes(outputFilePath, material.Write());
    }

    public static void TurnMaterialJade(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = ModOptions.AccentMaterialSubpaths.Any(s => inputFile.Name.Contains(s)) ? MaterialOptions.jadeHalfDarkerColour : MaterialOptions.jadeHalfDiffuseColour;
            table[30].SpecularColor = MaterialOptions.jadeHalfSpecularColour;
            table[30].Roughness = (Half)0.10;
            table[30].Metalness = (Half)0.25;
            table[30].SheenRate = (Half)0.20;
            table[30].SheenTintRate = (Half)1;
            table[30].SheenAperture = (Half)5.0;
            table[30].Exposure = (Half)1.0;
        }

        File.WriteAllBytes(outputFilePath, material.Write());
    }

    public static void TurnMaterialIce(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = MaterialOptions.iceHalfColor;
            table[30].Roughness = (Half)0.10;
            table[30].Metalness = (Half)0.1;
            table[30].SheenRate = (Half)0.75;
            table[30].SheenTintRate = (Half)0.2;
            table[30].SheenAperture = (Half)0.2;
            table[30].Exposure = (Half)1.0;
            table[30].SphereMapIndex = 28;
            table[30].SphereMapMask = (Half)0.14;

        }

        File.WriteAllBytes(outputFilePath, material.Write());
    }
    public static void TurnMaterialHologram(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        EditConstantValue(material, shdrPk, MaterialOptions.AlphaThresholdDivisorKey, MaterialOptions.AlphaThreshold);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = MaterialOptions.hologramHalfColor;
            table[30].Roughness = (Half)1;
            table[30].Metalness = (Half)0.5;
            table[30].SheenRate = (Half)0.60;
            table[30].SheenTintRate = (Half)1;
            table[30].SheenAperture = (Half)5.0;
            table[30].Exposure = (Half)1.0;
        }

        File.WriteAllBytes(outputFilePath, material.Write());
    }


    public static void TurnMaterialWhiteLatex(FileInfo inputFile, ShpkFile shdrPk, string outputFilePath)
    {
        byte[] file = File.ReadAllBytes(inputFile.FullName);
        MtrlFile material = new(file);
        material = MetaDataConversion(material, shdrPk);

        if (material.Table is null)
        {
            material.Table = new ColorTable();
        }
        if (material.Table is ColorTable table)
        {
            table[30].DiffuseColor = MaterialOptions.whiteHalfColor;
            table[30].SpecularColor = MaterialOptions.whiteHalfColor;
            table[30].Roughness = (Half)0.15;
            table[30].Metalness = (Half)0.10;
            table[30].SheenRate = (Half)0.15;
            table[30].SheenTintRate = (Half)0.2;
            table[30].SheenAperture = (Half)5.0;
            table[30].Exposure = (Half)1.0;
            table[30].SphereMapIndex = 2;
            table[30].SphereMapMask = (Half)0.08;
        }
        File.WriteAllBytes(outputFilePath, material.Write());
    }


    private static MtrlFile MetaDataConversion(MtrlFile material, ShpkFile shdrPk)
    {
        if (!material.IsDawntrail)
        {
            material.MigrateToDawntrail();
        }
        ref var shaderFlags = ref ShaderFlags.Wrap(ref material.ShaderPackage.Flags);
        shaderFlags.EnableTransparency = true;
        material.ShaderPackage.Flags = shaderFlags.Flags;
        material.ShaderPackage.Name = MaterialOptions.CharacterPackageName;
        //material.ShaderPackage.Flags.EnableTransperency
        material.GetOrAddShaderKey(MaterialOptions.shaderVertexModeKey, MaterialOptions.vertexModeMulti);
        material.GetOrAddShaderKey(MaterialOptions.shaderTextureModeKey, MaterialOptions.textureModeCompatability);

        var normalPath = Utils.GetSamplerTexturePath(material, ShpkFile.NormalSamplerId);

        var suffix = ModOptions.X4TextureSubpaths.Any(s => normalPath.Contains(s)) ? "_x4" : "";
        var diffusePath = $"{ModOptions.ScarStatuePathPrefix}_{ModOptions.fallbackPartName}{suffix}.tex".ToLower();

        foreach ((var shortName, var pathsToSearch) in ModOptions.alternativePartsSplits)
        {  
            if(pathsToSearch.Any(s => normalPath.IndexOf(s, 0, StringComparison.OrdinalIgnoreCase) != -1)) {
                diffusePath = $"{ModOptions.ScarStatuePathPrefix}_{shortName}{suffix}.tex".ToLower();
                break;
            }
        }

        Utils.SetSamplerTexturePath(material, ShpkFile.DiffuseSamplerId, diffusePath);
        Utils.SetSamplerTexturePath(material, ShpkFile.IndexSamplerId, ModOptions.WhiteInGameTexturePath);
        Utils.SetSamplerTexturePath(material, ShpkFile.MaskSamplerId, ModOptions.WhiteInGameTexturePath);

        return material;
    }

    private static void EditConstantValue(MtrlFile material, ShpkFile shdrPk, uint constantKey, float newValue)
    {
        var constantIndex = material.FindOrAddConstant(constantKey, shdrPk);
        if (constantIndex == -1)
        {
            throw new Exception("You didn't have the right constant key for the thing you were trying to update. Not even going to make it for you because this is just that fragile. Try again.");
        }
        var constant = material.ShaderPackage.Constants[constantIndex];
        var constantValue = material.GetConstantValue<float>(constant);
        constantValue.Fill(newValue);
    }
}