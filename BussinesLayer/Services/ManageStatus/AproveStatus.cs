using BussinesLayer.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    public class AproveStatus : ShipmentStatusHandler
    {
        IShippmentStatus _shippmentStatus;
       IShipmentCommands _shippmentsCommands;

        public AproveStatus(IShippmentStatus shippmentStatus, IShipmentCommands shipment)
        {
            _shippmentStatus = shippmentStatus;
            _shippmentsCommands = shipment;
        }
         

        ShippmentStatusEnum   TargetSate {get => ShippmentStatusEnum.Approved;}

        ShippmentStatusEnum ShipmentStatusHandler.TargetSate => TargetSate;

        public async Task HandleStatusChange(DtoShippment shipment)
        {
            await _shippmentsCommands.Edit(shipment);
            await _shippmentStatus.AddTraking(shipment.id , TargetSate);
            await _shippmentsCommands.ChangeStatus(shipment.id,(int)TargetSate);
        }
    }
}
