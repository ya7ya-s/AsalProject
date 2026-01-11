

namespace DataLayer.Repositories
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> GetAll();
        void Delete(T entity);
        void Create(T entity);
        public void Update(int id, int newAge);
    }
}
