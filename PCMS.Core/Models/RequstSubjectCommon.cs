using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;


namespace PCMS.Core.Models
{
    public class RequstSubjectCommon
    {
        public int CourseID { get; set; }
        public int StreamID { get;set; }
        public int SemesterID { get; set; }
        public int Regulation_Year { get; set; }
        public string Regulation_Subject_Code { get; set; }
        public string Subject_Code { get; set; }
        public string Subject_Name { get; set; }
        public int Subject_Type_ID { get; set; }
        public int Core_Elective_ID { get; set; }
        public int TemplateID { get; set; }
        public int Credit_Point { get; set; }
       
        public int NoOfModules { get; set; }
        public int NoOfCO { get; set; }
        public string? CODesc { get; set; }
        public string? MODesc { get; set; }
        public Nullable<int> Full_Marks { get; set; }
        public Nullable<int> Min_Marks { get; set; }
        public Nullable<int> Pass_Marks { get; set; }
        public Nullable<int> End_Sem_max { get; set; }
        public Nullable<int> End_sem_min { get; set; }
        public Nullable<int> Theory_Internal_max { get; set; }
        public Nullable<int> Pract_External_max { get; set; }
        public Nullable<int> Pract_External_min { get; set; }
        public Nullable<int> Pract_Internal_max { get; set; }

        public Nullable<int> Total_marks { get; set; }
        public Nullable<int> Total_Credit_Earned { get; set; }
        public Nullable<int> Credit_GPA { get; set; }
        public IFormFile? Syllabus { get; set; }
        public string? SyllabusPath { get; set; }
        public string? ModuelDesc { get; set; }
        public int CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public int Subject_ID { get; set; }
        public bool IsElective { get; set; }
        public bool IsGradial { get; set; }
        //public string  stream_Colleges { get; set; }



    }
}
