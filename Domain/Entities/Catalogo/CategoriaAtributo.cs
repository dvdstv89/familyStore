using Entidades.Entities.Atributos;

namespace Entidades.Entities.Catalogo
{
    public class CategoriaAtributo : MyEntity
    {
        public int Id { get; set; }

        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public int DefinicionAtributoId { get; set; }
        public DefinicionAtributo DefinicionAtributo { get; set; }

        public bool EsObligatorio { get; set; } // 🔥 clave
    }
}
