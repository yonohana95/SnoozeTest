using System.Collections.Generic;
using UnityEngine;

namespace SnoozeTest.DailyTasks
{
    /// <summary>
    /// The settings file: the pool of tasks the game picks from each day, how many it picks,
    /// and the bonus paid once the rewards of all the day's tasks are collected. Edit it in the Inspector.
    /// </summary>
    [CreateAssetMenu(fileName = "LiveOpsConfig", menuName = "SnoozeTest/LiveOps Config")]
    public class LiveOpsConfig : ScriptableObject
    {
        [Tooltip("Every task the game may offer. The daily tasks are picked from here at random.")]
        [SerializeField] private List<TaskDefinition> taskPool = new List<TaskDefinition>();

        [Tooltip("How many different tasks are picked each day.")]
        [Min(1)]
        [SerializeField] private int tasksPerDay = 3;

        [Tooltip("Bonus paid once the rewards of all the day's tasks are collected.")]
        [SerializeField] private Reward streakReward;

        public IReadOnlyList<TaskDefinition> TaskPool => taskPool;
        public int TasksPerDay => tasksPerDay;
        public Reward StreakReward => streakReward;

        /// <summary>Runs in the Editor whenever the settings file is loaded or changed; warns about every problem.</summary>
        private void OnValidate()
        {
            ReportProblems(FindSettingsProblems());
        }

        /// <summary>Returns a plain-English line for every problem in the settings; empty when all is fine.</summary>
        private List<string> FindSettingsProblems()
        {
            var problems = new List<string>();
            CheckTasksPerDayIsAtLeastOne(problems);
            CheckPoolIsBigEnough(problems);
            CheckStreakReward(problems);
            CheckEachTask(problems);
            return problems;
        }

        private void CheckTasksPerDayIsAtLeastOne(List<string> problems)
        {
            if (tasksPerDay < 1)
                problems.Add($"Tasks per day is {tasksPerDay}; it must be at least 1.");
        }

        private void CheckPoolIsBigEnough(List<string> problems)
        {
            int poolSize = taskPool == null ? 0 : taskPool.Count;
            if (poolSize < tasksPerDay)
                problems.Add($"The task pool has {poolSize} task(s) but {tasksPerDay} are picked each day. Add more tasks.");
        }

        private void CheckStreakReward(List<string> problems)
        {
            CheckReward(streakReward, "The streak reward", problems);
        }

        private void CheckEachTask(List<string> problems)
        {
            if (taskPool == null)
                return;

            var idsSeenSoFar = new HashSet<string>();
            for (int i = 0; i < taskPool.Count; i++)
                CheckOneTask(taskPool[i], $"Task {i + 1}", idsSeenSoFar, problems);
        }

        private static void CheckOneTask(TaskDefinition task, string label, HashSet<string> idsSeenSoFar, List<string> problems)
        {
            if (task == null)
            {
                problems.Add($"{label} is empty.");
                return;
            }
            CheckTaskId(task, label, idsSeenSoFar, problems);
            CheckTaskDescription(task, label, problems);
            CheckReward(task.Reward, $"{label} (\"{task.Id}\")", problems);
        }

        private static void CheckTaskId(TaskDefinition task, string label, HashSet<string> idsSeenSoFar, List<string> problems)
        {
            if (string.IsNullOrWhiteSpace(task.Id))
            {
                problems.Add($"{label} has no id.");
                return;
            }
            if (!idsSeenSoFar.Add(task.Id))
                problems.Add($"{label} uses the id \"{task.Id}\", which another task already uses.");
        }

        private static void CheckTaskDescription(TaskDefinition task, string label, List<string> problems)
        {
            if (string.IsNullOrWhiteSpace(task.Description))
                problems.Add($"{label} (\"{task.Id}\") has no description.");
        }

        private static void CheckReward(Reward reward, string label, List<string> problems)
        {
            if (reward.Type == null)
                problems.Add($"{label} has no reward type. Pick one, e.g. Coins.");
            if (reward.Amount <= 0)
                problems.Add($"{label} pays {reward.Amount}; it must pay more than 0.");
        }

        private void ReportProblems(List<string> problems)
        {
            foreach (string problem in problems)
                Debug.LogWarning($"[LiveOpsConfig] {name}: {problem}", this);
        }
    }
}
