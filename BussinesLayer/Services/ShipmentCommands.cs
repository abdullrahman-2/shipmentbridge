using AutoMapper;
using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using BussinesLayer.Services.ManageStatus;
using DataACessing.GenericRepo;
using DataACessing.GenericReposirtyClasses;
using Domain.Models;
using Domains;

namespace BussinesLayer.Services
{
    public interface IShipmentCommands  : IGenericBl<TbShippment, DtoShippment>
    {
        public Task Create(DtoShippment dto);
        public  Task Edit(DtoShippment dto);
    }
    public class ShipmentCommands : BaseService< TbShippment,DtoShippment>, IShipmentCommands
    {

        IUserSebderr _userSender;
        IUserReceiver _userReceiver;
        IRateCalculator _rateCalculator;
        ITrackingNumberCreatorServices _TrackingNumberCreatorServices;
        IUnitOfWork _unitOfWork;
        IUserService _userService;
        IShippmentStatus _shippmentStatus;
        public ShipmentCommands(IUnitOfWork unitOfWork, IMapper mapper,
                    IShippmentStatus shippmentStatus,
       
            IUserService userService,
            IUserService service, IUserReceiver
            userReceiver, IUserSebderr userSebderr,
            ITrackingNumberCreatorServices trackingNumberCreatorServices,
            IRateCalculator rateCalculator
            ) : base(unitOfWork, mapper, service)
        {

            _unitOfWork = unitOfWork;
            _rateCalculator = rateCalculator;
            _TrackingNumberCreatorServices = trackingNumberCreatorServices;
            _userReceiver = userReceiver;
            _userSender = userSebderr;
            _userService = userService;
        
            _shippmentStatus = shippmentStatus;

        }

        public async Task Create(DtoShippment dto)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                dto.ShippingRate = _rateCalculator.Calculate(dto);

                dto.TrackingNumber = _TrackingNumberCreatorServices.Create(dto);
                var userId = _userService.GetLoggedInUser();

                if (dto.SenderId == Guid.Empty)
                {
                    Guid gSenderId = await _userSender.AddAndGetId(dto.Sender);
                    dto.Sender.UserId = userId;

                    dto.SenderId = gSenderId;
                }
                // save receiver
                if (dto.ReceiverId == Guid.Empty)
                {
                    Guid gReciverId = await _userReceiver.AddAndGetId(dto.Receiver);
                    dto.Receiver.UserId = userId;

                    dto.ReceiverId = gReciverId;
                }
                Guid GShippmetId = await  AddAndGetId(dto);


                DtoShippmentStatus status = new DtoShippmentStatus();


                status.CarrierId = Guid.NewGuid();
                status.ShippmentId = GShippmetId;
                status.CurrentState = (int)ShippmentStatusEnum.created;




                await _shippmentStatus.Add(status);

                await _unitOfWork.commitAsync();
            }
            catch (Exception ex)
            {

                await _unitOfWork.RollBackAsync();
            }

        }

        public async Task Edit(DtoShippment dto)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                dto.ShippingRate = _rateCalculator.Calculate(dto);


                dto.Sender.id = dto.SenderId;




                await _userSender.Update(dto.Sender);


                dto.Receiver.id = dto.ReceiverId;


                await _userReceiver.Update(dto.Receiver);





                await this.Update(dto);
                await _unitOfWork.commitAsync();
            }
            catch (Exception ex)
            {

                await _unitOfWork.RollBackAsync();
            }

        }

    }
}
