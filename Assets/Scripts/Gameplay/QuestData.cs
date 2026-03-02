using UnityEngine;

namespace RealLifeStory.Gameplay
{
    [CreateAssetMenu(fileName = "QuestData", menuName = "RealLifeStory/Quest")]
    public class QuestData : ScriptableObject
    {
        [Header("Story")]
        public string questId;
        public string title;
        [TextArea(3, 6)] public string description;

        [Header("Goal")]
        public int targetCount = 1;

        [Header("Reward")]
        public int moneyReward = 100;
        public int reputationReward = 5;
    }
}
