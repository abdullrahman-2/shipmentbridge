using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using DataACessing.GenericRepo;
using Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BussinesLayer.Services
{
    public interface Icarrier : IGenericBl<TbCarrier,DtoCarrier>
    {
    }
    public class CarrierServices : BaseService<TbCarrier,DtoCarrier> ,Icarrier
    {
        public CarrierServices(ITableGeneric<TbCarrier> repo,IMapper mapper ,IUserService service) : base(repo,mapper,service) { }
    }
}
