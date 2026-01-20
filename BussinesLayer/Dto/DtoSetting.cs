using AppResources;
using BussinesLayer.Dto;
using Domains.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BussinesLayer.Dto;

public partial class DtoSetting : BaseDto
{

     [Required(ErrorMessageResourceName = "RequiredField", ErrorMessageResourceType = typeof(Messages))]
    [StringLength(100)]
    public string CompanyName { get; set; }

     [Required(ErrorMessageResourceName = "RequiredField", ErrorMessageResourceType = typeof(Messages))]
    [EmailAddress(ErrorMessageResourceName = "InvalidEmail", ErrorMessageResourceType = typeof(Shipping))]
    public string OfficialEmail { get; set; }

     [Phone(ErrorMessageResourceName = "InvalidPhone", ErrorMessageResourceType = typeof(Shipping))]
    public string SupportPhone { get; set; }

    public string Address { get; set; }

    public string AboutText { get; set; }

     public string BriefDescription { get; set; }

     
    public string FacebookUrl { get; set; }


}
