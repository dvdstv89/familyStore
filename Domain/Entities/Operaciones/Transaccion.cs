using Entidades.Entities.Finanzas;
using Entidades.Entities.Personas;
using Shared.Enums;

namespace Entidades.Entities.Operaciones
{
    public class Transaccion
    {
        public int Id { get; set; }
        public TransactionType Tipo { get; set; } // Venta, servicio o gasto
        public DateTime Fecha { get; set; }
        public int? PersonaId { get; set; }
        public Persona? Persona { get; set; } 
        public decimal Total { get; set; }
        public int MonedaId { get; set; }
        public Moneda Moneda { get; set; }
        public TransactionStatus Estado { get; set; }
        public ICollection<LineaTransaccion> LineasTransaccion { get; set; } //Arreglo pantalón → 1 x 5 USD = 5 USD TODO EL TICKET
        public ICollection<Pago> Pagos { get; set; }
    }
}