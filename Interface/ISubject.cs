using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Interface
{
    public interface ISubject:IGenric<Subject>
    {
        public Task<List<Subject>> GetAllsubjects(int min);
    }
}
