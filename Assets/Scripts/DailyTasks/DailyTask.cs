namespace SnoozeTest.DailyTasks
{
    /// <summary>One of today's tasks: what it asks, what it pays and how far the player got. Only the service changes it.</summary>
    public sealed class DailyTask
    {
        private readonly TaskDefinition _definition;

        public string Description => _definition.Description;
        public Reward Reward => _definition.Reward;
        public DailyTaskState State { get; internal set; }

        internal DailyTask(TaskDefinition definition)
        {
            _definition = definition;
            State = DailyTaskState.InProgress;
        }
    }
}
