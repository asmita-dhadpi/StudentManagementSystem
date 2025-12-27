using SchoolManagementSystem.Models.Common;

namespace SchoolManagementSystem.Models
{
    public class Section: BaseEntity
    {
        public string Name { get; set; } // A, B, C

        public int StandardId { get; set; }
        public Standard Standard { get; set; }
    }
}
