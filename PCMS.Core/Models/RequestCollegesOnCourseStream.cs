using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class RequestCollegesOnCourseStream
    {
      
        public int StreamID { get; set; }
        public int CourseID { get; set; }
        public int BatchYear { get; set; }
    }

    public class ResponseCollegesOnCourseStream
    {
               public string? CollegeID { get; set; }
      
    }
}
