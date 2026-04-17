namespace Entidades.Entities.Seguridad
{
    public class UsuarioRol
    {
        public int UserId { get; set; }
        public Usuario Usuario { get; set; }
        public int RolId { get; set; }
        public Rol Rol { get; set; }
    }
}