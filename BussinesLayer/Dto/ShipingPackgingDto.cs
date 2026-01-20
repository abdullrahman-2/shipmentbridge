using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // لازم تضيف دي
using AppResources; // تأكد من اسم النيم-سبيس الخاص بملفات الرسائل عندك

namespace BussinesLayer.Dto
{
    public class DtoShipingPackging : BaseDto
    {
        [Required(ErrorMessageResourceName = "NameArRequired", ErrorMessageResourceType = typeof(Messages))]
        [StringLength(100, MinimumLength = 3, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType = typeof(Messages))]
         public string? TbShippingPackgingAname { get; set; }

        [Required(ErrorMessageResourceName = "NameEnRequired", ErrorMessageResourceType = typeof(Messages))]
        [StringLength(100, MinimumLength = 3, ErrorMessageResourceName = "NameLenght", ErrorMessageResourceType = typeof(Messages))]
         public string? TbShippingPackgingEname { get; set; }
    }
}