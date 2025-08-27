using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_CRUD.Server.Models;

namespace Proyecto_CRUD.Server.Controllers
{
    [Route("api/[controller]")] // Ruta: api/contacto
    [ApiController]
    public class ContactoController : ControllerBase
    {
        private readonly DbCsharpReactContext _dbContext;

        public ContactoController(DbCsharpReactContext context)
        {
            this._dbContext = context;
        }

        // GET: api/contacto/lista - Obtiene los contactos ordenados por ID descendente
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            // Ordena del contacto mas reciente al mas antiguo
            List<Contacto> lista = await _dbContext.Contactos.OrderByDescending(c => c.IdContacto).ToListAsync();
            return StatusCode(StatusCodes.Status200OK, lista);
        }

        // POST: api/contacto/guardar - Crea un nuevo contacto
        [HttpPost]
        [Route("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] Contacto request)
        {
            await _dbContext.Contactos.AddAsync(request);
            await _dbContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created, request);
        }

        // PUT: api/contacto/editar - Actualiza un contacto existente
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] Contacto request)
        {
            // Update() marca toda la entidad como modificada
            _dbContext.Contactos.Update(request);
            await _dbContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status200OK, request);
        }

        // DELETE: api/contacto/eliminar/{id} - Elimina un contacto por ID
        [HttpDelete]
        [Route("Eliminar/{id:int}")] // {id:int} valida que el parametro sea entero
        public async Task<IActionResult> Eliminar(int id)
        {
            Contacto contacto = await _dbContext.Contactos.FindAsync(id);
            _dbContext.Contactos.Remove(contacto);
            await _dbContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

    }
}
