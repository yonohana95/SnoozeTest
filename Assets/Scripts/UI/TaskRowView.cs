using System;
using SnoozeTest.DailyTasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>
    /// One task in the popup: what to do, what it pays, and where it stands — "In progress",
    /// a Collect button once the task is done, or "Collected" (faded) once its reward is taken.
    /// </summary>
    public class TaskRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private RewardView rewardView;
        [SerializeField] private Image stripe;
        [SerializeField] private GameObject inProgressBadge;
        [SerializeField] private Button collectButton;
        [SerializeField] private GameObject collectedBadge;
        [SerializeField] private CanvasGroup fade;

        [Tooltip("Left stripe colour when the reward is ready to collect.")]
        [SerializeField] private Color readyStripeColour = new Color32(0xF5, 0xB7, 0x31, 0xFF);

        [Tooltip("Left stripe colour otherwise.")]
        [SerializeField] private Color waitingStripeColour = new Color32(0x4A, 0x52, 0x66, 0xFF);

        [Tooltip("How see-through the whole row is once its reward is collected.")]
        [Range(0f, 1f)]
        [SerializeField] private float collectedOpacity = 0.5f;

        private DailyTask _task;

        /// <summary>Fires with this row's task when the player taps Collect.</summary>
        public event Action<DailyTask> CollectRewardClicked;

        private void Awake() => collectButton.onClick.AddListener(OnCollectTapped);

        public void Show(DailyTask task)
        {
            _task = task;
            descriptionText.text = task.Description;
            rewardView.Show(task.Reward);
            ShowState(task.State);
        }

        private void ShowState(DailyTaskState state)
        {
            inProgressBadge.SetActive(state == DailyTaskState.InProgress);
            collectButton.gameObject.SetActive(state == DailyTaskState.Completed);
            collectedBadge.SetActive(state == DailyTaskState.RewardCollected);
            stripe.color = state == DailyTaskState.Completed ? readyStripeColour : waitingStripeColour;
            fade.alpha = state == DailyTaskState.RewardCollected ? collectedOpacity : 1f;
        }

        private void OnCollectTapped() => CollectRewardClicked?.Invoke(_task);
    }
}
