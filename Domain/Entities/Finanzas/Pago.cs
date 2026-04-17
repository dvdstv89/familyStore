using Entidades.Entities.Operaciones;
using Shared.Enums;

namespace Entidades.Entities.Finanzas
{
    public class Pago
    {
        //5 USD en efectivo
        public int Id { get; set; }
        public int TransaccionId { get; set; }
        public Transaccion Transaction { get; set; }
        public decimal Monto { get; set; }
        public int MonedaId { get; set; }
        public Moneda Moneda { get; set; }
        public MetodoPago Metodo { get; set; } // Efectivo, transferencia
        public DateTime Fecha { get; set; }
    }
}