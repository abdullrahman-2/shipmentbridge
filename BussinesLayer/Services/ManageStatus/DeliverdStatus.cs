using BussinesLayer.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    public class DeliverdStatus : ShipmentStatusHandler
    {
        IShippmentStatus _shippmentStatus;
       IShipmentCommands _shippmentsCommands;
        public DeliverdStatus(IShippmentStatus shippmentStatus, IShipmentCommands shippmentsCommands)
        {
            _shippmentStatus = shippmentStatus;
            _shippmentsCommands = shippmentsCommands;
        }


        ShippmentStatusEnum TargetSate { get => ShippmentStatusEnum.Delivered; }

        ShippmentStatusEnum ShipmentStatusHandler.TargetSate => TargetSate;

        public async Task HandleStatusChange(DtoShippment shipment)
        {
             await _shippmentStatus.AddTraking(shipment.id, TargetSate);
            await _shippmentsCommands.ChangeStatus(shipment.id, (int)TargetSate);
        }
    }
}
