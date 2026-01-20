using System;
using System.Collections.Generic;
using BussinesLayer.Dto;
using Domains.Models;

namespace BussinesLayer.Dto;

public partial class DtoUserReceiver : BaseDto
{

    public Guid UserId { get; set; }

    public string ReceiverName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public Guid CityId { get; set; }

    public string Address { get; set; } = null!;

    public string? Contact { get; set; }
    public string PostalCode { get; set; } = null!;

    public string? OtherAdress { get; set; }

    public Guid CountryId { get; set; }

 
 
}
