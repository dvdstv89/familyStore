using Shared.DTOs.Atributos;
using Shared.Enums;

namespace Shared.DTOs.Item
{
    public class CrearItemDto
    {
        public string Nombre { get; set; }
        public int? CategoriaId { get; set; }
        public ItemType Tipo { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal? Costo { get; set; }
        public List<CrearValorAtributoItemDto> Atributos { get; set; }
      
    }
}