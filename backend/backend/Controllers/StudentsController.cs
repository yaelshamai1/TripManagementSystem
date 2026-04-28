using backend.Moudels;
using backend.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentsRepository _studentsRepository;
        public StudentsController(IStudentsRepository studentsRepository)
        {
            _studentsRepository = studentsRepository;
        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAllAsync()
        {
            var students = await _studentsRepository.GetAllAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetByIdAsync(string id)
        {
            var student = await _studentsRepository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound("This student does not exist in the database.");
            }
            return Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult> AddAsync(Student student)
        {
            await _studentsRepository.AddAsync(student);
            return Ok();
        }
    }
}
