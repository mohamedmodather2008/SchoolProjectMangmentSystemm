using Microsoft.EntityFrameworkCore;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Repo
{
    public class StudentprofileRepo : GenricRepo<StudentProfile>, IStudentProfile
    {
        private readonly AppDbContxt _db;
        public StudentprofileRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<List<StudentProfile>> GetAllProfilesWithstudent()
        {
            var r = await _db.StudentProfiles.Include(v => v.Student).ToListAsync();
            return r;
        }

        public async Task<StudentProfile> Getsingleprofile(int id)
        {
           var  r =await _db.StudentProfiles.Include(s=>s.Student).FirstOrDefaultAsync(c=>c.Id==id);
            return r;
        }
    }
}
