namespace Entidades.Entities.Catalogo
{
    public class Categoria : MyEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }// "Ropa", "Electrónica"
        public int? PadreId { get; set; }
        public Categoria Padre { get; set; }
        public ICollection<Categoria> Hijos { get; set; }

        public ICollection<Item> Items { get; set; }
        public ICollection<CategoriaAtributo> AtributosConfigurados { get; set; }
    }
}