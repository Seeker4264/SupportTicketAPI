namespace SupportTicketAPI.Models.Ticket
{
    public class Ticket
    {
        public int id { get; set; }
        public string username { get; set; }
        public string description { get; set; }
        public string type { get; set; }

        public Ticket(int id, string username, string description, string type)
        {
            this.id = id;
            this.username = username;
            this.description = description;
            this.type = type;
        }
    }
}
