using SnoozeTest.DailyTasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>One reward on screen: its picture and "&lt;amount&gt; &lt;type name&gt;", e.g. "50 coins".</summary>
    public class RewardView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text amountText;

        [Tooltip("Shown when the reward type has no picture of its own.")]
        [SerializeField] private Sprite placeholderIcon;

        public void Show(Reward reward)
        {
            icon.sprite = PictureOf(reward.Type);
            amountText.text = $"{reward.Amount} {NameOf(reward.Type)}";
        }

        private Sprite PictureOf(RewardType type) => type != null && type.Icon != null ? type.Icon : placeholderIcon;

        private static string NameOf(RewardType type) => type != null ? type.DisplayName : string.Empty;
    }
}
