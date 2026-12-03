using Allatmenhely.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Allatmenhely.Controllers
{
    [ApiController]
    [Route("queries")]
    public class QueriesController : ControllerBase
    {
        private readonly AnimalshelterContext _adatbazis;

        public QueriesController(AnimalshelterContext adatbazis)
        {
            _adatbazis = adatbazis;
        }

        [HttpGet("allSheltersWithAnimals")]
        public async Task<IActionResult> MenhelyekAllatokkal()
        {
            try
            {
                var menhelyek = await _adatbazis.Shelters
                    .Include(m => m.Animals)
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = menhelyek });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }

        [HttpGet("allAnimalsWithShelter")]
        public async Task<IActionResult> AllatokMenhellyel()
        {
            try
            {
                var allatok = await _adatbazis.Animals
                    .Join(
                        _adatbazis.Shelters,
                        allat => allat.ShelterId,
                        menhely => menhely.Id,
                        (allat, menhely) => new
                        {
                            Nev = allat.Name,
                            Faj = allat.Species,
                            MenhelyNeve = menhely.Name
                        })
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = allatok });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }

        [HttpGet("animalsOfShelter")]
        public async Task<IActionResult> MenhelyAllatai(Guid shelterId)
        {
            try
            {
                var menhely = await _adatbazis.Shelters
                    .Include(m => m.Animals)
                    .FirstOrDefaultAsync(m => m.Id == shelterId);

                if (menhely == null)
                {
                    return NotFound(new { message = "Nincs ilyen menhely.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = menhely });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }

        [HttpGet("animalCountByShelter")]
        public async Task<IActionResult> AllatokSzamaMenhelyenkent()
        {
            try
            {
                var darabszamok = await _adatbazis.Shelters
                    .Select(menhely => new
                    {
                        MenhelyNeve = menhely.Name,
                        AllatokSzama = menhely.Animals.Count()
                    })
                    .OrderByDescending(elem => elem.AllatokSzama)
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = darabszamok });
            }
            catch (Exception hiba)
            {
                return BadRequest(new { message = hiba.Message, result = "" });
            }
        }
    }
}