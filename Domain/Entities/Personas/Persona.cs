using Entidades.Entities.Operaciones;
using Shared.Enums;

namespace Entidades.Entities.Personas
{
    public class Persona
    {
        public int Id { get; set; }// PK
        public string Nombre { get; set; }// OBLIGATORIO
        public TipoPersona Tipo { get; set; }// Cliente, proveedor, técnico
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Observacion { get; set; }
        public ICollection<Transaccion> Transacciones { get; set; }
    }
}