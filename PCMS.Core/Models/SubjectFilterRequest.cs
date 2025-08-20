using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class SubjectFilterRequest
    {
        public int? CourseId { get; set; }
        public int? StreamId { get; set; }
        public int? SemesterId { get; set; }
        public int? BatchYear { get; set; }
        public int? SetOfSubject { get; set; }
        public string? CollegeIds { get; set; }
        public string? ContainWords { get; set; }
        
    }

}
