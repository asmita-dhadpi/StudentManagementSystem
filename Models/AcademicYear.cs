using SchoolManagementSystem.Models.Common;

namespace SchoolManagementSystem.Models
{
    public class AcademicYear : BaseEntity
    {
        public string YearName { get; set; } // e.g. 2024-2025
        public bool IsCurrent { get; set; }
    }
}
