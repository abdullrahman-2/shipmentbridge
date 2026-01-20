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

namespace BussinesLayer.Services
{
    public interface ICountry : IGenericBl<TbCountry, DtoCountry>
    {
    }
    public class CountryServices  :BaseService<TbCountry, DtoCountry>, ICountry
    {
        public CountryServices(ITableGeneric<TbCountry> repo, IMapper mapper, IUserService service) : base(repo, mapper, service) { }
    }
}
