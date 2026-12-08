using SnoozeTest.DailyTasks;
using UnityEngine;

namespace SnoozeTest.UI
{
    /// <summary>
    /// The one place things get connected: reads the settings file, starts today's tasks and hands them
    /// to the main screen, together with the launcher that opens popups.
    /// </summary>
    public class DailyTasksBootstrap : MonoBehaviour
    {
        [Tooltip("The settings file with the task pool and the streak reward.")]
        [SerializeField] private LiveOpsConfig config;

        [SerializeField] private MainScreenView mainScreen;

        [Tooltip("Opens popups on the canvas.")]
        [SerializeField] private PopupLauncher popupLauncher;

        private void Awake()
        {
            if (!AreScreensLinked()) return;
            DailyTasksService service = StartTodaysTasks();
            mainScreen.Connect(service, popupLauncher);
        }

        private bool AreScreensLinked()
        {
            if (mainScreen != null && popupLauncher != null) return true;
            Debug.LogError("[DailyTasks] The main screen or the popup launcher is not linked on the bootstrap, so no buttons work.", this);
            return false;
        }

        private DailyTasksService StartTodaysTasks() => new DailyTasksService(config, new System.Random());
    }
}
