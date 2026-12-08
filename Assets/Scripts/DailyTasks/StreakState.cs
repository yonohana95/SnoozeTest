namespace SnoozeTest.DailyTasks
{
    /// <summary>Where the bonus is: not yet earned, ready once every daily task is collected, or paid out.</summary>
    public enum StreakState
    {
        Locked,
        Available,
        Collected
    }
}
