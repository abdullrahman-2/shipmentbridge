using BussinesLayer.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Services
{
    public interface IRateCalculator {

        public decimal Calculate(DtoShippment dto);
    
    }
    public class RateCalculatorServices : IRateCalculator
    {
        public decimal Calculate(DtoShippment dto)
        {
            return 4;
        }
    }
}
