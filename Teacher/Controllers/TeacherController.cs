using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Teacher.Services;

namespace Teacher.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet("GetAll")]
        public IActionResult Get()
        {
           var Teachers=_teacherService.GetAllTeachers();
            return Ok(Teachers);
        }
        [HttpGet("GetById")]
        public IActionResult Get(int id)
        {
            var teacher=_teacherService.GetTeacherById(id);
            if (teacher == null)
            {
                return NotFound();
            }
            return Ok(teacher);
        }
        [HttpPost("AddTeacher")]
        public IActionResult AddTeacher(Entityes.Teacher teacher)
        {
            _teacherService.AddNewTeacher(teacher);
            return Ok(teacher);
        }
    }
}
