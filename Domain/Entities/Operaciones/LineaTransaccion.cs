using Entidades.Entities.Catalogo;
using Shared.Enums;

namespace Entidades.Entities.Operaciones
{
    public class LineaTransaccion
    {
        //Arreglo pantalón → 1 x 5 USD = 5 USD
        public int Id { get; set; }
        public int TransaccionId { get; set; }
        public Transaccion Transaccion { get; set; }
        public int? ItemId { get; set; }
        public Item? Item { get; set; }      
        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }
        public decimal? DescuentoPorciento { get; set; }  // 🔥 DESCUENTO (%)     
        public MotivoDescuento? MotivoDescuento { get; set; }   // 🔥 Explicacion
        public decimal? DescuentoMonto { get; set; } // 🔥 Monto a descontar
        public decimal PrecioFinal { get; set; }// 🔥 PRECIO FINAL (después de descuentos)
        public decimal Total { get; set; }
    }
}