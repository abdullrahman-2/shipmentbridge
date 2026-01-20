using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataACessing.GenericRepo;
using BussinesLayer.Contrect;
using Domains.Models;
using BussinesLayer.Mapping;
using AutoMapper;
using DataACessing.GenericReposirtyClasses;

  


namespace BussinesLayer.Services
{
    public class BaseService<T, Dto> : IGenericBl<T, Dto> where T : BaseTable
    {
        ITableGeneric<T> _repo;
        IMapper _mapper;
        IUserService _userService;
        IUnitOfWork _unitOfWork;

        public BaseService(ITableGeneric<T> repo, IMapper imapper, IUserService userService)
        {
            _repo = repo;
            _mapper = imapper;
            _userService = userService;
        }

        public BaseService(IUnitOfWork unitOfWork, IMapper imapper, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _repo = _unitOfWork.Repository<T>();
            _mapper = imapper;
            _userService = userService;
        }

         public async Task<List<Dto>> GetAll()
        {
            var list = await _repo.GetAll();
            return _mapper.Map<List<T>, List<Dto>>(list);
        }

         public async Task<Dto> GetById(Guid id)
        {
            var obj = await _repo.GetById(id);
            return _mapper.Map<T, Dto>(obj);
        }

         public async Task<bool> Add(Dto entity)
        {
            var DbObj = _mapper.Map<Dto, T>(entity);
            DbObj.CreatedBy = _userService.GetLoggedInUser();
            
            return await _repo.Add(DbObj);
        }

         public async Task<Guid> AddAndGetId(Dto entity)
        {
            var DbObj = _mapper.Map<Dto, T>(entity);
            DbObj.CreatedBy = _userService.GetLoggedInUser();

             return await _repo.AddAndGetId(DbObj);
        }

         public async Task<bool> Update(Dto entity)
        {
            var DbObj = _mapper.Map<Dto, T>(entity);
            DbObj.UpdatedBy = _userService.GetLoggedInUser();

            return await _repo.Update(DbObj);
        }

        public async Task<bool> UpdateWithFileds(Action<Dto> entityAction, Guid id)
        {
             Action<T> dbObj = (dbEntity) =>
            {
                 var dto = _mapper.Map<Dto>(dbEntity);

                 entityAction(dto);

                 _mapper.Map(dto, dbEntity);
            };

             return await _repo.UpdateWithFields(dbObj, id);
        }

         public async Task<bool> ChangeStatus(Guid id, int status = 1)
        {
            Guid userId = _userService.GetLoggedInUser();

            return await _repo.ChangeStatus(id, userId, status);
        }
    }
}