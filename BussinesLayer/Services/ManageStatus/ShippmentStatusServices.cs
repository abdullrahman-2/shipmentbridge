
using AutoMapper; // Add this using directive for AutoMapper
using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using DataACessing.GenericRepo;
using DataACessing.GenericReposirtyClasses;
using Domain.Models;

namespace BussinesLayer.Services.ManageStatus
{
    // Assuming the Entity Model is TbShippmentStatus
    public interface IShippmentStatus : IGenericBl<TbShippmentStatus, DtoShippmentStatus>
    {
        public Task AddTraking(Guid GShippmetId, ShippmentStatusEnum Estatus);
    }
    public class ShippmentStatusServices : BaseService<TbShippmentStatus, DtoShippmentStatus>, IShippmentStatus
    {
        IMapper _mapper;
        ITableGeneric<TbShippmentStatus> _repo;
        IUserService _userService;
        public ShippmentStatusServices(IUnitOfWork unitOfWork, IMapper mapper, IUserService service, ITableGeneric<TbShippmentStatus> repo) : base(unitOfWork, mapper, service) {
        _repo = repo;
            _mapper = mapper;
            _userService = service;

        }

        public async Task AddTraking(Guid GShippmetId, ShippmentStatusEnum Estatus)
        {
            DtoShippmentStatus status = new DtoShippmentStatus();


            status.CarrierId = Guid.NewGuid();
            status.ShippmentId = GShippmetId;
            status.CurrentState = (int)Estatus;
              var Dbobject = _mapper.Map<DtoShippmentStatus,TbShippmentStatus>(status);

              await _repo.Add(Dbobject);


        }
    }
}