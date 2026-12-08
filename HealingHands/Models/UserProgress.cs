namespace HealingHands.Models;

public class UserPositiveTracker
{
    public int PositiveStreak { get; set; } = 0;
    
    public void PositiveStreakCounter(int posStreak)
    {
        posStreak += PositiveStreak;
    }
}