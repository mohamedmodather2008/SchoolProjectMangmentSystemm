using Microsoft.EntityFrameworkCore;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Repo
{
    public class SubjectRepo : GenricRepo<Subject>, ISubject
    {
        private readonly AppDbContxt _db;
        public SubjectRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<List<Subject>> GetAllsubjects(int min)
        {
            var r = await _db.subjects.Include(v => v.Students).Where(b=>b.Students.Count>min).ToListAsync();
            return r;
        }
    }
}
