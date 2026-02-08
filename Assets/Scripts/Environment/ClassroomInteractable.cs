using CampusValley.NPC;
using CampusValley.UI;
using UnityEngine;

namespace CampusValley.Environment
{
    public class ClassroomInteractable : MonoBehaviour
    {
        [SerializeField] private DialogueBubble dialogueBubble;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var npc = other.GetComponent<NpcStudent>();
            if (npc == null)
            {
                return;
            }

            if (dialogueBubble != null)
            {
                dialogueBubble.Show(npc.GetDialogueLine(), npc.transform.position);
            }
        }
    }
}
