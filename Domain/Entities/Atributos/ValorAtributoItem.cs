using Entidades.Entities.Catalogo;

namespace Entidades.Entities.Atributos
{
    public class ValorAtributoItem : MyEntity
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public int DefinicionAtributoId { get; set; }
        public DefinicionAtributo DefinicionAtributo { get; set; }
        public string Valor { get; set; } // "Rojo", "XL"
    }
}