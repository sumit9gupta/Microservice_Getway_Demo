using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Student.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    // This is the student Controller
    public class StudentController : ControllerBase
    {
        private readonly Service.IStudentService _studentService;
        public StudentController(Service.IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
           var students=await _studentService.GetAllStudents();
            return Ok(students);
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> Get(int id)
        {
            var student=await _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost("AddStudent")]
        public async Task<IActionResult> AddStudent(Entityes.Student student)
        {
            var newStudent=await _studentService.AddNewStudent(student);
            return Ok(newStudent);
        }
    }
}
