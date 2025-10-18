using Microsoft.EntityFrameworkCore;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Repo
{
    public class TeacherRepo : GenricRepo<Teacher>, ITeacher
    {
        private readonly AppDbContxt _db;
        public TeacherRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<List<Teacher>> GetAllTeachers()
        {
            var r = await _db.teachers.Include(v => v.Classes).ThenInclude(c => c.Students).Where(c=>c.Classes.Count>1).ToListAsync();
            return r;
        }

        public async Task<Teacher> GetTeacherWithClass(int id)
        {
            var r = await _db.teachers.Include(c => c.Classes).FirstOrDefaultAsync(g => g.Id == id);
            return r;
        }
    }
}
