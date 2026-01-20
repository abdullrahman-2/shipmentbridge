using BussinesLayer.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    
        public class ReturnedStatus : ShipmentStatusHandler
        {
            IShippmentStatus _shippmentStatus;
            IShipmentCommands _shipment;
            public ReturnedStatus(IShippmentStatus shippmentStatus, IShipmentCommands shipment)
            {
                _shippmentStatus = shippmentStatus;
                _shipment = shipment;
            }


            ShippmentStatusEnum TargetSate { get => ShippmentStatusEnum.Returned; }

            ShippmentStatusEnum ShipmentStatusHandler.TargetSate => TargetSate;

            public async Task HandleStatusChange(DtoShippment shipment)
            {
                await _shippmentStatus.AddTraking(shipment.id, TargetSate);
                await _shipment.ChangeStatus(shipment.id, (int)TargetSate);
            }
        }
    }

