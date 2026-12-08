using SnoozeTest.DailyTasks;
using UnityEngine;

namespace SnoozeTest.UI
{
    /// <summary>
    /// The one place things get connected: reads the settings file, starts today's tasks and hands them
    /// to the main screen and the popup.
    /// </summary>
    public class DailyTasksBootstrap : MonoBehaviour
    {
        [Tooltip("The settings file with the task pool and the streak reward.")]
        [SerializeField] private LiveOpsConfig config;

        [SerializeField] private MainScreenView mainScreen;
        [SerializeField] private DailyTasksPopup popup;

        private void Awake()
        {
            if (!AreScreensLinked()) return;
            DailyTasksService service = StartTodaysTasks();
            ConnectScreens(service);
        }

        private bool AreScreensLinked()
        {
            if (mainScreen != null && popup != null) return true;
            Debug.LogError("[DailyTasks] The main screen or the popup is not linked on the bootstrap, so no buttons work.", this);
            return false;
        }

        private DailyTasksService StartTodaysTasks() => new DailyTasksService(config, new System.Random());

        private void ConnectScreens(DailyTasksService service)
        {
            popup.Connect(service);
            mainScreen.Connect(service, popup);
        }
    }
}
