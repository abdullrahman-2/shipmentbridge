using System;
using System.Collections.Generic;
using BussinesLayer.Dto;
using Domains.Models;

namespace BussinesLayer.Dto;

public partial class DtoSubscriptionPackage : BaseDto
{

    public string PackageName { get; set; } = null!;

    public int ShippimentCount { get; set; }

    public double NumberOfKiloMeters { get; set; }

    public double TotalWeight { get; set; }

   

 }
