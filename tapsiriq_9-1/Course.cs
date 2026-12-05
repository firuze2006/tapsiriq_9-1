using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tapsiriq_9_1
{
    public class Course
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; }

        public virtual ICollection<Grade> Grades { get; set; }
    }
}
