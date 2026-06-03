namespace APIGroove.Model
{
    public static class TrialAbonementConstants
    {
        public const string Name = "Пробный абонемент";
        /// <summary>Бессрочный срок для неиспользованного пробного абонемента.</summary>
        public static readonly DateTime NoExpiryDate = new(2099, 12, 31);
    }
}
