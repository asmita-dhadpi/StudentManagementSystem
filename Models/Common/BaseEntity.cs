namespace SchoolManagementSystem.Models.Common
{
    public abstract class BaseEntity:IAuditable, ISoftDelete
    {
        public int Id { get; set; }

        // Soft Delete
        public bool IsDeleted { get; set; } = false;

        // Audit Fields
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.UtcNow;

        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
