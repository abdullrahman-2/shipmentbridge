using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // ضفنا دي عشان الفاليديشن يشتغل
using AppResources; // تأكد إن ده اسم النيم-سبيس اللي فيه ملف الـ Messages

namespace BussinesLayer.Dto;

public partial class DtoShippment : BaseDto
{
    [Required(ErrorMessageResourceName = "ShippingDateRequired", ErrorMessageResourceType = typeof(Messages))]
    public DateTime ShipingDate { get; set; }

    [Required(ErrorMessageResourceName = "DeliveryDateRequired", ErrorMessageResourceType = typeof(Messages))]
    public DateTime DelivryDate { get; set; }

    [Required(ErrorMessageResourceName = "SenderRequired", ErrorMessageResourceType = typeof(Messages))]
    public Guid SenderId { get; set; }

    public Guid? ShippingPackgingId { get; set; }

    [Required(ErrorMessageResourceName = "ReceiverRequired", ErrorMessageResourceType = typeof(Messages))]
    public Guid ReceiverId { get; set; }

    [Required(ErrorMessageResourceName = "ShippingTypeRequired", ErrorMessageResourceType = typeof(Messages))]
    public Guid ShippingTypeId { get; set; }

    [Range(0.1, 500, ErrorMessageResourceName = "InvalidWidth", ErrorMessageResourceType = typeof(Messages))]
    public double Width { get; set; }

    [Range(0.1, 500, ErrorMessageResourceName = "InvalidHeight", ErrorMessageResourceType = typeof(Messages))]
    public double Height { get; set; }

    [Required(ErrorMessageResourceName = "WeightRequired", ErrorMessageResourceType = typeof(Messages))]
    [Range(0.1, 2000, ErrorMessageResourceName = "InvalidWeight", ErrorMessageResourceType = typeof(Messages))]
    public double Weight { get; set; }

    [Range(0.1, 500, ErrorMessageResourceName = "InvalidLength", ErrorMessageResourceType = typeof(Messages))]
    public double Length { get; set; }

    [Required(ErrorMessageResourceName = "PackageValueRequired", ErrorMessageResourceType = typeof(Messages))]
    public decimal PackageValue { get; set; }

    public decimal ShippingRate { get; set; }

    public Guid? PaymentMethodId { get; set; }

    public Guid? UserSubscriptionId { get; set; }

    public double? TrackingNumber { get; set; }

    public Guid? ReferenceId { get; set; }

    public Guid? CarrierId { get; set; }

 
    public virtual DtoUserReceiver Receiver { get; set; } = null!;

    public virtual DtoUserSender Sender { get; set; } = null!;

 
    public virtual ICollection<DtoShippmentStatus> ShippmentStatuses { get; set; } = new List<DtoShippmentStatus>();
}