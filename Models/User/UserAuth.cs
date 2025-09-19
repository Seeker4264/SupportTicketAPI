namespace SupportTicketAPI.Models.User
{
    public class UserAuth
    {
        public string username { get; set; }
        public string email { get; set; }
        public string password { get; set; }

        public UserAuth(string username, string email, string password)
        {
            this.username = username;
            this.email = email;
            this.password = password;
        }
    }
}
