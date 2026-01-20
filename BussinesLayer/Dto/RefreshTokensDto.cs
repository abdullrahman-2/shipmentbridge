using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinesLayer.Dto
{
    public class RefreshTokensDto :BaseDto
    {
        public string Token { get; set; } = null!;


        public DateTime ExpiryDate { get; set; }


        public string UserId { get; set; } = null!;

        public int CurrentState { get; set; }

    }
}
