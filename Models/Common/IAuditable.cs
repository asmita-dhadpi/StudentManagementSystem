namespace SchoolManagementSystem.Models.Common
{
    public interface IAuditable
    {
        string? CreatedByUserId { get; set; }
        DateTime? CreatedOn { get; set; }

        string? ModifiedByUserId { get; set; }
        DateTime? ModifiedOn { get; set; }
    }
}
