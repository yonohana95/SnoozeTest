using System.Collections.Generic;
using UnityEngine;

namespace SnoozeTest.DailyTasks
{
    /// <summary>
    /// The settings file: the pool of tasks the game picks from each day, how many it picks,
    /// and the bonus paid once all of the day's tasks are collected. Edit it in the Inspector.
    /// </summary>
    [CreateAssetMenu(fileName = "LiveOpsConfig", menuName = "SnoozeTest/LiveOps Config")]
    public class LiveOpsConfig : ScriptableObject
    {
        [Tooltip("Every task the game may offer. The daily tasks are picked from here at random.")]
        public List<TaskDefinition> taskPool = new List<TaskDefinition>();

        [Tooltip("How many different tasks are picked each day.")]
        [Min(1)]
        public int tasksPerDay = 3;

        [Tooltip("Bonus coins once all of the day's tasks are collected.")]
        public int streakReward = 200;

        /// <summary>Returns a plain-English line for every problem in the settings; empty when all is fine.</summary>
        public List<string> Validate()
        {
            var problems = new List<string>();
            int count = taskPool == null ? 0 : taskPool.Count;

            if (tasksPerDay < 1)
                problems.Add($"Tasks per day is {tasksPerDay}; it must be at least 1.");
            if (count < tasksPerDay)
                problems.Add($"The task pool has {count} task(s) but {tasksPerDay} are picked each day. Add more tasks.");
            if (streakReward <= 0)
                problems.Add($"Streak reward is {streakReward}; it must be more than 0.");

            if (taskPool == null)
                return problems;

            var seenIds = new HashSet<string>();
            for (int i = 0; i < taskPool.Count; i++)
            {
                TaskDefinition task = taskPool[i];
                string label = $"Task {i + 1}";
                if (task == null)
                {
                    problems.Add($"{label} is empty.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(task.id))
                    problems.Add($"{label} has no id.");
                else if (!seenIds.Add(task.id))
                    problems.Add($"{label} uses the id \"{task.id}\", which another task already uses.");
                if (string.IsNullOrWhiteSpace(task.description))
                    problems.Add($"{label} (\"{task.id}\") has no description.");
                if (task.coinReward <= 0)
                    problems.Add($"{label} (\"{task.id}\") pays {task.coinReward} coins; it must pay more than 0.");
            }
            return problems;
        }

        private void OnValidate()
        {
            foreach (string problem in Validate())
                Debug.LogWarning($"[LiveOpsConfig] {name}: {problem}", this);
        }
    }
}
