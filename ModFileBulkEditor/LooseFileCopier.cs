using Penumbra.GameData.Files;

namespace ModFileBulkEditor;

public class LooseFileCopier
{
    private readonly ShpkFile shdrPk;
    private readonly string InputPath;
    private readonly string OutputPath;

    public LooseFileCopier(
        string shaderPackPath,
        string inputPath,
        string outputPath
        )
    {
        byte[] characterBytes = File.ReadAllBytes(shaderPackPath);
        shdrPk = new ShpkFile(characterBytes, true);

        InputPath = inputPath;
        OutputPath = outputPath;
    }

    public void CovertDirectories(List<(string, MaterialConvertor?, TextureConvertor?)> FoldersAndConvertors, string groupFolder)
    {
        foreach ((var optionFolder, var materialConvertor, var textureConvertor) in FoldersAndConvertors)
        {
            var groupInputPath = Path.Combine(InputPath, groupFolder);
            var groupOutputPath = Path.Combine(OutputPath, groupFolder);
            var optionOutputPath = Path.Combine(groupOutputPath, optionFolder);
            ConvertDirectory(groupInputPath, optionOutputPath, materialConvertor, textureConvertor);
        }
    }

    public void CopyDirectories(List<string> CopyFolders)
    {
        foreach (var folder in CopyFolders)
        {
            var copyInputPath = Path.Combine(InputPath, folder);
            var copyOutputPath = Path.Combine(OutputPath, folder);
            CopyDirectory(copyInputPath, copyOutputPath);
        }
    }

    public void ConvertDirectory(string folderPath, string newDirectoryPath, MaterialConvertor? materialConvertor = null, TextureConvertor? textureConvertor = null)
    {
        var directory = new DirectoryInfo(folderPath);
        foreach (var childDirectory in directory.GetDirectories())
        {
            var newOutputFolderPath = Path.Combine(newDirectoryPath, childDirectory.Name);
            ConvertDirectory(childDirectory.FullName, newOutputFolderPath, materialConvertor, textureConvertor);
        }
        foreach (var file in directory.GetFiles())
        {
            var newFilePath = Path.Combine(newDirectoryPath, file.Name);
            if (file.Name.EndsWith(".mtrl") && materialConvertor != null)
            {
                Directory.CreateDirectory(newDirectoryPath);
                materialConvertor(file, shdrPk, newFilePath);
            }
            else if (file.Name.EndsWith(".tex") && textureConvertor != null)
            {
                Directory.CreateDirectory(newDirectoryPath);
                textureConvertor(file, newFilePath);
            }
        }
    }

    private static void CopyDirectory(string directoryPath, string newDirectoryPath)
    {
        var directory = new DirectoryInfo(directoryPath);
        foreach (var childDirectory in directory.GetDirectories())
        {
            var newChildDirectoryPath = Path.Combine(newDirectoryPath, childDirectory.Name);
            CopyDirectory(childDirectory.FullName, newChildDirectoryPath);
        }
        foreach (var file in directory.GetFiles())
        {
            Directory.CreateDirectory(newDirectoryPath);
            var newFilePath = Path.Combine(newDirectoryPath, file.Name);
            file.CopyTo(newFilePath, true);
        }
    }
}