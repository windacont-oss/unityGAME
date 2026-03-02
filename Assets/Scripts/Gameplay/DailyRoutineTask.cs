using UnityEngine;

namespace RealLifeStory.Gameplay
{
    public class DailyRoutineTask : MonoBehaviour
    {
        [SerializeField] private string interactionPrompt = "Press E to interact";
        [SerializeField] private int questProgressValue = 1;
        [SerializeField] private bool disableAfterUse = true;

        private bool isPlayerInside;

        private void Update()
        {
            if (!isPlayerInside)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                PerformTask();
            }
        }

        private void PerformTask()
        {
            var questManager = FindObjectOfType<QuestManager>();
            if (questManager != null)
            {
                questManager.AddProgress(questProgressValue);
            }

            if (disableAfterUse)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                isPlayerInside = true;
                Debug.Log(interactionPrompt);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                isPlayerInside = false;
            }
        }
    }
}
