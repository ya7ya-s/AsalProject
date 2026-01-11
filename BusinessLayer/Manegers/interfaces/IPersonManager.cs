//using BusinessLayer.Models;
using BusinessLayer.Models;
namespace BusinessLayer.Manegers.interfaces
{
    public interface IPersonManager
    {
        Person? Get(int id);
        IEnumerable<Person> Get();
        void Create(Person person);
        void Delete(int id);
        void Update(int id, int age);
        
    }
}
