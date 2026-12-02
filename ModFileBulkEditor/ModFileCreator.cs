namespace ModFileBulkEditor;

using Constants;
using Models;
using ModFileBulkEditor.Enums;
using Penumbra.GameData.Files;

public class ModFileCreator
{
    private readonly string ModPath;
    private readonly bool SplitOptions;

    public PenumbraMetaFile metaFile;

    public ModFileCreator(
        string modName,
        string modPath,
        bool splitOptions = true
        )
    {
        ModPath = modPath;
        SplitOptions = splitOptions;

        metaFile = new PenumbraMetaFile() { 
            Name = modName, 
            Author = ModAuthor.Author, 
            Description = ModAuthor.StatueModDescription, 
            Version = ModAuthor.Version, 
            PageNames = ModOptions.PageNames 
        };
    
    }

    /*
     * Assumes that the directories will be of the form:
     * - Mod (modPath)
     * -- Option (optionDirectory)
     * --- SubOption
     * 
     * And assumes that each file is replacing itself in game (VERY Naive, need to get some stuff in here about that. Just hard coded? Curses.)
     * Inputs:
     * optionsDirectory: the directory that we are turing into options. Should have subdirectories for each option.
     * additonalOverwrites: any files in the directories that require additional tlc; like if specific material files overwrite multiple ones in game.
     * type: Single or Multi; the mode for the options.
     */
    public void CreateMaterialOptions(string optionDirectory, Dictionary<string, string>? additionalMappings = null)
    {
        var optionPath = Path.Join(ModPath, optionDirectory);
        if (!Path.Exists(optionPath))
        {
            return;
        }

        var childDirectories = Directory.GetDirectories(optionPath).ToList();

        var modOptions = GetOptionsFromDirectory(childDirectories, additionalMappings);
        var modGroups = SplitOptionsIntoParts(modOptions, optionDirectory);
        metaFile.Groups.AddRange(modGroups);
    }

    public List<PenumbraModOption> GetOptionsFromDirectory(List<string> directories, Dictionary<string, string>? additionalMappings = null)
    {
        List<PenumbraModOption> modOptions = [];
        foreach (var directory in directories)
        {
            var mappings = GetNaiveMappingsFromDirectory(directory);
            if (additionalMappings != null)
            {
                var optionSubpath = Path.GetRelativePath(ModPath, directory);
                foreach (var overwrite in additionalMappings)
                {
                    var newOverWritePath = Path.Combine(optionSubpath, overwrite.Value);
                    mappings[overwrite.Key] = newOverWritePath;
                }
            }
            modOptions.Add(new PenumbraModOption() { Name = new DirectoryInfo(directory).Name, Files = mappings });
        }
        return modOptions;
    }

    private Dictionary<string, string> GetNaiveMappingsFromDirectory(string directoryPath, string? originalPath = null)
    {
        originalPath ??= directoryPath;

        Dictionary<string, string> mappings = [];
        string[] childDirectories = Directory.GetDirectories(directoryPath);
        string[] childFiles = Directory.GetFiles(directoryPath);
        foreach (string directory in childDirectories)
        {
            var directoryMappings = GetNaiveMappingsFromDirectory(directory, originalPath);
            foreach (var newMapping in directoryMappings)
            {
                mappings[newMapping.Key] = newMapping.Value;
            }
        }
        foreach (string file in childFiles)
        {
            var modSubpath = Path.GetRelativePath(ModPath, file);
            var optionSubpath = Path.GetRelativePath(originalPath, file);
            var ffxivStyleName = optionSubpath.Replace("\\", "/");
            mappings[ffxivStyleName] = modSubpath;
        }
        return mappings;
    }

