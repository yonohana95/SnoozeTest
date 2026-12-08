using UnityEngine;

namespace SnoozeTest.DailyTasks
{
    /// <summary>A kind of reward the game can pay, such as Coins or Gems. One settings file per kind.</summary>
    [CreateAssetMenu(fileName = "RewardType", menuName = "SnoozeTest/Reward Type")]
    public class RewardType : ScriptableObject
    {
        [Tooltip("What the player sees after the amount, e.g. \"coins\" in \"50 coins\".")]
        [SerializeField] private string displayName;

        [Tooltip("Optional picture shown next to the amount.")]
        [SerializeField] private Sprite icon;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
    }
}
