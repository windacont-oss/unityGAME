using RealLifeStory.Gameplay;
using TMPro;
using UnityEngine;

namespace RealLifeStory.UI
{
    public class ObjectiveUIController : MonoBehaviour
    {
        [SerializeField] private QuestManager questManager;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text progressText;

        private void OnEnable()
        {
            if (questManager == null)
            {
                questManager = FindObjectOfType<QuestManager>();
            }

            if (questManager == null)
            {
                return;
            }

            questManager.OnQuestProgress += HandleQuestProgress;
            questManager.OnQuestCompleted += HandleQuestCompleted;
        }

        private void OnDisable()
        {
            if (questManager == null)
            {
                return;
            }

            questManager.OnQuestProgress -= HandleQuestProgress;
            questManager.OnQuestCompleted -= HandleQuestCompleted;
        }

        private void HandleQuestProgress(QuestData quest, int progress, int target)
        {
            titleText.text = quest.title;
            descriptionText.text = quest.description;
            progressText.text = $"{progress}/{target}";
        }

        private void HandleQuestCompleted(QuestData quest)
        {
            Debug.Log($"Quest completed: {quest.title}");
        }
    }
}
