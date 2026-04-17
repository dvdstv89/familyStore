using Shared.Enums;

namespace Shared.DTOs.Tag
{
    public class TagDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public TipoTag Tipo { get; set; }
    }
}
