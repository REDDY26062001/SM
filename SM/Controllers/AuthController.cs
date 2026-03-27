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
    public class AuthController(IUserService _userService,IMarkService _markService) : ControllerBase
    { 
        [HttpPost("signup")]
        public async Task<ActionResult> Signup(UserCreateDto dto)
        {
            var result = await _userService.TeacherSignup(dto);
            /*if (result == null)
            {
                return BadRequest("Email already exists");
            }*/
            return Ok(result);
        }

     
        [HttpPost("login")]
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
        [HttpGet("my-marks")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult> GetMyMarks()
        {

            var studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var marks = await _userService.GetMarksByStudentIdAsync(studentId);

            return Ok(marks);
        }

    }
}
