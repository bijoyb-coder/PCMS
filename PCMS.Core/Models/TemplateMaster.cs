using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCMS.Core.Models
{
    public class TemplateMaster
    {
        public int TemplateId { get; set; }
        public string TemplateName { get; set; }
        public decimal MaxMarks { get; set; }
        public decimal MinMarks { get; set; }
        public decimal Theory_Internal_Max_Marks { get; set; }
        public decimal PassMarks { get; set; }
        public decimal Theory_END_SEM_Max_Marks { get; set; }
        public decimal Theory_END_SEM_Min_Marks { get; set; }
    }
    public class TemplateCompleteDetails
    {
        public TemplateMaster TemplateMaster { get; set; }
        public List<TemplatePart> TemplateParts { get; set; }
        //public List<QuestionType> QuestionTypes { get; set; }
        //public List<TemplatePartQuestionTypeAllowed> TemplatePartQuestionMapping { get; set; }
    }
    public class TemplatePart
    {
        public int TemplatePartID { get; set; }
        public string templatePart { get; set; }
        public string TemplateLabel { get; set; }
        public string Questions { get; set; }
        public string MaxQuestions { get; set; }
        public string Marks { get; set; }
        public int PartNumber { get; set; }
        public string QuestionTypeNames { get; set; }
    }
    //public class QuestionType
    //{
    //    public int QuestionTypeId { get; set; }
    //    public string QuestionTypeName { get; set; }
    //}

    //public class TemplatePartQuestionTypeAllowed
    //{
    //    public int TemplatePartId { get; set; }
    //    public string QuestionTypeNames { get; set; } 
    //}

    //public class TemplatePartAllowedSaveModel
    //{
    //    public int TemplatePartId { get; set; }
    //    public List<int> QuestionTypeIds { get; set; }
    //}

}
