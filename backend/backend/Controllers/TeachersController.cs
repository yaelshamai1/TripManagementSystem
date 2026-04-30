using backend.Models;
using backend.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {
        private readonly ITeachersRepository _teachersRepository;

        public TeachersController(ITeachersRepository teachersRepository)
        {
            _teachersRepository = teachersRepository;
        }
        [HttpGet]
        public async Task<ActionResult<List<Teacher>>> GetAllAsync()
        {
            var teachers = await _teachersRepository.GetAllAsync();
            return Ok(teachers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Teacher>> GetByIdAsync(string id)
        {
            var teacher = await _teachersRepository.GetByIdAsync(id);
            if (teacher == null)
            {
                return NotFound("This teacher does not exist in the database.");
            }
            return Ok(teacher);
        }

        [HttpPost]
        public async Task<ActionResult> AddAsync(Teacher teacher)
        {
            await _teachersRepository.AddAsync(teacher);
            return Ok();
        }

        [HttpGet("students/{teacherId}")]
        public async Task<ActionResult<List<Student>>> GetByTeacherStudentsAsync(string teacherId)
        {
            var students = await _teachersRepository.GetTeacherStudentsAsync(teacherId);
            if (students == null || students.Count == 0)
            {
                return Ok(new List<Student>());
            }
            return Ok(students);
        }

        [HttpGet("{teacherId}/students-with-locations")]
        public async Task<IActionResult> GetStudentsWithLocations(string teacherId)
        {
            try
            {
                var students = await _teachersRepository.GetTeacherStudentsLocationAsync(teacherId);

                if (students == null || !students.Any())
                {
                    return NotFound("לא נמצאו תלמידות למורה זו");
                }

                return Ok(students);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה בשרת: {ex.Message}");
            }
        }
    }
}
