const baseUrl = 'https://localhost:7041';

// إعدادات افتراضية للتوستر عشان شكلها يكون ثابت
toastr.options = {
    "closeButton": true,
    "progressBar": true,
    "positionClass": "toast-top-center",
    "timeOut": "4000"
};

const paypalButtons = window.paypal.Buttons({
    async createOrder() {
        try {
            const result = await ShipmentService.SaveForPaypal();

            if (!result || !result.success) {
                 toastr.error('فشل في حفظ بيانات الشحنة، برجاء مراجعة البيانات', 'خطأ!');
                return;
            }

            const response = await fetch(`${baseUrl}/api/orders`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    items: [{
                        ProductName: "Shipping Service",
                        Description: "Payment for Shipment ID: " + result.id,
                        id: String(result.id),
                        Price: ShipmentService.GetModel().PackageValue || 1,
                        Quantity: 1
                    }]
                })
            });

            if (!response.ok) {
                toastr.error('حدث خطأ في الاتصال بسيرفر PayPal', 'خطأ تقني');
                return;
            }

            const orderData = await response.json();
            const paypalOrderId = orderData.id || orderData.Id;

            if (!paypalOrderId) {
                toastr.warning('لم يتم استلام معرف العملية من PayPal', 'تنبيه');
                return;
            }

            return paypalOrderId;

        } catch (e) {
            console.error("Detailed Error:", e);
            toastr.error('عذراً، حدث خطأ غير متوقع', 'خطأ نظام');
        }
    },

    async onApprove(data, actions) {
        try {
             toastr.info('جاري تأكيد عملية الدفع...', 'لحظة واحدة');

            const response = await fetch(`${baseUrl}/api/orders/${data.orderID}/capture`, {
                method: "POST",
                headers: { "Content-Type": "application/json" }
            });

            if (response.ok) {
                const captureData = await response.json();

                // ✅ نجاح العملية
                toastr.success('تمت عملية الدفع والحفظ بنجاح!', 'تم بنجاح');

                 setTimeout(() => {
                    window.location.href = "/shipment/list";
                }, 1500);

            } else {
                toastr.error('فشل تأكيد الدفع من البنك، برجاء المحاولة لاحقاً', 'فشل العملية');
            }
        } catch (error) {
            console.error("Capture Error:", error);
            toastr.error('حدث خطأ أثناء معالجة الدفع النهائي', 'خطأ');
        }
    },

    onCancel(data) {
         toastr.warning('لقد قمت بإلغاء عملية الدفع', 'عملية ملغاة');
    },

    onError(err) {
         toastr.error('حدث خطأ في بوابة الدفع، حاول مرة أخرى', 'خطأ PayPal');
    }
});

paypalButtons.render("#paypal-button-container");