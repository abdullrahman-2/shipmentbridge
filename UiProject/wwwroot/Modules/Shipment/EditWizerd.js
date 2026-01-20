         $(document).ready(function () {
         function updateTimeline(status) {
            const steps = ['Created', 'Approved', 'ReadyToShip', 'Shipped', 'Delivered', 'Returned'];
            $('.timeline-step').removeClass('active');
            const index = steps.indexOf(status);
            $('.timeline-step').each(function (i) {
                if (i <= index) {
                    $(this).addClass('active');
                }
            });
        }

            $('#ShipmentStatus').on('change', function () {
                const status = 'Approved';
                $('#deliveryManWrapper').toggle(status === 'Approved');
                $('#deliveryDateWrapper').toggle(status === 'ReadyToShip');
                updateTimeline(status);
            });
            function SetStatus()
            {
          switch (ShipmentService.FormIds.CurrentState) {
            case 0:
                updateTimeline('Created');
                break;
            case 2:
                updateTimeline('Approved');
                break;
            case 3:
                updateTimeline('ReadyToShip');
                break;
            case 4:
             updateTimeline('Shipped');
                break;
                            case 5:
             updateTimeline('Delivered');
                break;

                            case 6:
             updateTimeline('Returned');
                break;
            }
            }
            // Initialize timeline based on initial value
            SetStatus();

        $('.next').click(function () {
            var currentFieldset = $(this).closest('fieldset');
            var nextFieldset = currentFieldset.next('fieldset');

            currentFieldset.hide();
            nextFieldset.show();

            var nextIndex = $('form fieldset').index(nextFieldset);
            $('#progressbar li').removeClass('active');
            $('#progressbar li').each(function (i) {
                if (i <= nextIndex) {
                    $(this).addClass('active');
                }
            });
        });

        $('.previous').click(function () {
            var currentFieldset = $(this).closest('fieldset');
            var prevFieldset = currentFieldset.prev('fieldset');

            currentFieldset.hide();
            prevFieldset.show();

            var prevIndex = $('form fieldset').index(prevFieldset);
            $('#progressbar li').removeClass('active');
            $('#progressbar li').each(function (i) {
                if (i <= prevIndex) {
                    $(this).addClass('active');
                }
            });
        });

        });
 