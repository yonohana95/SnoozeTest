using System.Collections.Generic;
using SnoozeTest.DailyTasks;
using UnityEngine;

namespace SnoozeTest.Tests
{
    /// <summary>
    /// Builds settings files, tasks and rewards for tests the same way the Inspector would: by filling
    /// their saved fields. Also reads the settings file's warnings the way the owner sees them in the console.
    /// </summary>
    internal static class TestSettings
    {
        public static RewardType MakeRewardType(string displayName)
        {
            var type = ScriptableObject.CreateInstance<RewardType>();
            PrivateAccess.SetField(type, "displayName", displayName);
            return type;
        }

        public static Reward MakeReward(RewardType type, int amount)
        {
            object reward = new Reward();   // boxed so the private fields can be filled in place
            PrivateAccess.SetField(reward, "type", type);
            PrivateAccess.SetField(reward, "amount", amount);
            return (Reward)reward;
        }

        public static TaskDefinition MakeTask(string id, string description, Reward reward)
        {
            var task = new TaskDefinition();
            SetTaskId(task, id);
            SetTaskDescription(task, description);
            SetTaskReward(task, reward);
            return task;
        }

        public static LiveOpsConfig MakeConfig(int tasksPerDay, Reward streakReward, IEnumerable<TaskDefinition> tasks)
        {
            var config = ScriptableObject.CreateInstance<LiveOpsConfig>();
            config.name = "TestConfig";
            PrivateAccess.SetField(config, "tasksPerDay", tasksPerDay);
            SetStreakReward(config, streakReward);
            TaskListOf(config).AddRange(tasks);
            return config;
        }

        /// <summary>The settings file's own task list, so a test can add, remove or blank out entries.</summary>
        public static List<TaskDefinition> TaskListOf(LiveOpsConfig config) =>
            PrivateAccess.GetField<List<TaskDefinition>>(config, "taskPool");

        public static void SetStreakReward(LiveOpsConfig config, Reward reward) =>
            PrivateAccess.SetField(config, "streakReward", reward);

        public static void SetTaskId(TaskDefinition task, string id) =>
            PrivateAccess.SetField(task, "id", id);

        public static void SetTaskDescription(TaskDefinition task, string description) =>
            PrivateAccess.SetField(task, "description", description);

        public static void SetTaskReward(TaskDefinition task, Reward reward) =>
            PrivateAccess.SetField(task, "reward", reward);

        /// <summary>Runs the settings file's Editor check and returns the warnings it prints to the console.</summary>
        public static List<string> ConsoleWarningsFromEditorCheck(LiveOpsConfig config)
        {
            var warnings = new List<string>();
            void Capture(string message, string stackTrace, LogType type)
            {
                if (type == LogType.Warning)
                    warnings.Add(message);
            }

            Application.logMessageReceived += Capture;
            try
            {
                PrivateAccess.CallMethod(config, "OnValidate");
            }
            finally
            {
                Application.logMessageReceived -= Capture;
            }
            return warnings;
        }
    }
}
