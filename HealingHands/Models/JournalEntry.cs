namespace HealingHands.Models;


public class SurvivorsStats
{
    public int Id { get; set; }
    public int HealingPoints { get; set; }
    public int TreeGrowthTier { get; set; } = 1;
}

public class SurvivorsJournal
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string JournalEntry { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; } = DateTime.UtcNow;
}