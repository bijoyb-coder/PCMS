using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class SubjectrRelationSaveRequest
    {
        public List<long> SubjectIds { get; set; }
        public int CourseId { get; set; }
        public int StreamId { get; set; }
        public int SemesterId { get; set; }
        public string CollegeIDs { get; set; }
        public int SetNo { get; set; }
        public int BatchYear { get; set; }
    }
}
