using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SM.Data;
using SM.Entities;
using SM.Exceptions;
using SM.Models;

namespace SM.Services
{ 
    public class MarkService(SchoolDbContext _context) : IMarkService
    {
        public async Task<UserViewDto> TeacherSignup(UserCreateDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {

                throw new BadRequestException("Email already exists");
                //return null;
            }
            var users = new User();
            var password = new PasswordHasher<User>().HashPassword(users, dto.Password);
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = password,
                Role = "Teacher"
                
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return new UserViewDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }
        public async Task<List<UserViewDto>> GetAllStudentsAsync()
        {
            return await _context.Users
                .Where(u => u.Role == "Student")
                .Select(u => new UserViewDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role
                })
                .ToListAsync();
        }
        public async Task<MarkViewDto> AssignMarksAsync(CreateMarkDto dto, int teacherId)
        {
            if (dto.Score < 0 || dto.Score > 100)
            {
                throw new BadRequestException("Score must be between 0 and 100");
            }

            var student = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == dto.StudentId && x.Role == "Student");

            if (student == null)
            {
                throw new NotFoundException("Student not found");
            }

            var teacher = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == teacherId && x.Role == "Teacher");

            if (teacher == null)
            {
                
                throw new UnauthorizedAccessException("Only teachers can assign marks");
            }

            var mark = new Mark
            {
                StudentId = dto.StudentId,
                Subject = dto.Subject,
                Score = dto.Score,
                AssignedById = teacherId
            };

            _context.Marks.Add(mark);
            await _context.SaveChangesAsync();

            return new MarkViewDto
            {
                Id = mark.Id,
                StudentName = student.Name,
                Subject = mark.Subject,
                Score = mark.Score,
                AssignedBy = teacher.Name
            };
        }

        public async Task<List<MarkViewDto>> GetTeacherWillseetheyasignmarksonlyAsync(int studentId,int teacherId)
        {
            var marks = await _context.Marks
                .Include(m => m.Student)
                .Include(m => m.AssignedBy)
                .Where(m => m.StudentId == studentId && m.AssignedById == teacherId)
                .ToListAsync();

            return marks.Select(m => new MarkViewDto
            {
                Id = m.Id,
                StudentName = m.Student.Name,
                Subject = m.Subject,
                Score = m.Score,
                AssignedBy = m.AssignedBy.Name
            }).ToList();
        }
        public async Task<MarkViewDto> UpdateMarkAsync(int markId, UpdateMarkDto dto, int teacherId)
        {
            var mark = await _context.Marks
                .Include(m => m.Student)
                .Include(m => m.AssignedBy)
                .FirstOrDefaultAsync(m => m.Id == markId);

            if (mark == null)
                throw new NotFoundException("Mark not found");

            if (mark.AssignedById != teacherId)
                throw new UnauthorizedAccessException("You can only update your own marks");

            if (dto.Score < 0 || dto.Score > 100)
                throw new BadRequestException("Score must be between 0 and 100");

            mark.Subject = dto.Subject;
            mark.Score = dto.Score;

            await _context.SaveChangesAsync();

            return new MarkViewDto
            {
                Id = mark.Id,
                StudentName = mark.Student.Name,
                Subject = mark.Subject,
                Score = mark.Score,
                AssignedBy = mark.AssignedBy.Name
            };
        }
        /*

        public async Task DeleteMarkAsync(int markId)
        {
            var mark = await _context.Marks.FindAsync(markId);
            if (mark == null)
                throw new NotFoundException("Mark not found");

            _context.Marks.Remove(mark);
            await _context.SaveChangesAsync();
        }*/
    }
}
