using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using DataACessing.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    public class ReadyForShipStatus : ShipmentStatusHandler
    {
        IShippmentStatus _shippmentStatus;
        IShipmentCommands _ShipmentCommands;
        IUserService _user;

        public ReadyForShipStatus(IShippmentStatus shippmentStatus, IShipmentCommands ShipmentCommandst, IUserService userReceiver)
        {
            _shippmentStatus = shippmentStatus;
             
            _ShipmentCommands = ShipmentCommandst;
            _user  = userReceiver;
        }
        ShippmentStatusEnum TargetSate { get => ShippmentStatusEnum.ReadyForShipment; }

        ShippmentStatusEnum ShipmentStatusHandler.TargetSate => TargetSate;

        public async Task HandleStatusChange(DtoShippment shipment)
        {
            var userId =  _user.GetLoggedInUser();
            await _ShipmentCommands.UpdateWithFileds(x => {
                x.CurrentState = (int)TargetSate;
                x.CarrierId = shipment.CarrierId;
                x.CreatedBy = userId;
                
                
            },shipment.id);
         
        }
    }
}
