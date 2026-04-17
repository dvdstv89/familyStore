namespace Entidades.Entities.Seguridad
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
    }
}