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
        private string _groupName;
        private readonly IConfiguration _configuration;
        private readonly FileUploadSettings _fileSettings;
        public SubjectController(ISubjectRepository repository, IOptions<AppSettings> config, IOptions<FileUploadSettings> fileSettings, IConfiguration configuration)
        {
            _repository = repository;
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
        private void SetGroupName(string collegeID)
        {


            if (collegeID == "1" || collegeID == "2" || collegeID == "5" || collegeID == "401")
            {
                _groupName = "TECH";
            }
            if (collegeID == "9")
            {
                _groupName = "UNIVERSITY";
            }
            if (collegeID == "10")
            {
                _groupName = "MEDICAL";
            }
            if (collegeID == "3")
            {
                _groupName = "PHARMA";
            }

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
            var result = _repository.GetAllStreams(collegeID, courseid);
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
            var collegeID = HttpContext.Request.Headers["CollegeID"].ToString();
            var UserName = HttpContext.Request.Headers["UserID"].ToString(); // Optional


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
                int userid = _repository.GetUserIDFromUserName(UserName, collegeID);

                dto.CollegeID = Convert.ToInt16(collegeID.ToString());
                dto.CreatedBy = userid;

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
            SetGroupName(collegeID);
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
                var UserName = HttpContext.Request.Headers["UserID"].ToString(); // Optional


                int userid = _repository.GetUserIDFromUserName(UserName, collegeID);


                dto.updatedBy = userid;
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

        //[HttpGet("IsQuestionGenerated")]
        //public async Task<IActionResult> IsQuestionGenerated(long subjectId)
        //{

        //    var collegeID = HttpContext.Request.Headers["CollegeID"].ToString();
        //    var result = await _repository.IsQuestionGeneratedAsync(subjectId, collegeID);
        //    return Ok(result); // returns true or false
        //}

        [HttpGet("IsQuestionGenerated")]
        public IActionResult IsQuestionGenerated([FromQuery] int subjectId, [FromHeader] string CollegeID)
        {
            try
            {
                bool isGenerated = _repository.IsQuestionGenerated(subjectId, CollegeID);
                return Ok(isGenerated);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Error checking question status");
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
        //public IActionResult DownloadSubjectData([FromQuery] string? courseId, [FromQuery] string? collegeids, [FromQuery] int? semesterId, [FromQuery] int? year, [FromQuery] string? streamIds, [FromQuery] string collegeID)
        //{
        //    if (string.IsNullOrWhiteSpace(collegeID))
        //        return BadRequest("College ID is required.");

        //    var dt = _repository.GetSubjectExcelData(collegeID, courseId, collegeids, semesterId, year, streamIds);
        //    if (dt == null || dt.Rows.Count == 0)
        //        return NotFound("No data available to export.");

        //    if (dt.Columns.Contains("Course_ID")) dt.Columns.Remove("Course_ID");
        //    if (dt.Columns.Contains("Stream_ID")) dt.Columns.Remove("Stream_ID");
        //    if (dt.Columns.Contains("subject_type_ID")) dt.Columns.Remove("subject_type_ID");

        //    // Handle QP Template column specifically
        //    // Debug: Check what's actually in the QP Temeplet column before processing
        //    if (dt.Columns.Contains("QP Temeplet"))
        //    {
        //        Console.WriteLine("QP Temeplet values before processing:");
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            var qpValue = row["QP Temeplet"];
        //            Console.WriteLine($"Subject: {row["Subject Code"]}, QP Temeplet: '{qpValue}', Type: {qpValue?.GetType()}, IsDBNull: {qpValue == DBNull.Value}");
        //        }

        //        // Now process the column
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            var qpValue = row["QP Temeplet"];
        //            if (qpValue == DBNull.Value || qpValue == null)
        //            {
        //                row["QP Temeplet"] = "NA";
        //            }
        //        }

        //        // Debug after processing
        //        Console.WriteLine("QP Temeplet values after processing:");
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            Console.WriteLine($"Subject: {row["Subject Code"]}, QP Temeplet: '{row["QP Temeplet"]}'");
        //        }
        //    }
        //    string[] otherSpecialCols = { "NoOfModule", "NoOfCO" };
        //    foreach (var col in otherSpecialCols)
        //    {
        //        if (dt.Columns.Contains(col))
        //        {
        //            // Create a new string column
        //            string tempColName = col + "_Temp";
        //            dt.Columns.Add(tempColName, typeof(string));

        //            // Copy data with "NA" for null/empty values
        //            foreach (DataRow row in dt.Rows)
        //            {
        //                var val = row[col];
        //                row[tempColName] = (val == DBNull.Value || string.IsNullOrWhiteSpace(val?.ToString()))
        //                                  ? "NA"
        //                                  : val.ToString();
        //            }

        //            // Remove the original column and rename the temp column
        //            dt.Columns.Remove(col);
        //            dt.Columns[tempColName].ColumnName = col;
        //        }
        //    }



        //    //var grouped = dt.AsEnumerable()
        //    //                .GroupBy(r => r.Field<string>("Stream")!)
        //    //                .ToDictionary(g => g.Key, g => g.CopyToDataTable());

        //    var grouped = (collegeID == "9" ? dt.AsEnumerable().GroupBy(r => r.Field<string>("Degree")!) : dt.AsEnumerable().GroupBy(r => r.Field<string>("Stream")!))
        //                    .ToDictionary(g => g.Key, g => g.CopyToDataTable());


        //    using var workbook = new XLWorkbook();

        //    foreach (var kv in grouped)
        //    {
        //        var dtSheet = kv.Value;

        //        // Add SlNo column
        //        dtSheet.Columns.Add("SlNo", typeof(int)).SetOrdinal(0);
        //        for (int i = 0; i < dtSheet.Rows.Count; i++)
        //            dtSheet.Rows[i]["SlNo"] = i + 1;

        //        var ws = workbook.Worksheets.Add(dtSheet, kv.Key);

        //        var usedRange = ws.RangeUsed();

        //        if (usedRange != null)
        //        {
        //            var headers = usedRange.FirstRow().Cells().Select(c => c.GetString()).ToList();

        //            foreach (var column in usedRange.Columns())
        //            {
        //                var header = column.FirstCell().GetString().Trim();

        //                // Apply text/number formatting for special columns
        //                if (otherSpecialCols.Contains(header, StringComparer.OrdinalIgnoreCase))
        //                {
        //                    foreach (var cell in column.CellsUsed().Skip(1)) // skip header
        //                    {
        //                        var val = cell.Value.ToString();

        //                        if (int.TryParse(val, out int num))
        //                        {
        //                            cell.Value = num;
        //                            cell.Style.NumberFormat.Format = "0"; // Number format
        //                        }
        //                        else
        //                        {
        //                            cell.Value = "NA";
        //                            cell.Style.NumberFormat.Format = "@"; // Text format
        //                        }
        //                    }
        //                }

        //                // Center alignment (except Subject Name)
        //                if (!header.Equals("Subject Name", StringComparison.OrdinalIgnoreCase))
        //                    column.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            }

        //            // Auto-fit all columns
        //            ws.Columns().AdjustToContents();
        //        }
        //    }

        //    using var ms = new MemoryStream();
        //    workbook.SaveAs(ms);
        //    ms.Position = 0;

        //    var fileName = $"SubjectData_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

        //    return File(ms.ToArray(),
        //                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //                fileName);
        //}

        [HttpGet("DownloadSubjectData")]
        public IActionResult DownloadSubjectData(
       [FromQuery] string? courseId,
       [FromQuery] string? collegeids,
       [FromQuery] int? semesterId,
       [FromQuery] int? year,
       [FromQuery] string? streamIds,
       [FromQuery] string collegeID)
        {
            if (string.IsNullOrWhiteSpace(collegeID))
                return BadRequest("College ID is required.");

            var dt = _repository.GetSubjectExcelData(collegeID, courseId, collegeids, semesterId, year, streamIds);
            if (dt == null || dt.Rows.Count == 0)
                return NotFound("No data available to export.");

            // Remove unwanted technical columns
            if (dt.Columns.Contains("Course_ID")) dt.Columns.Remove("Course_ID");
            if (dt.Columns.Contains("Stream_ID")) dt.Columns.Remove("Stream_ID");
            if (dt.Columns.Contains("subject_type_ID")) dt.Columns.Remove("subject_type_ID");

            // Handle QP Template
            if (dt.Columns.Contains("QP Temeplet"))
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (row["QP Temeplet"] == DBNull.Value || row["QP Temeplet"] == null)
                        row["QP Temeplet"] = "NA";
                }
            }

            // Special numeric/text switchable columns
            string[] otherSpecialCols = { "NoOfModule", "NoOfCO" };

            foreach (var col in otherSpecialCols)
            {
                if (dt.Columns.Contains(col))
                {
                    string tempColName = col + "_Temp";
                    dt.Columns.Add(tempColName, typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        var val = row[col];
                        row[tempColName] = (val == DBNull.Value || string.IsNullOrWhiteSpace(val?.ToString()))
                            ? "NA"
                            : val.ToString();
                    }

                    dt.Columns.Remove(col);
                    dt.Columns[tempColName].ColumnName = col;
                }
            }

            // Identify dynamic college columns (AEC, GNIT, NIT, JIS, etc.)
            var dynamicCollegeColumns = dt.Columns.Cast<DataColumn>()
                .Where(c =>
                    c.ColumnName.Length <= 12 &&
                    c.ColumnName.All(char.IsLetter) &&
                    !new[] { "Degree", "Stream", "Semester", "Regulation", "Subject", "Subject Name", "SlNo" }
                        .Contains(c.ColumnName, StringComparer.OrdinalIgnoreCase)
                )
                .Select(c => c.ColumnName)
                .ToList();

            

            // Grouping Logic (Degree if central = 9, else Stream)
            var grouped = (collegeID == "9"
                ? dt.AsEnumerable().GroupBy(r => r.Field<string>("Degree")!)
                : dt.AsEnumerable().GroupBy(r => r.Field<string>("Stream")!))
                .ToDictionary(g => g.Key, g => g.CopyToDataTable());

            using var workbook = new XLWorkbook();

            foreach (var kv in grouped)
            {
                var dtSheet = kv.Value;

                // Add SlNo at first position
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

                        // Format dynamic college columns
                        if (dynamicCollegeColumns.Contains(header))
                        {
                            foreach (var cell in column.CellsUsed().Skip(1))
                            {
                                cell.Style.NumberFormat.Format = "@"; // text
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            }
                        }

                        // Format NoOfModule, NoOfCO
                        if (otherSpecialCols.Contains(header, StringComparer.OrdinalIgnoreCase))
                        {
                            foreach (var cell in column.CellsUsed().Skip(1))
                            {
                                var val = cell.Value.ToString();

                                if (int.TryParse(val, out int num))
                                {
                                    cell.Value = num;
                                    cell.Style.NumberFormat.Format = "0";
                                }
                                else
                                {
                                    cell.Value = "NA";
                                    cell.Style.NumberFormat.Format = "@";
                                }
                            }
                        }
                        // ======================================================
                        // MOVE ALL COLLEGE COLUMNS TO THE END
                        // ======================================================
                        foreach (var colName in dynamicCollegeColumns)
                        {
                            if (dt.Columns.Contains(colName))
                            {
                                dt.Columns[colName].SetOrdinal(dt.Columns.Count - 1);
                            }
                        }

                        // Center alignment (except Subject Name)
                        if (!header.Equals("Subject Name", StringComparison.OrdinalIgnoreCase))
                            column.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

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
        public ActionResult<IEnumerable<SubjectMaster>> GetSubjectsByCourseSemester(string? courseIds, int? semesterId, string? streamids = null)
        {

            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var userID = HttpContext.Request.Headers["userID"].ToString(); // Optional



            var result = _repository.GetSubjectsByCourseSemester(collegeID, courseIds, semesterId, streamids);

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

        [HttpGet("GetTemplateValue")]
        public IActionResult GetTemplateValue(string templateID)
        {

            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();

            var result = _repository.GetTemplateVlues(collegeID, templateID);

            return Ok(result);
        }

        [HttpGet("GetTemplateDetailsByID")]
        public IActionResult GetTemplateDetailsByID(string templateId)
        {
            var collegeID = HttpContext.Request.Headers["collegeID"].ToString();
            var result = _repository.GetTemplateByID(collegeID, templateId);

            if (result == null || result.TemplateMaster == null)
            {
                return NotFound("No template found.");
            }
            return Ok(result);
        }

        //[HttpPost("SaveTemplatePartAllowedTypes")]
        //public IActionResult SaveTemplatePartAllowedTypes([FromBody] List<TemplatePartAllowedSaveModel> model)
        //{
        //    var collegeID = Request.Headers["collegeID"].ToString();
        //    //var result = 
        //      _repository.SaveTemplatePartAllowedTypes(collegeID, model);

        //    return Ok(new { message = "Saved successfully" });
        //}


    }
}
