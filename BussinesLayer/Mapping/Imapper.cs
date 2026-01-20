

namespace BussinesLayer.Mapping
{
   public interface Imapper
    {
        public TDestination Map<Tsource, TDestination>();
    }
}
