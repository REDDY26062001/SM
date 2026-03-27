using SM.Entities;
using SM.Models;

namespace SM.Services
{
    public interface IUserService
    {
        Task<UserViewDto> AdminSignup(UserCreateDto dto);
        Task<UserViewDto> TeacherSignup(UserCreateDto dto);

        Task<UserViewDto> CreateTeacherAsync(UserCreateDto dto);

        Task<UserViewDto> CreateStudentByAdminAsync(UserCreateDto dto);

        Task<TokenResponceDto> LoginAsync(UserLoginDto dto);
        //Task<string> LoginAsync(UserLoginDto dto);
        Task<TokenResponceDto?> RefreshTokenAsync(RefreshTokenRequestDto request);

        Task<List<User>> GetAllUsersAsync();
        //Task<List<UserViewDto>> GetAllUsersAsync();
        Task<PagedResultDto<UserViewDto>> GetUsersWithPaginationAsync(int pageNumber, int pageSize);
        Task<PagedResultDto<UserViewDto>> GetStudentUsers(int pageNumber, int pageSize);
        //Task<List<UserViewDto>> GetStudentUsers(int pageNumber, int pageSize);
        Task<PagedResultDto<UserViewDto>> GetTeacherUsers(int pageNumber, int pageSize);
        //Task<List<UserViewDto>> GetTeacherUsers(int pageNumber, int pageSize);
        Task<UserViewDto> AdmincanUpdateUserAsync(int id, AdminUpdateUserDto dto);
        Task AdminDeleteUserAsync(int id);
        Task<List<MarkViewDto>> GetMarksByStudentIdAsync(int studentId);
    }
}
