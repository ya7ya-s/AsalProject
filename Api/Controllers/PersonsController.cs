using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Models;
using BusinessLayer.Manegers.interfaces;
namespace Api.Controllers;

using System.Data;
[ApiController]
[Route("[controller]")]
public class PersonsController : ControllerBase
{
    private readonly IPersonManager _personManager;
    private readonly ILogger<PersonsController> _logger;
    public PersonsController(IPersonManager personManager, ILogger<PersonsController> logger)
    {
        _personManager = personManager;
        _logger = logger;
    }
    [HttpGet(Name = "getPersons")]
    public IEnumerable<Person> GetPeople()
    {
        _logger.LogInformation($"[{DateTime.Now.TimeOfDay}] getPersons");
        return _personManager.Get();
    }

    [HttpPost(Name = "setPerson")]
    public IActionResult create(Person person)
    {
        if (person == null) return BadRequest();
        _personManager.Create(person);
        _logger.LogInformation($"[{DateTime.Now.TimeOfDay}] create --> [{person.id}] {person.name} ({person.age})");
        return Ok(new { message = "Created successfully!" });
    }

    [HttpDelete(Name = "DeletePerson")]
    public IActionResult Delete(int id)
    {
        //if (_personManager.Get(id) == null) return BadRequest(); 
        _personManager.Delete(id);
        _logger.LogInformation($"[{DateTime.Now.TimeOfDay}] delete --> Person Id[{id}]");
        return Ok(new { message = "deleted successfully" });

    }

    [HttpPatch(Name = "UpdatePerson")]
    public IActionResult update(int id, int age)
    {
        _personManager.Update(id, age);
        _logger.LogInformation($"[{DateTime.Now.TimeOfDay}] update --> Person[{id}] age to be ({age})");
        return Ok(new { message = "updated successfully" });
    }


}
