namespace UIInventoryManagement.Models
{
    public class AdminUser
    {
        public int AdminId { get; set; }

        public string UserName { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;
    }
}
