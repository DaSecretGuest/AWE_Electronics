namespace AWE.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }

        // REQUIRED FOR AuthService
        public string PasswordHash { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
