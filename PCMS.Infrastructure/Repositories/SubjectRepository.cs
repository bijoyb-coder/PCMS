using Microsoft.Extensions.Configuration;
using PCMS.Core.Models;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace PCMS.Infrastructure.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly IConnectionResolver _connectionResolver;


        public SubjectRepository(IConnectionResolver connectionResolver)
        {
            _connectionResolver = connectionResolver;
        }

        public List<SubjectMaster> GetCommonSubjects(string collegeId)
        {
            var data = new List<SubjectMaster>();

            // Resolve connection string dynamically based on collegeId
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("Proc_Get_common_Paper_code", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add(new SubjectMaster
                            {
                                Subject_ID = Convert.ToInt32(reader["Subject_ID"]),
                                Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
                                Subject_Code = reader["Subject_Code"].ToString(),
                                Subject_Name = reader["Subject_Name"].ToString(),
                                Regulation_Year = reader["Regulation_Year"].ToString(),
                                IsElective = reader["IsElective"].ToString(),
                                Subject_Type = reader["Subject_Type"].ToString(),
                                IsGradial = reader["IsGradial"].ToString(),
                                Full_Marks = reader["Full_Marks"].ToString(),
                                Pass_Marks = reader["Pass_Marks"].ToString(),
                                End_Sem_max = reader["End_Sem_max"].ToString(),
                                End_sem_min = reader["End_sem_min"].ToString(),
                                Mid_sem_max = reader["Mid_sem_max"].ToString(),
                                Mid_sem_min = reader["Mid_sem_min"].ToString(),
                                Theory_Internal_max = reader["Theory_Internal_max"].ToString(),
                                Pract_External_max = reader["Pract_External_max"].ToString(),
                                Pract_External_min = reader["Pract_External_min"].ToString(),
                                Pract_Internal_max = reader["Pract_Internal_max"].ToString(),
                                TemplateID = reader["TemplateID"].ToString(),
                                Credit_Point = reader["Credit_Point"].ToString(),
                                CGPA_Applicable = reader["CGPA_Applicable"].ToString(),
                                Syllabus = reader["SyllabusFile"].ToString(),
                                CollegeIDs = reader["collegeIDs"].ToString(),
                                college_shortNames = reader["College_ShortNames"].ToString().Trim(),
                                MODesc = reader["ModuleDesc"].ToString()
                            });
                        }
                    }
                }
            }

            return data;
        }

        public List<SubjectMaster> GetInvidualSubjects(string collegeId)
        {
            var data = new List<SubjectMaster>();


            // Resolve connection string dynamically based on collegeId
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))

            using (SqlCommand cmd = new SqlCommand("Proc_Get_College_Paper_code", conn))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new SubjectMaster
                        {
                            Subject_ID = Convert.ToInt32(reader["Subject_ID"].ToString()),
                            Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
                            Subject_Code = reader["Subject_Code"].ToString(),
                            Subject_Name = reader["Subject_Name"].ToString(),
                            Regulation_Year = reader["Regulation_Year"].ToString(),
                            IsElective = reader["IsElective"].ToString(),
                            Subject_Type = reader["Subject_Type"].ToString(),
                            IsGradial = reader["IsGradial"].ToString(),
                            Full_Marks = reader["Full_Marks"].ToString(),
                            Pass_Marks = reader["Pass_Marks"].ToString(),
                            End_Sem_max = reader["End_Sem_max"].ToString(),
                            End_sem_min = reader["End_sem_min"].ToString(),
                            Mid_sem_max = reader["Mid_sem_max"].ToString(),
                            Mid_sem_min = reader["Mid_sem_min"].ToString(),
                            Theory_Internal_max = reader["Theory_Internal_max"].ToString(),
                            Pract_External_max = reader["Pract_External_max"].ToString(),
                            Pract_External_min = reader["Pract_External_min"].ToString(),
                            Pract_Internal_max = reader["Pract_Internal_max"].ToString(),
                            TemplateID = reader["TemplateID"].ToString(),
                            Credit_Point = reader["Credit_Point"].ToString(),
                            CGPA_Applicable = reader["CGPA_Applicable"].ToString(),
                            Syllabus = reader["SyllabusFile"].ToString(),
                            MODesc = reader["ModuleDesc"].ToString()
                        });
                    }
                }
            }
            return data;
        }


        public List<CourseMaster> GetAllCourses(string collegeId)
        {

            var data = new List<CourseMaster>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_AllCourses_New", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_login_college_ID", collegeId);  // Pass parameter
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new CourseMaster
                        {
                            Courseid = Convert.ToInt32(reader["Course_ID"].ToString()),
                            CourseName = reader["Course_Name"].ToString()

                        });
                    }
                }
            }
            return data;
        }

        public List<StreamMaster> GetAllStreams(string collegeId,string courseid)
        {

            var data = new List<StreamMaster>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_AllStreams_New", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_login_college_ID", collegeId);  // Pass parameter
                cmd.Parameters.AddWithValue("@p_Course_ID", courseid);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new StreamMaster
                        {
                            Streamid = Convert.ToInt32(reader["Stream_ID"].ToString()),
                            StreamName = reader["Stream_name"].ToString()

                        });
                    }
                }

            }
            return data;
        }

        public List<StreamMaster> GetAllStreamsByCourse(string collegeId, string courseId)
        {

            var data = new List<StreamMaster>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_AllStreamsByCollegeCourse", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new StreamMaster
                        {
                            Streamid = Convert.ToInt32(reader["StreamCode"].ToString()),
                            StreamName = reader["Stream_Name"].ToString()

                        });
                    }
                }

            }
            return data;
        }

        public List<Semester> GetAllSemester(string collegeId)
        {

            var data = new List<Semester>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_AllSemester", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new Semester
                        {
                            SemesterId = Convert.ToInt32(reader["SemesterID"]),
                            SemesterName = reader["SemesterName"].ToString()

                        });
                    }
                }

            }
            return data;
        }

        public List<SubjectType> GetAllSubjectType(string collegeId)
        {
            var data = new List<SubjectType>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_AllSubjectType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new SubjectType
                        {
                            SubjectTypeId = Convert.ToInt32(reader["Subject_Type_ID"]),
                            SubjectTypeName = reader["Subject_Type_Name"].ToString()

                        });
                    }
                }

            }
            return data;
        }
        public List<CoreElective> GetAllCoreElectives(string collegeId)
        {
            var data = new List<CoreElective>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_AllCoreElective", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new CoreElective
                        {
                            CoreElectiveId = Convert.ToInt32(reader["Core-Elective_ID"]),
                            CoreElectiveName = reader["Core-Elective_Name"].ToString()

                        });
                    }
                }

            }
            return data;
        }
        public List<TemplateMaster> GetAllTemplates(string collegeId)
        {
            var data = new List<TemplateMaster>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_GetAll_Templates", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new TemplateMaster
                        {
                            TemplateId = Convert.ToInt32(reader["TemplateID"]),
                            TemplateName = reader["TemplateName"].ToString()

                        });
                    }
                }

            }
            return data;

        }
        public async Task<bool> SaveSubjectAsync(RequestSubject dto, string collegeId)
        {
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("proc_Save_Subject", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_course_id", dto.CourseID);
                cmd.Parameters.AddWithValue("@p_stream_ids", dto.StreamIDs ?? "");   // 🔑 multi-select streams
                cmd.Parameters.AddWithValue("@p_college_ids", dto.CollegeIDs ?? ""); // 🔑 multi-select colleges
                cmd.Parameters.AddWithValue("@p_semester_id", dto.SemesterID);
                cmd.Parameters.AddWithValue("@p_regulation_year", dto.Regulation_Year);
                cmd.Parameters.AddWithValue("@p_regulation_subject_code", dto.Regulation_Subject_Code);
                cmd.Parameters.AddWithValue("@p_subject_code", dto.Subject_Code);
                cmd.Parameters.AddWithValue("@p_subject_name", dto.Subject_Name);
                cmd.Parameters.AddWithValue("@p_subject_type_id", dto.Subject_Type_ID);
                cmd.Parameters.AddWithValue("@p_core_elective_type", dto.coreElective);
                cmd.Parameters.AddWithValue("@p_is_gradial", dto.IsGradial);
                cmd.Parameters.AddWithValue("@p_template_id", dto.TemplateID);
                cmd.Parameters.AddWithValue("@p_credit_point", dto.Credit_Point);
                cmd.Parameters.AddWithValue("@p_noOfModules", dto.NoOfModules);
                cmd.Parameters.AddWithValue("@p_ModuleDesc", dto.MODesc ?? "");
                cmd.Parameters.AddWithValue("@p_noOfCO", dto.NoOfCO);
                cmd.Parameters.AddWithValue("@p_codesc", dto.CODesc ?? "");
                cmd.Parameters.AddWithValue("@p_full_marks", dto.Full_Marks ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_Pass_marks", dto.Pass_Marks ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_End_Sem_max", dto.End_Sem_max ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_End_sem_min", dto.End_sem_min ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_Th_internal_max", dto.Theory_Internal_max ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_Pr_internal_max", dto.Pract_Internal_max ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_pr_external_max", dto.Pract_External_max ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_pr_extrenal_min", dto.Pract_External_min ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_total_marks", dto.Total_marks ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_credit_earned", dto.Total_Credit_Earned ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_credit_gpa", dto.Credit_GPA ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@p_user_id", dto.CreatedBy);
                cmd.Parameters.AddWithValue("@p_IsActive", dto.IsActive);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
        }


        public async Task<bool> SaveCommonSubjectAsync(RequstSubjectCommon dto, string collegeId)
        {
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("proc_Save_Common_Subject", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_course_id", dto.CourseID);
                    cmd.Parameters.AddWithValue("@p_semester_id", dto.SemesterID);
                    cmd.Parameters.AddWithValue("@p_regulation_year", dto.Regulation_Year);
                    cmd.Parameters.AddWithValue("@p_regulation_subject_code", dto.Regulation_Subject_Code);
                    cmd.Parameters.AddWithValue("@p_subject_code", dto.Subject_Code);
                    cmd.Parameters.AddWithValue("@p_subject_name", dto.Subject_Name);
                    cmd.Parameters.AddWithValue("@p_subject_type_id", dto.Subject_Type_ID);
                    cmd.Parameters.AddWithValue("@p_core_elective_type", dto.IsElective);
                    cmd.Parameters.AddWithValue("@p_is_gradial", dto.IsGradial);
                    cmd.Parameters.AddWithValue("@p_template_id", dto.TemplateID);
                    cmd.Parameters.AddWithValue("@p_credit_point", dto.Credit_Point);
                    cmd.Parameters.AddWithValue("@p_noOfModules", dto.NoOfModules);
                    cmd.Parameters.AddWithValue("@p_ModuleDesc", dto.MODesc);
                    cmd.Parameters.AddWithValue("@p_noOfCO", dto.NoOfCO);
                    cmd.Parameters.AddWithValue("@p_codesc", string.IsNullOrEmpty(dto.CODesc) ? "" : dto.CODesc);
                    cmd.Parameters.AddWithValue("@p_full_marks", dto.Full_Marks ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_min_marks", dto.Min_Marks ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Pass_marks", dto.Pass_Marks ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_End_Sem_max", dto.End_Sem_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_End_sem_min", dto.End_sem_min ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Th_internal_max", dto.Theory_Internal_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Pr_internal_max", dto.Pract_Internal_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_pr_external_max", dto.Pract_External_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_pr_extrenal_min", dto.Pract_External_min ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_user_id", dto.CreatedBy);
                    cmd.Parameters.AddWithValue("@p_IsActive", dto.IsActive);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                    return true;
                }
            }
        }

        public List<CollegeMaster> GetCollegesByGroup(string groupName, string collegeId)
        {
            var colleges = new List<CollegeMaster>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("Proc_Get_Colleges_Groupwise", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_Group_Name", groupName);  // Pass parameter
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        colleges.Add(new CollegeMaster
                        {
                            Branch_Master_nId = Convert.ToInt32(reader["Branch_Master_nId"]),
                            Branch_Master_sShortName = reader["Branch_Master_sShortName"].ToString()
                        });
                    }
                }
            }
            return colleges;
        }

        //public List<SubjectMaster> GetCommonSubjectsByID(int subjectId, string collegeId)
        //{
        //    List<SubjectMaster> subjectList = new List<SubjectMaster>();

        //    var connectionString = _connectionResolver.GetConnectionString(collegeId);

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    using (SqlCommand cmd = new SqlCommand("Proc_Get_Common_Paper_code_By_ID", conn))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@p_subject_id", subjectId);

        //        conn.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();


        //        while (reader.Read())
        //        {


        //            SubjectMaster subject = new SubjectMaster
        //            {
        //                CourseID = reader["Course_ID"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Course_ID"].ToString()),
        //                StreamID = reader["Stream_ID"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Stream_ID"].ToString()),
        //                SemesterID = reader["Semester_ID"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Semester_ID"].ToString()),
        //                Subject_ID = Convert.ToInt32(reader["Subject_ID"].ToString()),
        //                Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
        //                Subject_Code = reader["Subject_Code"].ToString(),
        //                Subject_Name = reader["Subject_Name"].ToString(),
        //                Regulation_Year = reader["Regulation_Year"].ToString().IsNullOrEmpty() ? "" : reader["Regulation_Year"].ToString(),
        //                IsElective = reader["IsElective"].ToString().IsNullOrEmpty() ? "" : reader["IsElective"].ToString(),
        //                Core_Elective_ID = reader["Core_Elective_ID"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Core_Elective_ID"].ToString()),
        //                Subject_Type_ID = reader["Subject_Type_ID"].ToString().IsNullOrEmpty() ? "" : reader["Subject_Type_ID"].ToString(),
        //                IsGradial = reader["IsGradial"].ToString().IsNullOrEmpty() ? "" : reader["IsGradial"].ToString(),
        //                Full_Marks = reader["Full_Marks"].ToString().IsNullOrEmpty() ? "" : reader["Full_Marks"].ToString(),
        //                Pass_Marks = reader["Pass_Marks"].ToString().IsNullOrEmpty() ? "" : reader["Pass_Marks"].ToString(),
        //                End_Sem_max = reader["End_Sem_max"].ToString().IsNullOrEmpty() ? "" : reader["End_Sem_max"].ToString(),
        //                End_sem_min = reader["End_sem_min"].ToString().IsNullOrEmpty() ? "" : reader["End_sem_min"].ToString(),
        //                Mid_sem_max = reader["Mid_sem_max"].ToString().IsNullOrEmpty() ? "" : reader["Mid_sem_max"].ToString(),
        //                Mid_sem_min = reader["Mid_sem_min"].ToString().IsNullOrEmpty() ? "" : reader["Mid_sem_min"].ToString(),
        //                Theory_Internal_max = reader["Theory_Internal_max"].ToString().IsNullOrEmpty() ? "" : reader["Theory_Internal_max"].ToString(),
        //                Pract_External_max = reader["Pract_External_max"].ToString().IsNullOrEmpty() ? "" : reader["Pract_External_max"].ToString(),
        //                Pract_External_min = reader["Pract_External_min"].ToString().IsNullOrEmpty() ? "" : reader["Pract_External_min"].ToString(),
        //                Pract_Internal_max = reader["Pract_Internal_max"].ToString().IsNullOrEmpty() ? "" : reader["Pract_Internal_max"].ToString(),
        //                TemplateID = reader["TemplateID"].ToString().IsNullOrEmpty() ? "" : reader["TemplateID"].ToString(),
        //                Credit_Point = reader["Credit_Point"].ToString().IsNullOrEmpty() ? "" : reader["Credit_Point"].ToString(),
        //                CGPA_Applicable = reader["CGPA_Applicable"].ToString().IsNullOrEmpty() ? "" : reader["CGPA_Applicable"].ToString(),
        //                NoOfCO = reader["NoOfCOs"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["NoOfCOs"].ToString()),
        //                NoOfModules = reader["NoOfModules"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["NoOfModules"].ToString()),
        //                IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"])


        //            };

        //            subjectList.Add(subject);
        //        }

        //        reader.Close();
        //    }

        //    return subjectList;
        //}


        public List<SubjectMaster> GetCommonSubjectsByID(int subjectId, string collegeId)
        {
            List<SubjectMaster> subjectList = new List<SubjectMaster>();

            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_Common_Paper_code_By_ID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_subject_id", subjectId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // === First resultset: subject master ===
                    SubjectMaster subject = null;
                    if (reader.Read())
                    {
                        subject = new SubjectMaster
                        {
                            CourseID = reader["Course_ID"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Course_ID"]),
                            StreamIDs = reader["Stream_IDs"].ToString(),
                            SemesterID = reader["Semester_ID"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Semester_ID"]),
                            Subject_ID = Convert.ToInt32(reader["Subject_ID"]),
                            Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
                            Subject_Code = reader["Subject_Code"].ToString(),
                            Subject_Name = reader["Subject_Name"].ToString(),
                            Regulation_Year = reader["Regulation_Year"].ToString(),
                            IsElective = reader["IsElective"].ToString(),
                            Core_Elective_ID = reader["Core_Elective_ID"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Core_Elective_ID"]),
                            Subject_Type_ID = reader["Subject_Type_ID"].ToString(),
                            IsGradial = reader["IsGradial"].ToString(),
                            min_marks= reader["min_marks"].ToString(),
                            Full_Marks = reader["Full_Marks"].ToString(),
                            Pass_Marks = reader["Pass_Marks"].ToString(),
                            End_Sem_max = reader["End_Sem_max"].ToString(),
                            End_sem_min = reader["End_sem_min"].ToString(),
                            Mid_sem_max = reader["Mid_sem_max"].ToString(),
                            Mid_sem_min = reader["Mid_sem_min"].ToString(),
                            Theory_Internal_max = reader["Theory_Internal_max"].ToString(),
                            Pract_External_max = reader["Pract_External_max"].ToString(),
                            Pract_External_min = reader["Pract_External_min"].ToString(),
                            Pract_Internal_max = reader["Pract_Internal_max"].ToString(),
                            TemplateID = reader["TemplateID"].ToString(),
                            Credit_Point = reader["Credit_Point"].ToString(),
                            CGPA_Applicable = reader["CGPA_Applicable"].ToString(),
                            NoOfCO = reader["NoOfCos"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["NoOfCos"]),
                            NoOfModules = reader["NoOfModules"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["NoOfModules"]),
                            IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]),
                            CollegeIDs= reader["collegeIDs"].ToString(),
                        };
                    }

                    // === Second resultset: CO mappings ===
                    if (reader.NextResult() && subject != null)
                    {
                        while (reader.Read())
                        {
                            subject.COs.Add(new SubjectCO
                            {
                                CO_ID = Convert.ToInt32(reader["CO_ID"]),
                                CO_Description = reader["CO_Description"] == DBNull.Value ? "" : reader["CO_Description"].ToString()
                            });
                        }
                    }

                    // === Third resultset: Module mappings ===
                    if (reader.NextResult() && subject != null)
                    {
                        while (reader.Read())
                        {
                            subject.Modules.Add(new SubjectModule
                            {
                                Module_ID = Convert.ToInt32(reader["Module_ID"]),
                                Module_Description = reader["Module_Description"] == DBNull.Value ? "" : reader["Module_Description"].ToString()
                            });
                        }
                    }

                    if (subject != null)
                        subjectList.Add(subject);
                }
            }

            return subjectList;
        }


        public List<CollegeMaster> GetCollegesBySubjectId(int subjectId, string collegeId)
        {
            var data = new List<CollegeMaster>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Proc_Get_Colleges_By_Subject_ID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_subject_id", subjectId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new CollegeMaster
                        {
                            CollegeID = Convert.ToInt32(reader["College_ID"].ToString()),


                        });
                    }
                }
            }
            return data;
        }

        public List<COModuleMaster> GetCO_Module_Desc(int subjectId, int comoduletype, string collegeId)
        {
            var data = new List<COModuleMaster>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("proc_GetCOModuleDescription_by_Subject", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_subject_id", subjectId);
                cmd.Parameters.AddWithValue("@co_module", comoduletype);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows == false)
                    {
                        return data; // Return empty list if no rows found
                    }
                    while (reader.Read())
                    {
                        var check1 = reader["COModuleID"].ToString();
                        var check2 = reader["COModuleDesc"].ToString();
                        if (check1 == "")
                        {
                            return data; // Return empty list if no rows found
                        }
                        data.Add(new COModuleMaster
                        {
                            CO_Module_ID = Convert.ToInt32(reader["COModuleID"].ToString()),
                            CO_Module_Desc = reader["COModuleDesc"].ToString(),


                        });
                    }
                }
            }
            return data;
        }

        public async Task<bool> UpdateCommonSubjectAsync(RequestSubjectEdit dto, string collegeId)
        {
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("proc_Update_Common_Subject", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_subject_ID", dto.Subject_ID);
                    cmd.Parameters.AddWithValue("@p_subject_name", dto.Subject_Name);
                    cmd.Parameters.AddWithValue("@p_subject_type_id", dto.Subject_Type_ID);
                    cmd.Parameters.AddWithValue("@p_core_elective_type", dto.IsElective);
                    cmd.Parameters.AddWithValue("@p_is_gradial", dto.IsGradial);
                    cmd.Parameters.AddWithValue("@p_template_id", dto.TemplateID);
                    cmd.Parameters.AddWithValue("@p_credit_point", dto.Credit_Point);
                           
                    cmd.Parameters.AddWithValue("@p_noOfModules", dto.NoOfModules);
                    cmd.Parameters.AddWithValue("@p_ModuleDesc", dto.MODesc);
                    cmd.Parameters.AddWithValue("@p_noOfCO", dto.NoOfCO);

                    cmd.Parameters.AddWithValue("@p_codesc", string.IsNullOrEmpty(dto.CODesc) ? "" : dto.CODesc);
                    cmd.Parameters.AddWithValue("@p_min_marks", dto.min_marks == default(decimal) ? (object)DBNull.Value : dto.min_marks);
                    cmd.Parameters.AddWithValue("@p_full_marks", dto.Full_Marks ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Pass_marks", dto.Pass_Marks ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_End_Sem_max", dto.End_Sem_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_End_sem_min", dto.End_sem_min ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Th_internal_max", dto.Theory_Internal_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Pr_internal_max", dto.Pract_Internal_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_pr_external_max", dto.Pract_External_max ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_pr_extrenal_min", dto.Pract_External_min ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Stream_IDs", dto.StreamIDs);
                    cmd.Parameters.AddWithValue("@p_College_IDs", dto.CollegeIDs);
                    cmd.Parameters.AddWithValue("@p_user_id", dto.updatedBy);
                    cmd.Parameters.AddWithValue("@p_IsActive", dto.IsActive);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                    return true;
                }
            }
        }

       

        public List<string> SetColleges(int courseid, int streamid, int batchyear,int sem_id, string currentCollege)
        {
            var result = new List<string>();
            var connectionString = _connectionResolver.GetConnectionString(currentCollege);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("proc_GetCollegesByCourseSemesterStream", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_course_id", courseid);
                cmd.Parameters.AddWithValue("@p_stream_id", streamid);
                cmd.Parameters.AddWithValue("@p_semester_id", sem_id);
                cmd.Parameters.AddWithValue("@p_year", batchyear);
                cmd.Parameters.AddWithValue("@p_login_college_id", currentCollege);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var ids = reader["CollegeIDs"].ToString();
                        if (!string.IsNullOrEmpty(ids))
                            result = ids.Split(',').ToList(); // split string into list
                    }
                }
            }
            return result;
        }


        public List<SubjectMaster> GetSubjectFromExamDb(int courseid, int streamid, int sem_id, int batchyear, string collegeids, string CurrentcollegeId)
        {
            var data = new List<SubjectMaster>();

            // Resolve connection string dynamically based on collegeId
            var connectionString = _connectionResolver.GetConnectionString(CurrentcollegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("proc_GetSubjectsFrom_Diff_Db", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_courseid", courseid);
                    cmd.Parameters.AddWithValue("@p_streamid", streamid);
                    cmd.Parameters.AddWithValue("@p_sem_id", sem_id);
                    cmd.Parameters.AddWithValue("@p_year", batchyear);
                    cmd.Parameters.AddWithValue("@p_collegeids", collegeids);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add(new SubjectMaster
                            {

                                Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
                                Subject_Name = reader["Subject_Name"].ToString()

                            });
                        }
                    }
                }
            }

            return data;
        }

        public List<SubjectMaster> GetSubjectByCourseStreamSemCollegeSet(int courseid, int streamid, int sem_id, int Aceyear, int setofSubject, string collegeids, string CurrentcollegeId)
        {
            var data = new List<SubjectMaster>();


            // Resolve connection string dynamically based on collegeId
            var connectionString = _connectionResolver.GetConnectionString(CurrentcollegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))

            using (SqlCommand cmd = new SqlCommand("Proc_Get_Papercode_byCouseStream_Sem_College_SetOfSubject", conn))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_courseid", courseid);
                cmd.Parameters.AddWithValue("@p_streamid", streamid);
                cmd.Parameters.AddWithValue("@p_sem_id", sem_id);
                cmd.Parameters.AddWithValue("@p_year", Aceyear);
                cmd.Parameters.AddWithValue("@p_setOfSubject", setofSubject);
                cmd.Parameters.AddWithValue("@p_collegeids", collegeids);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new SubjectMaster
                        {
                            Subject_ID = Convert.ToInt32(reader["Subject_ID"].ToString()),
                            Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
                            Subject_Code = reader["Subject_Code"].ToString(),
                            Subject_Name = reader["Subject_Name"].ToString(),
                            Regulation_Year = reader["Regulation_Year"].ToString(),
                            IsElective = reader["IsElective"].ToString(),
                            Subject_Type = reader["Subject_Type"].ToString(),
                            IsGradial = reader["IsGradial"].ToString(),
                            Full_Marks = reader["Full_Marks"].ToString(),
                            Pass_Marks = reader["Pass_Marks"].ToString(),
                            End_Sem_max = reader["End_Sem_max"].ToString(),
                            End_sem_min = reader["End_sem_min"].ToString(),
                            Mid_sem_max = reader["Mid_sem_max"].ToString(),
                            Mid_sem_min = reader["Mid_sem_min"].ToString(),
                            Theory_Internal_max = reader["Theory_Internal_max"].ToString(),
                            Pract_External_max = reader["Pract_External_max"].ToString(),
                            Pract_External_min = reader["Pract_External_min"].ToString(),
                            Pract_Internal_max = reader["Pract_Internal_max"].ToString(),
                            TemplateID = reader["TemplateID"].ToString(),
                            Credit_Point = reader["Credit_Point"].ToString(),
                            CGPA_Applicable = reader["CGPA_Applicable"].ToString(),
                            Syllabus = reader["SyllabusFile"].ToString(),
                            MODesc = reader["ModuleDesc"].ToString(),
                            isMapped = Convert.ToBoolean(reader["IsMapped"].ToString())
                        });
                    }

                }
            }
            return data;
        }

        public List<SetOfSubjects> GetSetOfSubjects(string CurrentcollegeId)
        {
            var data = new List<SetOfSubjects>();

            // Resolve connection string dynamically based on collegeId
            var connectionString = _connectionResolver.GetConnectionString(CurrentcollegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("proc_Get_SetOfSubjects", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add(new SetOfSubjects
                            {

                                SetNo = Convert.ToInt16(reader["SetNo"].ToString()),
                                SetName = reader["SetName"].ToString()

                            });
                        }
                    }
                }
            }

            return data;
        }

        public void SaveSubjectBatchMapping(List<long> subjectIds, int courseId, int streamId, int semesterId, string CollegeIDs, int currentCollegeID, int setNo, int BatchYear)
        {
            if (subjectIds == null || !subjectIds.Any()) return;

            var subjectIdCsv = string.Join(",", subjectIds);

            using (SqlConnection conn = new SqlConnection(_connectionResolver.GetConnectionString(currentCollegeID.ToString())))
            using (SqlCommand cmd = new SqlCommand("Proc_Save_Subject_Batch_Mapping", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SubjectIDs", subjectIdCsv);
                cmd.Parameters.AddWithValue("@Course_ID", courseId);
                cmd.Parameters.AddWithValue("@Stream_ID", streamId);
                cmd.Parameters.AddWithValue("@Semester_ID", semesterId);
                cmd.Parameters.AddWithValue("@College_IDs", CollegeIDs);
                cmd.Parameters.AddWithValue("@SetNo", setNo);
                cmd.Parameters.AddWithValue("@BatchYear", BatchYear);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public async Task<bool> IsQuestionGeneratedAsync(long subjectId, string collegeId)
        {
            var connectionString = _connectionResolver.GetConnectionString(collegeId);
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("proc_Check_Question_generated", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_subject_id", subjectId);

                // Use output param instead of RETURN
                SqlParameter outputParam = new SqlParameter("@isDone", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Convert.ToBoolean(outputParam.Value);
            }
        }

        //public List<SubjectMaster> FilterSubjects(int? courseid, int? streamid, int? semesterid, int? batchyear, int? setofSubjects, string? collegeids, string? containwords, string CurrentcollegeId)
        //{
        //    var data = new List<SubjectMaster>();

        //    // Resolve connection string dynamically based on collegeId
        //    var connectionString = _connectionResolver.GetConnectionString(CurrentcollegeId);

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {

        //        using (SqlCommand cmd = new SqlCommand("Proc_Filter_Papercode_byCouseStream_Sem_College_SetOfSubject", conn))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Add("@p_courseid", SqlDbType.Int).Value = (object)courseid ?? DBNull.Value;
        //            cmd.Parameters.Add("@p_streamid", SqlDbType.Int).Value = (object)streamid ?? DBNull.Value;
        //            cmd.Parameters.Add("@p_sem_id", SqlDbType.Int).Value = (object)semesterid ?? DBNull.Value;
        //            cmd.Parameters.Add("@p_year", SqlDbType.Int).Value = (object)batchyear ?? DBNull.Value;
        //            cmd.Parameters.Add("@p_setOfSubject", SqlDbType.Int).Value = (object)setofSubjects ?? DBNull.Value;
        //            cmd.Parameters.Add("@p_collegeids", SqlDbType.VarChar, 100).Value = string.IsNullOrEmpty(collegeids) ? (object)DBNull.Value : collegeids;
        //            cmd.Parameters.Add("@p_containWords", SqlDbType.VarChar, -1).Value = string.IsNullOrEmpty(containwords) ? (object)DBNull.Value : containwords;
        //            conn.Open();


        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {

        //                while (reader.Read())
        //                {
        //                    data.Add(new SubjectMaster
        //                    {

        //                        CourseID = reader["Courseid"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Courseid"]),
        //                        StreamID = reader["Streamid"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Streamid"]),
        //                        SemesterID = reader["Sem_id"].ToString().IsNullOrEmpty() ? 0 : Convert.ToInt32(reader["Sem_id"]),
        //                        Subject_ID = Convert.ToInt32(reader["Subject_ID"]),
        //                        Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
        //                        Subject_Code = reader["Subject_Code"].ToString(),
        //                        Subject_Name = reader["Subject_Name"].ToString(),
        //                        Regulation_Year = reader["Regulation_Year"]?.ToString(),
        //                        IsElective = reader["IsElective"]?.ToString(),
        //                        Subject_Type_ID = reader["Subject_Type_ID"]?.ToString(),
        //                        IsGradial = reader["IsGradial"]?.ToString(),
        //                        Full_Marks = reader["Full_Marks"]?.ToString(),
        //                        Pass_Marks = reader["Pass_Marks"]?.ToString(),
        //                        End_Sem_max = reader["End_Sem_max"]?.ToString(),
        //                        End_sem_min = reader["End_sem_min"]?.ToString(),
        //                        Mid_sem_max = reader["Mid_sem_max"]?.ToString(),
        //                        Mid_sem_min = reader["Mid_sem_min"]?.ToString(),
        //                        Theory_Internal_max = reader["Theory_Internal_max"]?.ToString(),
        //                        Pract_External_max = reader["Pract_External_max"]?.ToString(),
        //                        Pract_External_min = reader["Pract_External_min"]?.ToString(),
        //                        Pract_Internal_max = reader["Pract_Internal_max"]?.ToString(),
        //                        TemplateID = reader["TemplateID"]?.ToString(),
        //                        Credit_Point = reader["Credit_Point"]?.ToString(),
        //                        CGPA_Applicable = reader["CGPA_Applicable"]?.ToString(),
        //                        isMapped = reader["IsMapped"] != DBNull.Value && Convert.ToBoolean(reader["IsMapped"])

        //                    });
        //                }
        //            }
        //        }
        //    }

        //    return data;
        //}

        public List<BatchYear> GetAllBatchYear(string collegeId)
        {
            var data = new List<BatchYear>();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("proc_GetAll_Batchyear", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new BatchYear
                        {
                            batchYear = Convert.ToInt32(reader["Batch_year"]),

                        });
                    }
                }
            }
            return data;
        }

        public DataTable GetSubjectExcelData(string collegeId,int? courseId, int? semesterId, int? year, int? set, int? streamId)
        {
            var dt = new DataTable();
            var connectionString = _connectionResolver.GetConnectionString(collegeId);
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("proc_Get_Excel_data", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CourseID", (object?)courseId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SemesterID", (object?)semesterId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Year", (object?)year ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Set", (object?)set ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StreamID", (object?)streamId ?? DBNull.Value);

               
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public List<SubjectMaster> GetAllSubjects(string CurrentcollegeId,string collegeids)
        {
            var data = new List<SubjectMaster>();


            // Resolve connection string dynamically based on collegeId
            var connectionString = _connectionResolver.GetConnectionString(CurrentcollegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))

            using (SqlCommand cmd = new SqlCommand("Proc_Get_All_Papercode", conn))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                 cmd.Parameters.AddWithValue("@p_collegeids", collegeids);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new SubjectMaster
                        {
                            Subject_ID = Convert.ToInt32(reader["Subject_ID"].ToString()),
                            CourseName = reader["Course"].ToString(),
                            SemesterName= reader["Semester"].ToString(),
                            Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
                            Subject_Code = reader["Subject_Code"].ToString(),
                            Subject_Name = reader["Subject_Name"].ToString(),
                            Regulation_Year = reader["Regulation_Year"].ToString(),
                            IsElective = reader["IsElective"].ToString(),
                            Subject_Type = reader["Subject_Type"].ToString(),
                            IsGradial = reader["IsGradial"].ToString(),
                            Full_Marks = reader["Full_Marks"].ToString(),
                            Pass_Marks = reader["Pass_Marks"].ToString(),
                            End_Sem_max = reader["End_Sem_max"].ToString(),
                            End_sem_min = reader["End_sem_min"].ToString(),
                            Mid_sem_max = reader["Mid_sem_max"].ToString(),
                            Mid_sem_min = reader["Mid_sem_min"].ToString(),
                            Theory_Internal_max = reader["Theory_Internal_max"].ToString(),
                            Pract_External_max = reader["Pract_External_max"].ToString(),
                            Pract_External_min = reader["Pract_External_min"].ToString(),
                            Pract_Internal_max = reader["Pract_Internal_max"].ToString(),
                            TemplateID = reader["TemplateID"].ToString(),
                            Credit_Point = reader["Credit_Point"].ToString(),
                            CGPA_Applicable = reader["CGPA_Applicable"].ToString(),
                            Syllabus = reader["SyllabusFile"].ToString(),
                            MODesc = reader["ModuleDesc"].ToString(),
                            isMapped = Convert.ToBoolean(reader["IsMapped"].ToString())
                        });
                    }

                }
            }
            return data;
        }

        public List<SubjectMaster> GetSubjectsByCourseSemester(string collegeId,int? CourseID,int? SemesterID)
        {
            var data = new List<SubjectMaster>();

            // Resolve connection string dynamically based on collegeId
            var connectionString = _connectionResolver.GetConnectionString(collegeId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("Proc_Get_Paper_codesByCourseStream", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_course_ID", (object?)CourseID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_Semester_ID", (object?)SemesterID ?? DBNull.Value);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add(new SubjectMaster
                            {
                                Subject_ID = Convert.ToInt32(reader["Subject_ID"]),
                                CourseName = reader["Course"].ToString(),
                                SemesterName = reader["Semester"].ToString(),
                                Regulation_Subject_Code = reader["Regulation_Subject_Code"].ToString(),
                                Subject_Code = reader["Subject_Code"].ToString(),
                                Subject_Name = reader["Subject_Name"].ToString(),
                                Regulation_Year = reader["Regulation_Year"].ToString(),
                                IsElective = reader["IsElective"].ToString(),
                                Subject_Type = reader["Subject_Type"].ToString(),
                                IsGradial = reader["IsGradial"].ToString(),
                                Full_Marks = reader["Full_Marks"].ToString(),
                                Pass_Marks = reader["Pass_Marks"].ToString(),
                                End_Sem_max = reader["End_Sem_max"].ToString(),
                                End_sem_min = reader["End_sem_min"].ToString(),
                                Mid_sem_max = reader["Mid_sem_max"].ToString(),
                                Mid_sem_min = reader["Mid_sem_min"].ToString(),
                                Theory_Internal_max = reader["Theory_Internal_max"].ToString(),
                                Pract_External_max = reader["Pract_External_max"].ToString(),
                                Pract_External_min = reader["Pract_External_min"].ToString(),
                                Pract_Internal_max = reader["Pract_Internal_max"].ToString(),
                                TemplateID = reader["TemplateID"].ToString(),
                                Credit_Point = reader["Credit_Point"].ToString(),
                                CGPA_Applicable = reader["CGPA_Applicable"].ToString(),
                                Syllabus = reader["SyllabusFile"].ToString(),
                                CollegeIDs = reader["collegeIDs"].ToString(),
                                college_shortNames = reader["College_ShortNames"].ToString().Trim(),
                                MODesc = reader["ModuleDesc"].ToString(),
                                Status= reader["Status"].ToString(),

                            });
                        }
                    }
                }
            }

            return data;
        }


        public bool CheckDuplicateCode(string collegeid, string subject_code)
        {
            bool exists = false;
            var connectionString = _connectionResolver.GetConnectionString(collegeid);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("Proc_Check_SubjectCode", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_regulation_Subject_code", subject_code);

                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    exists = result != null && Convert.ToInt32(result) > 0;
                }
            }

            return exists;

        }

    }
}


