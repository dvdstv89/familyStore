namespace Shared.DTOs.Moneda
{
    public class MonedaDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } // USD, EUR, etc
        public string Nombre { get; set; }
    }
}
