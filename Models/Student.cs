using SchoolManagementSystem.Models.Common;

namespace SchoolManagementSystem.Models
{
    public class Student : BaseEntity
    {
        // FK to Identity User
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        // Academic Info
        public int AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; }

        public int StandardId { get; set; }
        public Standard Standard { get; set; }

        public int SectionId { get; set; }
        public Section Section { get; set; }

        // Student-specific info
        public DateTime DateOfBirth { get; set; }
        public string RollNumber { get; set; }
    }
}
