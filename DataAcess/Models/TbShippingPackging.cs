using System;
using System.Collections.Generic;
using Domains;
using Domains.Models;

namespace Domain.Models;

public partial class TbShippingPackging  : BaseTable
{

    public string? TbShippingPackgingAname { get; set; }

    public string? TbShippingPackgingEname { get; set; }

 
   

    public virtual ICollection<TbShippment> TbShippments { get; set; } = new List<TbShippment>();
}
