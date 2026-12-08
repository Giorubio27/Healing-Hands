using Microsoft.EntityFrameworkCore;
using HealingHands.Models;



namespace HealingHands.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    public DbSet<SurvivorsJournal> SurvivorsJournals { get; set; }
    public DbSet<SurvivorsStats> SurvivorsStats{ get; set; }
}