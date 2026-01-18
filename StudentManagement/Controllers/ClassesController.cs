using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassesController(IClassService classService)
        {
            _classService = classService;
        }

        /// <summary>
        /// Lấy danh sách tất cả các lớp
        /// </summary>
        [HttpGet]
        public ActionResult<List<ClassDto>> GetAll()
        {
            var classes = _classService.GetAllClasses();
            return Ok(classes);
        }

        /// <summary>
        /// Lấy chi tiết lớp theo ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<ClassDetailDto> GetById(int id)
        {
            var classDto = _classService.GetClassById(id);
            if (classDto == null)
            {
                return NotFound(new { message = $"Không tìm thấy lớp có ID {id}" });
            }
            return Ok(classDto);
        }

        /// <summary>
        /// Tạo lớp mới
        /// </summary>
        [HttpPost]
        public ActionResult<ClassDto> Create(CreateClassDto createClassDto)
        {
            var created = _classService.CreateClass(createClassDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Cập nhật thông tin lớp
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<ClassDto> Update(int id, CreateClassDto updateClassDto)
        {
            var updated = _classService.UpdateClass(id, updateClassDto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy lớp có ID {id}" });
            }
            return Ok(updated);
        }

        /// <summary>
        /// Xóa lớp
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var result = _classService.DeleteClass(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy lớp có ID {id}" });
            }
            return NoContent();
        }
    }
}