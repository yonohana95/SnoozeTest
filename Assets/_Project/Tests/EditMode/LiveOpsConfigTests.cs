using NUnit.Framework;
using SnoozeTest.DailyTasks;
using UnityEditor;
using UnityEngine;

namespace SnoozeTest.Tests
{
    public class LiveOpsConfigTests
    {
        private LiveOpsConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<LiveOpsConfig>();
            _config.tasksPerDay = 3;
            _config.streakReward = 200;
            for (int i = 0; i < 3; i++)
                _config.taskPool.Add(new TaskDefinition($"t{i}", $"Task {i}", 10));
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void Good_settings_have_no_problems() => Assert.IsEmpty(_config.Validate());

        [Test]
        public void Too_few_tasks_is_reported()
        {
            _config.taskPool.RemoveAt(0);
            Assert.AreEqual(1, _config.Validate().Count);
        }

        [Test]
        public void Empty_description_is_reported()
        {
            _config.taskPool[0].description = " ";
            Assert.AreEqual(1, _config.Validate().Count);
        }

        [Test]
        public void Zero_or_negative_reward_is_reported()
        {
            _config.taskPool[0].coinReward = 0;
            _config.taskPool[1].coinReward = -5;
            Assert.AreEqual(2, _config.Validate().Count);
        }

        [Test]
        public void Duplicate_id_is_reported()
        {
            _config.taskPool[2].id = "t0";
            Assert.AreEqual(1, _config.Validate().Count);
        }

        [Test]
        public void Shipped_settings_file_is_valid()
        {
            var shipped = AssetDatabase.LoadAssetAtPath<LiveOpsConfig>("Assets/_Project/Config/LiveOpsConfig.asset");
            Assert.IsNotNull(shipped, "Settings file missing.");
            Assert.IsEmpty(shipped.Validate());
            Assert.AreEqual(3, shipped.tasksPerDay);
            Assert.AreEqual(200, shipped.streakReward);
            Assert.GreaterOrEqual(shipped.taskPool.Count, 8);
        }
    }
}
