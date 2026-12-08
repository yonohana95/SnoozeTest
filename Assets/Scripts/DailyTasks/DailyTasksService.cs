using System;
using System.Collections.Generic;

namespace SnoozeTest.DailyTasks
{
    /// <summary>
    /// All the daily task rules, with no screen code. Picks the day's tasks at random from the settings,
    /// moves each task from in progress to completed to collected, and unlocks the bonus once all are collected.
    /// Calls in the wrong order are ignored and return false. <see cref="Changed"/> fires after every real change.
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

        public StreakState StreakState { get; private set; } = StreakState.Locked;

        public int StreakReward => _config.streakReward;

        /// <param name="config">The settings file with the task pool.</param>
        /// <param name="random">Dice for picking tasks; pass a seeded one in tests for repeatable picks.</param>
        /// <exception cref="InvalidOperationException">The pool has fewer usable tasks than are picked each day.</exception>
        public DailyTasksService(LiveOpsConfig config, Random random)
        {
            _config = config ? config : throw new ArgumentNullException(nameof(config));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            Reset();
        }

        /// <summary>Picks a fresh set of different tasks, all in progress, and locks the bonus again.</summary>
        /// <exception cref="InvalidOperationException">The pool has fewer usable tasks than are picked each day.</exception>
        public void Reset()
        {
            int wanted = _config.tasksPerDay;
            var pool = new List<TaskDefinition>();
            if (_config.taskPool != null)
            {
                foreach (TaskDefinition task in _config.taskPool)
                    if (task != null)
                        pool.Add(task);
            }

            if (wanted < 1)
                throw new InvalidOperationException(
                    $"LiveOpsConfig '{_config.name}' picks {wanted} tasks per day; it must pick at least 1.");
            if (pool.Count < wanted)
                throw new InvalidOperationException(
                    $"LiveOpsConfig '{_config.name}' has {pool.Count} task(s) in its pool but {wanted} are picked each day. Add more tasks to the pool.");

            // Partial Fisher-Yates shuffle: the first `wanted` entries end up as a random pick with no repeats.
            for (int i = 0; i < wanted; i++)
            {
                int j = _random.Next(i, pool.Count);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            _tasks.Clear();
            for (int i = 0; i < wanted; i++)
                _tasks.Add(new DailyTask(pool[i]));
            StreakState = StreakState.Locked;
            Changed?.Invoke();
        }

        /// <summary>Marks an in-progress task as done. False if the index is wrong or the task is not in progress.</summary>
        public bool CompleteTask(int index)
        {
            if (!IsValidIndex(index) || _tasks[index].State != DailyTaskState.InProgress)
                return false;
            _tasks[index].State = DailyTaskState.Completed;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Pays out a completed task. False if the index is wrong or the task is not completed.</summary>
        public bool CollectTask(int index)
        {
            if (!IsValidIndex(index) || _tasks[index].State != DailyTaskState.Completed)
                return false;
            _tasks[index].State = DailyTaskState.Collected;
            if (AllCollected())
                StreakState = StreakState.Available;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Pays out the bonus. False unless every task is collected and the bonus was not taken yet.</summary>
        public bool CollectStreak()
        {
            if (StreakState != StreakState.Available)
                return false;
            StreakState = StreakState.Collected;
            Changed?.Invoke();
            return true;
        }

        private bool IsValidIndex(int index) => index >= 0 && index < _tasks.Count;

        private bool AllCollected()
        {
            foreach (DailyTask task in _tasks)
                if (task.State != DailyTaskState.Collected)
                    return false;
            return true;
        }
    }
}
