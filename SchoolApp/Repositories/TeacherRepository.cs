using System.Collections.Immutable;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Core.Enums;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Repositories;

public class TeacherRepository : BaseRepository<Teacher>, ITeacherRepository
{
    public TeacherRepository(SchoolAppDbContext context) : base(context)
    {
    }

    
    public async Task<Teacher?> GetByPhoneNumberAsync(string phoneNumber)
    {
        return await _context.Teachers.Where(t => t.PhoneNumber == phoneNumber).FirstOrDefaultAsync();
    }
    
    
    public async Task<List<Course>> GetTeacherCoursesAsync(int teacherId)
    {
        List<Course> courses;

        courses = await _context.Teachers.
            Where(c => c.Id == teacherId)
            .SelectMany(t => t.Courses)
            .ToListAsync();

        return courses;
    }

    public async Task<List<User>> GetAllUsersTeachersAsync()
    {
        var usersWithRoleTeacher =  await _context.Users.Where(u => u.UserRole == UserRole.Teacher)
            .Include(u => u.Teacher) // Eager Loading της σχετικής οντότητας Teacher
            .ToListAsync();
        return usersWithRoleTeacher;
    }

    

    public async Task<User?> GetUserTeacherByUsernameAsync(string username)
    {
        var userTeacher = await _context.Users.Where(u => u.Username == username && u.UserRole == UserRole.Teacher)
            .Include(u => u.Teacher)
            .SingleOrDefaultAsync();
        
        return userTeacher;
    }
    
    public async Task<PaginatedResult<User>> GetPaginatedUsersTeachersAsync(int pageNumber, int pageSize)
    {
        int skip = (pageNumber - 1) * pageSize;
        
        var usersWithRoleTeacher = await  _context.Users.Where(u => u.UserRole == UserRole.Teacher)
            .Include(u => u.Teacher)
            
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
        
        int totalRecords = await _context.Users
            .Where(u => u.UserRole == UserRole.Teacher)
            .CountAsync();

        return new PaginatedResult<User>(usersWithRoleTeacher, totalRecords, pageNumber, pageSize);
    }

    public async Task<PaginatedResult<User>> GetPaginatedUsersTeachersFilteredAsync(int pageNumber, int pageSize, List<Expression<Func<User, bool>>> predicates)
    {
        IQueryable<User> query = _context.Users
            .Where(u => u.UserRole == UserRole.Teacher)
            .Include(u => u.Teacher);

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
        
        return new PaginatedResult<User>(data, totalRecords, pageNumber, pageSize);
    }
}