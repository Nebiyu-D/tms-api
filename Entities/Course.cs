using System.Collections.Generic;

namespace tms_api.Entities
{
    public class Course
    {
        public int Id  { get;set; }
        public required string Code { get; set; }
        public required string Title { get; set; }
        public int Capacity { get; set; }
public ICollection<Enrollment> GetEnrollments { get; set; } = new List<Enrollment>();
    }
}