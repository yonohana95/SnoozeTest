using System.Collections.Generic;
using SnoozeTest.DailyTasks;
using UnityEngine;

namespace SnoozeTest.UI
{
    /// <summary>
    /// The daily tasks popup: one row per task and the streak card. Redraws every time the tasks change,
    /// so it stays up to date while it is open, and sends the player's Collect taps to the tasks.
    /// </summary>
    public class DailyTasksPopup : PopupBase
    {
        [SerializeField] private TaskRowView taskRowPrefab;
        [SerializeField] private Transform taskRowsParent;
        [SerializeField] private StreakCardView streakCard;

        private readonly List<TaskRowView> _rows = new List<TaskRowView>();
        private DailyTasksService _service;

        /// <summary>Shows today's tasks and keeps showing them as they change.</summary>
        public void Setup(DailyTasksService service)
        {
            if (!IsGiven(service)) return;
            StopFollowingTasks();
            FollowTasks(service);
            Redraw();
        }

        protected override void Awake()
        {
            base.Awake();
            streakCard.CollectStreakRewardClicked += CollectStreakReward;
        }

        protected override void OnClosing() => StopFollowingTasks();

        private void OnDestroy() => StopFollowingTasks();

        private bool IsGiven(DailyTasksService service)
        {
            if (service != null) return true;
            Debug.LogError("[DailyTasks] The popup was opened without today's tasks, so it shows nothing.", this);
            return false;
        }

        private void FollowTasks(DailyTasksService service)
        {
            _service = service;
            _service.Changed += Redraw;
        }

        private void StopFollowingTasks()
        {
            if (_service == null) return;
            _service.Changed -= Redraw;
            _service = null;
        }

        private void Redraw()
        {
            MakeOneRowPerTask();
            ShowEachTask();
            streakCard.Show(_service);
        }

        private void MakeOneRowPerTask()
        {
            while (_rows.Count < _service.Tasks.Count)
                _rows.Add(CreateRow());
            for (int i = 0; i < _rows.Count; i++)
                _rows[i].gameObject.SetActive(i < _service.Tasks.Count);
        }

        private TaskRowView CreateRow()
        {
            TaskRowView row = Instantiate(taskRowPrefab, taskRowsParent);
            row.CollectRewardClicked += CollectReward;
            return row;
        }

        private void ShowEachTask()
        {
            for (int i = 0; i < _service.Tasks.Count; i++)
                _rows[i].Show(_service.Tasks[i]);
        }

        private void CollectReward(DailyTask task) => _service?.CollectReward(task);

        private void CollectStreakReward() => _service?.CollectStreakReward();
    }
}
