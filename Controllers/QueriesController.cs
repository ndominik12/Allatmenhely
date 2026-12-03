using Allatmenhely.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Allatmenhely.Controllers
{
    [ApiController]
    [Route("queries")]
    public class QueriesController : ControllerBase
    {
        private readonly AnimalshelterContext _context;

        public QueriesController(AnimalshelterContext context)
        {
            _context = context;
        }

        [HttpGet("allSheltersWithAnimals")]
        public async Task<IActionResult> AllSheltersWithAnimals()
        {
            try
            {
                var shelters = await _context.Shelters.Include(s => s.Animals).ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = shelters });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpGet("allAnimalsWithShelter")]
        public async Task<IActionResult> AllAnimalsWithShelter()
        {
            try
            {
                var animals = await _context.Animals
                    .Join(_context.Shelters,
                        a => a.ShelterId,
                        s => s.Id,
                        (a, s) => new
                        {
                            a.Id,
                            a.Name,
                            a.Species,
                            a.Age,
                            a.Weight,
                            a.RegTime,
                            ShelterName = s.Name
                        })
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = animals });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpGet("animalsOfShelter")]
        public async Task<IActionResult> AnimalsOfShelter(Guid shelterId)
        {
            try
            {
                var shelter = await _context.Shelters
                    .Include(s => s.Animals)
                    .Where(s => s.Id == shelterId)
                    .FirstOrDefaultAsync();

                if (shelter == null)
                {
                    return NotFound(new { message = "A menhely nem található.", result = (object?)null });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = shelter });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpGet("animalCountByShelter")]
        public async Task<IActionResult> AnimalCountByShelter()
        {
            try
            {
                var counts = await _context.Shelters
                    .Select(s => new
                    {
                        ShelterName = s.Name,
                        AnimalCount = s.Animals.Count()
                    })
                    .OrderByDescending(x => x.AnimalCount)
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = counts });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }
    }
}