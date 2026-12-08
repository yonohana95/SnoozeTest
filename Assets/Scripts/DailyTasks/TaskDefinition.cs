using System;
using UnityEngine;

namespace SnoozeTest.DailyTasks
{
    /// <summary>One task the game can offer: what the player must do and what it pays. Filled in the Inspector.</summary>
    [Serializable]
    public class TaskDefinition
    {
        [Tooltip("Unique key for this task. Never shown to the player.")]
        [SerializeField] private string id;

        [Tooltip("What the player sees, e.g. \"Win 3 matches\".")]
        [SerializeField] private string description;

        [Tooltip("What the player gets when they collect this task's reward.")]
        [SerializeField] private Reward reward;

        public string Id => id;
        public string Description => description;
        public Reward Reward => reward;
    }
}
