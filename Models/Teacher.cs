using SchoolManagementSystem.Models.Common;

namespace SchoolManagementSystem.Models
{
    public class Teacher: BaseEntity
    {
        // FK to Identity User
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        // Organizational mapping
        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        // Teacher-specific info
        public DateTime JoiningDate { get; set; }
        public string EmployeeCode { get; set; }
    }
}
