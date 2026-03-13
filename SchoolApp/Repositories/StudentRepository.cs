using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Core.Enums;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Repositories;

public class StudentRepository : BaseRepository<Student>, IStudentRepository
{
    public StudentRepository(SchoolAppDbContext context) : base(context)
    {
    }

    public async Task<List<Course>> GetStudentCoursesAsync(int studentId)
    {
        List<Course> courses;
        
        courses = await _context.Students
            .Where(s => s.Id == studentId)
            .SelectMany(s => s.Courses)
            .ToListAsync();
        return courses;
    }

    public async Task<Student?> GetByAm(string? am)
    {
        return await _context.Students.Where(s => s.Am == am).FirstOrDefaultAsync();
    }

    public async Task<PaginatedResult<User>> GetPaginatedStudentsAsync(int pageNumber, int pageSize)
    {
        var skip = (pageNumber - 1) * pageSize;
        var usersWithRoleStudent = await _context.Users
            .Where(u=>u.UserRole == UserRole.Student)
            .Include(u=>u.Student)
            .OrderBy(u => u.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
        
        int totalRecords = await _context.Users.Where(u => u.UserRole == UserRole.Student).CountAsync();

        return new PaginatedResult<User>(usersWithRoleStudent, totalRecords, pageNumber, pageSize);
    }

    public async Task<PaginatedResult<Student>> GetPaginatedStudentsFilteredAsync(int pageNumber, int pageSize, List<Expression<Func<Student, bool>>> predicates)
    {
        IQueryable<Student> query = _context.Students;
        
        if (predicates != null && predicates.Count > 0)
        {
            foreach (var predicate in predicates)
            {
                query = query.Where(predicate);
            }
        }

        int totalRecords = await query.CountAsync();
        
        int skip = (pageNumber - 1) * pageSize;
        
        var data = await query.OrderBy(u => u.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
        
        return new PaginatedResult<Student>
        {
            Data = data,
            TotalRecords = totalRecords,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}