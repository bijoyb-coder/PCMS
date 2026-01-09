using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{


    public class SubjectCO
    {
        public int CO_ID { get; set; }
        public string? CO_Description { get; set; }
    }

    public class SubjectModule
    {
        public int Module_ID { get; set; }
        public string? Module_Description { get; set; }
    }

    public class SubjectMaster
    {
        public string CourseID { get; set; }
        public string CourseName { get; set; }
        public string StreamIDs { get; set; }
        public string StreamName { get; set; }
        public int SemesterID { get; set; }
        public string SemesterName { get; set; }
        public int Subject_ID { get; set; }
        public string Regulation_Subject_Code { get; set; }
        public string Subject_Code { get; set; }
        public string Subject_Name { get; set; }
        public string Regulation_Year { get; set; }
        public string IsElective { get; set; }
        public int Core_Elective_ID { get; set; }
        public string Subject_Type_ID { get; set; }
        public string Subject_Type { get; set; }
        public string IsGradial { get; set; }
        public string Full_Marks { get; set; }
        public string min_marks { get; set; }
        public string Pass_Marks { get; set; }
        public string End_Sem_max { get; set; }
        public string End_sem_min { get; set; }
        public string Mid_sem_max { get; set; }
        public string Mid_sem_min { get; set; }
        public string Theory_Internal_max { get; set; }
        public string Theory_Internal_min { get; set; }
        public string Pract_Internal_max { get; set; }
        public string Pract_External_max { get; set; }
        public string Pract_External_min { get; set; }
        public int Total_marks { get; set; }
        public int Total_Credit_Earned { get; set; }
        public int Credit_GPA { get; set; }
        public string TemplateID { get; set; }
        public string Credit_Point { get; set; }
        public string CGPA_Applicable { get; set; }
        public bool IsActive { get; set; }
        public bool IsCommon { get; set; }
        public int NoOfModules { get; set; }
        public string? MODesc { get; set; }
        public int NoOfCO { get; set; }
        public string CODesc { get; set; }
        public string Syllabus { get; set; }
        public string  Module { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CollegeIDs { get; set; }
        public string  college_shortNames { get; set; }
        public bool isMapped { get; set; }
        public List<SubjectCO> COs { get; set; } = new List<SubjectCO>();
        public List<SubjectModule> Modules { get; set; } = new List<SubjectModule>();
        public string  Status { get; set; }

    }

    
}


