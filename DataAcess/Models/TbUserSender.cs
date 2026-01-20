using System;
using System.Collections.Generic;
using Domains;
using Domains.Models;

namespace Domain.Models;

public partial class TbUserSender : BaseTable
{

    public Guid UserId { get; set; }

    public string SenderName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public Guid CityId { get; set; }

    public string Address { get; set; } = null!;


    public string? Contact { get; set; }
    public string PostalCode { get; set; } = null!;

    public string? OtherAdress { get; set; }

    bool IsDeafult { get; set; }

    public virtual TbCity City { get; set; } = null!;

    public virtual ICollection<TbShippment> TbShippments { get; set; } = new List<TbShippment>();
}
