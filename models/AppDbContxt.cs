using Microsoft.EntityFrameworkCore;

namespace SchoolProjectMangmentSystemm.models
{
    public class AppDbContxt : DbContext
    {
        public AppDbContxt(DbContextOptions <AppDbContxt> options) : base(options)
        {
        }

       public DbSet<Student> Students { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<Teacher> teachers { get; set; }
        public DbSet<Class> classes { get; set; }
        public DbSet<Subject> subjects { get; set; }
    }
}
