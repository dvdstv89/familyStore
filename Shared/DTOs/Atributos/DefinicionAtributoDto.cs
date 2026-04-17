using Shared.Enums;

namespace Shared.DTOs.Atributos
{
    public class DefinicionAtributoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public AtributoTipoDato TipoDato { get; set; }
    }
}
