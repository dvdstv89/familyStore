using Entidades.Entities.Catalogo;
using Entidades.Entities.Personas;

namespace Entidades.Entities.Consignacion
{
    public class Consignment
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }// Dueño del producto
        public Persona Owner { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public decimal CommissionPercent { get; set; }// 20%
    }
}