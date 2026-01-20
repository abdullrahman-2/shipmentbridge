const ManagePageControls = {
    fillCountryDropdown: function (selectSelector) {
        CountriesService.GetAll(function (response) {
            
            $(selectSelector).empty();
            $(selectSelector).append('<option value="">Select a country</option>');
            
            ;
         
            response.data.forEach(function (country) {
                $(selectSelector).append(
                   
                    `<option value="${country.id}">${country.countryAname}</option>`
                );
            });
        }, function (error) {
            console.error('Error fetching countries:', error.responseText);
        });
    }, 

    fillShippingTypesDropdown: function (selectSelector) {
        ShippingTypesService.GetAll(function (response) {
            $(selectSelector).empty();
            $(selectSelector).append('<option value="">Select a shipping type</option>');

            console.log("ShippingTypes data is ",response.data);
            response.data.forEach(function (type) {
                $(selectSelector).append(
                    `<option value="${type.id}">${type.shippingTypeAname}</option>`
                );
            });
        }, function (error) {
            console.error('Error fetching shipping types:', error.responseText);
        });
    },

    fillShippingPackgingDropdown: function (selectSelector) {
        ShippingPackgingService.GetAll(function (response) {
            $(selectSelector).empty();
            $(selectSelector).append('<option value="">Select a packaging type</option>');
            console.log(" fillShippingPackging is",response.data)
         
             
            response.data.forEach(function (pack) {
           

                $(selectSelector).append(
                    `<option value="${pack.id}">${pack.tbShippingPackgingAname}</option>`
                );
            });
        }, function (error) {
            console.error('Error fetching shipping packging:', error.responseText);
        });
    },

    fillCityDropdown: function (selectSelector, countryId, cityId) {

        if (!countryId) {
            $(selectSelector).empty();
            $(selectSelector).append('<option value="">Select a city</option>');
            return;
        }

        CititesService.GetByCountryId(countryId, function (response) {
            $(selectSelector).empty();
            $(selectSelector).append('<option value="">Select a city</option>');

         

             response.data.forEach(function (city) {
                $(selectSelector).append(
                    `<option value="${city.id}">${city.cityAname}</option>`
                );

                if (cityId) {
                    $(selectSelector).val(cityId);
                }
            });
        }, function (error) {
            console.error('Error fetching cities:', error.responseText);
        });
    },
    fillCarrierDropdown: function (selectSelector) {
        CarriersService.GetAll(function (response) {
            $(selectSelector).empty();
            $(selectSelector).append('<option value="">Select a carrier</option>');

            console.log(response.data);
            response.data.forEach(function (country) {
                $(selectSelector).append(
                    `<option value="${country.id}">${country.carrierName}</option>`
                );
            });
        }, function (error) {
            console.error('Error fetching countries:', error.responseText);
        });
    }
};