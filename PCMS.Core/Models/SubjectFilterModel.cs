using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class SubjectFilterModel
    {
        public int CourseId { get; set; }
        public int StreamId { get; set; }
        public int SemId { get; set; }
        public int Year { get; set; }
        public int SetOfSubject { get; set; }
        public string CollegeIds { get; set; } 
    }
}
