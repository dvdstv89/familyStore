using Entidades.Entities.Catalogo;
using Shared.Enums;

namespace Entidades.Entities.Atributos
{
    public class DefinicionAtributo : MyEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; } // "Color", "Tamaño"
        public AtributoTipoDato TipoDato { get; set; }
        public ICollection<ValorAtributoItem> Valores { get; set; }
        public ICollection<CategoriaAtributo> Categorias { get; set; }
    }
}