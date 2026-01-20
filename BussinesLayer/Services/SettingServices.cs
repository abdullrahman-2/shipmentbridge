using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BussinesLayer.Contrect;
using DataACessing.GenericRepo;
using Domain.Models;
using AutoMapper;
using BussinesLayer.Dto;

namespace BussinesLayer.Services
{

    
       
        public interface ISetting : IGenericBl<TbSetting, DtoSetting>
        {
            
        }

        public class SettingServices : BaseService<TbSetting, DtoSetting>, ISetting
        {
            public SettingServices(ITableGeneric<TbSetting> repo, IMapper mapper, IUserService service) : base(repo, mapper, service)
            {
                
            }
        }
    
}
