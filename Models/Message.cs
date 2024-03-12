using MimeKit;

namespace AuthApp_Api.Models
{
    public class Message
    {
        public List<MailboxAddress> To { get; set; } = new List<MailboxAddress>();
        public string Subject { get; set; }
        public string Content { get; set; }
    }
}
