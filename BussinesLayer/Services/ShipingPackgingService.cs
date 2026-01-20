using AutoMapper;
using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using DataACessing.GenericRepo;
using DataACessing.GenericReposirtyClasses;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services
{
    public interface IPackgingTypes : IGenericBl<ShipingPackgingService, DtoShipingPackging> { 
    
    }
    public class ShipingPackgingService : BaseService<TbShippingPackging, DtoShipingPackging>, IPackgingTypes
    {
        public ShipingPackgingService(ITableGeneric<TbShippingPackging> repo, IMapper mapper,
             IUserService userService) : base(repo, mapper, userService)
        {

        }
    }
}
 