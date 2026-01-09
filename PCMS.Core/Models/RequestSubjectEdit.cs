using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class RequestSubjectEdit
    {
        public string CourseID { get; set; }
         public int SemesterID { get; set; }
        public string Subject_Name { get; set; }
        public int Subject_Type_ID { get; set; }
        public int Core_Elective_ID { get; set; }
        public int? TemplateID { get; set; }
        public decimal Credit_Point { get; set; }

        public int NoOfModules { get; set; }
        public int NoOfCO { get; set; }
        public string? CODesc { get; set; }
        public string? MODesc { get; set; }
        public decimal min_marks { get; set; }
        public decimal? Full_Marks { get; set; }
        public decimal? Pass_Marks { get; set; }
        public decimal? End_Sem_max { get; set; }
        public decimal? End_sem_min { get; set; }
        public decimal? Theory_Internal_max { get; set; }
        public decimal? Pract_External_max { get; set; }
        public decimal? Pract_External_min { get; set; }
        public decimal? Pract_Internal_max { get; set; }

      
         public string? ModuelDesc { get; set; }
         //public string CollegeIDs { get; set; }
        public bool IsActive { get; set; }
        public int Subject_ID { get; set; }
        public int updatedBy { get; set; }
        public bool IsElective { get; set; }
        public bool IsGradial { get; set; }
        public string CollegeIDs { get; set; }
        public string StreamIDs { get; set; }
    }
}
