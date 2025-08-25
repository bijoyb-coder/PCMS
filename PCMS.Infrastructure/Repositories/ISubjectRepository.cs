using DocumentFormat.OpenXml.Drawing;
using PCMS.Core.Models;
using System.Collections.Generic;
using System.Data;

namespace PCMS.Infrastructure.Repositories
{
    public interface ISubjectRepository
    {
        List<SubjectMaster> GetCommonSubjects(string collegeId);
        List<SubjectMaster> GetInvidualSubjects(string collegeId);
        List<CourseMaster> GetAllCourses(string collegeId);
        List<StreamMaster> GetAllStreams(string collegeId,string courseid);
        List<Semester> GetAllSemester(string collegeId);
        List<SubjectType> GetAllSubjectType(string collegeId);
        List<CoreElective> GetAllCoreElectives(string collegeId);

        List<TemplateMaster> GetAllTemplates(string collegeId);
        public List<CollegeMaster> GetCollegesByGroup(string groupName, string collegeId);

        Task<bool> SaveSubjectAsync(RequestSubject subjectDto, string collegeId);
        Task<bool> SaveCommonSubjectAsync(RequstSubjectCommon subjectDto, string collegeId);
        List<SubjectMaster> GetCommonSubjectsByID(int subjectId, string collegeId);
        List<CollegeMaster> GetCollegesBySubjectId(int subjectId, string collegeId);
        List<COModuleMaster> GetCO_Module_Desc(int subjectId, int comodule_type, string collegeId);
        Task<bool> UpdateSubjectAsync(RequestSubjectEdit subjectDto, string collegeId);
        Task<bool> UpdateCommonSubjectAsync(RequestSubjectEdit dto, string collegeId);

        List<string> SetColleges(int courseid, int streamid, int batchyear, int sem_id, string currentCollege);
        List<SubjectMaster> GetSubjectFromExamDb(int courseid, int streamid, int sem_id, int batchyear, string collegeids, string CurrentcollegeId);
        List<SubjectMaster> GetSubjectByCourseStreamSemCollegeSet(int courseid, int streamid, int sem_id, int Aceyear, int setofSubject, string collegeids, string CurrentcollegeId);
        List<SetOfSubjects> GetSetOfSubjects(string CurrentcollegeId);
        void SaveSubjectBatchMapping(List<long> subjectIds, int courseId, int streamId, int semesterId, string CollegeIDs, int currentCollegeID, int setNo,int BatchYear);
       Task<bool> IsQuestionGeneratedAsync(long subjectId, string collegeId);
        List<SubjectMaster> FilterSubjects(int? courseid, int? streamid, int? semesterid, int? batchyear, int? setofSubjects, string? collegeids, string? containwords, string CurrentcollegeId);
        List<BatchYear> GetAllBatchYear(string collegeId);
        public DataTable GetSubjectExcelData(string collegeId,int? courseId, int? semesterId, int? year, int? set, int? streamId);
        List<SubjectMaster> GetAllSubjects(string CurrentcollegeId, string collegeids);
        List<SubjectMaster> GetSubjectsByCourseSemester(string collegeId, int? CourseID, int? SemesterID);


        bool CheckDuplicateCode(string collegeid, string subject_code);
    }
}
