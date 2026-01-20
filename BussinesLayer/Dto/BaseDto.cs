using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Dto
{
   public class BaseDto
    {
        public  Guid  id { set; get; }
        public int  CurrentState { set; get; }

        public Guid CreatedBy { set; get; }

        public DateTime CreatedDate { set; get; } = DateTime.Now;
    }
}
