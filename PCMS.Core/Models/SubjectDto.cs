using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class SubjectDto
    {
        public long Subject_ID { get; set; }
        public string Regulation_Subject_Code { get; set; }
        public string Subject_Code { get; set; }
        public string Subject_Name { get; set; }
        public int Regulation_Year { get; set; }
        public bool IsElective { get; set; }
        public string Subject_Type { get; set; }
        public decimal Full_Marks { get; set; }
        public int Credit_Point { get; set; }
        public string College_ShortNames { get; set; }
        public string ModuleDesc { get; set; }
    }
}
