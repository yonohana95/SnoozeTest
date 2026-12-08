using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SnoozeTest.DailyTasks;
using UnityEngine;
using Random = System.Random;

namespace SnoozeTest.Tests
{
    public class DailyTasksServiceTests
    {
        private readonly List<LiveOpsConfig> _created = new List<LiveOpsConfig>();

        [TearDown]
        public void TearDown()
        {
            foreach (LiveOpsConfig config in _created)
                UnityEngine.Object.DestroyImmediate(config);
            _created.Clear();
        }

        private LiveOpsConfig MakeConfig(int poolSize, int tasksPerDay = 3, int streakReward = 200)
        {
            var config = ScriptableObject.CreateInstance<LiveOpsConfig>();
            config.name = "TestConfig";
            config.tasksPerDay = tasksPerDay;
            config.streakReward = streakReward;
            for (int i = 0; i < poolSize; i++)
                config.taskPool.Add(new TaskDefinition($"task_{i}", $"Task number {i}", 10 * (i + 1)));
            _created.Add(config);
            return config;
        }

        private DailyTasksService MakeService(int poolSize = 8, int seed = 1234) =>
            new DailyTasksService(MakeConfig(poolSize), new Random(seed));

        private static string Picks(DailyTasksService service) =>
            string.Join(",", service.Tasks.Select(t => t.Id));

        // --- Picking ---

        [Test]
        public void New_service_picks_three_different_tasks_all_in_progress()
        {
            var service = MakeService();

            Assert.AreEqual(3, service.Tasks.Count);
            Assert.AreEqual(3, service.Tasks.Select(t => t.Id).Distinct().Count());
            Assert.IsTrue(service.Tasks.All(t => t.State == DailyTaskState.InProgress));
            Assert.AreEqual(StreakState.Locked, service.StreakState);
        }

