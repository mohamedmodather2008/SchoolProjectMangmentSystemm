using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Interface
{
    public interface IStudent:IGenric<Student>
    {
        public Task<List<Student>> GetAllStudentinclodingDetails();
        public Task<Student> GetStudentDetailsById(int id);
    }
}
