using System;
using System.Collections.Generic;
using Domains.Models;

namespace Domain.Models;

public partial class TbSetting  : BaseTable
{

     public int CurrentState { get; set; }
    public string CompanyName { get; set; }
    public string OfficialEmail { get; set; }
    public string SupportPhone { get; set; }
    public string Address { get; set; }

    public string AboutText { get; set; }
    public string BriefDescription { get; set; }

    public string FacebookUrl { get; set; }
 
}
