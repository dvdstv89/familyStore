using Shared.Enums;

namespace Entidades.Entities.Catalogo
{
    public class Tag: MyEntity
    {
        public int Id { get; set; }

        public string Nombre { get; set; }
        // "Destacado", "Inicio", "Menu_Ropa"

        public TipoTag Tipo { get; set; }
        // "UI", "MENU", "PROMOCION"
        public ICollection<ItemTag> ItemTags { get; set; }
    }
}
