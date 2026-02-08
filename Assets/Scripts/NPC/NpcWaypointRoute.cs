using UnityEngine;

namespace CampusValley.NPC
{
    public class NpcWaypointRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        private int index;

        public Transform GetNextWaypoint()
        {
            if (waypoints == null || waypoints.Length == 0)
            {
                return null;
            }

            var target = waypoints[index % waypoints.Length];
            index++;
            return target;
        }
    }
}
