using System;
using UnityEngine;

namespace CampusValley.Core
{
    public class GameClock : MonoBehaviour
    {
        [Header("Time Settings")]
        [SerializeField] private int startHour = 8;
        [SerializeField] private int startMinute = 0;
        [SerializeField] private float realSecondsPerGameMinute = 1.0f;

        public event Action<int, int> TimeChanged;

        public int Hour { get; private set; }
        public int Minute { get; private set; }

        private float timer;

        private void Awake()
        {
            Hour = startHour;
            Minute = startMinute;
            timer = 0f;
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer < realSecondsPerGameMinute)
            {
                return;
            }

            timer -= realSecondsPerGameMinute;
            AdvanceMinute();
        }

        private void AdvanceMinute()
        {
            Minute++;
            if (Minute >= 60)
            {
                Minute = 0;
                Hour = (Hour + 1) % 24;
            }

            TimeChanged?.Invoke(Hour, Minute);
        }
    }
}
