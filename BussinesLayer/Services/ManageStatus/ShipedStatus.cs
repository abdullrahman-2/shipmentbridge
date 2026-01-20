using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    public class  ShipedStatus : ShipmentStatusHandler
    {
        IShippmentStatus _shippmentStatus;
        IShipmentCommands _shipment;
        IUserService _user;

        public  ShipedStatus(IShippmentStatus shippmentStatus, IShipmentCommands shipment, IUserService userReceiver)
        {
            _shippmentStatus = shippmentStatus;
            _shipment = shipment;
            _user = userReceiver;
        }
        ShippmentStatusEnum TargetSate { get => ShippmentStatusEnum.Shipped; }

        ShippmentStatusEnum ShipmentStatusHandler.TargetSate => TargetSate;

        public async Task HandleStatusChange(DtoShippment shipment)
        {
            var userId = _user.GetLoggedInUser();

             await _shipment.UpdateWithFileds(x => {
                x.CurrentState = (int)TargetSate;
                x.DelivryDate = shipment.DelivryDate;
                x.CreatedBy = userId;
                x.CreatedDate = DateTime.UtcNow;

            }, shipment.id);

            await _shippmentStatus.AddTraking(shipment.id, TargetSate);
 

         

        }
    }
}
