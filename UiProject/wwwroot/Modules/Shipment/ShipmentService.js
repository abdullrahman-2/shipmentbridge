

const ShipmentService =
{
    FormIds: {},
    GetModel: function () {
        const shipmentDto = {
            
             DelivryDate: new Date(new Date().setDate(new Date().getDate() + 3)).toISOString(),
            
            SenderId: "00000000-0000-0000-0000-000000000000",
            sender: {
                Id: "00000000-0000-0000-0000-000000000000",
                UserId: "00000000-0000-0000-0000-000000000000",
                SenderName: $('input[name="SenderName"]').val(),
                Email: $('input[name="Email"]').val(),
                Phone: $('input[name="Phone"]').val(),
                CityId: $('select[name="SenderCityId"]').val(),
                Address: $('input[name="Address"]').val(),
                Contact: $('input[name="Contact"]').val(),
                PostalCode: $('input[name="PostalCode"]').val(),
                OtherAdress: $('input[name="OtherAddress"]').val()
            },

            ReceiverId: "00000000-0000-0000-0000-000000000000",
            receiver: {
                Id: "00000000-0000-0000-0000-000000000000",
                UserId: "00000000-0000-0000-0000-000000000000",
                ReceiverName: $('input[name="ReciverName"]').val(),
                Email: $('input[name="ReciverEmail"]').val(),
                Phone: $('input[name="ReciverPhone"]').val(),
                CityId: $('select[name="ReciverCity"]').val(),
                Address: $('input[name="ReciverAddress"]').val(),
                Contact: $('input[name="ReciverContact"]').val(),
                PostalCode: $('input[name="ReciverPostalCode"]').val(),
                OtherAdress: $('input[name="ReciverOtherAddress"]').val()
            },

            ShippingTypeId: $('select[name="ShippingType"]').val(),
            ShippingPackgingId: $('select[name="PackageType"]').val() || null,

            Width: parseFloat($('input[name="Width"]').val()) || 0,
            Height: parseFloat($('input[name="Height"]').val()) || 0,
            Weight: parseFloat($('input[name="Weight"]').val()) || 0,
            Length: parseFloat($('input[name="Length"]').val()) || 0,

            PackageValue: parseFloat($('input[name="PackageValue"]').val()) || 0,
            ShippingRate: 0.0,
            ShipingDate: $('input[name="ShipingDate"]').val() ? new Date($('input[name="ShipingDate"]').val()).toISOString() : null,
            PaymentMethodId: null,
            UserSubscriptionId: null,
            TrackingNumber: null,
            ReferenceId: null
        };
       
        switch (this.FormIds.CurrentState) {

            case 2:
                shipmentDto.CarrierId = $('select[name="DeliveryManId"]').val() || null;
                break;
            case 3:
                shipmentDto.DelivryDate = $('input[name="DeliveryDate"]').val();
                break;
        }
        
        return shipmentDto;
    },
    FillShipmentForm: function (data) {
        this.FormIds = {
            Id: data.id,
            SenderId: data.sender?.id,
            ReciverId: data.receiver?.id,
            TrackingNumber: data.trackingNumber,
            ShippingRate: data.shippingRate,
            CurrentState: data.currentState
        };
        console.log("the data is ",data);
        $('input[name="SenderName"]').val(data.sender?.senderName || "");
        $('input[name="Email"]').val(data.sender?.email || "");
        $('input[name="Phone"]').val(data.sender?.phone || "");
         $('select[name="Sendercountry"]').val(data.sender?.countryId || "");
        ManagePageControls.fillCityDropdown('select[name="SenderCityId"]', data.sender?.countryId, data.sender?.cityId);
        $('input[name="Address"]').val(data.sender?.address || "");
        $('input[name="Contact"]').val(data.sender?.contact || "");
        $('input[name="PostalCode"]').val(data.sender?.postalCode || "");
        $('input[name="OtherAddress"]').val(data.sender?.otherAdress || "");

         $('input[name="ReciverName"]').val(data.receiver?.receiverName || "");
        $('input[name="ReciverEmail"]').val(data.receiver?.email || "");
        $('input[name="ReciverPhone"]').val(data.receiver?.phone || "");
         $('select[name="ReciverCountry"]').val(data.receiver?.countryId || "");
        ManagePageControls.fillCityDropdown('select[name="ReciverCity"]', data.receiver?.countryId, data.receiver?.cityId);
        $('input[name="ReciverAddress"]').val(data.receiver?.address || "");
        $('input[name="ReciverContact"]').val(data.receiver?.contact || "");
        $('input[name="ReciverPostalCode"]').val(data.receiver?.postalCode || "");
        $('input[name="ReciverOtherAddress"]').val(data.receiver?.otherAdress || "");
         $('select[name="ShippingType"]').val(data.shippingTypeId || "");
        $('select[name="PackageType"]').val(data.shippingPackgingId  || "");
        $('input[name="Width"]').val(data.width);
        $('input[name="Height"]').val(data.height);
        $('input[name="Weight"]').val(data.weight);
        $('input[name="Length"]').val(data.length);
        $('input[name="PackageValue"]').val(data.packageValue);
        $('input[name="TrackingNumber"]').val(data.trackingNumber ?? "");

        // Dates
        $('input[name="ShipingDate"]').val(new Date(data.shipingDate).toISOString().split("T")[0]);
        $('input[name="DelivryDate"]').val(new Date(data.delivryDate).toISOString().split("T")[0]);
       
        switch (data.currentState) {
            case 0:
                $("#mainButton").val("Approve").text("Approve");
                break;
            case 2:
                $("#deliveryManWrapper").show();
                $("#mainButton").val("Ready For Ship").text("Ready For Ship");
                break;
            case 3:
                $("#deliveryDateWrapper").show();
                $("#mainButton").val("Shipped").text("Shipped");
                break;
            case 4:
                $("#mainButton").val("Delivered").text("Delivered");
                $("#secandryButton").show();
                break;
        }
    },
    
    SaveForPaypal: function () {
        return new Promise((resolve, reject) => {
            let data = ShipmentService.GetModel();

            ApiClient.post("/api/Shipment/Create", data,
                function (response) {
                    resolve({ success: true, id: response.data });
                },
                function (xhr) {
                    if (xhr.status === 400) {
                        try {
                            let response = JSON.parse(xhr.responseText);
                            // نداء الدالة السحرية هنا
                            ShipmentService.HandleApiErrors(response.errors);
                        } catch (e) {
                            toastr.error("Format Error in Server Response");
                        }
                    } else {
                        toastr.error("Connection Error");
                    }
                    resolve({ success: false });
                }
            );
        });
    },
    EditShippment: function () {
        let data = ShipmentService.GetModel();
        data.Id = this.FormIds.Id;
        data.SenderId = this.FormIds.SenderId;
        data.ReceiverId = this.FormIds.ReciverId;
        data.TrackingNumber = this.FormIds.TrackingNumber;
        data.ShippingRate = this.FormIds.ShippingRate;
        data.ShippingPackgingId = this.shippingPackgingId;

        let self = this; // عشان نقدر ننادي HandleApiErrors جوه الـ callback

        ApiClient.post("/api/Shipment/Edit", data,
            function (response) {
                // حالة النجاح
                toastr.success('تم تحديث بيانات الشحنة بنجاح', 'عملية ناجحة');

                setTimeout(function () {
                    window.location.href = "/Shipment/list";
                }, 2000);
            },
            function (xhr) {
                // حالة الفشل
                console.error("Error details:", xhr);

                // 1. لو السيرفر باعت أخطاء Validation (Model State)
                if (xhr.status === 400 && xhr.responseJSON && xhr.responseJSON.errors) {
                    self.HandleApiErrors(xhr.responseJSON.errors);
                }
                // 2. لو فيه رسالة خطأ واحدة مباشرة
                else if (xhr.responseJSON && xhr.responseJSON.message) {
                    toastr.error(xhr.responseJSON.message, 'خطأ في التعديل');
                }
                 else {
                    toastr.error("حدث خطأ غير متوقع أثناء حفظ التعديلات", 'خطأ تقني');
                }
            }
        );
    },
    ChangeStatus: function (status) {
         let self = this;

        let data = ShipmentService.GetModel();
        data.id = this.FormIds.Id;
        data.senderId = this.FormIds.SenderId;
        data.receiverId = this.FormIds.ReciverId;
        data.trackingNumber = this.FormIds.TrackingNumber;
        data.shippingRate = this.FormIds.ShippingRate;
        data.currentState = status;

        ApiClient.post("/api/Shipment/ChangeStatus", data,
            function (response) {
                 toastr.success('تم تحديث حالة الشحنة بنجاح', 'تم بنجاح');

                window.location.href = "/admin/Shippment/list" 
                 
            },
            function (xhr) {
                console.error("Error details:", xhr);

                 if (xhr.status === 400 && xhr.responseJSON && xhr.responseJSON.errors) {
                    self.HandleApiErrors(xhr.responseJSON.errors);
                }
                else if (xhr.responseJSON && xhr.responseJSON.message) {
                    toastr.error(xhr.responseJSON.message, 'خطأ في التحديث');
                }
                else {
                    toastr.error("حدث خطأ غير متوقع", 'خطأ تقني');
                }
            }
        );
    },
    GetShipments: function (onSuccess, onError) {
        ApiClient.get(`/api/Shipment/shipments`, onSuccess, onError, true);
    },
    GetById: function (id, onSuccess, onError) {
        ApiClient.get(`/api/Shipment/${id}`, onSuccess, onError, true);
    },
    HandleApiErrors: function (errors) {
         $('.is-invalid').removeClass('is-invalid');

         if (!errors) return;

         $.each(errors, function (key, messages) {
        

             toastr.error(messages[0]);

     
            let inputName = key.includes('.') ? key.split('.').pop() : key;
            $(`input[name="${inputName}"], select[name="${inputName}"]`).addClass('is-invalid');
        });
    }
}