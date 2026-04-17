namespace Negocio.Util
{
    public class GenericMessage
    {
        private readonly string entity;
        public GenericMessage(string entity)
        {
            this.entity = entity;
        }

        public string NotFoundMesagge(int id)
        {
            return $"{entity} con id {id} no encontrado";
        }

        public string NotFoundMesaggeCount()
        {
            return $"No se encontraron {entity}s";
        }
    }
}
