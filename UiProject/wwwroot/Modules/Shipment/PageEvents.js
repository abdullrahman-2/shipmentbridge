$(document).ready(function () {
 
    

    ManagePageControls.fillCountryDropdown('select[name="Sendercountry"]');
    ManagePageControls.fillCountryDropdown('select[name="ReciverCountry"]');

     ManagePageControls.fillShippingTypesDropdown('select[name="ShippingType"]');

     ManagePageControls.fillShippingPackgingDropdown('select[name="PackageType"]');

     $('select[name="Sendercountry"]').on('change', function () {

        const countryId = $(this).val();
        console.log(countryId);
        ManagePageControls.fillCityDropdown('select[name="SenderCityId"]', countryId, null);
    });

    $('select[name="ReciverCountry"]').on('change', function () {
        const countryId = $(this).val();
        ManagePageControls.fillCityDropdown('select[name="ReciverCity"]', countryId, null);
    });
    ManagePageControls.fillCarrierDropdown('select[name ="DeliveryManId"]');

});