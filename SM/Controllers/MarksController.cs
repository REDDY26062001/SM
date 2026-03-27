using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SM.Entities;
using SM.Services;
using System.Security.Claims;

namespace SM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarksController(IUserService _userService,IMarkService _markService) : ControllerBase
    {
        [HttpPost("Teachersignup")]
        public async Task<ActionResult> Signup(UserCreateDto dto)
        {
            var result = await _userService.TeacherSignup(dto);
            /*if (result == null)
            {
                return BadRequest("Email already exists");
            }*/
            return Ok(result);
        }
        [HttpPost("Teacherlogin")]
        public async Task<ActionResult<TokenResponceDto>> Login(UserLoginDto dto)
        {
            var token = await _userService.LoginAsync(dto);
            /*if (token == null)
            {
                return BadRequest("invalid credentials");
            }*/
            return Ok(token);
            //return Ok(new { Token = token });
        }
        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponceDto>> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await _userService.RefreshTokenAsync(request);
            /*if (result is null || result.AccessToken is null || result.RefreshToken is null)
                return Unauthorized("Invalid refresh token.");
            */
            return Ok(result);
        }
        [HttpGet("Teachercanseeallstudents")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> GetAllStudents()
        {
            var students = await _markService.GetAllStudentsAsync();
            return Ok(students);
        }
      
        [HttpPost("assign")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> AssignMarks(CreateMarkDto dto)
        {
           
            var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _markService.AssignMarksAsync(dto, teacherId);
            /*if (result == null)
            {
                return BadRequest("Student not found or you are not authorized to assign marks");
            }*/

            return Ok(result);
        }
        [HttpGet("studentTeachercanseeonlytheirassignmarks/{studentId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> GetMarksByStudent(int studentId)
        {
            var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var marks = await _markService.GetTeacherWillseetheyasignmarksonlyAsync(studentId, teacherId);

            return Ok(marks);
        }
        [HttpPut("update/{markId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> UpdateMark(int markId, UpdateMarkDto dto)
        {
            var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _markService.UpdateMarkAsync(markId, dto, teacherId);

            return Ok(result);
        }

        /*
        [HttpDelete("delete-mark/{markId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> DeleteMark(int markId)
        {
            var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var mark = await _markService.GetMarkByIdAsync(markId);

            if (mark.AssignedBy != User.Identity!.Name)
            {
                return Unauthorized("You can only delete marks assigned by you");
            }

            await _markService.DeleteMarkAsync(markId);
            return NoContent();
        }*/
    }
}
