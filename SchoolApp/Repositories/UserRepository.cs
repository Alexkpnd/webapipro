using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.DTO;
using SchoolApp.Models;
using SchoolApp.Security;

namespace SchoolApp.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository (SchoolAppDbContext context) : base(context)
    {
    }

    public async Task<User?> GetUserAsync(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username || u.Email == username);
        if (user == null) return null;
        
        if (!EncryptionUtil.IsValidPassword(password, user.Password)) return null;
        
        return user;
    }

    public async Task<User?> GetUserByUsernameAsync(string username) => await _context.Users.FirstOrDefaultAsync(u => u.Username == username);


    public async Task<PaginatedResult<User>> GetUsersAsync(int pageNumber, int pageSize, List<Expression<Func<User, bool>>> predicates)
    {
        IQueryable<User> query = _context.Users; // δεν εκτελείται.

        if (predicates != null && predicates.Count > 0)
        {
            foreach (var predicate in predicates)
            {
                query = query.Where(predicate); // εκτελείται.  Υπονοείται το AND
            }
        }

        int totalRecords = await query.CountAsync();
        
        int skip = (pageNumber - 1) * pageSize;

        var data = await query.OrderBy(u => u.Id) // παντα να υπάρχει ένα OrderBy πριν το Skip.
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
        
        return new PaginatedResult<User>(data, pageNumber, pageSize, totalRecords);
    }

    public async Task<UserTeacherReadOnlyDTO?> GetUserTeacherAsync(string? username)
    {
        var userTeacher = await _context.Users
            .Where(u => u.Username == username)
            .Include(u  => u.Teacher)
            .Select(u => new UserTeacherReadOnlyDTO
            {
                Id = u.Id,
                Username = u.Username,
                Password = u.Password,
                Email = u.Email,
                Firstname = u.Firstname,
                Lastname = u.Lastname,
                UserRole = u.UserRole.ToString()!,
                PhoneNumber = u.Teacher!.PhoneNumber,
                Institution = u.Teacher.Institution
            })
            .FirstOrDefaultAsync();
        Console.WriteLine("UserTeacher: " + userTeacher!.Firstname + ", " + userTeacher.Institution);
        return userTeacher;
    } 
}