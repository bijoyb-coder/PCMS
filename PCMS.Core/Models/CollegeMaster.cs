using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public  class CollegeMaster
    {
        public int Branch_Master_nId { get; set; }
        public string Branch_Master_sShortName { get; set; }

        public int CollegeID { get; set; }
        public int SubjectId { get; set; }
    }
}
