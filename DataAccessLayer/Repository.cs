using DataLayer.Repositories;

namespace DataLayer
{
    public class Repository<T> : IRepository<T> where T : class
    {
    private readonly AppDbContext context;
    public Repository(AppDbContext context)
    {
        this.context = context;
    }
    public void Create(T entity)
    {
        context.Set<T>().Add(entity);
        context.SaveChanges();
    }
    public void Delete(T entity)
    {
        context.Remove(entity);
        context.SaveChanges();
    }
    public IQueryable<T> GetAll()
    {
        return context.Set<T>();
    }

    public void Update(int id, int newAge)
        {
            var person = context.Persons.FirstOrDefault(x => x.id == id);

            person.age = newAge;
            context.SaveChanges();
        }
    
    }
}
