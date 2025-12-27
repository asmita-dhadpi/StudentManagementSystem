using SchoolManagementSystem.Models.Common;

namespace SchoolManagementSystem.Models
{
    public class Branch: BaseEntity
    {
        public string BranchName { get; set; }

        // FK
        public int SchoolId { get; set; }
        public School School { get; set; }
    }
}
