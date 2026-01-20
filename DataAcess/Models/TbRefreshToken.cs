using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Models
{
   public class TbRefreshToken : BaseTable
    {
     
        public string Token { get; set; } = null!;


        public DateTime ExpiryDate { get; set; }


        public string UserId { get; set; } = null!;

       
    }
}
