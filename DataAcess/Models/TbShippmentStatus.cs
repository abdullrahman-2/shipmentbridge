using System;
using System.Collections.Generic;
using Domains;
using Domains.Models;

namespace Domain.Models;

public partial class TbShippmentStatus : BaseTable
{

 

    public string? Notes { get; set; }

    public Guid ShippmentId { get; set; }



    public Guid CarrierId { get; set; }

    public virtual TbShippment? Shippment { get; set; }
}
