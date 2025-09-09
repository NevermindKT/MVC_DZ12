namespace MVC_FUTURE_ME_DZ.Models
{
    public class Message
    {
        public int Id { get; set; }

        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }

        public DateTime ScheduledTime { get; set; }
        public bool IsSent { get; set; }
    }
}
