using SchoolApp.Data;

namespace SchoolApp.Repositories;

public class UnitOfWork : IUnitOfWork
{

    private readonly SchoolAppDbContext context;
    
    public UnitOfWork(SchoolAppDbContext context)
    {
        this.context = context;
    }


    public UserRepository UserRepository { get { return new UserRepository(context); } } // αλλιώς => new (context);
    public TeacherRepository TeacherRepository => new (context);
    public StudentRepository StudentRepository => new (context);
    public CourseRepository CourseRepository => new (context);
    
    
    
    public async Task<bool> SaveChangesAsync()
    {
        return await context.SaveChangesAsync() > 0; // κανει commit και αυτόματα rollback αν αποτύχει.
    }
}