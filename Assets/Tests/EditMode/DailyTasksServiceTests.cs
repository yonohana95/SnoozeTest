using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SnoozeTest.DailyTasks;
using UnityEngine;
using UnityEngine.TestTools;
using Random = System.Random;

namespace SnoozeTest.Tests
{
    public class DailyTasksServiceTests
    {
        private const int DefaultPoolSize = 8;
        private const int DefaultSeed = 1234;

        private readonly List<ScriptableObject> _created = new List<ScriptableObject>();
        private RewardType _coins;

        [SetUp]
        public void SetUp()
        {
            _coins = MakeRewardType("coins");
        }

        [TearDown]
        public void TearDown()
        {
            DestroyEverythingCreated();
        }

        // --- Picking ---

        [Test]
        public void New_service_picks_three_different_tasks_all_in_progress()
        {
            var service = MakeService();

            Assert.AreEqual(3, service.Tasks.Count);
            AssertPicksAreAllDifferent(service);
            AssertAllTasksAre(service, DailyTaskState.InProgress);
            Assert.AreEqual(StreakState.Locked, service.StreakState);
        }

        [Test]
        public void Picks_are_always_distinct_across_many_seeds()
        {
            for (int seed = 0; seed < 200; seed++)
                AssertPicksAreAllDifferent(MakeService(poolSize: 4, seed: seed), $"seed {seed}");
        }

        [Test]
        public void Picks_come_from_the_pool_with_their_rewards()
        {
            var config = MakeConfig(DefaultPoolSize);
            var service = new DailyTasksService(config, new Random(7));

            foreach (DailyTask task in service.Tasks)
            {
                TaskDefinition source = config.TaskPool.Single(d => d.Description == task.Description);
                Assert.AreSame(source.Reward.Type, task.Reward.Type);
                Assert.AreEqual(source.Reward.Amount, task.Reward.Amount);
            }
        }

        [Test]
        public void Same_seed_gives_same_picks()
        {
            Assert.AreEqual(PickedDescriptions(MakeService(seed: 42)), PickedDescriptions(MakeService(seed: 42)));
        }

        [Test]
        public void Pool_of_exactly_three_picks_all_three()
        {
            AssertPickedExactly(MakeService(poolSize: 3), "Task number 0", "Task number 1", "Task number 2");
        }

        [Test]
        public void Empty_entries_in_the_pool_are_skipped_quietly()
        {
            var config = MakeConfig(3);
            TestSettings.TaskListOf(config).Insert(1, null);

            var service = new DailyTasksService(config, new Random(1));

            AssertPickedExactly(service, "Task number 0", "Task number 1", "Task number 2");
        }

        [Test]
        public void Missing_random_number_source_still_picks_tasks()
        {
            var service = new DailyTasksService(MakeConfig(DefaultPoolSize), null);

            Assert.AreEqual(3, service.Tasks.Count);
            AssertPicksAreAllDifferent(service);
        }

        // --- Reset ---

        [Test]
        public void Reset_gives_new_picks()
        {
            var service = MakeService();
            var seen = new HashSet<string> { PickedDescriptions(service) };
            for (int i = 0; i < 10; i++)
            {
                service.Reset();
                seen.Add(PickedDescriptions(service));
            }
            Assert.Greater(seen.Count, 1, "Ten resets never changed the picked tasks.");
        }

        [Test]
        public void Reset_clears_all_progress_and_relocks_streak_reward()
        {
            var service = MakeService();
            CompleteAndCollectEveryReward(service);
            service.CollectStreakReward();

            service.Reset();

            Assert.AreEqual(3, service.Tasks.Count);
            AssertAllTasksAre(service, DailyTaskState.InProgress);
            Assert.AreEqual(StreakState.Locked, service.StreakState);
        }

        // --- Each state step ---

        [Test]
        public void CompleteTask_moves_InProgress_to_Completed()
        {
            var service = MakeService();
            Assert.IsTrue(service.CompleteTask(service.Tasks[1]));
            Assert.AreEqual(DailyTaskState.Completed, service.Tasks[1].State);
            Assert.AreEqual(DailyTaskState.InProgress, service.Tasks[0].State);
            Assert.AreEqual(DailyTaskState.InProgress, service.Tasks[2].State);
        }

        [Test]
        public void CollectReward_moves_Completed_to_RewardCollected()
        {
            var service = MakeService();
            DailyTask task = service.Tasks[0];
            service.CompleteTask(task);
            Assert.IsTrue(service.CollectReward(task));
            Assert.AreEqual(DailyTaskState.RewardCollected, task.State);
        }

        // --- Wrong-order calls ---

