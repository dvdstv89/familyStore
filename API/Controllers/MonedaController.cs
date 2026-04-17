using Microsoft.AspNetCore.Mvc;
using Negocio.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using Shared.ApiClient.Base;
using Shared.DTOs.Moneda;

namespace API.Controllers
{
    [ApiController]
    [Route("api/monedas")]
    [SwaggerTag("Gestión de Monedas")]
    public class MonedaController : ControllerBase
    {
        private readonly IMonedaService monedaService;

        public MonedaController(IMonedaService monedaService)
        {
            this.monedaService = monedaService;
        }


        /// <summary>
        /// Obtiene todos las monedas disponibles
        /// </summary>
        /// <returns>Lista de monedas</returns>
        [HttpGet]
        [SwaggerOperation(
            Summary = "Obtener todas las monedas",
            Description = "Retorna una lista completa de todas las monedas registradas en el sistema"
        )]
        [ProducesResponseType(typeof(ApiResponse<List<MonedaDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> GetAll()
        {
            var result = await monedaService.GetAllAsync();
            return Ok(ApiResponse<List<MonedaDto>>.Ok(result));
        }


        /// <summary>
        /// Obtiene una moneda específica por su ID
        /// </summary>
        /// <param name="id">ID de la moneda a consultar</param>
        /// <returns>Moneda encontrada</returns>
        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Obtener moneda por ID",
            Description = "Retorna una moneda específica basado en su ID único"
        )]
        [ProducesResponseType(typeof(ApiResponse<MonedaDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> GetById(
            [SwaggerParameter(Description = "ID de la moneda a consultar")] int id)
        {
            var monedaDto = await monedaService.GetById(id);
            return Ok(ApiResponse<MonedaDto>.Ok(monedaDto));
        }


        /// <summary>
        /// Crea una nueva moneda
        /// </summary>
        /// <param name="dto">Datos de la moneda a crear</param>
        /// <returns>ID de la moneda creada</returns>
        [HttpPost]
        [SwaggerOperation(
            Summary = "Crear nueva moneda",
            Description = "Crea una nueva moneda con los datos proporcionados"
        )]
        [ProducesResponseType(typeof(ApiResponse<int>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Create(
            [SwaggerRequestBody(Description = "Datos de la moneda a crear", Required = true)]
            GestionarMonedaDto dto)
        {
            var id = await monedaService.Create(dto);
            return Ok(ApiResponse<int>.Ok(id, "Moneda creada correctamente"));
        }


        /// <summary>
        /// Actualiza una moneda existente
        /// </summary>
        /// <param name="id">ID de la moneda a actualizar</param>
        /// <param name="dto">Datos actualizados de la moneda</param>
        /// <returns>Mensaje de confirmación</returns>
        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Actualizar moneda",
            Description = "Actualiza los datos de una moneda existente basado en su ID"
        )]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Update(
            [SwaggerParameter(Description = "ID de la moneda a actualizar")] int id,
            [SwaggerRequestBody(Description = "Datos actualizados de la moneda", Required = true)]
            GestionarMonedaDto dto)
        {
            await monedaService.Update(id, dto);
            return Ok(ApiResponse<string>.Ok("OK", "Moneda actualizada correctamente"));
        }


        /// <summary>
        /// Elimina una moneda
        /// </summary>
        /// <param name="id">ID de la moneda a eliminar</param>
        /// <returns>Mensaje de confirmación</returns>
        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Eliminar moneda",
            Description = "Elimina una moneda del sistema basado en su ID"
        )]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Delete(
            [SwaggerParameter(Description = "ID de la moneda a eliminar")] int id)
        {
            await monedaService.Delete(id);
            return Ok(ApiResponse<string>.Ok("OK", "Moneda eliminada correctamente"));
        }
    }
}