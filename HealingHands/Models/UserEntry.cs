namespace HealingHands.Models;

public class UserAccount
{
    public string UserId { get; set; } = Guid.NewGuid().ToString("N");
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}

public class UserJournalEntry
{

    public int Id { get; set; }
    public string JournalUserId { get; set; } = string.Empty;
    public string JournalEntry { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; } = DateTime.UtcNow;

}

public class UserProgress
{
    public string Id { get; set; } = string.Empty;

    public string JournalUserId { get; set; } = string.Empty;
    public int HealingPoints { get; set; }
    public int GrowthTier { get; set; }
    public int TrackerCheckIns { get; set; }

    public void RecordCheckIn(int pointsEarned, int nextTierLimit)
    {
        TrackerCheckIns += 1;
        HealingPoints += Math.Max(0, pointsEarned);
        if (HealingPoints >= nextTierLimit)
        {
            GrowthTier += 1;
        }
    }
}

public record HealthTreeTier(int Tier, string Title, int MinPoints, int? NextLimit);
