using Microsoft.AspNetCore.Mvc;
using Negocio.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using Shared.ApiClient.Base;
using Shared.DTOs.Item;
using Shared.DTOs.Tag;

namespace API.Controllers
{
    [ApiController]
    [Route("api/tags")]
    [SwaggerTag("Gestión de Tags")]
    public class TagController : ControllerBase
    {
        private readonly ITagService tagService;

        public TagController(ITagService tagService)
        {
            this.tagService = tagService;
        }


        /// <summary>
        /// Obtiene todos los tags disponibles
        /// </summary>
        /// <returns>Lista de tags</returns>
        [HttpGet]
        [SwaggerOperation(
            Summary = "Obtener todos los tags",
            Description = "Retorna una lista completa de todos los tags registrados en el sistema"
        )]
        [ProducesResponseType(typeof(ApiResponse<List<TagDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> GetAll()
        {
            var result = await tagService.GetAllAsync();
            return Ok(ApiResponse<List<TagDto>>.Ok(result));
        }


        /// <summary>
        /// Obtiene un tag específico por su ID
        /// </summary>
        /// <param name="id">ID del tag a consultar</param>
        /// <returns>Tag encontrado</returns>
        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Obtener tag por ID",
            Description = "Retorna un tag específico basado en su ID único"
        )]
        [ProducesResponseType(typeof(ApiResponse<ItemDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> GetById(
            [SwaggerParameter(Description = "ID del tag a consultar")] int id)
        {
            var tag = await tagService.GetById(id);
            return Ok(ApiResponse<TagDto>.Ok(tag));
        }


        /// <summary>
        /// Crea un nuevo tag
        /// </summary>
        /// <param name="dto">Datos del tag a crear</param>
        /// <returns>ID del tag creado</returns>
        [HttpPost]
        [SwaggerOperation(
            Summary = "Crear nuevo tag",
            Description = "Crea un nuevo tag con los datos proporcionados"
        )]
        [ProducesResponseType(typeof(ApiResponse<int>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Create(
            [SwaggerRequestBody(Description = "Datos del tag a crear", Required = true)]
            GestionarTagDto dto)
        {
            var id = await tagService.Create(dto);
            return Ok(ApiResponse<int>.Ok(id, "Tag creado correctamente"));
        }


        /// <summary>
        /// Actualiza un tag existente
        /// </summary>
        /// <param name="id">ID del tag a actualizar</param>
        /// <param name="dto">Datos actualizados del tag</param>
        /// <returns>Mensaje de confirmación</returns>
        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Actualizar tag",
            Description = "Actualiza los datos de un tag existente basado en su ID"
        )]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Update(
            [SwaggerParameter(Description = "ID del tag a actualizar")] int id,
            [SwaggerRequestBody(Description = "Datos actualizados del tag", Required = true)]
            GestionarTagDto dto)
        {
            await tagService.Update(id, dto);
            return Ok(ApiResponse<string>.Ok("OK", "Tag actualizado correctamente"));
        }


        /// <summary>
        /// Elimina un tag
        /// </summary>
        /// <param name="id">ID del tag a eliminar</param>
        /// <returns>Mensaje de confirmación</returns>
        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Eliminar tag",
            Description = "Elimina un tag del sistema basado en su ID"
        )]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        [ProducesResponseType(typeof(ApiResponse<string>), 401)]
        [ProducesResponseType(typeof(ApiResponse<string>), 500)]
        public async Task<IActionResult> Delete(
            [SwaggerParameter(Description = "ID del tag a eliminar")] int id)
        {
            await tagService.Delete(id);
            return Ok(ApiResponse<string>.Ok("OK", "Tag eliminado correctamente"));
        }
    }
}