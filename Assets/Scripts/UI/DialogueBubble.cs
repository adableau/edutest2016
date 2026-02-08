using TMPro;
using UnityEngine;

namespace CampusValley.UI
{
    public class DialogueBubble : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float displayTime = 2f;

        private float timer;

        private void Update()
        {
            if (canvasGroup == null || canvasGroup.alpha <= 0f)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                canvasGroup.alpha = 0f;
            }
        }

        public void Show(string message, Vector3 worldPosition)
        {
            if (dialogueText != null)
            {
                dialogueText.text = message;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }

            transform.position = worldPosition + new Vector3(0f, 1f, 0f);
            timer = displayTime;
        }
    }
}
