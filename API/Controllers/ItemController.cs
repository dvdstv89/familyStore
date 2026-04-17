using Microsoft.AspNetCore.Mvc;
using Negocio.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using Shared.ApiClient.Base;
using Shared.DTOs.Item;

namespace API.Controllers
{
    [ApiController]
    [Route("api/items")]
    [SwaggerTag("Gestión de Items")]
    public class ItemController : ControllerBase
    {
        private readonly IItemService itemService;

        public ItemController(IItemService itemService)
        {
            this.itemService = itemService;
        }


        /// <summary>
        /// Obtiene todos los items disponibles
        /// </summary>
        /// <returns>Lista de items</returns>
        [HttpGet]
        [SwaggerOperation(
            Summary = "Obtener todos los items",
            Description = "Retorna una lista completa de todos los items registrados en el sistema"
        )]
        [ProducesResponseType(typeof(ApiResponse<List<ItemDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> GetAll()
        {
            var result = await itemService.GetAllAsync();
            return Ok(ApiResponse<List<ItemDto>>.Ok(result));
        }


        /// <summary>
        /// Obtiene un item específico por su ID
        /// </summary>
        /// <param name="id">ID del item a consultar</param>
        /// <returns>Item encontrado</returns>
        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Obtener item por ID",
            Description = "Retorna un item específico basado en su ID único"
        )]
        [ProducesResponseType(typeof(ApiResponse<ItemDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> GetById(
            [SwaggerParameter(Description = "ID del item a consultar")] int id)
        {
            var item = await itemService.GetById(id);
            return Ok(ApiResponse<ItemDto>.Ok(item));
        }


        /// <summary>
        /// Crea un nuevo item
        /// </summary>
        /// <param name="dto">Datos del item a crear</param>
        /// <returns>ID del item creado</returns>
        [HttpPost]
        [SwaggerOperation(
            Summary = "Crear nuevo item",
            Description = "Crea un nuevo item con los datos proporcionados"
        )]
        [ProducesResponseType(typeof(ApiResponse<int>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Create(
            [SwaggerRequestBody(Description = "Datos del item a crear", Required = true)]
            CrearItemDto dto)
        {
            var id = await itemService.Create(dto);
            return Ok(ApiResponse<int>.Ok(id, "Item creado correctamente"));
        }


        /// <summary>
        /// Actualiza un item existente
        /// </summary>
        /// <param name="id">ID del item a actualizar</param>
        /// <param name="dto">Datos actualizados del item</param>
        /// <returns>Mensaje de confirmación</returns>
        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Actualizar item",
            Description = "Actualiza los datos de un item existente basado en su ID"
        )]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Update(
            [SwaggerParameter(Description = "ID del item a actualizar")] int id,
            [SwaggerRequestBody(Description = "Datos actualizados del item", Required = true)]
            ActualizarItemDto dto)
        {
            await itemService.Update(id, dto);
            return Ok(ApiResponse<string>.Ok("OK", "Item actualizado correctamente"));
        }


        /// <summary>
        /// Elimina un item
        /// </summary>
        /// <param name="id">ID del item a eliminar</param>
        /// <returns>Mensaje de confirmación</returns>
        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Eliminar item",
            Description = "Elimina un item del sistema basado en su ID"
        )]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Delete(
            [SwaggerParameter(Description = "ID del item a eliminar")] int id)
        {
            await itemService.Delete(id);
            return Ok(ApiResponse<string>.Ok("OK", "Item eliminado correctamente"));
        }
    }
}