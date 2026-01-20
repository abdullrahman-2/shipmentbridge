using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.ManageStatus
{
    public interface IShipmentStatusFactory
    {
       Task <ShipmentStatusHandler> GetShipmentStatusHandler(ShippmentStatusEnum status);
    }
    public class ShipmentStatusFactory : IShipmentStatusFactory
    {
        IServiceProvider _serviceProvider;

        public ShipmentStatusFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task <ShipmentStatusHandler> GetShipmentStatusHandler(ShippmentStatusEnum status)
        {
            return status switch
            {

                ShippmentStatusEnum.created => _serviceProvider.GetRequiredService<AproveStatus>(),
                ShippmentStatusEnum.Approved => _serviceProvider.GetRequiredService<ReadyForShipStatus>(),
                ShippmentStatusEnum.ReadyForShipment => _serviceProvider.GetRequiredService<ShipedStatus>(),
                ShippmentStatusEnum.Shipped => _serviceProvider.GetRequiredService<DeliverdStatus>(),
                ShippmentStatusEnum.Delivered => _serviceProvider.GetRequiredService<ReturnedStatus>(),

                _ => throw new NotImplementedException($"No handler implemented for status {status}"),

            };
         }
    }
}
