using CampusValley.Data;
using UnityEngine;

namespace CampusValley.NPC
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class NpcStudent : MonoBehaviour
    {
        [SerializeField] private NpcProfile profile;
        [SerializeField] private NpcSchedule schedule;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private NpcWaypointRoute breakRoute;

        private Rigidbody2D body;
        private ScheduleSlot currentSlot;
        private Vector2 targetPosition;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            targetPosition = body.position;
        }

        private void FixedUpdate()
        {
            var position = body.position;
            if (Vector2.Distance(position, targetPosition) < 0.05f)
            {
                body.velocity = Vector2.zero;
                return;
            }

            var direction = (targetPosition - position).normalized;
            body.velocity = direction * moveSpeed;
        }

        public void EvaluateSchedule(int hour, int minute)
        {
            var slot = schedule.GetSlotForTime(hour, minute);
            if (slot == null || slot == currentSlot)
            {
                return;
            }

            currentSlot = slot;
            ApplySlot(slot);
        }

        private void ApplySlot(ScheduleSlot slot)
        {
            switch (slot.state)
            {
                case NpcState.WalkToSeat:
                case NpcState.Study:
                    if (slot.target != null)
                    {
                        targetPosition = slot.target.position;
                    }
                    break;
                case NpcState.Break:
                    var next = breakRoute != null ? breakRoute.GetNextWaypoint() : null;
                    if (next != null)
                    {
                        targetPosition = next.position;
                    }
                    break;
                default:
                    body.velocity = Vector2.zero;
                    break;
            }
        }

        public string GetDialogueLine()
        {
            if (profile == null || profile.dialogueLines == null || profile.dialogueLines.Length == 0)
            {
                return "今天要认真学习！";
            }

            var index = Random.Range(0, profile.dialogueLines.Length);
            return profile.dialogueLines[index];
        }
    }
}
