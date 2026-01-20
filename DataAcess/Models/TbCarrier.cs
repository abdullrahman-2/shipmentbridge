using System;
using System.Collections.Generic;
using Domains;
using Domains.Models;

namespace Domain.Models;

public partial class TbCarrier : BaseTable
{

    public string CarrierName { get; set; } = null!;


    public virtual ICollection<TbShippment> TbShippments { get; set; } = new List<TbShippment>();
}
