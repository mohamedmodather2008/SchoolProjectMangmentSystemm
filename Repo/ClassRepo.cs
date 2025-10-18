using Microsoft.EntityFrameworkCore;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Repo
{
    public class ClassRepo : GenricRepo<Class>, IClass
    {
        private readonly AppDbContxt _db;
        public ClassRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<List<Class>> GetClassInfo()
        {
            var r = await _db.classes.Include(c => c.Teacher).Include(v => v.Students).ToListAsync();
            return r;
        }

        public async Task<Class> Getclasswithstudent(int id)
        {
            var r = await _db.classes.Include(c => c.Students).FirstOrDefaultAsync(v => v.Id == id);
            return r;
        }
    }
}
