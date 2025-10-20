using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonAPI.Data;
using PersonAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PersonAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly PersonDbContext _context;

        public PersonsController(PersonDbContext context)
        {
            _context = context;
        }

        // GET: api/persons?firstName=abc&lastName=xyz
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Person>>> GetPersons([FromQuery] string? firstName, [FromQuery] string? lastName)
        {
            var query = _context.Persons.AsQueryable();

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                query = query.Where(p => EF.Functions.Like(p.FirstName.ToLower(), $"%{firstName.ToLower()}%"));
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                query = query.Where(p => EF.Functions.Like(p.LastName.ToLower(), $"%{lastName.ToLower()}%"));
            }

            return await query.ToListAsync();
        }

        // GET: api/persons/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Person>> GetPerson(Guid id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person == null)
                return NotFound();

            return person;
        }

        // POST: api/persons
        [HttpPost]
        public async Task<ActionResult<Person>> CreatePerson(Person person)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPerson), new { id = person.Id }, person);
        }

        // PUT: api/persons/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePerson(Guid id, Person updatedPerson)
        {
            if (id != updatedPerson.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var person = await _context.Persons.FindAsync(id);
            if (person == null)
                return NotFound();

            person.FirstName = updatedPerson.FirstName;
            person.LastName = updatedPerson.LastName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/persons/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(Guid id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person == null)
                return NotFound();

            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
