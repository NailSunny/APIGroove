namespace APIGroove.Model
{
    /// <summary>Интервалы аренды по слотам студии (8:30, 9:40, …, 20:10).</summary>
    public static class HallRentalSlotHelper
    {
        public const int PricePerHour = 600;

        public static int GetSlotIndex(TimeOnly startTime)
        {
            for (var i = 0; i < ScheduleSlotConstants.SlotStartTimes.Length; i++)
            {
                if (ScheduleSlotConstants.SlotStartTimes[i] == startTime)
                    return i;
            }
            return -1;
        }

        public static TimeOnly? GetSlotStart(int index)
        {
            if (index < 0 || index >= ScheduleSlotConstants.SlotStartTimes.Length)
                return null;
            return ScheduleSlotConstants.SlotStartTimes[index];
        }

        /// <summary>Интервалы занятости: по одному на каждый выбранный слот (60 мин).</summary>
        public static List<(DateTime Start, DateTime End)> GetSlotIntervals(
            DateTime date,
            TimeOnly startTime,
            int durationHours)
        {
            var startIndex = GetSlotIndex(startTime);
            if (startIndex < 0)
                throw new ArgumentException("Недопустимое время начала аренды.");

            if (durationHours < 1 || startIndex + durationHours > ScheduleSlotConstants.SlotStartTimes.Length)
                throw new ArgumentException("Недопустимая длительность аренды.");

            var intervals = new List<(DateTime Start, DateTime End)>();
            for (var i = 0; i < durationHours; i++)
            {
                var slotStart = ScheduleSlotConstants.CombineDateAndTime(
                    date,
                    ScheduleSlotConstants.SlotStartTimes[startIndex + i]);
                intervals.Add((slotStart, ScheduleSlotConstants.SlotEnd(slotStart)));
            }
            return intervals;
        }

        public static IEnumerable<(DateTime Start, DateTime End)> GetRentalIntervals(ArendaHall rental)
        {
            if (rental.Duration_hours > 0)
            {
                var startTime = TimeOnly.FromDateTime(rental.Date_start);
                foreach (var interval in GetSlotIntervals(
                             rental.Date_start.Date,
                             startTime,
                             rental.Duration_hours))
                {
                    yield return interval;
                }
                yield break;
            }

            yield return (rental.Date_start, rental.Date_end);
        }

        public static bool RangesOverlap(DateTime s1, DateTime e1, DateTime s2, DateTime e2) =>
            s1 < e2 && e1 > s2;

        public static bool IsDateAllowedForClient(DateTime date, DateTime today)
        {
            if (date.Date < today.Date)
                return false;

            var mondayThis = ScheduleSlotConstants.WeekMonday(today);
            var lastAllowed = mondayThis.AddDays(13);
            return date.Date >= mondayThis && date.Date <= lastAllowed;
        }

        /// <summary>Слот уже начался или закончился.</summary>
        public static bool IsSlotInPast(DateTime date, TimeOnly slotStart, DateTime now) =>
            ScheduleSlotConstants.CombineDateAndTime(date, slotStart) <= now;
    }
}
