using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PCMS.Core.Models;
using PCMS.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Data;

namespace PCMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : Controller
    {
        private readonly ISubjectRepository _repository;
        private readonly string _groupName;
        private readonly IConfiguration _configuration;
        private readonly FileUploadSettings _fileSettings;
        public SubjectController(ISubjectRepository repository, IOptions<AppSettings> config, IOptions<FileUploadSettings> fileSettings, IConfiguration configuration)
        {
            _repository = repository;
            _groupName = config.Value.CollegeGroupName;
            _fileSettings = fileSettings.Value;
            _configuration = configuration;
        }

        [HttpGet("GetCommonSubjects")]
        public ActionResult<IEnumerable<SubjectMaster>> GetCommonSubjects()
        {
            // Retrieve custom headers
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional

            // Pass collegeID to repository (you can use constructor-injected IHttpContextAccessor instead if preferred)
            var result = _repository.GetCommonSubjects(collegeID); // Modify repository method to accept collegeID

            return Ok(result);
        }


        [HttpGet("GetIndividualSubjects")]
        public ActionResult<IEnumerable<SubjectMaster>> GetIndividualSubjects()
        {
            // Retrieve custom headers
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional

            var result = _repository.GetInvidualSubjects(collegeID);
            return Ok(result);
        }

        [HttpGet("GetAllCourses")]
        public IActionResult GetCourses()
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetAllCourses(collegeID);
            if (result == null || result.Count == 0)
            {
                return NotFound("No course found.");
            }
            return Ok(result);
        }

        [HttpGet("GetAllStreams")]
        public IActionResult GetAllStreams(string courseid)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetAllStreams(collegeID,courseid);
            if (result == null || result.Count == 0)
            {
                return NotFound("No Stream found.");
            }
            return Ok(result);
        }

        [HttpGet("GetAllSemester")]
        public IActionResult GetAllSemester()
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetAllSemester(collegeID);
            if (result == null || result.Count == 0)
            {
                return NotFound("No Semester found.");
            }
            return Ok(result);
        }

        [HttpGet("GetAllSubjectType")]
        public IActionResult GetAllSubjectType()
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetAllSubjectType(collegeID);

            if (result == null || result.Count == 0)
            {
                return NotFound("No Subject Type found.");
            }
            return Ok(result);
        }

        [HttpGet("GetAllCoreElectives")]
        public IActionResult GetAllCoreElectives()
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetAllCoreElectives(collegeID);

            if (result == null || result.Count == 0)
            {
                return NotFound("No Paper type Type found.");
            }
            return Ok(result);
        }


        [HttpGet("GetAllTemplates")]
        public IActionResult GetAllTemplates()
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetAllTemplates(collegeID);

            if (result == null || result.Count == 0)
            {
                return NotFound("No template found.");
            }
            return Ok(result);
        }



        [HttpPost("SaveSubject")]
        public async Task<IActionResult> SaveSubject([FromForm] RequestSubject dto)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional


            try
            {
                // Handle file upload if present
                if (dto.Syllabus != null && dto.Syllabus.Length > 0)
                {
                    // Get configuration values
                    var uploadBasePath = _configuration["FileUploadSettings:UploadBasePath"];
                    var syllabusFolder = _configuration["FileUploadSettings:SyllabusFolder"];

                    // Combine paths
                    var uploadsFolder = Path.Combine(uploadBasePath, syllabusFolder);

                    // Ensure directory exists
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Generate unique filename
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Syllabus.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    // Save the file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.Syllabus.CopyToAsync(stream);
                    }

                    // Store relative path in DTO
                    dto.SyllabusPath = $"/{syllabusFolder.Replace("\\", "/")}/{fileName}";
                }

                // Save subject data

                dto.CollegeID = Convert.ToInt16(collegeID.ToString());
                dto.CreatedBy = Convert.ToInt16(userID.ToString()); ; // Or get from authentication

                bool result = await _repository.SaveSubjectAsync(dto, collegeID);

                return result
                    ? Ok(new { status = "success", message = "Subject saved successfully." })
                    : BadRequest(new { status = "error", message = "Saving failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }
        }

        [HttpPost("SaveCommonSubject")]
        public async Task<IActionResult> SaveCommonSubject([FromForm] RequstSubjectCommon dto)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional
            try
            {
                // Handle file upload if present
                if (dto.Syllabus != null && dto.Syllabus.Length > 0)
                {
                    // Get configuration values
                    var uploadBasePath = _configuration["FileUploadSettings:UploadBasePath"];
                    var syllabusFolder = _configuration["FileUploadSettings:SyllabusFolder"];

                    // Combine paths
                    var uploadsFolder = Path.Combine(uploadBasePath, syllabusFolder);

                    // Ensure directory exists
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Generate unique filename
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Syllabus.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    // Save the file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.Syllabus.CopyToAsync(stream);
                    }

                    // Store relative path in DTO
                    dto.SyllabusPath = $"/{syllabusFolder.Replace("\\", "/")}/{fileName}";
                }

                // Save subject data
                HttpContext.Session.SetString("UserID", "966");
                HttpContext.Session.SetString("collegID", "2");
                HttpContext.Session.SetString("collegname", "NIT");

                dto.CreatedBy = Convert.ToInt16(userID.ToString()); ; // Or get from authentication
                bool result = await _repository.SaveCommonSubjectAsync(dto, collegeID);

                return result
                    ? Ok(new { status = "success", message = "Subject saved successfully." })
                    : BadRequest(new { status = "error", message = "Saving failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }
        }

        [HttpGet("GetColleges")]
        public IActionResult GetColleges()
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional
            var result = _repository.GetCollegesByGroup(_groupName, collegeID);

            if (result == null || result.Count == 0)
            {
                return NotFound("No College found.");
            }
            return Ok(result);
        }

        [HttpGet("GetSyllabusPdf")]
        public IActionResult GetSyllabusPdf(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return BadRequest("Filename is required.");

            // Combine paths safely (no double slash issues)
            var syllabusPath = Path.Combine(_fileSettings.UploadBasePath, _fileSettings.SyllabusFolder);
            var filePath = Path.Combine(syllabusPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = "application/pdf";
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType, fileName);
        }


        [HttpGet("GetCommonSubjectsByID")]
        public IActionResult GetCommonSubjectsByID(int id)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString();


            var subjects = _repository.GetCommonSubjectsByID(id, collegeID);
            if (subjects == null || !subjects.Any())
                return NotFound();

            return Ok(subjects);
        }

        [HttpGet("GetCollegesBySubjectId")]
        public IActionResult GetCollegesBySubjectId(int subject_id)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();

            var subjects = _repository.GetCollegesBySubjectId(subject_id, collegeID);
            if (subjects == null || !subjects.Any())
                return NotFound();

            return Ok(subjects);
        }

        [HttpGet("GetCOModuleDesc")]
        public IActionResult GetCOModuleDesc(int subject_id, int co_module_type_id)
        {

            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();

            var desc = _repository.GetCO_Module_Desc(subject_id, co_module_type_id, collegeID);
            if (desc == null || !desc.Any())
                return NotFound();

            return Ok(desc);
        }

        [HttpPost("UpdateCommonSubject")]
        public async Task<IActionResult> UpdateCommonSubject([FromForm] RequestSubjectEdit dto)
        {
            try
            {


                var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
                var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional

                dto.updatedBy = Convert.ToInt16(userID.ToString()); ; // Or get from authentication
                bool result = await _repository.UpdateCommonSubjectAsync(dto, collegeID);

                return result
                    ? Ok(new { status = "success", message = "Subject Updated successfully." })
                    : BadRequest(new { status = "error", message = "Updatation failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }
        }

        [HttpPost("UpdateSubject")]
        public async Task<IActionResult> UpdateSubject([FromForm] RequestSubjectEdit dto)
        {
            try
            {


                var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
                var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional

                dto.updatedBy = Convert.ToInt16(userID.ToString()); ; // Or get from authentication
                bool result = await _repository.UpdateSubjectAsync(dto, collegeID);

                return result
                    ? Ok(new { status = "success", message = "Subject Updated successfully." })
                    : BadRequest(new { status = "error", message = "Updatation failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }
        }

        [HttpGet("SetColleges")]
        public IActionResult SetColleges(int courseid, int streamid, int batchyear, int sem_id)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.SetColleges(courseid, streamid, batchyear, sem_id, collegeID);

            if (result == null || result.Count == 0)
            {
                return NotFound("No College found.");
            }
            return Ok(result);
        }

        [HttpGet("GetSetofSubjects")]
        public ActionResult<IEnumerable<SubjectMaster>> GetSetofSubjects()
        {
            // Retrieve custom headers
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetSetOfSubjects(collegeID);

            return Ok(result);
        }

        [HttpPost("GetSubjects")]
        public ActionResult<IEnumerable<SubjectMaster>> GetSubjects([FromBody] SubjectFilterModel model)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString();

            var result = _repository.GetSubjectByCourseStreamSemCollegeSet(
                model.CourseId,
                model.StreamId,
                model.SemId,
                model.Year,
                model.SetOfSubject,
                model.CollegeIds,
                collegeID);

            return Ok(result);
        }


        [HttpPost("SaveSelectedSubjectsRelation")]
        public IActionResult SaveSelectedSubjects([FromBody] SubjectrRelationSaveRequest request)
        {
            try
            {
                var collegeId = HttpContext.Request.Headers["collegeID"].ToString();
                if (string.IsNullOrEmpty(collegeId)) return BadRequest("collegeID header is required");

                _repository.SaveSubjectBatchMapping(
                    request.SubjectIds,
                    request.CourseId,
                    request.StreamId,
                    request.SemesterId,
                    request.CollegeIDs,
                    int.Parse(collegeId),
                    request.SetNo,
                    request.BatchYear
                );

                return Ok("Subjects saved successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public class SubjectSaveRequest
        {
            public List<int> SubjectIds { get; set; }
        }

        [HttpGet("IsQuestionGenerated")]
        public async Task<IActionResult> IsQuestionGenerated(long subjectId)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = await _repository.IsQuestionGeneratedAsync(subjectId, collegeID);
            return Ok(result); // returns true or false
        }

        [HttpPost("FilterSubjects")]
        public IActionResult FilterSubjects([FromBody] SubjectFilterRequest request)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            try
            {
                var result = _repository.FilterSubjects(
                    request.CourseId,
                    request.StreamId,
                    request.SemesterId,
                    request.BatchYear,
                    request.SetOfSubject,
                    request.CollegeIds,
                    request.ContainWords,
                    collegeID

                );

                //return Ok(result);
                return Ok(new { data = result });
            }
            catch (Exception ex)
            {
                // Log exception if needed
                return StatusCode(500, new { message = "Error occurred while processing the request.", error = ex.Message });
            }
        }

        [HttpGet("GetAllBatchYear")]
        public IActionResult GetBatchYear()
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetAllBatchYear(collegeID);
            if (result == null || result.Count == 0)
            {
                return NotFound("No Batch year found.");
            }
            return Ok(result);
        }

        //[HttpGet("DownloadSubjectData")]
        //public IActionResult DownloadSubjectData([FromQuery] int? courseId, [FromQuery] int? semesterId, [FromQuery] int? year, [FromQuery] int? set, [FromQuery] int? streamId)
        //{
        //    var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
        //    var dt = _repository.GetSubjectExcelData(collegeID,courseId, semesterId, year, set, streamId); // Call your SP
        //    var streamGroupedData = dt.AsEnumerable()
        //                              .GroupBy(row => row.Field<string>("Stream")!)
        //                              .ToDictionary(g => g.Key, g => g.CopyToDataTable());

        //    using var workbook = new XLWorkbook();

        //    foreach (var kv in streamGroupedData)
        //    {
        //        var sheet = workbook.Worksheets.Add(kv.Value, kv.Key);
        //    }

        //    using var ms = new MemoryStream();
        //    workbook.SaveAs(ms);
        //    ms.Position = 0;

        //    var fileName = $"SubjectData_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

        //    Response.Headers.Append("Content-Disposition", $"attachment; filename=\"{fileName}\"");

        //    return File(ms.ToArray(),
        //      "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //      fileName);


        //}

        [HttpGet("DownloadSubjectData")]
        public IActionResult DownloadSubjectData([FromQuery] int? courseId,[FromQuery] int? semesterId, [FromQuery] int? year, [FromQuery] int? set, [FromQuery] int? streamId, [FromQuery] string? collegeID)
        {
            if (string.IsNullOrWhiteSpace(collegeID))
                return BadRequest("College ID is required.");

            var dt = _repository.GetSubjectExcelData(collegeID, courseId, semesterId, year, set, streamId);
            if (dt == null || dt.Rows.Count == 0)
                return NotFound("No data available to export.");

            if (dt.Columns.Contains("Course_ID")) dt.Columns.Remove("Course_ID");
            if (dt.Columns.Contains("Stream_ID")) dt.Columns.Remove("Stream_ID");

            // Columns needing special handling
            string[] specialCols = { "NoOfModule", "NoOfCO", "QP Temeplet", "NOCHMOSCHI", "NOCARS" };

            // Convert and clean columns
            foreach (var col in specialCols)
            {
                if (dt.Columns.Contains(col))
                {
                    var originalCol = dt.Columns[col];
                    if (originalCol.DataType != typeof(string))
                    {
                        var tempCol = col + "_text";
                        dt.Columns.Add(tempCol, typeof(string));

                        foreach (DataRow row in dt.Rows)
                        {
                            var val = row[col];
                            row[tempCol] = (val == DBNull.Value || string.IsNullOrWhiteSpace(val?.ToString()))
                                            ? "NA"
                                            : val.ToString();
                        }

                        dt.Columns.Remove(col);
                        dt.Columns[tempCol].ColumnName = col;
                    }
                }
            }

            // Fill any remaining blanks with "NA"
            foreach (DataRow row in dt.Rows)
            {
                foreach (string col in specialCols)
                {
                    if (dt.Columns.Contains(col) && string.IsNullOrWhiteSpace(row[col]?.ToString()))
                        row[col] = "NA";
                }
            }

            // Reorder NoOfModule and NoOfCO after "Subject Type"
            if (dt.Columns.Contains("Subject Type"))
            {
                int targetIndex = dt.Columns["Subject Type"].Ordinal + 1;
                if (dt.Columns.Contains("NoOfModule")) dt.Columns["NoOfModule"].SetOrdinal(targetIndex++);
                if (dt.Columns.Contains("NoOfCO")) dt.Columns["NoOfCO"].SetOrdinal(targetIndex++);
            }

            var grouped = dt.AsEnumerable()
                            .GroupBy(r => r.Field<string>("Stream")!)
                            .ToDictionary(g => g.Key, g => g.CopyToDataTable());

            using var workbook = new XLWorkbook();

            foreach (var kv in grouped)
            {
                var dtSheet = kv.Value;

                // Add SlNo column
                dtSheet.Columns.Add("SlNo", typeof(int)).SetOrdinal(0);
                for (int i = 0; i < dtSheet.Rows.Count; i++)
                    dtSheet.Rows[i]["SlNo"] = i + 1;

                var ws = workbook.Worksheets.Add(dtSheet, kv.Key);

                var usedRange = ws.RangeUsed();

                if (usedRange != null)
                {
                    var headers = usedRange.FirstRow().Cells().Select(c => c.GetString()).ToList();

                    foreach (var column in usedRange.Columns())
                    {
                        var header = column.FirstCell().GetString().Trim();

                        // Apply text/number formatting for special columns
                        if (specialCols.Contains(header, StringComparer.OrdinalIgnoreCase))
                        {
                            foreach (var cell in column.CellsUsed().Skip(1)) // skip header
                            {
                                var val = cell.Value.ToString();

                                if (int.TryParse(val, out int num))
                                {
                                    cell.Value = num;
                                    cell.Style.NumberFormat.Format = "0"; // Number format
                                }
                                else
                                {
                                    cell.Value = "NA";
                                    cell.Style.NumberFormat.Format = "@"; // Text format
                                }
                            }
                        }

                        // Center alignment (except Subject Name)
                        if (!header.Equals("Subject Name", StringComparison.OrdinalIgnoreCase))
                            column.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

                    // Auto-fit all columns
                    ws.Columns().AdjustToContents();
                }
            }

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            ms.Position = 0;

            var fileName = $"SubjectData_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(ms.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);
        }



        [HttpPost("GetAllSubjects")]
        public ActionResult<IEnumerable<SubjectMaster>> GetAllSubjects([FromBody] SubjectFilterModel model)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString();

            var result = _repository.GetAllSubjects(collegeID, model.CollegeIds);

            return Ok(result);
        }

        [HttpGet("GetSubjectsByCourseSemester")]
        public ActionResult<IEnumerable<SubjectMaster>> GetSubjectsByCourseSemester(int? courseId,int? semesterId)
        {
          
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional

            var result = _repository.GetSubjectsByCourseSemester(collegeID, courseId, semesterId); 

            return Ok(result);
        }


        [HttpGet("CheckDuplicateCode")]
        public IActionResult CheckDuplicateCode(string subjectCode)
        {
            bool isDuplicate = false;
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();

            isDuplicate = _repository.CheckDuplicateCode(collegeID, subjectCode);

            return Ok(new { isDuplicate });
        }


    }
}
