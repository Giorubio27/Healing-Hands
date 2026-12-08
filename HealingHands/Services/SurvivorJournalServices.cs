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

    public async Task<List<SurvivorsJournal>> GetAllAsync() =>
    await _db.SurvivorsJournals.OrderByDescending(x => x.EntryTime).ToListAsync();

    public async Task AddAsync(SurvivorsJournal journal)
    {
        _db.SurvivorsJournals.Add(journal);
        await _db.SaveChangesAsync();
    }
}