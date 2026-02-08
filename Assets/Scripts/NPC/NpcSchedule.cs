using System;
using UnityEngine;

namespace CampusValley.NPC
{
    [Serializable]
    public class NpcSchedule
    {
        public ScheduleSlot[] slots;

        public ScheduleSlot GetSlotForTime(int hour, int minute)
        {
            var currentMinutes = hour * 60 + minute;
            ScheduleSlot result = null;

            foreach (var slot in slots)
            {
                if (slot == null)
                {
                    continue;
                }

                if (slot.Includes(currentMinutes))
                {
                    result = slot;
                    break;
                }
            }

            return result;
        }
    }

    [Serializable]
    public class ScheduleSlot
    {
        public string label;
        public int startHour;
        public int startMinute;
        public int endHour;
        public int endMinute;
        public Transform target;
        public NpcState state;

        public bool Includes(int totalMinutes)
        {
            var start = startHour * 60 + startMinute;
            var end = endHour * 60 + endMinute;
            return totalMinutes >= start && totalMinutes < end;
        }
    }

    public enum NpcState
    {
        Idle,
        WalkToSeat,
        Study,
        Break
    }
}
