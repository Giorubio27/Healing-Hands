using Microsoft.EntityFrameworkCore;
using HealingHands.Data;
using HealingHands.Models;

namespace HealingHands.Services;

public class SurvivorJournalService
{
    private readonly ApplicationDbContext _db;

    public SurvivorJournalService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<SurvivorsJournal>> GetAllAsync(string userId) =>
        await _db.SurvivorsJournals
            .Where(j => j.UserId == userId)
            .OrderByDescending(j => j.EntryTime)
            .ToListAsync();

    public async Task<List<SurvivorsJournal>> SearchForUserAsync(string userId, string query)
    {
        var term = query.Trim();
        var baseQuery = _db.SurvivorsJournals.Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(term))
        {
            baseQuery = baseQuery.Where(x => x.JournalEntry.Contains(term));
        }

        return await baseQuery
            .OrderByDescending(x => x.EntryTime)
            .ToListAsync();
    }


    public async Task AddAsync(string userId, SurvivorsJournal journal)
    {
        journal.UserId = userId;
        _db.SurvivorsJournals.Add(journal);
        await _db.SaveChangesAsync();
    }
    public async Task<bool> DeleteAsync(string userId, int journalId)
    {
        var existing = await _db.SurvivorsJournals
            .FirstOrDefaultAsync(j => j.Id == journalId && j.UserId == userId);

        if (existing is null) return false;

        _db.SurvivorsJournals.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(string userId, SurvivorsJournal journal)
    {
        var existing = await _db.SurvivorsJournals
            .FirstOrDefaultAsync(x => x.Id == journal.Id && x.UserId == userId);

        if (existing is null) return false;

        existing.JournalEntry = journal.JournalEntry;
        existing.EntryTime = journal.EntryTime;
        await _db.SaveChangesAsync();
        return true;
    }
}