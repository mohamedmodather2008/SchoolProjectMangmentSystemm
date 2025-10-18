using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Interface
{
    public interface ITeacher:IGenric<Teacher>
    {
        public Task<List<Teacher>> GetAllTeachers();
        public Task<Teacher> GetTeacherWithClass(int id);
    }
}
