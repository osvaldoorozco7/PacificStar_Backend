using Microsoft.AspNetCore.Mvc;
using PacificStarBackend.DTO.Request;
using PacificStarBackend.Models;
using PacificStarBackend.Service;

namespace PacificStarBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BitacoraController : ControllerBase
    {
        private readonly IBitacoraService _service;
        private readonly IUnidadService _unidadService;

        public BitacoraController(IBitacoraService service, IUnidadService unidadService)
        {
            _service = service;
            _unidadService = unidadService;
        }

        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin, [FromQuery] int? numeroUnidad, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            // Validar paginación
            if (page < 1)
                page = 1;

            if (pageSize < 1)
                pageSize = 50;

            if (pageSize > 100)
                pageSize = 100;

            var resultado = await _service.ObtenerPaginadas(
                fechaInicio,
                fechaFin,
                numeroUnidad,
                page,
                pageSize
            );

            return Ok(resultado);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var bitacora = await _service.ObtenerPorId(id);

            if (bitacora == null)
                return NotFound();

            return Ok(bitacora);
        }

        [HttpPost("{saveBitacora}")]
        public async Task<IActionResult> Post(CrearBitacoraRequest BitacoraDTO)
        {
            var bitacora = new Bitacora
            {
                NumeroUnidad = BitacoraDTO.NumeroUnidad,
                HorasMotor = BitacoraDTO.HorasMotor,
                NivelCombustible = BitacoraDTO.NivelCombustible,
                HoraEncendido = BitacoraDTO.HoraEncendido,
                TempInicial = BitacoraDTO.TempInicial,
                TempFinal = BitacoraDTO.TempFinal,
                Fecha = BitacoraDTO.Fecha
            };

            var unidad = new Unidad
            {
                NumeroUnidad = BitacoraDTO.NumeroUnidad,
                HorasMotor = BitacoraDTO.HorasMotor
            };

            var updateUnidad = await _unidadService.Actualizar(
                BitacoraDTO.NumeroUnidad,
                unidad
            );

            if (!updateUnidad)
            {
                return NotFound($"No se encontró la unidad {BitacoraDTO.NumeroUnidad}");
            }

            var resultado = await _service.Crear(bitacora);

            return Ok(resultado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Bitacora bitacora)
        {
            var actualizado = await _service.Actualizar(id, bitacora);

            if (!actualizado)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Eliminar(id);

            if (!eliminado)
                return NotFound();

            return NoContent();
        }
    }
}