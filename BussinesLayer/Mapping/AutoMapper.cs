using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Mapping
{
    public class AutoMapper : Imapper
    {

       private readonly Imapper _Imapper;
        public AutoMapper(Imapper imapper) {
        
            _Imapper = imapper;
        }

        public TDestination Map<Tsource, TDestination>()
        {
             return _Imapper.Map<Tsource, TDestination>();
        }
    }
}
