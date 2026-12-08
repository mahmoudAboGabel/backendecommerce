namespace CommerceShop.Models.Identity
{
    public class Role
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();    
    }
}
