namespace Shared.DTOs.Atributos
{
    public class ValorAtributoItemDto
    {
        public int Id { get; set; }

        public int ItemId { get; set; }

        public int DefinicionAtributoId { get; set; }

        public string NombreAtributo { get; set; }

        public string Valor { get; set; }
    }
}
