namespace Shared.DTOs.Item
{
    public class ActualizarItemDto
    {
        public string Nombre { get; set; }
        public int? CategoriaId { get; set; }
        public bool Activo { get; set; }
    }
}
