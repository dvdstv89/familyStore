namespace Entidades.Entities.Finanzas
{
    public class Moneda : MyEntity
    {
        public int Id { get; set; }
        public string Codigo { get; set; } // USD, EUR, etc
        public string Nombre { get; set; }
    }
}