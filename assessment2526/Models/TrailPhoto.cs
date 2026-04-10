namespace assessment2526.Models;

public class TrailPhoto
{
    public string FilePath { get; set; } = string.Empty; 
    public string FirebaseUrl { get; set; } = string.Empty; 
    public DateTime DateTaken { get; set; }

    public bool IsSynced => !string.IsNullOrEmpty(FirebaseUrl);
    
    public string DisplayPath => File.Exists(FilePath) ? FilePath : FirebaseUrl;
}
