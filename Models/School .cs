using SchoolManagementSystem.Models.Common;

namespace SchoolManagementSystem.Models
{
    public class School: BaseEntity
    {
        public string SchoolName { get; set; }
        public string Code { get; set; }

        public ICollection<Branch> Branches { get; set; }
    }
}
