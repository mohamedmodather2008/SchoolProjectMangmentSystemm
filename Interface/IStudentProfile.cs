using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Interface
{
    public interface IStudentProfile:IGenric<StudentProfile>
    {
        public Task<List<StudentProfile>> GetAllProfilesWithstudent();
        public Task<StudentProfile> Getsingleprofile(int id);
    }
}
