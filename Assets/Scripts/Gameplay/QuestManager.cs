using System;
using System.Collections.Generic;
using UnityEngine;

namespace RealLifeStory.Gameplay
{
    public class QuestManager : MonoBehaviour
    {
        [SerializeField] private List<QuestData> mainStoryQuests = new();

        public event Action<QuestData, int, int> OnQuestProgress;
        public event Action<QuestData> OnQuestCompleted;

        private int currentQuestIndex;
        private int progress;

        public QuestData CurrentQuest =>
            currentQuestIndex >= 0 && currentQuestIndex < mainStoryQuests.Count
                ? mainStoryQuests[currentQuestIndex]
                : null;

        private void Start()
        {
            currentQuestIndex = 0;
            progress = 0;
            NotifyProgress();
        }

        public void AddProgress(int value = 1)
        {
            if (CurrentQuest == null)
            {
                return;
            }

            progress += value;
            progress = Mathf.Clamp(progress, 0, CurrentQuest.targetCount);
            NotifyProgress();

            if (progress >= CurrentQuest.targetCount)
            {
                CompleteCurrentQuest();
            }
        }

        private void CompleteCurrentQuest()
        {
            var completedQuest = CurrentQuest;
            OnQuestCompleted?.Invoke(completedQuest);

            currentQuestIndex++;
            progress = 0;
            NotifyProgress();
        }

        private void NotifyProgress()
        {
            if (CurrentQuest == null)
            {
                return;
            }

            OnQuestProgress?.Invoke(CurrentQuest, progress, CurrentQuest.targetCount);
        }
    }
}