    public void CreateRequiredOptions(string materialsDirectory,
       string? normalsDirectory = null,
       List<string>? naiveMappingFolders = null,
       bool addAdditionalDiffuse = false)
    {
        List<PenumbraModOption> modOptions = [];

        var materialsFullPath = Path.Combine(ModPath, materialsDirectory);
        var texturePaths = GetStatueTexturesFromMaterialsDirectory(materialsFullPath);

        var fileSwaps = (texturePaths.IndexTextures.Union(texturePaths.MaskTextures)).ToDictionary(x => x, x => ModOptions.WhiteTexturePath);

        modOptions.Add(new PenumbraModOption() { Name = "Mask and Index Swaps", FileSwaps = fileSwaps });
        if (naiveMappingFolders != null)
        {
            foreach (var mappingFolder in naiveMappingFolders)
            {
                var mappingFolderFullPath = Path.Combine(ModPath, mappingFolder);

                var directoryMappings = GetNaiveMappingsFromDirectory(mappingFolderFullPath);
                modOptions.Add(new PenumbraModOption() { Name = mappingFolder, Files = directoryMappings });
            }
        }

        var normalMappings = GetNormalOptions(materialsDirectory, normalsDirectory);
        modOptions.AddRange(normalMappings);

        var splitGroups = SplitOptionsIntoParts(modOptions, "Required Files", PenumbraModGroupType.Multi, 1);
        metaFile.Groups.AddRange(splitGroups);

        CreateDiffuseOptions(texturePaths.DiffuseTextures, addAdditionalDiffuse);

    }

    private void CreateDiffuseOptions(HashSet<string> diffusePaths, bool addAdditionalDiffuse = false)
    {
        if (addAdditionalDiffuse)
        {
            diffusePaths.UnionWith(ModOptions.additionalDiffuseTextures);
        }
        List<PenumbraModOption> modOptions = [];
        foreach ((var name, var x4TexturePath, var texturePath) in ModOptions.diffuseMappings)
        {
            var diffuseMaps = diffusePaths.ToDictionary(x => x, x => ModOptions.X4TextureSubpaths.Any(s => x.Contains(s)) ? x4TexturePath : texturePath);
            var modOption = new PenumbraModOption() { Name = name };
            if (ModOptions.fileSwapOptionNames.Contains(name))
            {
                modOption.FileSwaps = diffuseMaps;
            }
            else
            {
                modOption.Files = diffuseMaps;
            }
            modOptions.Add(modOption);
        }

        var modGroups = SplitOptionsIntoParts(modOptions, "Textures");
        metaFile.Groups.AddRange(modGroups);

    }

    private List<PenumbraModGroup> SplitOptionsIntoParts(List<PenumbraModOption> modOptions, string optionsName, PenumbraModGroupType multi = PenumbraModGroupType.Single, int page = 0)
    {
        List<PenumbraModGroup> modGroups = [];
        if (SplitOptions)
        {
            foreach ((var shortName, var pathsToSearch) in ModOptions.alternativePartsSplits)
            {
                List<PenumbraModOption> partMappings = [];
                for (int i = 0; i < modOptions.Count; i++)
                {
                    (modOptions[i], var matchingModOption) = SplitMappingByRegexInKey(modOptions[i], pathsToSearch, shortName);
                    if (matchingModOption != null)
                    {
                        partMappings.Add((PenumbraModOption)matchingModOption);
                    }
                }
                if (partMappings.Count > 0)
                {
                    modGroups.AddRange(AddMultiOrSingleGroups(partMappings, shortName, optionsName, multi, page));
                }
            }
            modOptions = RemoveEmptyModOptions(modOptions);
        }

        if (modOptions.Count > 0)
        {
            modGroups.AddRange(AddMultiOrSingleGroups(modOptions, "Other", optionsName, multi, page));
        }

        return modGroups;
    }

    private List<PenumbraModGroup> AddMultiOrSingleGroups(List<PenumbraModOption> modOptions, string shortName, string optionsName, PenumbraModGroupType multi = PenumbraModGroupType.Single, int page = 0)
    {
        List<PenumbraModGroup> modGroups = [];

        var defaultSettings = 1;
        if (multi == PenumbraModGroupType.Single)
        {
            modOptions.Insert(0, new PenumbraModOption { Name = "Do Not Install" });
        }
        else
        {
            // saves default options on and off state as a binary number, so we want them all to be 1;
            defaultSettings = (int)(Math.Pow(2, modOptions.Count) - 1);
        }

        var group = new PenumbraModGroup() { Name = $"{shortName} {optionsName}", Options = modOptions, Type = multi, DefaultSettings = defaultSettings };

        if (page != 0)
        {
            group.Page = page;
        }
        modGroups.Add(group);

        return modGroups;
    }

    private static List<PenumbraModOption> RemoveEmptyModOptions(List<PenumbraModOption> modOptions)
    {
        List<PenumbraModOption> newModOptions = [];
        foreach (var modOption in modOptions)
        {
            if (modOption.Files.Count > 0 || modOption.FileSwaps.Count > 0)
            {
                newModOptions.Add(modOption);
            }
        }
        return newModOptions;
    }

