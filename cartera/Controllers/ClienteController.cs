using cartera.Dto.Mapper;
using cartera.Service;
using Microsoft.AspNetCore.Mvc;

namespace cartera.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController: ControllerBase
    {
        private readonly ClienteService _service;

        public ClienteController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCliente()
        {
            var clientes = await _service.ObtenerCliente();
            return Ok(clientes.toResponse());
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var cliente = await _service.ObtenerPorId(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return Ok(cliente.toResponse());
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Dto.Requets.ClienteRequets clienteRequest)
        {
            var cliente = clienteRequest.toEntity();
            var id = await _service.Crear(cliente);
            return CreatedAtAction(nameof(ObtenerPorId), new { id }, cliente.toResponse());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] Dto.Requets.ClienteRequets clienteRequest)
        {
            var cliente = await _service.ObtenerPorId(id);
            if (cliente == null)
            {
                return NotFound();
            }

            cliente = clienteRequest.toEntity();
            await _service.Actualizar(cliente);
            return Ok(cliente.toResponse());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _service.ObtenerPorId(id);
            if (cliente == null)
            {
                return NotFound();
            }

            await _service.Eliminar(id);
            return Ok(cliente.toResponse());
        }
    }
}
