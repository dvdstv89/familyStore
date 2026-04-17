using Entidades.Entities.Catalogo;
using Shared.Enums;

namespace Entidades.Entities.Inventario
{
    public class StockMovement
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public StockMovementType Type { get; set; }
        public decimal Cantidad { get; set; }
        public DateTime Date { get; set; }
        public int? ReferenceId { get; set; } // TransactionId
    }
}