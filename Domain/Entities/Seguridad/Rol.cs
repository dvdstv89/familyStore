namespace Entidades.Entities.Seguridad
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public ICollection<RolPermiso> RolePermissions { get; set; }
    }
}