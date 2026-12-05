using System.Collections.Generic;

namespace tapsiriq_9_1
{
    public class Student
    {
        public int StudentId { get; set; }

        public string FullName { get; set; }

        public virtual ICollection<Grade> Grades { get; set; }
    }
}
