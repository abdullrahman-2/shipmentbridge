using System;
using System.Collections.Generic;
using BussinesLayer.Dto;
using Domains.Models;

namespace BussinesLayer.Dto;

public partial class DtoShippmentStatus : BaseDto
{

    public Guid? ShippmentId { get; set; }

    public string? Notes { get; set; }

    public Guid CarrierId { get; set; }

   
 
}
