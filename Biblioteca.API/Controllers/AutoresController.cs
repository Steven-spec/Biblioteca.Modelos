using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Modelos;

namespace Biblioteca.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {
        private readonly BibliotecaAPIContext _context;

        public AutoresController(BibliotecaAPIContext context)
        {
            _context = context;
        }

        // GET: api/Autores
        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Autor>>>> GetAutores()
        {
            try
            {
                var data = await _context.Autores.ToListAsync();
                return ApiResult<List<Autor>>.Ok(data);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Autor>>.Fail(ex.Message);
            }
        }

        // GET: api/Autores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Autor>>> GetAutor(int id)
        {
            try
            {
                var autor = await _context
                    .Autores
                    .Include(a => a.Libros)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (autor == null)
                {
                    return ApiResult<Autor>.Fail("Datos no encontrados");
                }

                return ApiResult<Autor>.Ok(autor);
            }
            catch (Exception ex)
            {
                return ApiResult<Autor>.Fail(ex.Message);
            }
        }

        // PUT: api/Autores/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<Autor>>> PutAutor(int id, Autor autor)
        {
            if (id != autor.Id)
            {
                return ApiResult<Autor>.Fail("No coinciden los identificadores");
            }

            _context.Entry(autor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!AutorExists(id))
                {
                    return ApiResult<Autor>.Fail("Datos no encontrados");
                }
                else
                {
                    return ApiResult<Autor>.Fail(ex.Message);
                }
            }

            return ApiResult<Autor>.Ok(null);
        }

        // POST: api/Autores
        [HttpPost]
        public async Task<ActionResult<ApiResult<Autor>>> PostAutor(Autor autor)
        {
            try
            {
                _context.Autores.Add(autor);
                await _context.SaveChangesAsync();

                return ApiResult<Autor>.Ok(autor);
            }
            catch (Exception ex)
            {
                return ApiResult<Autor>.Fail(ex.Message);
            }
        }

        // DELETE: api/Autores/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<Autor>>> DeleteAutor(int id)
        {
            try
            {
                var autor = await _context.Autores.FindAsync(id);
                if (autor == null)
                {
                    return ApiResult<Autor>.Fail("Datos no encontrados");
                }

                _context.Autores.Remove(autor);
                await _context.SaveChangesAsync();

                return ApiResult<Autor>.Ok(null);
            }
            catch (Exception ex)
            {
                return ApiResult<Autor>.Fail(ex.Message);
            }
        }

        private bool AutorExists(int id)
        {
            return _context.Autores.Any(e => e.Id == id);
        }
    }
}