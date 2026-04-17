using AutoMapper;
using Entidades.Entities.Finanzas;
using Entidades.Interfaces;
using Negocio.Config;
using Negocio.Interfaces;
using Shared.DTOs.Moneda;

namespace Negocio.Services
{
    public class MonedaService : BaseNomencladorService<Moneda, MonedaDto, GestionarMonedaDto>, IMonedaService
    {    
        public MonedaService(IMonedaRepository monedaRepository, IMapper mapper, SistemaSettings sistemaSettings) 
            : base(monedaRepository, mapper, sistemaSettings, "Moneda")
        {           
        }
    }
}