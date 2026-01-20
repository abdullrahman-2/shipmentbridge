using System;
using System.Collections.Generic;
using AppResources;
using System.ComponentModel.DataAnnotations;
using BussinesLayer.Dto;
using Domains.Models;

namespace BussinesLayer.Dto;
public partial class DtoCountry : BaseDto
{
    [Required(ErrorMessageResourceName = "NameArRequired", ErrorMessageResourceType = typeof(Messages), AllowEmptyStrings = false)]
    [StringLength(100, MinimumLength = 5, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType = typeof(Messages))]
    public string? CountryAname { get; set; }

    [Required(ErrorMessageResourceName = "NameEnRequired", ErrorMessageResourceType = typeof(Messages), AllowEmptyStrings = false)]
    [StringLength(100, MinimumLength = 5, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType = typeof(Messages))]
    public string? CountryEname { get; set; }

    

 }
