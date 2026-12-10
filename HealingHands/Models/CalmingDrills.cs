namespace HealingHands.Models;

public class CalmingDrill
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    public string summary { get; set; } = string.Empty;

    public List<string> Steps { get; set; } = new();
}