using Microsoft.AspNetCore.Identity;
using HealingHands.Models;

namespace HealingHands.Services;

public class SurvivorService
{
    private static readonly IReadOnlyList<HealthTreeTier> Tiers =
    [
        new(1, "Alma's seed", 0, 15),
        new(2, "burning bush", 15, 30),
        new(3, "A tree of good fruits", 35, 60),
        new(4, "Tree of Change",60, 90)

    ];

    private readonly PasswordHasher<UserAccount> _hasher = new();
    private readonly List<UserAccount> _users = [];
    private readonly List<UserJournalEntry> _journals = [];
    private readonly Dictionary<string, UserProgress> _progressByUser = new();

    public UserAccount? ActiveUser { get; private set; }

    public (bool Ok, string Message) Register(string username, string password)
    {
        var clean = username.Trim();
        if (string.IsNullOrWhiteSpace(clean) || string.IsNullOrWhiteSpace(password))
            return (false, "Username and Password are required.");
        if (_users.Any(u => u.Username.Equals(clean, StringComparison.OrdinalIgnoreCase)))
            return (false, "Username already exists. ");

        var user = new UserAccount { Username = clean };
        user.PasswordHash = _hasher.HashPassword(user, password);
        _users.Add(user);

        GetOrCreateProgress(user.UserId);
        ActiveUser = user;
        return (true, $"Created account for {user.Username} (ID: {user.UserId}).");
    }

    public bool Login(string username, string password)
    {
        var clean = username.Trim();
        var user = _users.FirstOrDefault(u =>
            u.Username.Equals(clean, StringComparison.OrdinalIgnoreCase));

        if (user is null) return false;

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verify == PasswordVerificationResult.Failed) return false;

        GetOrCreateProgress(user.UserId);
        ActiveUser = user;
        return true;

    }

    public void Logout() => ActiveUser = null;

    public UserProgress GetActiveProgress()
    {
        if (ActiveUser is null) return new UserProgress();
        return GetOrCreateProgress(ActiveUser.UserId);
    }

    public HealthTreeTier GetHealthTreeTier(int points)
    {
        var current = Tiers[0];
        foreach (var tier in Tiers)
        {
            if (points >= tier.MinPoints)
                current = tier;
        }
        return current;
    }

    public IReadOnlyList<UserJournalEntry> GetActiveUserEntries()
    {
        if (ActiveUser is null) return [];
        return _journals
            .Where(l => l.JournalUserId == ActiveUser.UserId)
            .OrderByDescending(l => l.EntryTime)
            .ToList();
    }

    public void AddJournalAndAdvance(string notes, int points = 10)
    {
        if (ActiveUser is null) throw new InvalidOperationException("No user is currently signed in.");

        _journals.Add(new UserJournalEntry
        {
            JournalUserId = ActiveUser.UserId,
            JournalEntry = notes.Trim()
        });

        var progress = GetOrCreateProgress(ActiveUser.UserId);
        var tier = GetHealthTreeTier(progress.HealingPoints);
        int threshold = tier.NextLimit ?? int.MaxValue;
        progress.RecordCheckIn(points, threshold);


    }

    public void CompleteTracherStep(int points = 5)
    {
        if (ActiveUser is null) return;

        var progress = GetOrCreateProgress(ActiveUser.UserId);
        var tier = GetHealthTreeTier(progress.HealingPoints);
        int threshold = tier.NextLimit ?? int.MaxValue;
        progress.RecordCheckIn(points, threshold);
    }

    private UserProgress GetOrCreateProgress(string userId)
    {
        if (!_progressByUser.TryGetValue(userId, out var progress))
        {
            progress = new UserProgress { JournalUserId = userId };
            _progressByUser[userId] = progress;
        }
        return progress;
    }
}