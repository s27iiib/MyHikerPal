namespace assessment2526.Models;

public class TrailSession
{
    public string? FirebaseKey { get; set; }
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserId { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.Now;
    public int Steps { get; set; }
    public string Time { get; set; } = "00:00:00";
    public double Distance { get; set; }
    public string StartLocation { get; set; } = string.Empty;
    public string Elevation { get; set; } = string.Empty;
}