using System;
using SnoozeTest.DailyTasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>
    /// The streak bonus card in the popup: the bonus, a bar of how many task rewards are collected,
    /// and "Locked", a Collect button once every task reward is collected, or "Collected" once the bonus is taken.
    /// </summary>
    public class StreakCardView : MonoBehaviour
    {
        [SerializeField] private RewardView rewardView;
        [SerializeField] private Image progressFill;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private GameObject lockedBadge;
        [SerializeField] private Button collectButton;
        [SerializeField] private GameObject collectedBadge;
        [SerializeField] private GameObject readyOutline;
        [SerializeField] private CanvasGroup fade;

        [Tooltip("Bar colour until the bonus is collected.")]
        [SerializeField] private Color fillColour = new Color32(0xF5, 0xB7, 0x31, 0xFF);

        [Tooltip("Bar colour once the bonus is collected.")]
        [SerializeField] private Color collectedFillColour = new Color32(0x4A, 0x52, 0x66, 0xFF);

        [Tooltip("How see-through the card is once the bonus is collected.")]
        [Range(0f, 1f)]
        [SerializeField] private float collectedOpacity = 0.5f;

        /// <summary>Fires when the player taps Collect on the bonus.</summary>
        public event Action CollectStreakRewardClicked;

        private void Awake() => collectButton.onClick.AddListener(OnCollectTapped);

        public void Show(DailyTasksService service)
        {
            rewardView.Show(service.StreakReward);
            ShowProgress(service);
            ShowState(service.StreakState);
        }

        private void ShowProgress(DailyTasksService service)
        {
            int collected = CountCollectedRewards(service);
            int total = service.Tasks.Count;
            progressText.text = $"{collected} of {total} rewards collected";
            FillBar(total == 0 ? 0f : (float)collected / total);
        }

        private static int CountCollectedRewards(DailyTasksService service)
        {
            int collected = 0;
            foreach (DailyTask task in service.Tasks)
                if (task.State == DailyTaskState.RewardCollected)
                    collected++;
            return collected;
        }

        private void FillBar(float share) => progressFill.rectTransform.anchorMax = new Vector2(share, 1f);

        private void ShowState(StreakState state)
        {
            lockedBadge.SetActive(state == StreakState.Locked);
            collectButton.gameObject.SetActive(state == StreakState.RewardAvailable);
            collectedBadge.SetActive(state == StreakState.RewardCollected);
            readyOutline.SetActive(state == StreakState.RewardAvailable);
            progressFill.color = state == StreakState.RewardCollected ? collectedFillColour : fillColour;
            fade.alpha = state == StreakState.RewardCollected ? collectedOpacity : 1f;
        }

        private void OnCollectTapped() => CollectStreakRewardClicked?.Invoke();
    }
}
