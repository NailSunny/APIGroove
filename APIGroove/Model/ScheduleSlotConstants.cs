namespace APIGroove.Model
{
    /// <summary>Шаблон времени начала слотов студии (групповые и персональные).</summary>
    public static class ScheduleSlotConstants
    {
        public const int SlotDurationMinutes = 60;
        public const int BreakAfterGroupMinutes = 10;
        public static readonly TimeOnly StudioOpen = new(8, 0);
        public static readonly TimeOnly StudioClose = new(22, 0);

        /// <summary>8:30, 9:40, 10:50, 12:00, 13:10, 14:20, 15:30, 16:40, 17:50, 19:00, 20:10</summary>
        public static readonly TimeOnly[] SlotStartTimes =
        {
            new(8, 30),
            new(9, 40),
            new(10, 50),
            new(12, 0),
            new(13, 10),
            new(14, 20),
            new(15, 30),
            new(16, 40),
            new(17, 50),
            new(19, 0),
            new(20, 10),
        };

        public static DateTime CombineDateAndTime(DateTime date, TimeOnly time) =>
            date.Date.Add(time.ToTimeSpan());

        public static DateTime SlotEnd(DateTime start) =>
            start.AddMinutes(SlotDurationMinutes);

        public static DateTime EarliestPersonalAfterGroup(DateTime groupEnd) =>
            groupEnd.AddMinutes(BreakAfterGroupMinutes);

        /// <summary>Понедельник недели, содержащей дату (ISO: пн — первый день).</summary>
        public static DateTime WeekMonday(DateTime date)
        {
            var dow = (int)date.DayOfWeek;
            var offset = dow == 0 ? 6 : dow - 1;
            return date.Date.AddDays(-offset);
        }

        /// <summary>Неделя заполнения: следующая от текущей (пн следующей недели).</summary>
        public static DateTime NextSchedulingWeekStart(DateTime today)
        {
            var thisMonday = WeekMonday(today);
            return thisMonday.AddDays(7);
        }
    }
}
