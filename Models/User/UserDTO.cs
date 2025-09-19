namespace SupportTicketAPI.Models.User
{
    public class UserDTO
    {
        public Guid id { get; set; }
        public string username { get; set; }
        public string email { get; set; }

        public UserDTO(Guid id, string username, string email)
        {
            this.id = id;
            this.username = username;
            this.email = email;
        }
    }
}
