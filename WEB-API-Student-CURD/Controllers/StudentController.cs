using Microsoft.AspNetCore.Mvc;
using WEB_API_Student_CURD.Models;
using WEB_API_Student_CURD.Repository;

namespace WEB_API_Student_CURD.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [HttpGet("GetAll")]
       
        public ActionResult<List<Student>> GetAllStudents()
        {
            return Ok(_studentRepository.GetAllStudents());
        }

        [HttpGet]
        public ActionResult<Student> GetStudentById([FromQuery] int id)
        {
            var student = _studentRepository.GetStudentById(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }

        [HttpPost("Add")]
        public ActionResult<Student> AddStudent([FromBody] Student student)
        {
         
            _studentRepository.AddStudent(student);
            return Ok(student);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateStudent(int id, [FromBody] Student student)
        {
            if (id != student.Id)
                return BadRequest();

            var result = _studentRepository.UpdateStudent(student);
            if (result == 0)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("{id}/course")]
        public ActionResult UpdateCourse(int id, [FromBody] string course)
        {
            var student = _studentRepository.GetStudentById(id);
            if (student == null)
                return NotFound();

            student.Course = course;
            var result = _studentRepository.UpdateStudent(student);
            if (result == 0)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteStudent(int id)
        {
            var result = _studentRepository.DeleteStudent(id);
            if (result == 0)
                return NotFound();

            return Ok();
        }


    }
}
