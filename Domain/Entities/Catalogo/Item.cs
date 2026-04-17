using Entidades.Entities.Atributos;
using Shared.Enums;

namespace Entidades.Entities.Catalogo
{
    public class Item : MyEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }// "Arreglo pantalón", "Laptop Dell"
        public ItemType Tipo { get; set; } // Producto o Servicio

        public decimal PrecioVenta { get; set; } // USD
        public decimal? Costo { get; set; } // opcional

        public int? CategoryId { get; set; }
        public Categoria? Categoria { get; set; }       
      
        public ICollection<ValorAtributoItem> Atributos { get; set; }
        public ICollection<ItemTag> ItemTags { get; set; }
        public bool Activo { get; set; } = true;
    }
}
