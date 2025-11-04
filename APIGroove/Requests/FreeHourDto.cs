namespace APIGroove.Requests
{
    public class FreeHourDto
    {
        public int Hour { get; set; }
        public string Label => $"{Hour}:00";
    }
}
