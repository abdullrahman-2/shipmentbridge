
using BussinesLayer.Contrect;
using DataACessing.GenericReposirtyClasses;
using Domain.Models;
using DataACessing;
using Microsoft.Extensions.Logging;
using DataACessing.GenericRepo;
using Domains.Models;
using AutoMapper;
using BussinesLayer.Dto;

namespace BussinesLayer.Services
{
  
    public interface IShipmentType : IGenericBl<TbShippingType, DtoShippingType>
    {

    }
    public class ShipmentTypeServise : BaseService<TbShippingType, DtoShippingType>, IShipmentType
    {
        public ShipmentTypeServise(ITableGeneric<TbShippingType> repo, IMapper mapper, IUserService service) : base(repo, mapper, service) { }
    }
}