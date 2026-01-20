using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    public enum ShippmentStatusEnum
    {
        Deleted = 1,
        created = 0,
        Approved = 2,
        ReadyForShipment = 3,
        Shipped = 4,    
        Delivered = 5,
        Returned = 6

    }
}
