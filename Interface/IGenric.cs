namespace SchoolProjectMangmentSystemm.Interface
{
    public interface IGenric<T> where T : class
    {
        public Task Add(T item);
        public Task Remove(int id);
        public Task<T> GetById(int id);
        public Task update(T item);

        public Task<List<T>> GetAll();  
    }
}
