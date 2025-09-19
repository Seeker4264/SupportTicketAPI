namespace SupportTicketAPI.Models.User
{
    public class User
    {
        public Guid id { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string role { get; set; } = "User";

        public User(Guid id, string username, string email, string password, string role)
        {
            this.id = id;
            this.username = username;
            this.email = email;
            this.password = password;
            this.role = role;
        }
    }
}
