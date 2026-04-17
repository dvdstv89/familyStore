namespace Entidades.Entities.Finanzas
{
    public class CashMovement
    {
        public int Id { get; set; }
        public bool IsIncome { get; set; }
        public decimal Amount { get; set; }
        public string Descripcion { get; set; }
        public DateTime Date { get; set; }
        public int? ReferenceId { get; set; }
    }
}