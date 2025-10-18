using Microsoft.EntityFrameworkCore;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Repo
{
    public class StudentRepo : GenricRepo<Student>, IStudent
    {
        private readonly AppDbContxt _db;
        public StudentRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<List<Student>> GetAllStudentinclodingDetails()
        {
            var r = await _db.Students.Include(p=>p.StudentProfile).Include(v => v.Class).Include(s => s.Subjects).ToListAsync();
            return r;
        }

        public async Task<Student> GetStudentDetailsById(int id)
        {
            var r = await _db.Students
                .Include(p => p.StudentProfile)
                .Include(v => v.Subjects)
                .Include(v => v.Subjects)
                .FirstOrDefaultAsync(v => v.Id == id);
            return r;
        }
    }
}
