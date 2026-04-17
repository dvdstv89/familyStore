using Entidades.Entities.Operaciones;

namespace Entidades.Entities.DetalleServicio
{
    public class ServiceDetail
    {
        public int Id { get; set; }
        public int TransaccionId { get; set; }
        public Transaccion Transaccion { get; set; }
        public string Observaciones { get; set; }
    }
}