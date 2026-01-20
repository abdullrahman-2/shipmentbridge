 
using AutoMapper;
using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using DataACessing.GenericRepo;
using Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BussinesLayer.Services
{
    public interface Icity : IGenericBl<TbCity,DtoCity>
    {

    
        public Task<List<DtoCity>> getAllCities();  
        public Task<List<DtoCity>> getCitiesByCountryId(Guid CountryId);  
    

}
    public class CityServices : BaseService<TbCity, DtoCity>, Icity
    {
        IviewRepositry<VwCities> _IviewRepositry;

        IMapper _mapper;

        // تم إضافة IviewRepositry في الـ constructor 
        public CityServices(
            ITableGeneric<TbCity> repo,
            IMapper mapper,
            IUserService service,
            IviewRepositry<VwCities> IviewRepositry)
            : base(repo, mapper, service)
        {
            _IviewRepositry = IviewRepositry;
            _mapper = mapper;
        }

  
        public async Task<List<DtoCity>> getAllCities()
        {
            // تم استخدام await لدالة GetList
            var AllCities = await _IviewRepositry.GetList(a => a.CurrentState == 0);

            return _mapper.Map<List<VwCities>, List<DtoCity>>(AllCities);
        }

    
        public async Task<List<DtoCity>> getCitiesByCountryId(Guid CountryId)
        {
            // تم استخدام await لدالة GetList
            var city = await _IviewRepositry.GetList(a => a.CurrentState == 0 && a.CountryId == CountryId);

            return _mapper.Map<List<VwCities>, List<DtoCity>>(city);
        }
    }
}
     
    
