using System;
using System.Collections.Generic;
using BussinesLayer.Dto;
using Domains.Models;

namespace BussinesLayer.Dto;

public partial class DtoUserSender : BaseDto
{

    public Guid UserId { get; set; }

    public string SenderName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Contact { get; set; }
    public string PostalCode { get; set; }

    public string? OtherAdress  { get; set; }

    public bool IsDeafult { get; set; }

    public Guid CityId { get; set; }

    public string Address { get; set; } = null!;

    public Guid CountryId { get; set; }

 
}
