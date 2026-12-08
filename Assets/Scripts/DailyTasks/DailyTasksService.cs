using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace SnoozeTest.DailyTasks
{
    /// <summary>
    /// All the daily task rules, with no screen code. Picks the day's tasks at random from the settings,
    /// moves each task from in progress to completed to reward collected, and unlocks the streak reward once
    /// every task's reward is collected. Calls in the wrong order are ignored and return false.
    /// <see cref="Changed"/> fires after every real change.
    /// </summary>
    public class DailyTasksService
    {
        private readonly LiveOpsConfig _config;
        private readonly Random _random;
        private readonly List<DailyTask> _tasks = new List<DailyTask>();

        /// <summary>Fires after any change that a screen should redraw for.</summary>
        public event Action Changed;

        /// <summary>Today's tasks, in the order they were picked.</summary>
        public IReadOnlyList<DailyTask> Tasks => _tasks;

        /// <summary>How many of today's tasks have had their reward collected.</summary>
        public int CollectedRewardCount => CountTasksWithRewardCollected();

        public StreakState StreakState { get; private set; } = StreakState.Locked;

        public Reward StreakReward => _config != null ? _config.StreakReward : default;

        /// <param name="config">The settings file with the task pool.</param>
        /// <param name="random">Dice for picking tasks; if none is given, fresh dice are used.</param>
        public DailyTasksService(LiveOpsConfig config, Random random)
        {
            _config = config;
            _random = random ?? new Random();
            Reset();
        }

        /// <summary>Picks a fresh set of different tasks, all in progress, and locks the streak reward again.</summary>
        public void Reset()
        {
            List<TaskDefinition> picks = PickTodaysTasks();
            StartNewDayWith(picks);
            LockStreakReward();
            NotifyChanged();
        }

        /// <summary>Marks one of today's tasks as done. False if it is not today's task or not in progress.</summary>
        public bool CompleteTask(DailyTask task)
        {
            if (!IsInProgress(task)) return false;
            MarkCompleted(task);
            NotifyChanged();
            return true;
        }

        /// <summary>Pays out a completed task's reward. False if it is not today's task or not completed.</summary>
        public bool CollectReward(DailyTask task)
        {
            if (!IsCompleted(task)) return false;
            MarkRewardCollected(task);
            UnlockStreakRewardIfAllRewardsCollected();
            NotifyChanged();
            return true;
        }

        /// <summary>Pays out the streak reward. False unless every task's reward is collected and it was not taken yet.</summary>
        public bool CollectStreakReward()
        {
            if (!IsStreakRewardAvailable()) return false;
            MarkStreakRewardCollected();
            NotifyChanged();
            return true;
        }

        // --- Picking today's tasks ---

        private List<TaskDefinition> PickTodaysTasks()
        {
            if (_config == null)
            {
                Debug.LogError("[DailyTasks] No settings file is assigned, so today has no tasks.");
                return new List<TaskDefinition>();
            }
            List<TaskDefinition> pool = TasksInPool();
            int count = HowManyToPick(pool.Count);
            return PickDifferentTasksAtRandom(pool, count);
        }

        /// <summary>The settings' task list, with empty entries left out.</summary>
        private List<TaskDefinition> TasksInPool()
        {
            var pool = new List<TaskDefinition>();
            if (_config.TaskPool == null) return pool;
            foreach (TaskDefinition task in _config.TaskPool)
                if (task != null)
                    pool.Add(task);
            return pool;
        }

        /// <summary>The number of tasks per day from the settings, or all there are if the list is shorter.</summary>
        private int HowManyToPick(int poolSize)
        {
            int wanted = Math.Max(0, _config.TasksPerDay);
            if (poolSize < wanted)
                Debug.LogWarning($"[DailyTasks] Settings file '{_config.name}' has {poolSize} task(s) but {wanted} are picked " +
                                 $"each day, so today has {poolSize}. Add more tasks to its list.", _config);
            return Math.Min(poolSize, wanted);
        }

        /// <summary>Shuffles only the front of the pool (Fisher-Yates), so the first <paramref name="count"/> are a random pick with no repeats.</summary>
        private List<TaskDefinition> PickDifferentTasksAtRandom(List<TaskDefinition> pool, int count)
        {
            for (int i = 0; i < count; i++)
            {
                int j = _random.Next(i, pool.Count);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            return pool.GetRange(0, count);
        }

        private void StartNewDayWith(List<TaskDefinition> picks)
        {
            _tasks.Clear();
            foreach (TaskDefinition definition in picks)
                _tasks.Add(new DailyTask(definition));
        }

        // --- Task steps ---

        private bool IsTodaysTask(DailyTask task) => task != null && _tasks.Contains(task);

        private bool IsInProgress(DailyTask task) => IsTodaysTask(task) && task.State == DailyTaskState.InProgress;

        private bool IsCompleted(DailyTask task) => IsTodaysTask(task) && task.State == DailyTaskState.Completed;

        private static void MarkCompleted(DailyTask task) => task.State = DailyTaskState.Completed;

        private static void MarkRewardCollected(DailyTask task) => task.State = DailyTaskState.RewardCollected;

        // --- Streak reward steps ---

        private void LockStreakReward() => StreakState = StreakState.Locked;

        private void UnlockStreakRewardIfAllRewardsCollected()
        {
            if (AllRewardsCollected())
                StreakState = StreakState.RewardAvailable;
        }

        private bool AllRewardsCollected() => CollectedRewardCount == _tasks.Count;

        private int CountTasksWithRewardCollected()
        {
            int collected = 0;
            foreach (DailyTask task in _tasks)
                if (task.State == DailyTaskState.RewardCollected)
                    collected++;
            return collected;
        }

        private bool IsStreakRewardAvailable() => StreakState == StreakState.RewardAvailable;

        private void MarkStreakRewardCollected() => StreakState = StreakState.RewardCollected;

        private void NotifyChanged() => Changed?.Invoke();
    }
}
