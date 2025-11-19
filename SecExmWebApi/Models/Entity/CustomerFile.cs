using SecExmWebApi.Entity;

namespace SecExmWebApi.Models.Entity;

public class CustomerFile:BaseEntity
{
    public CustomerFile(){}
    public string FileName { get; set; }
    public string FileExtension { get; set; }
    public string FilePath { get; set; }
    
    public CustomerFile(string fileName, string fileExtension, string filePath)
    {
        FileName = fileName;
        FileExtension = fileExtension;
        FilePath = filePath;
    }
    
}