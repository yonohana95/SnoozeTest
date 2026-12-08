using System;
using UnityEngine;

namespace SnoozeTest.DailyTasks
{
    /// <summary>One task the game can offer: what the player must do and how many coins it pays.</summary>
    [Serializable]
    public class TaskDefinition
    {
        [Tooltip("Unique key for this task. Never shown to the player.")]
        public string id;

        [Tooltip("What the player sees, e.g. \"Win 3 matches\".")]
        public string description;

        [Tooltip("Coins paid when the player collects this task.")]
        public int coinReward;

        public TaskDefinition() { }

        public TaskDefinition(string id, string description, int coinReward)
        {
            this.id = id;
            this.description = description;
            this.coinReward = coinReward;
        }
    }
}
