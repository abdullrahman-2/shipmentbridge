using AutoMapper;
using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using DataACessing.GenericRepo;
using DataACessing.GenericReposirtyClasses;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Services;

namespace BussinesLayer.Services.ManageStatus
{
    public interface IShipmentQuery : IGenericBl<TbShippment, DtoShippment>
    {
        public Task<DtoShippment> GetShippment(Guid id);

        public Task<PagedResult<DtoShippment>> GetShippmens(int currenPage, int Size, bool isUserData, ShippmentStatusEnum? status);
    }
    public class ShipmentQuery : BaseService<TbShippment, DtoShippment>, IShipmentQuery
    {
       
        IUserService _userService;
        ITableGeneric<TbShippment> _repo;
      
        public ShipmentQuery(IUnitOfWork unitOfWork, IMapper mapper,
                    IShippmentStatus shippmentStatus,
        ITableGeneric<TbShippment> repo,
            IUserService userService

         
            ) : base(repo, mapper, userService)
        {

      
            _userService = userService;
            _repo = repo;
         

        }
        public async Task<DtoShippment> GetShippment(Guid id)
        {

            // var userId = _userService.GetLoggedInUser();
            var listShipment = await _repo.GetList(

                 filter: x => x.Id == id,


                   selector: a => new DtoShippment
                   {
                       id = a.Id,
                       ShipingDate = a.ShipingDate,
                       DelivryDate = a.DelivryDate,
                       SenderId = a.SenderId,
                       ReceiverId = a.ReceiverId,
                       ShippingTypeId = a.ShippingTypeId,
                       ShippingPackgingId = a.ShipingPackgingId,
                       Width = a.Width,
                       Height = a.Height,
                       Weight = a.Weight,
                       Length = a.Length,
                       PackageValue = a.PackageValue,
                       ShippingRate = a.ShippingRate,
                       PaymentMethodId = a.PaymentMethodId,
                       UserSubscriptionId = a.UserSubscriptionId,
                       TrackingNumber = a.TrackingNumber,
                       ReferenceId = a.ReferenceId,
                       CurrentState = a.CurrentState,

                       Sender = new DtoUserSender
                       {
                           id = a.Sender.Id,
                           SenderName = a.Sender.SenderName,
                           Email = a.Sender.Email,
                           Phone = a.Sender.Phone,
                           CityId = a.Sender.CityId,
                           CountryId = a.Sender.City.CountryId,
                           Address = a.Sender.Address,
                           OtherAdress = a.Sender.OtherAdress,
                           Contact = a.Sender.Contact,
                           PostalCode = a.Sender.PostalCode

                       },
                       Receiver = new DtoUserReceiver
                       {
                           id = a.Receiver.Id,
                           ReceiverName = a.Receiver.ReceiverName,
                           Email = a.Receiver.Email,
                           Phone = a.Receiver.Phone,
                           CityId = a.Receiver.CityId,
                           CountryId = a.Receiver.City.CountryId,
                           Address = a.Receiver.Address,
                           OtherAdress = a.Receiver.OtherAdress,
                           Contact = a.Receiver.Contact,
                           PostalCode = a.Receiver.PostalCode

                       }
                   }
                     , orderBy: a => a.CreatedDate,
                   isDescending: true,

                     a => a.Sender, a => a.Receiver
                     , a => a.Sender.City,
                     a => a.Receiver.City,
                     a => a.Receiver.City.Country,
                     a => a.Sender.City.Country
                     );
            return  listShipment.FirstOrDefault();

        }


        public async Task<PagedResult<DtoShippment>> GetShippmens(int currenPage, int Size, bool isUserData, ShippmentStatusEnum? status)
        {

            int? statusInt = null;

            if (status != null)

                statusInt = (int)status;


            var userId = _userService.GetLoggedInUser();
            var listShipment = await _repo.GetPagedListAsync(



                currenPage,
                Size,
                 filter: x => (x.CreatedBy == userId || isUserData == false)

    // ربط شرطي الصلاحية والحالة بـ 'AND'
    &&

    // الجزء الثاني: شرط فلترة الحالة
    (statusInt == null || x.CurrentState == statusInt && x.CurrentState != 1)


    ,




                   selector: a => new DtoShippment
                   {
                       id = a.Id,
                       ShipingDate = a.ShipingDate,
                       DelivryDate = a.DelivryDate,
                       SenderId = a.SenderId,
                       ReceiverId = a.ReceiverId,
                       ShippingTypeId = a.ShippingTypeId,
                       ShippingPackgingId = a.ShipingPackgingId,
                       Width = a.Width,
                       Height = a.Height,
                       Weight = a.Weight,
                       Length = a.Length,
                       PackageValue = a.PackageValue,
                       ShippingRate = a.ShippingRate,
                       PaymentMethodId = a.PaymentMethodId,
                       UserSubscriptionId = a.UserSubscriptionId,
                       TrackingNumber = a.TrackingNumber,
                       ReferenceId = a.ReferenceId,
                       CurrentState = a.CurrentState,

                       Sender = new DtoUserSender
                       {
                           id = a.Sender.Id,
                           SenderName = a.Sender.SenderName,
                           Email = a.Sender.Email,
                           Phone = a.Sender.Phone,
                           CityId = a.Sender.CityId,
                           CountryId = a.Sender.City.CountryId

                       },
                       Receiver = new DtoUserReceiver
                       {
                           id = a.Receiver.Id,
                           ReceiverName = a.Receiver.ReceiverName,
                           Email = a.Receiver.Email,
                           Phone = a.Receiver.Phone,
                           CityId = a.Receiver.CityId,
                           CountryId = a.Receiver.City.CountryId

                       }
                   }
                     , orderBy: a => a.CreatedDate,
                   isDescending: true,

                     a => a.Sender, a => a.Receiver
                     , a => a.Sender.City,
                     a => a.Receiver.City,
                     a => a.Receiver.City.Country,
                     a => a.Sender.City.Country
                     );
            return listShipment;

        }





    }
}