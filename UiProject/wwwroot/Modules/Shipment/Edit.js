$('form.steps').on('submit', function (e) {
    e.preventDefault();  
    alert("i will submit");
    ShipmentService.EditShippment();
});