using System.Collections.Generic;
namespace TmsApi.Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public required  string RegistrationNumber { get; set; }
        public required string Name { get; set; }
        public int Age { get; set; }
        public decimal GPA { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

//navigate property for many-to many relationships
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}