        [Test]
        public void Picks_are_always_distinct_across_many_seeds()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var service = MakeService(poolSize: 4, seed: seed);
                Assert.AreEqual(3, service.Tasks.Select(t => t.Id).Distinct().Count(), $"seed {seed}");
            }
        }

        [Test]
        public void Picks_come_from_the_pool_with_their_rewards()
        {
            var config = MakeConfig(8);
            var service = new DailyTasksService(config, new Random(7));

            foreach (DailyTask task in service.Tasks)
            {
                TaskDefinition source = config.taskPool.Single(d => d.id == task.Id);
                Assert.AreEqual(source.description, task.Description);
                Assert.AreEqual(source.coinReward, task.CoinReward);
            }
        }

        [Test]
        public void Same_seed_gives_same_picks()
        {
            Assert.AreEqual(Picks(MakeService(seed: 42)), Picks(MakeService(seed: 42)));
        }

        [Test]
        public void Pool_of_exactly_three_picks_all_three()
        {
            var service = MakeService(poolSize: 3);
            CollectionAssert.AreEquivalent(new[] { "task_0", "task_1", "task_2" }, service.Tasks.Select(t => t.Id));
        }

        // --- Reset ---

        [Test]
        public void Reset_gives_new_picks()
        {
            var service = MakeService();
            var seen = new HashSet<string> { Picks(service) };
            for (int i = 0; i < 10; i++)
            {
                service.Reset();
                seen.Add(Picks(service));
            }
            Assert.Greater(seen.Count, 1, "Ten resets never changed the picked tasks.");
        }

        [Test]
        public void Reset_clears_all_progress_and_relocks_streak()
        {
            var service = MakeService();
            for (int i = 0; i < 3; i++)
            {
                service.CompleteTask(i);
                service.CollectTask(i);
            }
            service.CollectStreak();

            service.Reset();

            Assert.AreEqual(3, service.Tasks.Count);
            Assert.IsTrue(service.Tasks.All(t => t.State == DailyTaskState.InProgress));
            Assert.AreEqual(StreakState.Locked, service.StreakState);
        }

        // --- Each state step ---

        [Test]
        public void CompleteTask_moves_InProgress_to_Completed()
        {
            var service = MakeService();
            Assert.IsTrue(service.CompleteTask(1));
            Assert.AreEqual(DailyTaskState.Completed, service.Tasks[1].State);
            Assert.AreEqual(DailyTaskState.InProgress, service.Tasks[0].State);
            Assert.AreEqual(DailyTaskState.InProgress, service.Tasks[2].State);
        }

        [Test]
        public void CollectTask_moves_Completed_to_Collected()
        {
            var service = MakeService();
            service.CompleteTask(0);
            Assert.IsTrue(service.CollectTask(0));
            Assert.AreEqual(DailyTaskState.Collected, service.Tasks[0].State);
        }

        // --- Wrong-order calls ---

        [Test]
        public void Collecting_an_unfinished_task_is_rejected()
        {
            var service = MakeService();
            Assert.IsFalse(service.CollectTask(0));
            Assert.AreEqual(DailyTaskState.InProgress, service.Tasks[0].State);
        }

        [Test]
        public void Completing_twice_is_rejected()
        {
            var service = MakeService();
            service.CompleteTask(0);
            Assert.IsFalse(service.CompleteTask(0));
            Assert.AreEqual(DailyTaskState.Completed, service.Tasks[0].State);
        }

        [Test]
        public void Collecting_twice_is_rejected()
        {
            var service = MakeService();
            service.CompleteTask(0);
            service.CollectTask(0);
            Assert.IsFalse(service.CollectTask(0));
            Assert.AreEqual(DailyTaskState.Collected, service.Tasks[0].State);
        }

        [Test]
        public void Completing_a_collected_task_is_rejected()
        {
            var service = MakeService();
            service.CompleteTask(0);
            service.CollectTask(0);
            Assert.IsFalse(service.CompleteTask(0));
            Assert.AreEqual(DailyTaskState.Collected, service.Tasks[0].State);
        }

        [TestCase(-1)]
        [TestCase(3)]
        [TestCase(99)]
        public void Bad_index_is_rejected(int index)
        {
            var service = MakeService();
            Assert.IsFalse(service.CompleteTask(index));
            Assert.IsFalse(service.CollectTask(index));
        }

        // --- Streak ---

        [Test]
        public void Streak_stays_locked_until_all_three_are_collected()
        {
            var service = MakeService();
            for (int i = 0; i < 3; i++)
                service.CompleteTask(i);
            Assert.AreEqual(StreakState.Locked, service.StreakState, "all completed but none collected");

            service.CollectTask(0);
            service.CollectTask(1);
            Assert.AreEqual(StreakState.Locked, service.StreakState, "two of three collected");
            Assert.IsFalse(service.CollectStreak());

            service.CollectTask(2);
            Assert.AreEqual(StreakState.Available, service.StreakState);
        }

        [Test]
        public void Streak_can_be_collected_only_once()
        {
            var service = MakeService();
            for (int i = 0; i < 3; i++)
            {
                service.CompleteTask(i);
                service.CollectTask(i);
            }

            Assert.IsTrue(service.CollectStreak());
            Assert.AreEqual(StreakState.Collected, service.StreakState);
            Assert.IsFalse(service.CollectStreak());
            Assert.AreEqual(StreakState.Collected, service.StreakState);
        }

        [Test]
        public void Streak_reward_comes_from_the_settings()
        {
            var service = new DailyTasksService(MakeConfig(8, streakReward: 321), new Random(1));
            Assert.AreEqual(321, service.StreakReward);
        }

        // --- Changed event ---

        [Test]
        public void Changed_fires_once_per_real_change_and_never_on_rejected_calls()
        {
            var service = MakeService();
            int fired = 0;
            service.Changed += () => fired++;

            service.CollectTask(0);      // rejected
            service.CollectStreak();     // rejected
            Assert.AreEqual(0, fired);

            service.CompleteTask(0);
            Assert.AreEqual(1, fired);
            service.CompleteTask(0);     // rejected
            Assert.AreEqual(1, fired);
            service.CollectTask(0);
            Assert.AreEqual(2, fired);

            for (int i = 1; i < 3; i++)
            {
                service.CompleteTask(i);
                service.CollectTask(i);
            }
            Assert.AreEqual(6, fired);
            service.CollectStreak();
            Assert.AreEqual(7, fired);

            service.Reset();
            Assert.AreEqual(8, fired);
        }

        // --- Bad settings ---

        [TestCase(0)]
        [TestCase(2)]
        public void Pool_smaller_than_tasks_per_day_throws_a_clear_error(int poolSize)
        {
            var config = MakeConfig(poolSize);
            var error = Assert.Throws<InvalidOperationException>(() => new DailyTasksService(config, new Random(1)));
            StringAssert.Contains($"{poolSize} task(s)", error.Message);
            StringAssert.Contains("3 are picked each day", error.Message);
        }

        [Test]
        public void Empty_entries_in_the_pool_are_skipped()
        {
            var config = MakeConfig(3);
            config.taskPool.Insert(1, null);
            var service = new DailyTasksService(config, new Random(1));
            Assert.IsTrue(service.Tasks.All(t => t.Definition != null));
        }

        [Test]
        public void Missing_config_or_random_throws()
        {
            Assert.Throws<ArgumentNullException>(() => new DailyTasksService(null, new Random(1)));
            Assert.Throws<ArgumentNullException>(() => new DailyTasksService(MakeConfig(8), null));
        }
    }
}
