using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Dto
{
    public class CreatePaymentRequest
    {
        public List<CartItemDto>  Items { get; set; }

        public decimal ShipingValue { get; set; }

    }
}