        [Test]
        public void Collecting_the_reward_of_an_unfinished_task_is_rejected()
        {
            var service = MakeService();
            Assert.IsFalse(service.CollectReward(service.Tasks[0]));
            Assert.AreEqual(DailyTaskState.InProgress, service.Tasks[0].State);
        }

        [Test]
        public void Completing_twice_is_rejected()
        {
            var service = MakeService();
            service.CompleteTask(service.Tasks[0]);
            Assert.IsFalse(service.CompleteTask(service.Tasks[0]));
            Assert.AreEqual(DailyTaskState.Completed, service.Tasks[0].State);
        }

        [Test]
        public void Collecting_a_reward_twice_is_rejected()
        {
            var service = MakeService();
            CompleteAndCollectReward(service, service.Tasks[0]);
            Assert.IsFalse(service.CollectReward(service.Tasks[0]));
            Assert.AreEqual(DailyTaskState.RewardCollected, service.Tasks[0].State);
        }

        [Test]
        public void Completing_a_task_whose_reward_is_collected_is_rejected()
        {
            var service = MakeService();
            CompleteAndCollectReward(service, service.Tasks[0]);
            Assert.IsFalse(service.CompleteTask(service.Tasks[0]));
            Assert.AreEqual(DailyTaskState.RewardCollected, service.Tasks[0].State);
        }

        [Test]
        public void Missing_task_is_rejected()
        {
            var service = MakeService();
            Assert.IsFalse(service.CompleteTask(null));
            Assert.IsFalse(service.CollectReward(null));
        }

        [Test]
        public void Task_from_before_a_reset_is_rejected()
        {
            var service = MakeService();
            DailyTask yesterdays = service.Tasks[0];
            service.Reset();

            Assert.IsFalse(service.CompleteTask(yesterdays));
            AssertAllTasksAre(service, DailyTaskState.InProgress);
        }

        [Test]
        public void Task_from_another_service_is_rejected()
        {
            var service = MakeService();
            var other = MakeService(seed: 99);

            Assert.IsFalse(service.CompleteTask(other.Tasks[0]));
            AssertAllTasksAre(service, DailyTaskState.InProgress);
            AssertAllTasksAre(other, DailyTaskState.InProgress);
        }

        // --- Collected reward count ---

        [Test]
        public void Collected_reward_count_goes_up_only_when_a_reward_is_collected_and_resets_to_zero()
        {
            var service = MakeService();
            Assert.AreEqual(0, service.CollectedRewardCount, "fresh day");

            service.CompleteTask(service.Tasks[0]);
            Assert.AreEqual(0, service.CollectedRewardCount, "completed but not collected");

            service.CollectReward(service.Tasks[0]);
            Assert.AreEqual(1, service.CollectedRewardCount);
            CompleteAndCollectReward(service, service.Tasks[1]);
            CompleteAndCollectReward(service, service.Tasks[2]);
            Assert.AreEqual(3, service.CollectedRewardCount);

            service.Reset();
            Assert.AreEqual(0, service.CollectedRewardCount, "after reset");
        }

        // --- Streak reward ---

        [Test]
        public void Streak_reward_stays_locked_until_all_three_task_rewards_are_collected()
        {
            var service = MakeService();
            CompleteEveryTask(service);
            Assert.AreEqual(StreakState.Locked, service.StreakState, "all completed but no reward collected");

            service.CollectReward(service.Tasks[0]);
            service.CollectReward(service.Tasks[1]);
            Assert.AreEqual(StreakState.Locked, service.StreakState, "two of three rewards collected");
            Assert.IsFalse(service.CollectStreakReward());

            service.CollectReward(service.Tasks[2]);
            Assert.AreEqual(StreakState.RewardAvailable, service.StreakState);
        }

        [Test]
        public void Streak_reward_can_be_collected_only_once()
        {
            var service = MakeService();
            CompleteAndCollectEveryReward(service);

            Assert.IsTrue(service.CollectStreakReward());
            Assert.AreEqual(StreakState.RewardCollected, service.StreakState);
            Assert.IsFalse(service.CollectStreakReward());
            Assert.AreEqual(StreakState.RewardCollected, service.StreakState);
        }

        [Test]
        public void Streak_reward_comes_from_the_settings()
        {
            var service = new DailyTasksService(MakeConfig(DefaultPoolSize, streakRewardAmount: 321), new Random(1));
            Assert.AreSame(_coins, service.StreakReward.Type);
            Assert.AreEqual(321, service.StreakReward.Amount);
        }

        // --- Changed event ---

