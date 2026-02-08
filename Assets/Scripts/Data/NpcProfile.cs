using UnityEngine;

namespace CampusValley.Data
{
    [CreateAssetMenu(menuName = "Campus Valley/NPC Profile", fileName = "NpcProfile")]
    public class NpcProfile : ScriptableObject
    {
        public string displayName;
        [TextArea] public string personality;
        [TextArea] public string[] dialogueLines;
    }
}
