using System.Linq.Expressions;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Repositories;

public interface ITeacherRepository
{
    Task<List<Course>> GetTeacherCoursesAsync(int teacherId);
    Task<Teacher?> GetByPhoneNumberAsync(string phoneNumber);
    Task<List<User>> GetAllUsersTeachersAsync();
    Task<User?> GetUserTeacherByUsernameAsync(string username);
    Task<PaginatedResult<User>> GetPaginatedUsersTeachersAsync(int pageNumber, int pageSize);
    
    Task<PaginatedResult<User>> GetPaginatedUsersTeachersFilteredAsync(int pageNumber, int pageSize, List<Expression<Func<User, bool>>> predicates);
}