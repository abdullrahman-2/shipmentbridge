using BL.Services.Payment;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services.PayPalServices
{
    public class PaymentFactory  
    {
        IServiceProvider _serviceProvider;
        public PaymentFactory( IServiceProvider serviceProvider ) {
        
            _serviceProvider = serviceProvider;
        
        }

        public IPayPalService CreatePaymentGateway(string CountryCode) 
        {
            if (CountryCode == "US")
                return _serviceProvider.GetRequiredService<PayPalGateway>();
            else
                return _serviceProvider.GetRequiredService<PaymobGateway>()
            ;
        }
    }
}
