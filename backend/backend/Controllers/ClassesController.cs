using backend.Models;
using backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController: ControllerBase
    {
        private readonly IClassesRepository _classesRepository;
        public ClassesController(IClassesRepository classesRepository)
        {
            _classesRepository = classesRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Class>>> GetAllAsync()
        {
            var classes = await _classesRepository.GetAllAsync();
            return Ok(classes);
        }
    }
}
