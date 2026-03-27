namespace SM.Services;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SM.Data;
using SM.Entities;
using SM.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using SM.Exceptions;


public class UserService(SchoolDbContext _context, IConfiguration configuration) : IUserService
{
    public async Task<UserViewDto> AdminSignup(UserCreateDto dto)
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
            Role = "admin" 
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
            Role = "Student"
            //Role="Admin" 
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

    public async Task<UserViewDto> CreateTeacherAsync(UserCreateDto dto)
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


    public async Task<UserViewDto> CreateStudentByAdminAsync(UserCreateDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
        {

            throw new BadRequestException("Email already exists");
            // return null;

        }
        var users = new User();
        var password = new PasswordHasher<User>().HashPassword(users, dto.Password);
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = password,
            Role = "Student"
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


    public async Task<TokenResponceDto> LoginAsync(UserLoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (user == null || new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        {

            //return null;
            throw new UnauthorizedAccessException("Invalid credentials");

        }
        return await CreateTokenResponse(user);
        /*var response = new TokenResponceDto
        {
            AccessToken = CreateToken(user),
            RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
        };
        return response;*/
        //var result=CreateToken(user);
        //return result;
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Email, user.Email),

        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
        var token = new JwtSecurityToken(
            issuer: configuration.GetValue<string>("AppSettings:Issuer"),
            audience: configuration.GetValue<string>("AppSettings:Audience"),
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
    private async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
    {
        var refreshToken = GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _context.SaveChangesAsync();
        return refreshToken;
    }
    /*private async Task<User?> ValidateRefreshTokenAsync(int userId, string refreshToken)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user is null || user.RefreshToken != refreshToken
            || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return null;
        }

        return user;
    }*/
    private async Task<User> ValidateRefreshTokenAsync(int userId, string refreshToken)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user is null)
        {

            throw new NotFoundException("User not found");
        }

        if (user.RefreshToken != refreshToken)
        {

            throw new UnauthorizedAccessException("Invalid refresh token");
        }

        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {

            throw new UnauthorizedAccessException("Invalid refresh token");
        }

        return user;
    }
    public async Task<TokenResponceDto?> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        var user = await ValidateRefreshTokenAsync(request.UserId, request.RefreshToken);
        /*if (user is null)
        {
            return null;
        }*/
        return await CreateTokenResponse(user);
    }
    private async Task<TokenResponceDto> CreateTokenResponse(User user)
    {
        var response = new TokenResponceDto
        {
            AccessToken = CreateToken(user),
            RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
        };
        return response;
    }
    public async Task<List<User>> GetAllUsersAsync() {
        return await _context.Users.ToListAsync();
    }
    /* public async Task<List<UserViewDto>> GetAllUsersAsync()
     {
         return await _context.Users
             .Select(u => new UserViewDto
             {
                 Id = u.Id,
                 Name = u.Name,
                 Email = u.Email,
                 Role = u.Role
             })
             .ToListAsync();
     }*/
    public async Task<PagedResultDto<UserViewDto>> GetUsersWithPaginationAsync(int pageNumber, int pageSize)
    {
        var totalRecords = await _context.Users.CountAsync();

        var users = await _context.Users
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var data = users.Select(u => new UserViewDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Role = u.Role
        }).ToList();

        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        return new PagedResultDto<UserViewDto>
        {
            Data = data,
            TotalRecords = totalRecords,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }
    public async Task<PagedResultDto<UserViewDto>> GetStudentUsers(int pageNumber, int pageSize)
    {
        var totalRecords = await _context.Users.CountAsync();

        var users = await _context.Users
            .Where(u => u.Role == "Student")
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var data = users.Select(u => new UserViewDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Role = u.Role
        }).ToList();

        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        return new PagedResultDto<UserViewDto>
        {
            Data = data,
            TotalRecords = totalRecords,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }
    public async Task<PagedResultDto<UserViewDto>> GetTeacherUsers(int pageNumber, int pageSize)
    {
        var totalRecords = await _context.Users.CountAsync();
        var users = await _context.Users
            .Where(u => u.Role == "Teacher")
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        var data = users.Select(u => new UserViewDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Role = u.Role
        }).ToList();

        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        return new PagedResultDto<UserViewDto>
        {
            Data = data,
            TotalRecords = totalRecords,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };

    }
    public async Task<UserViewDto> AdmincanUpdateUserAsync(int id, AdminUpdateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            throw new NotFoundException("User not found");

        // Email uniqueness check
        if (user.Email != dto.Email && await _context.Users.AnyAsync(u => u.Email == dto.Email))
            throw new BadRequestException("Email already exists");

        // Update fields
        user.Name = dto.Name;
        user.Email = dto.Email;
        user.Role = dto.Role;

        if (!string.IsNullOrEmpty(dto.Password))
        {
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, dto.Password);
        }

        await _context.SaveChangesAsync();

        return new UserViewDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }
    public async Task AdminDeleteUserAsync(int id)
    {
        // Find the user by Id
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            throw new NotFoundException("User not found");

        // Remove the user
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
    public async Task<List<MarkViewDto>> GetMarksByStudentIdAsync(int studentId)
    {
        var marks = await _context.Marks
            .Include(m => m.Student)
            .Include(m => m.AssignedBy)
            .Where(m => m.StudentId == studentId)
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

}


