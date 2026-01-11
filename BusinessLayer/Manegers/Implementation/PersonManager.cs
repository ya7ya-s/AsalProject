using BusinessLayer.Manegers.interfaces;
using BusinessLayer.Models;
using DataLayer.Repositories;
using DataLayer.entities;
using AutoMapper;
using Microsoft.Extensions.Logging;
namespace BusinessLayer.Manegers.Implementation
{
    public class PersonManager : IPersonManager
    {
        private readonly IRepository<PersonEntity> repository;
        private readonly IMapper _mapper;
        private readonly ILogger<PersonManager> _logger;
        public PersonManager(
            IRepository<PersonEntity> repository,
            IMapper mapper,
            ILogger<PersonManager> logger)
        {
            this.repository = repository;
            this._mapper = mapper;
            this._logger = logger;
        }
        public void Create(Person person)
        {
            var e = _mapper.Map<PersonEntity>(person);
            repository.Create(e);
            _logger.LogInformation("create from personManager ");
        }
        public void Delete(int id)
        {
           
            var per = repository.GetAll().SingleOrDefault(x => x.id == id);
            if (per == null) throw new Exception("Person not found.");
            var e = _mapper.Map < PersonEntity >( per);
           repository.Delete(e);
            _logger.LogInformation("delete from personManager ");

        }

        // Person here should  be from BL 
        public Person Get(int id)
        {
            var e = repository.GetAll().SingleOrDefault(x => x.id == id);
            _logger.LogInformation("Get from personManager ");
            return _mapper.Map<Person>(e);
            

        }


        public IEnumerable<Person> Get()
        {
            var e = repository.GetAll().ToList();
            _logger.LogInformation("Get from personManager ");

            return _mapper.Map<IEnumerable<Person>>(e);
        }

        public void Update(int id, int newAge) { 
            var e = repository.GetAll().SingleOrDefault(x =>x.id == id);
            if (e == null) throw new Exception("Person not found");

            repository.Update(id, newAge);
            _logger.LogInformation("update from personManager ");

        }
    } 
}
