using System.Linq.Expressions;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Repositories;

public interface IStudentRepository
{
    Task<List<Course>> GetStudentCoursesAsync(int studentId);
    Task<Student?> GetByAm(string? am);
    Task<PaginatedResult<User>> GetPaginatedStudentsAsync(int pageNumber, int pageSize);
    Task<PaginatedResult<Student>> GetPaginatedStudentsFilteredAsync(int pageNumber, int pageSize, List<Expression<Func<Student, bool>>> predicates);
}