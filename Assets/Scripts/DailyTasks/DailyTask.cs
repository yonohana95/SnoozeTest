namespace SnoozeTest.DailyTasks
{
    /// <summary>One of today's tasks: which task it is and how far the player got. Only the service changes it.</summary>
    public sealed class DailyTask
    {
        public TaskDefinition Definition { get; }
        public DailyTaskState State { get; internal set; }

        public string Id => Definition.id;
        public string Description => Definition.description;
        public int CoinReward => Definition.coinReward;

        internal DailyTask(TaskDefinition definition)
        {
            Definition = definition;
            State = DailyTaskState.InProgress;
        }
    }
}
