using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BussinesLayer.Dto;
using Domains.Models;
using AppResources;
namespace BussinesLayer.Dto;

public partial class DtoShippingType : BaseDto
{

    [Required(ErrorMessageResourceName = "NameArRequired", ErrorMessageResourceType =typeof(Messages),AllowEmptyStrings =false)]
    [StringLength(100, MinimumLength = 5, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType =typeof(Messages))]
    public string? ShippingTypeAname { get; set; }
    [Required(ErrorMessageResourceName = "NameEnRequired", ErrorMessageResourceType = typeof(Messages), AllowEmptyStrings = false)]
    [StringLength( 100 ,MinimumLength =5, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType = typeof(Messages))]

    public string? ShippingTypeEname { get; set; }
    [Required(ErrorMessageResourceName = "FactorRequired", ErrorMessageResourceType = typeof(Shipping), AllowEmptyStrings = false)]
    [Range(0.20,10,ErrorMessageResourceName = "FactorRange", ErrorMessageResourceType = typeof(Shipping))]
    public double ShippingFactor { get; set; }

   

 }
