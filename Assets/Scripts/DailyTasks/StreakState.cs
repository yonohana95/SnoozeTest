namespace SnoozeTest.DailyTasks
{
    /// <summary>
    /// Where the streak bonus is: not earned yet, ready once every daily task's reward is collected,
    /// or already collected.
    /// </summary>
    public enum StreakState
    {
        Locked,
        RewardAvailable,
        RewardCollected
    }
}