        [Test]
        public void Changed_fires_once_per_real_change_and_never_on_rejected_calls()
        {
            var service = MakeService();
            int fired = 0;
            service.Changed += () => fired++;

            service.CollectReward(service.Tasks[0]);   // rejected
            service.CollectStreakReward();             // rejected
            Assert.AreEqual(0, fired);

            service.CompleteTask(service.Tasks[0]);
            Assert.AreEqual(1, fired);
            service.CompleteTask(service.Tasks[0]);    // rejected
            Assert.AreEqual(1, fired);
            service.CollectReward(service.Tasks[0]);
            Assert.AreEqual(2, fired);

            CompleteAndCollectReward(service, service.Tasks[1]);
            CompleteAndCollectReward(service, service.Tasks[2]);
            Assert.AreEqual(6, fired);
            service.CollectStreakReward();
            Assert.AreEqual(7, fired);

            service.Reset();
            Assert.AreEqual(8, fired);
        }

        // --- Bad settings: one console line, never a crash ---

        [Test]
        public void Pool_smaller_than_tasks_per_day_picks_what_it_has_and_warns()
        {
            var config = MakeConfig(poolSize: 2);
            ExpectConsole(LogType.Warning, "'TestConfig' has 2 task(s) but 3 are picked each day, so today has 2.");

            var service = new DailyTasksService(config, new Random(1));

            AssertPickedExactly(service, "Task number 0", "Task number 1");
            AssertAllTasksAre(service, DailyTaskState.InProgress);
        }

        [Test]
        public void Missing_settings_file_gives_an_error_and_an_empty_day()
        {
            ExpectConsole(LogType.Error, "No settings file is assigned, so today has no tasks.");
            var service = new DailyTasksService(null, new Random(1));

            Assert.AreEqual(0, service.Tasks.Count);
            Assert.AreEqual(StreakState.Locked, service.StreakState);
            Assert.AreEqual(0, service.StreakReward.Amount);
            Assert.IsFalse(service.CollectStreakReward());
        }

        // --- Helpers: making test settings ---

        private RewardType MakeRewardType(string displayName) =>
            Remember(TestSettings.MakeRewardType(displayName));

        private LiveOpsConfig MakeConfig(int poolSize, int tasksPerDay = 3, int streakRewardAmount = 200) =>
            Remember(TestSettings.MakeConfig(tasksPerDay, TestSettings.MakeReward(_coins, streakRewardAmount), NumberedTasks(poolSize)));

        private IEnumerable<TaskDefinition> NumberedTasks(int count)
        {
            for (int i = 0; i < count; i++)
                yield return TestSettings.MakeTask($"task_{i}", $"Task number {i}", TestSettings.MakeReward(_coins, 10 * (i + 1)));
        }

        private DailyTasksService MakeService(int poolSize = DefaultPoolSize, int seed = DefaultSeed) =>
            new DailyTasksService(MakeConfig(poolSize), new Random(seed));

        private T Remember<T>(T asset) where T : ScriptableObject
        {
            _created.Add(asset);
            return asset;
        }

        private void DestroyEverythingCreated()
        {
            foreach (ScriptableObject asset in _created)
                Object.DestroyImmediate(asset);
            _created.Clear();
        }

        // --- Helpers: moving tasks along ---

        private static void CompleteAndCollectReward(DailyTasksService service, DailyTask task)
        {
            service.CompleteTask(task);
            service.CollectReward(task);
        }

        private static void CompleteEveryTask(DailyTasksService service)
        {
            foreach (DailyTask task in service.Tasks)
                service.CompleteTask(task);
        }

        private static void CompleteAndCollectEveryReward(DailyTasksService service)
        {
            foreach (DailyTask task in service.Tasks)
                CompleteAndCollectReward(service, task);
        }

        // --- Helpers: checking ---

        private static string PickedDescriptions(DailyTasksService service) =>
            string.Join(",", service.Tasks.Select(t => t.Description));

        private static void AssertPickedExactly(DailyTasksService service, params string[] descriptions) =>
            CollectionAssert.AreEquivalent(descriptions, service.Tasks.Select(t => t.Description));

        private static void AssertPicksAreAllDifferent(DailyTasksService service, string because = null) =>
            Assert.AreEqual(service.Tasks.Count, service.Tasks.Select(t => t.Description).Distinct().Count(), because);

        private static void AssertAllTasksAre(DailyTasksService service, DailyTaskState state) =>
            Assert.IsTrue(service.Tasks.All(t => t.State == state), $"Not every task is {state}.");

        /// <summary>Tells the test framework this console line is coming, and fails the test if it never does.</summary>
        private static void ExpectConsole(LogType type, string piece) =>
            LogAssert.Expect(type, new Regex(Regex.Escape(piece)));
    }
}
