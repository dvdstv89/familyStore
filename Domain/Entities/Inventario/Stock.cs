using Entidades.Entities.Catalogo;

namespace Entidades.Entities.Inventario
{
    public class Stock : MyEntity
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public decimal Cantidad { get; set; }
    }
}