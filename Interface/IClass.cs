using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Interface
{
    public interface IClass:IGenric<Class>
    {
        public Task<List<Class>> GetClassInfo();
        public Task<Class> Getclasswithstudent(int id);
    }
}
