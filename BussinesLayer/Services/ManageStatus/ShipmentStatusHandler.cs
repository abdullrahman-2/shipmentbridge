using BussinesLayer.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    public interface ShipmentStatusHandler
    {
        public ShippmentStatusEnum TargetSate { get;  }
        public Task HandleStatusChange(DtoShippment shipment);


    }
}
