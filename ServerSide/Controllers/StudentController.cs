using Microsoft.AspNetCore.Mvc;
using ServerSide.Models;
using ServerSide.Services;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class StudentController : ControllerBase
    {
        private readonly StudentServices _studentServices;

        public StudentController(StudentServices studentservices)
        {
            _studentServices = studentservices;
        }

        [HttpGet("getallstud")]
        public async Task<IActionResult> GetAllStudent()
        {
            var students = await _studentServices.GetAllStudent();
            return Ok(students);
        }

        [HttpPost("addstud")]
        public async Task<IActionResult> AddStudent([FromBody] Studentclass student)
        {
            try
            {
                var result = await _studentServices.AddStudent(student);
                if (result)
                {
                    return Ok(new { message = "Student add Successfully" });

                }
                return BadRequest(new { message = "failed to add student" });
            }

            catch (Exception ex)
            {
                //throw;
            }
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Studentclass student)
        {

            try 
	        {
                var result = await _studentServices.UpdateStudent(id, student);
                if (result)
                {
                    return Ok(new { message = "Student Update Successfully"});
                }
                return BadRequest();
		
	        }
	        catch (Exception ex)
	        {

		        //throw;
	        }
            return Ok();

        }

        [HttpDelete("{id}")]
        public async Task <IActionResult> Deletestudent(int id)
        {
            var result = await _studentServices.Deletestudent(id);
            if (result)
            {
                return Ok(new {message = "Student Delete Successfully"});
            }
            return Ok();
        }


    }
}
