namespace assessment2526.Models;

public class TrailSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } 
    public DateTime Date { get; set; } = DateTime.Now;
    public int Steps { get; set; }
    public string Time { get; set; } = "00:00:00";
    public double Distance { get; set; }
    public string StartLocation { get; set; } = "";
    public string Elevation { get; set; } = "";
}