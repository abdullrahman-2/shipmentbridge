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
    public interface IRefreshToken : IGenericBl<TbRefreshToken,RefreshTokensDto>
    {
  
        public Task<bool> RefreshToken(RefreshTokensDto RefreshtokensDto);
    }


    public class RefreshTokenServices : BaseService<TbRefreshToken, RefreshTokensDto>, IRefreshToken
    {
        ITableGeneric<TbRefreshToken> _repo;
        IMapper _mapper;
        public RefreshTokenServices(ITableGeneric<TbRefreshToken> repo,IMapper mapper ,IUserService service) : base(repo,mapper,service) {

            _repo = repo;       
            _mapper = mapper;

        }


        public async Task<RefreshTokensDto> GetByToken(string token)
        {
            var refreshTokemn =await _repo.getFirsOrDefault(a => a.Token == token);

            return _mapper.Map<TbRefreshToken, RefreshTokensDto>(refreshTokemn);
        }

        public async Task<bool>  RefreshToken(RefreshTokensDto RefreshtokensDto)
        {

            var TokenList = await  _repo.GetList(e => e.UserId == RefreshtokensDto.UserId );
            foreach (var Token in TokenList) {

            await   _repo.ChangeStatus(Token.Id, Guid.Parse(RefreshtokensDto.UserId), 2);

            }
    var dbToken = _mapper.Map<RefreshTokensDto, TbRefreshToken>(RefreshtokensDto);
            
            dbToken.CreatedBy = Guid.NewGuid();
            dbToken.UpdatedBy = Guid.NewGuid();
            dbToken.UpdatedDate = DateTime.Now;
         await   _repo.Add(dbToken);
        
            return true;
        }
    }
}
