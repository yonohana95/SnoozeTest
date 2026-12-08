using System.Collections.Generic;
using SnoozeTest.DailyTasks;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>
    /// The daily tasks popup: one row per task and the streak card. Redraws every time the tasks change,
    /// so it stays up to date while it is open, and sends the player's Collect taps to the tasks.
    /// </summary>
    public class DailyTasksPopup : MonoBehaviour
    {
        [SerializeField] private TaskRowView taskRowPrefab;
        [SerializeField] private Transform taskRowsParent;
        [SerializeField] private StreakCardView streakCard;
        [SerializeField] private Button closeButton;
        [SerializeField] private SheetSlide sheetSlide;

        private readonly List<TaskRowView> _rows = new List<TaskRowView>();
        private DailyTasksService _service;
        private bool _isOpen;

        public void Connect(DailyTasksService service) => _service = service;

        /// <summary>Slides the popup up. Does nothing if it is already open.</summary>
        public void Open()
        {
            if (_isOpen) return;
            _isOpen = true;
            gameObject.SetActive(true);
            sheetSlide.SlideIn();
        }

        /// <summary>Slides the popup down and hides it. Does nothing if it is already closed.</summary>
        public void Close()
        {
            if (!_isOpen) return;
            _isOpen = false;
            sheetSlide.SlideOut(Hide);
        }

        private void Awake()
        {
            closeButton.onClick.AddListener(Close);
            streakCard.CollectStreakRewardClicked += CollectStreakReward;
        }

        private void OnEnable()
        {
            if (!IsConnected()) return;
            _service.Changed += Redraw;
            Redraw();
        }

        private void OnDisable()
        {
            if (_service != null) _service.Changed -= Redraw;
        }

        private bool IsConnected()
        {
            if (_service != null) return true;
            Debug.LogError("[DailyTasks] The popup opened before it was given today's tasks, so it shows nothing.", this);
            return false;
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

        private void CollectReward(DailyTask task) => _service.CollectReward(task);

        private void CollectStreakReward() => _service.CollectStreakReward();

        private void Hide() => gameObject.SetActive(false);
    }
}
