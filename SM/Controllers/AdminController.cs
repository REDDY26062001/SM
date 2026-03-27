using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SM.Entities;
using SM.Exceptions;
using SM.Services;

namespace SM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IUserService _userService) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("create-admin")]
        public async Task<ActionResult> CreateAdmin(UserCreateDto dto)
        {
            var result = await _userService.AdminSignup(dto);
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
        [Authorize(Roles = "Admin")]
        [HttpPost("create-teacher")]
        public async Task<ActionResult> CreateTeacher(UserCreateDto dto)
        {
            var result = await _userService.CreateTeacherAsync(dto);
            /*if (result == null)
            {
                return BadRequest("Email already exist");
            }*/
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("create-student")]
        public async Task<ActionResult> CreateStudent(UserCreateDto dto)
        {
            var result = await _userService.CreateStudentByAdminAsync(dto);
            /*if (result == null)
            {
                return BadRequest("Email already exists");
            }*/
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("all-users")]
        public async Task<ActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        public async Task<ActionResult> GetUsers([FromQuery] PaginationDto pagination)
        {
            var result = await _userService.GetUsersWithPaginationAsync(
                pagination.pageNumber,
                pagination.pageSize
            );

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("Only Teachers")]
        public async Task<ActionResult> GetTeacherUsers([FromQuery] PaginationDto pagination)
        {
            var result = await _userService.GetTeacherUsers(
                pagination.pageNumber,
                pagination.pageSize
            );

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("Only Studdents")]
        public async Task<ActionResult> GetStudentUsers([FromQuery] PaginationDto pagination)
        {
            var result = await _userService.GetStudentUsers(
                pagination.pageNumber,
                pagination.pageSize
            );

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("update-user/{id}")]
        public async Task<ActionResult> UpdateUser(int id, AdminUpdateUserDto dto)
        {
            var result = await _userService.AdmincanUpdateUserAsync(id, dto);
            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete-user/{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            await _userService.AdminDeleteUserAsync(id);
            return Ok(new { Message = "User deleted successfully" });
        }
    }
}
