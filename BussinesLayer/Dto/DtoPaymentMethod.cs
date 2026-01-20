using System;
using System.Collections.Generic;
using BussinesLayer.Dto;
using Domains.Models;

namespace BussinesLayer.Dto;

public partial class DtoPaymentMethod : BaseDto
{

    public string? MethdAname { get; set; }

    public string? MethodEname { get; set; }

    public double? Commission { get; set; }

    

 }
