using System;
using System.Collections.Generic;
using Domains.Models;

namespace Domain.Models;

public partial class VwCities : BaseTable

{

    public string? CityAname { get; set; }

    public string? CityEname { get; set; }

    public Guid CountryId { get; set; }
    public string? CountryAname { get; set; }

    public string? CountryEname { get; set; }
   

  
}
