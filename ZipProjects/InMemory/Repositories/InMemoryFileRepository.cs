using Domain.Entities;
using Domain.Interfaces;

namespace InMemory.Repositories;

public class InMemoryFileRepository : IFileRepository
{
    private readonly Dictionary<string, StoredFile> _files = new(); 
    private readonly string _dataDirectoryPath;

    public InMemoryFileRepository()
    {
        _dataDirectoryPath = Path.Combine(AppContext.BaseDirectory, "Data");
        Console.WriteLine(_dataDirectoryPath);
        Console.WriteLine(Directory.GetCurrentDirectory());
        
        InitializeFiles();
    }

    private void InitializeFiles()
    { 
        try
        {
            Directory.CreateDirectory(_dataDirectoryPath);
            
            var physicalFiles = Directory.GetFiles(_dataDirectoryPath);
                
            if (physicalFiles.Length == 0)
            {
                CreateSampleFiles();
                physicalFiles = Directory.GetFiles(_dataDirectoryPath);
            }
                
            foreach (var filePath in physicalFiles)
            {
                var fileName = Path.GetFileName(filePath);
                var fileInfo = new FileInfo(filePath);
                
                var storedFile = new StoredFile(
                    fileName,
                    filePath,
                    fileInfo.Length);
                
                _files[fileName] = storedFile;
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private void CreateSampleFiles()
    {
        var sampleFiles = new[]
        {
            "sample1.txt",
            "sample2.jpg", 
            "sample3.pdf",
            "document.docx",
            "image.png"
        };
            
        foreach (var fileName in sampleFiles)
        {
            var filePath = Path.Combine(_dataDirectoryPath, fileName);
            File.WriteAllText(filePath, $"This is sample content for {fileName}");
        }
    }

    public Task<IEnumerable<StoredFile>> GetFilesAsync(CancellationToken cancellationToken = default)
    {
        var files = _files.Values.ToList();
        return Task.FromResult(files.AsEnumerable());
    }

    public Task<bool> ExistsAsync(string fileName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(fileName))
        {
            throw new ArgumentException("Имя файла не может быть пустым", nameof(fileName));
        }

        var exists = _files.ContainsKey(fileName);
        return Task.FromResult(exists);
    }

    public Task<StoredFile?> GetByNameAsync(string fileName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(fileName))
        {
            throw new ArgumentException("Имя файла не может быть пустым", nameof(fileName));
        }

        _files.TryGetValue(fileName, out var file);
            
        if (file == null)
        {
            return Task.FromResult<StoredFile?>(null);
        }
        
        if (!File.Exists(file.Path))
        {
            _files.Remove(fileName);
            return Task.FromResult<StoredFile?>(null);
        }
        
        return Task.FromResult<StoredFile?>(file);
    }
}