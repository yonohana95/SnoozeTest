using System.Collections.Generic;
using NUnit.Framework;
using SnoozeTest.DailyTasks;
using UnityEditor;
using UnityEngine;

namespace SnoozeTest.Tests
{
    /// <summary>Checks the warnings the owner sees in the console when the settings file has a problem.</summary>
    public class LiveOpsConfigTests
    {
        private const string ShippedConfigPath = "Assets/Config/LiveOpsConfig.asset";
        private const string ShippedCoinsPath = "Assets/Config/RewardTypes/Coins.asset";

        private LiveOpsConfig _config;
        private RewardType _coins;

        [SetUp]
        public void SetUp()
        {
            _coins = TestSettings.MakeRewardType("coins");
            _config = MakeValidConfigWithThreeTasks(_coins);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_coins);
        }

        [Test]
        public void Good_settings_show_no_warnings() => AssertWarnings();

        [Test]
        public void Too_few_tasks_is_reported()
        {
            Tasks.RemoveAt(0);
            AssertWarnings("has 2 task(s) but 3 are picked each day");
        }

        [Test]
        public void Empty_description_is_reported()
        {
            TestSettings.SetTaskDescription(Tasks[0], " ");
            AssertWarnings("has no description");
        }

        [Test]
        public void Zero_or_negative_reward_is_reported()
        {
            TestSettings.SetTaskReward(Tasks[0], TestSettings.MakeReward(_coins, 0));
            TestSettings.SetTaskReward(Tasks[1], TestSettings.MakeReward(_coins, -5));
            AssertWarnings("pays 0; it must pay more than 0", "pays -5; it must pay more than 0");
        }

        [Test]
        public void Missing_reward_type_is_reported()
        {
            TestSettings.SetTaskReward(Tasks[0], TestSettings.MakeReward(null, 10));
            AssertWarnings("has no reward type");
        }

        [Test]
        public void Bad_streak_reward_is_reported()
        {
            TestSettings.SetStreakReward(_config, TestSettings.MakeReward(null, 0));
            AssertWarnings("The streak reward has no reward type", "The streak reward pays 0");
        }

        [Test]
        public void Duplicate_id_is_reported()
        {
            TestSettings.SetTaskId(Tasks[2], "t0");
            AssertWarnings("uses the id \"t0\", which another task already uses");
        }

        [Test]
        public void Shipped_settings_file_is_valid()
        {
            LiveOpsConfig shipped = LoadShippedConfig();
            RewardType coins = LoadShippedCoins();

            Assert.IsEmpty(TestSettings.ConsoleWarningsFromEditorCheck(shipped));
            Assert.AreEqual(3, shipped.TasksPerDay);
            AssertPays(shipped.StreakReward, coins, 200, "streak reward");
            AssertShippedTasksPayCoins(shipped, coins);
        }

        // --- Helpers ---

        private List<TaskDefinition> Tasks => TestSettings.TaskListOf(_config);

        private static LiveOpsConfig MakeValidConfigWithThreeTasks(RewardType rewardType)
        {
            var tasks = new List<TaskDefinition>();
            for (int i = 0; i < 3; i++)
                tasks.Add(TestSettings.MakeTask($"t{i}", $"Task {i}", TestSettings.MakeReward(rewardType, 10)));
            return TestSettings.MakeConfig(3, TestSettings.MakeReward(rewardType, 200), tasks);
        }

        /// <summary>Exactly these warnings (matched by a piece of their text), no more, no fewer.</summary>
        private void AssertWarnings(params string[] expectedPieces)
        {
            List<string> warnings = TestSettings.ConsoleWarningsFromEditorCheck(_config);
            string shown = string.Join("\n", warnings);
            Assert.AreEqual(expectedPieces.Length, warnings.Count, shown);
            foreach (string piece in expectedPieces)
                Assert.IsTrue(warnings.Exists(w => w.Contains(piece)), $"No warning containing \"{piece}\". Shown:\n{shown}");
        }

        private static LiveOpsConfig LoadShippedConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<LiveOpsConfig>(ShippedConfigPath);
            Assert.IsNotNull(config, "Settings file missing.");
            return config;
        }

        private static RewardType LoadShippedCoins()
        {
            var coins = AssetDatabase.LoadAssetAtPath<RewardType>(ShippedCoinsPath);
            Assert.IsNotNull(coins, "Coins reward type missing.");
            Assert.AreEqual("coins", coins.DisplayName);
            return coins;
        }

        private static void AssertShippedTasksPayCoins(LiveOpsConfig shipped, RewardType coins)
        {
            var expected = new[]
            {
                ("win_matches", 50), ("play_games", 30), ("collect_stars", 40), ("use_boosters", 25),
                ("perfect_round", 75), ("spin_wheel", 20), ("invite_friend", 100), ("daily_login", 10)
            };
            Assert.AreEqual(expected.Length, shipped.TaskPool.Count);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i].Item1, shipped.TaskPool[i].Id);
                AssertPays(shipped.TaskPool[i].Reward, coins, expected[i].Item2, expected[i].Item1);
            }
        }

        private static void AssertPays(Reward reward, RewardType type, int amount, string what)
        {
            Assert.AreSame(type, reward.Type, what);
            Assert.AreEqual(amount, reward.Amount, what);
        }
    }
}
