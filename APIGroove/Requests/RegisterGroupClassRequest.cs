namespace APIGroove.Requests
{
    public class RegisterGroupClassRequest
    {
        public int UserId { get; set; }
        public int GroupClassId { get; set; }
        /// <summary>true — списать пробный; false — без пробного; null — без пробного.</summary>
        public bool? UseTrial { get; set; }
    }
}
