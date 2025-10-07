namespace Domain.Entities;

public class StoredFile
{
    public string Name { get; }
    public string Path { get; }
    public long Size { get; }
    
    public StoredFile(string name, string path, long size)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Path = path ?? throw new ArgumentNullException(nameof(path));
        Size = size;
    }
}