using System.Collections.Generic;
using SnoozeTest.DailyTasks;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>The main screen's five buttons: open the popup, reset the day, and mark task 1, 2 or 3 as done.</summary>
    public class MainScreenView : MonoBehaviour
    {
        [SerializeField] private Button openPopupButton;
        [SerializeField] private Button resetDailyTasksButton;

        [Tooltip("The Complete Task buttons, in order: task 1, task 2, task 3.")]
        [SerializeField] private List<Button> completeTaskButtons = new List<Button>();

        [Tooltip("The daily tasks popup prefab, created each time Open Popup is tapped.")]
        [SerializeField] private DailyTasksPopup dailyTasksPopupPrefab;

        private DailyTasksService _service;
        private PopupLauncher _popupLauncher;

        /// <summary>Makes the buttons work on today's tasks. Until this is called the buttons do nothing.</summary>
        public void Connect(DailyTasksService service, PopupLauncher popupLauncher)
        {
            _service = service;
            _popupLauncher = popupLauncher;
            ListenToButtons();
        }

        private void ListenToButtons()
        {
            openPopupButton.onClick.AddListener(OpenPopup);
            resetDailyTasksButton.onClick.AddListener(ResetDailyTasks);
            ListenToCompleteTaskButtons();
        }

        private void ListenToCompleteTaskButtons()
        {
            for (int i = 0; i < completeTaskButtons.Count; i++)
            {
                int position = i;
                completeTaskButtons[i].onClick.AddListener(() => CompleteTaskAt(position));
            }
        }

        /// <summary>Opens the daily tasks popup (or keeps the open one) and gives it today's tasks.</summary>
        private void OpenPopup()
        {
            DailyTasksPopup popup = _popupLauncher.Open(dailyTasksPopupPrefab);
            if (popup == null) return;
            popup.Setup(_service);
        }

        private void ResetDailyTasks() => _service.Reset();

        /// <summary>Marks today's task at this place in the list as done; does nothing if today has fewer tasks.</summary>
        private void CompleteTaskAt(int position)
        {
            if (position >= _service.Tasks.Count) return;
            _service.CompleteTask(_service.Tasks[position]);
        }
    }
}
