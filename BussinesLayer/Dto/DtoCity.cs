using System;
using System.Collections.Generic;
using AppResources;
using System.ComponentModel.DataAnnotations;
using BussinesLayer.Dto;
using Domains.Models;

namespace BussinesLayer.Dto;
public partial class DtoCity :BaseDto

{
    [Required(ErrorMessageResourceName = "NameArRequired", ErrorMessageResourceType = typeof(Messages), AllowEmptyStrings = false)]
    [StringLength(100, MinimumLength = 5, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType = typeof(Messages))]
    public string? CityAname { get; set; }
    [Required(ErrorMessageResourceName = "NameArRequired", ErrorMessageResourceType = typeof(Messages), AllowEmptyStrings = false)]
    [StringLength(100, MinimumLength = 5, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType = typeof(Messages))]
    public string? CityEname { get; set; }
    [Required(ErrorMessageResourceName = "CountryRequired", ErrorMessageResourceType = typeof(Messages), AllowEmptyStrings = false)]
    public Guid CountryId { get; set; }

    public string? CountryAname { get; set; }

    public string? CountryEname { get; set; }

  
}
