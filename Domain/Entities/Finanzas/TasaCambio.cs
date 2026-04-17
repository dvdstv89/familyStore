namespace Entidades.Entities.Finanzas
{
    public class TasaCambio
    {
        public int Id { get; set; }
        public int FromMonedaId { get; set; }
        public int ToMonedaId { get; set; }
        public decimal Rate { get; set; }
        public DateTime Date { get; set; }
    }
}