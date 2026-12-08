namespace SnoozeTest.DailyTasks
{
    /// <summary>
    /// Where one daily task is: being worked on, done with its reward waiting to be collected,
    /// or done with its reward already collected.
    /// </summary>
    public enum DailyTaskState
    {
        InProgress,
        Completed,
        RewardCollected
    }
}