    private static (PenumbraModOption, PenumbraModOption?) SplitMappingByRegexInKey(PenumbraModOption originalModFile, List<string> pathsToSearch, string? shortName = null)
    {
        var falseFileMappings = originalModFile.Files.Where(x => !pathsToSearch.Any(s => x.Key.Contains(s))).ToDictionary();
        var falseFileSwapMappings = originalModFile.FileSwaps.Where(x => !pathsToSearch.Any(s => x.Key.Contains(s))).ToDictionary();

        var trueFileMappings = originalModFile.Files.Where(x => pathsToSearch.Any(s => x.Key.Contains(s))).ToDictionary();
        var trueFileSwapMappings = originalModFile.FileSwaps.Where(x => pathsToSearch.Any(s => x.Key.Contains(s))).ToDictionary();

        originalModFile.Files = falseFileMappings;
        originalModFile.FileSwaps = falseFileSwapMappings;
        PenumbraModOption? splitModFile = null;
        if (trueFileMappings.Count > 0 || trueFileSwapMappings.Count > 0)
        {
            splitModFile = new PenumbraModOption() { Name = originalModFile.Name, Files = trueFileMappings, FileSwaps = trueFileSwapMappings, Description = originalModFile.Description };
        }
        return (originalModFile, splitModFile);
    }

    private List<PenumbraModOption> GetNormalOptions(string materialsDirectory, string? normalsDirectory = null)
    {
        List<PenumbraModOption> modOptions = [];
        if (normalsDirectory != null)
        {
            var normalsFullPath = Path.Combine(ModPath, normalsDirectory);
            // Get the true normalMaps from installed normal folder becuase we don't have a new normal for every material, unlike indexes/diffuses/masks.
            var normalMappings = GetNaiveMappingsFromDirectory(normalsFullPath);

            modOptions.Add(new PenumbraModOption() { Name = ModOptions.vanillaNormalsOptionName, Files = normalMappings });
        }

        var materialsFullPath = Path.Combine(ModPath, materialsDirectory);

        var texturePaths = GetStatueTexturesFromMaterialsDirectory(materialsFullPath);

        // Ignore hair for Smooth normals cause it does funky stuff.
        var normalSmoothMappings = texturePaths.NormalTextures.Where(x => !ModOptions.SmoothIgnoringSubPaths.Any(s => x.Contains(s))).ToDictionary(x => x, x => ModOptions.SmoothNomalsTexturePath);

        modOptions.Add(new PenumbraModOption() { Name = ModOptions.smoothNormalsOptionName, Files = normalSmoothMappings, Description = ModOptions.SmoothNormalsDescription, Priority = 1 });

        return modOptions;
    }

    private static MaterialTexturePaths GetStatueTexturesFromMaterialsDirectory(string directoryPath)
    {
        if (!Path.Exists(directoryPath))
        {
            return new MaterialTexturePaths();
        }

        MaterialTexturePaths texturePaths = new();
        string[] childDirectories = Directory.GetDirectories(directoryPath);
        string[] childFiles = Directory.GetFiles(directoryPath);
        foreach (string directory in childDirectories)
        {
            var directoryTexturePaths = GetStatueTexturesFromMaterialsDirectory(directory);
            texturePaths.UnionWith(directoryTexturePaths);
        }
        foreach (string file in childFiles)
        {
            if (File.Exists(file) && file.EndsWith(".mtrl"))
            {
                var filePaths = GetMaterialTextures(file);
                texturePaths.UnionWith(filePaths);
            }
        }
        return texturePaths;
    }

    private static MaterialTexturePaths GetMaterialTextures(string materialPath)
    {
        byte[] file = File.ReadAllBytes(materialPath);
        MtrlFile material = new(file);

        var normalPath = Utils.GetSamplerTexturePath(material, ShpkFile.NormalSamplerId);
        var diffusePath = Utils.GetSamplerTexturePath(material, ShpkFile.DiffuseSamplerId);
        var indexPath = Utils.GetSamplerTexturePath(material, ShpkFile.IndexSamplerId);
        var maskPath = Utils.GetSamplerTexturePath(material, ShpkFile.MaskSamplerId);

        return new MaterialTexturePaths()
        {
            NormalTextures = [normalPath],
            DiffuseTextures = [diffusePath],
            IndexTextures = [indexPath],
            MaskTextures = [maskPath]
        };
    }
}
