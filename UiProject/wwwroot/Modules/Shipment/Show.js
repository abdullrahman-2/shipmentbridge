$(document).ready(function () {
    const shipmentId = AppHelper.getQueryParam("id") || AppHelper.getIdFromPath();

    if (shipmentId) {

        LoadShipmentById(shipmentId);  
    }
});



function LoadShipmentById(id) {
    ShipmentService.GetById(
        id,
        function (response) {

            console.log("data return success")
            ShipmentService.FillShipmentForm(response.data);

        },
        function (error) {
            console.error("API Error", error);
            alert("فشل في تحميل بيانات الشحنة");
        }
    );
}