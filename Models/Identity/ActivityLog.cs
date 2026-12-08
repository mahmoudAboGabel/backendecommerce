namespace CommerceShop.Models.Identity
{
    public class ActivityLog
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public string Action { get; set; } = string.Empty;

        public string EntityName { get; set; } = string.Empty;

        public int? EntityId { get; set; }

        public string? Details { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public ApplicationUser User { get; set; } = null!;
    }
}
