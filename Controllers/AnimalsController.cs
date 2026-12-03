using Allatmenhely.Models;
using Allatmenhely.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Allatmenhely.Controllers
{
    [ApiController]
    [Route("animals")]
    public class AnimalsController : ControllerBase
    {
        private readonly AnimalshelterContext _adatbazis;

        public AnimalsController(AnimalshelterContext adatbazis)
        {
            _adatbazis = adatbazis;
        }

        [HttpPost("newAnimal")]
        public async Task<IActionResult> UjAllat(NewAnimalDto adatok)
        {
            try
            {
                var menhely = await _adatbazis.Shelters.FirstOrDefaultAsync(m => m.Id == adatok.ShelterId);
                if (menhely == null)
                {
                    return NotFound(new { message = "Nincs ilyen menhely.", result = "" });
                }

                var allat = new Animal();
                allat.Id = Guid.NewGuid();
                allat.Name = adatok.Name;
                allat.Species = adatok.Species;
                allat.Age = adatok.Age;
                allat.Weight = adatok.Weight;
                allat.RegTime = DateTime.Now;
                allat.ShelterId = adatok.ShelterId;

                _adatbazis.Animals.Add(allat);
                await _adatbazis.SaveChangesAsync();

                return StatusCode(201, new { message = "Az állat felvéve.", result = allat });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }

        [HttpGet("allAnimal")]
        public async Task<IActionResult> MindenAllat()
        {
            try
            {
                var allatok = await _adatbazis.Animals.ToListAsync();
                if (allatok.Count == 0)
                {
                    return NotFound(new { message = "Nincs állat.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = allatok });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> AzonositoAlapjan(Guid id)
        {
            try
            {
                var allat = await _adatbazis.Animals.FirstOrDefaultAsync(a => a.Id == id);
                if (allat == null)
                {
                    return NotFound(new { message = "Nincs ilyen állat.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = allat });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Modositas(Guid id, UpdateAnimalDto adatok)
        {
            try
            {
                var allat = await _adatbazis.Animals.FirstOrDefaultAsync(a => a.Id == id);
                if (allat == null)
                {
                    return NotFound(new { message = "Nincs ilyen állat.", result = "" });
                }

                var menhely = await _adatbazis.Shelters.FirstOrDefaultAsync(m => m.Id == adatok.ShelterId);
                if (menhely == null)
                {
                    return NotFound(new { message = "Nincs ilyen menhely.", result = "" });
                }

                allat.Name = adatok.Name;
                allat.Species = adatok.Species;
                allat.Age = adatok.Age;
                allat.Weight = adatok.Weight;
                allat.ShelterId = adatok.ShelterId;

                await _adatbazis.SaveChangesAsync();

                return Ok(new { message = "Az állat módosítva.", result = allat });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }

        [HttpDelete("deleteAnimal")]
        public async Task<IActionResult> AllatTorlese(Guid id)
        {
            try
            {
                var allat = await _adatbazis.Animals.FirstOrDefaultAsync(a => a.Id == id);
                if (allat == null)
                {
                    return NotFound(new { message = "Nincs ilyen állat.", result = "" });
                }

                _adatbazis.Animals.Remove(allat);
                await _adatbazis.SaveChangesAsync();

                return Ok(new { message = "Az állat törölve.", result = allat });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }
    }
}