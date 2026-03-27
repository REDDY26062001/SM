using SM.Entities;

namespace SM.Services
{
    public interface IMarkService
    {
        Task<UserViewDto> TeacherSignup(UserCreateDto dto);
        Task<List<UserViewDto>> GetAllStudentsAsync();
        Task<MarkViewDto> AssignMarksAsync(CreateMarkDto dto, int teacherId);

        Task<List<MarkViewDto>> GetTeacherWillseetheyasignmarksonlyAsync(int studentId,int teacherId);

        Task<MarkViewDto> UpdateMarkAsync(int markId, UpdateMarkDto dto, int teacherId);
        /*Task DeleteMarkAsync(int markId);*/

    }
}
