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
using Domains.Models;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BussinesLayer.Services
{
    public interface RefreshTokenRetreval 
    {
        public  Task< RefreshTokensDto> GetByToken(string token);
       
    }


    public class RefreshTokenRetrevalServices :  RefreshTokenRetreval
    {
        ITableGeneric<TbRefreshToken> _repo;
        IMapper _mapper;
        public RefreshTokenRetrevalServices(ITableGeneric<TbRefreshToken> repo,IMapper mapper ) { 

            _repo = repo;       
            _mapper = mapper;

        }


        public async Task< RefreshTokensDto> GetByToken(string token)
        {
            var refreshTokemn = await _repo.getFirsOrDefault(a => a.Token == token);

            return _mapper.Map<TbRefreshToken, RefreshTokensDto>(refreshTokemn);
        }

      
    }
}
