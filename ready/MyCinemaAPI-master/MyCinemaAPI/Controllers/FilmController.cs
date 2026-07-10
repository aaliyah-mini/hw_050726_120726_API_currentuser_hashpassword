using Microsoft.AspNetCore.Mvc;
using MyCinemaAPI.Database;
using MyCinemaAPI.Models;
using System.Threading.Tasks;

namespace MyFilmApi.Controllers
{
    [ApiController]
    [Route("api/films")]
    public class FilmController : ControllerBase
    {
        // /api/films
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var films = await FilmData.GetAllFilmsAsync();
            return Ok(films);
        }

        // /api/films/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var film = await FilmData.GetFilm(id);
            if (film == null)
                return NotFound($"Фильм с ID {id} не найден");
            return Ok(film);
        }

        // /api/films
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Film newFilm)
        {
            if (newFilm == null)
                return BadRequest("Тело запроса не может быть пустым");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int newId = await FilmData.AddFilmAsync(newFilm);
            newFilm.Id = newId;

            return CreatedAtAction(nameof(GetById), new { id = newId }, newFilm);
        }

        // DELETE /api/films/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await FilmData.DeleteFilmAsync(id);
            if (!deleted)
                return NotFound($"Фильм с ID {id} не найден");

            return NoContent(); 
        }

        //UPDATE /api/films/{id , FilmData}

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Film film)
        {
            if (id != film.Id)
            {
                return BadRequest($"ID в ссылке , не совпадает с ID сущности (Теле BODY)");
            }
            var findedFilm = await FilmData.GetFilm(id); //GetFilmByID
            if (findedFilm == null)
            {
                return NotFound($"Фильм с ID {id} , не найден в БД.");
            }
            if (findedFilm.Title == null || film.Title == null)
            {
                return BadRequest($"Наличие НАЗВАНИЯ у фильма {id} ОБЯЗАТЕЛЬНО !!!");
            }

            var success = await FilmData.UpdateFilmAsync(id, film);
            if (!success)
            {
                return BadRequest($"Найти фильм с ID {id} не удалось"); 
            }

            var edited_film = await FilmData.GetFilm(id); 
            return Ok(edited_film);

        }
    }
}