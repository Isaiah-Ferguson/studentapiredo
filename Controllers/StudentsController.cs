using Microsoft.AspNetCore.Mvc;
using studentapiredo.Models;
using studentapiredo.Services;

namespace studentapiredo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentServices _service;

        public StudentsController(IStudentServices service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPost("Add")]
        public async Task<ActionResult<Student>> Create([FromBody] Student student)
        {
            return Ok(await _service.CreateAsync(student));
        }
    }
}