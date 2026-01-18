using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        /// <summary>
        /// Lấy danh sách tất cả sinh viên
        /// </summary>
        [HttpGet]
        public ActionResult<List<StudentDto>> GetAll()
        {
            var students = _studentService.GetAllStudents();
            return Ok(students);
        }

        /// <summary>
        /// Lấy chi tiết sinh viên theo ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<StudentDto> GetById(int id)
        {
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound(new { message = $"Không tìm thấy sinh viên có ID {id}" });
            }
            return Ok(student);
        }

        /// <summary>
        /// Thêm sinh viên mới
        /// </summary>
        [HttpPost]
        public ActionResult<StudentDto> Create(CreateStudentDto createStudentDto)
        {
            var created = _studentService.CreateStudent(createStudentDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Cập nhật thông tin sinh viên
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<StudentDto> Update(int id, UpdateStudentDto updateStudentDto)
        {
            var updated = _studentService.UpdateStudent(id, updateStudentDto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy sinh viên có ID {id}" });
            }
            return Ok(updated);
        }

        /// <summary>
        /// Xóa sinh viên
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var deleted = _studentService.DeleteStudent(id);
            if (!deleted)
            {
                return NotFound(new { message = $"Không tìm thấy sinh viên có ID {id}" });
            }
            return NoContent();
        }
    }
}