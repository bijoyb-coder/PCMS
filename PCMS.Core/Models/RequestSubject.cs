using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class RequestSubject
    {
        public string CourseID { get; set; }
        public string StreamIDs { get; set; }   // 🔑 CSV string instead of int
        public string CollegeIDs { get; set; }  // 🔑 CSV string instead of int
        public int CollegeID { get; set; }
        public int SemesterID { get; set; }
        public int Regulation_Year { get; set; }
        public string Regulation_Subject_Code { get; set; }
        public string Subject_Code { get; set; }
        public string Subject_Name { get; set; }
        public int Subject_Type_ID { get; set; }
        public int? TemplateID { get; set; }
        public decimal Credit_Point { get; set; }
        public int? NoOfModules { get; set; }
        public int? NoOfCO { get; set; }
        public string? CODesc { get; set; }
        public string? MODesc { get; set; }
        public int? Full_Marks { get; set; }
        public int? Pass_Marks { get; set; }
        public int? End_Sem_max { get; set; }
        public int? End_sem_min { get; set; }
        public int? Theory_Internal_max { get; set; }
        public int? Pract_External_max { get; set; }
        public int? Pract_External_min { get; set; }
        public int? Pract_Internal_max { get; set; }
        public int? Total_marks { get; set; }
        public int? Total_Credit_Earned { get; set; }
        public int? Credit_GPA { get; set; }
        public IFormFile? Syllabus { get; set; }
        public string? SyllabusPath { get; set; }
        public int CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public int Subject_ID { get; set; }
        public bool IsElective { get; set; }
        public bool IsGradial { get; set; }
        public bool coreElective { get; set; }
    }

}

