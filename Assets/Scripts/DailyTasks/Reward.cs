using System;
using UnityEngine;

namespace SnoozeTest.DailyTasks
{
    /// <summary>What the player gets: an amount of one reward type, e.g. 50 coins. Filled in the Inspector.</summary>
    [Serializable]
    public struct Reward
    {
        [Tooltip("Which kind of reward, e.g. Coins.")]
        [SerializeField] private RewardType type;

        [Tooltip("How many of it the player gets.")]
        [SerializeField] private int amount;

        public RewardType Type => type;
        public int Amount => amount;
    }
}
