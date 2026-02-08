using System.Collections.Generic;
using CampusValley.NPC;
using UnityEngine;

namespace CampusValley.Core
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameClock gameClock;
        [SerializeField] private List<NpcStudent> npcStudents = new();

        private void Awake()
        {
            if (gameClock == null)
            {
                gameClock = FindObjectOfType<GameClock>();
            }
        }

        private void OnEnable()
        {
            if (gameClock != null)
            {
                gameClock.TimeChanged += HandleTimeChanged;
            }
        }

        private void OnDisable()
        {
            if (gameClock != null)
            {
                gameClock.TimeChanged -= HandleTimeChanged;
            }
        }

        private void HandleTimeChanged(int hour, int minute)
        {
            foreach (var student in npcStudents)
            {
                student.EvaluateSchedule(hour, minute);
            }
        }
    }
}
