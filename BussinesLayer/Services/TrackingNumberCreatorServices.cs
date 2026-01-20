using BussinesLayer.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services
{
    public interface ITrackingNumberCreatorServices {

        public double Create(DtoShippment dto);
    
    }
    public class TrackingNumberCreatorServices : ITrackingNumberCreatorServices
    {
        public double Create(DtoShippment dto)
        {
            return 24234;
        }
    }
}
