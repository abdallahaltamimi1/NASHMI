/*
** nopCommerce country select js functions
*/
+function ($) {
    'use strict';
    if ('undefined' == typeof (jQuery)) {
        throw new Error('jQuery JS required');
    }
    function countrySelectHandler() {
        var $this = $(this);
        var selectedItem = $this.val();
        var stateProvince = $($this.data('stateprovince'));

        if(stateProvince.length == 0)
          return;

        var loading = $($this.data('loading'));
        var inCheckout = $this.closest('.checkout-page').length > 0;
        if (inCheckout) {
            var previousRequest = $this.data('checkout-state-request');
            if (previousRequest)
                previousRequest.abort();
            stateProvince.prop('disabled', true);
        }
        loading.show();
        var request = $.ajax({
            cache: false,
            type: "GET",
            url: $this.data('url'),
            data: { 
              'countryId': selectedItem,
              'addSelectStateItem': "true" 
            },
            success: function (data, textStatus, jqXHR) {
                stateProvince.html('');
                $.each(data,
                    function (id, option) {
                        stateProvince.append($('<option></option>').val(option.id).html(option.name));
                    });
            },
            error: function (jqXHR, textStatus, errorThrown) {
                if (textStatus === 'abort')
                    return;
                if (inCheckout)
                    stateProvince.empty();
                alert('Failed to retrieve states.');
            },
            complete: function(jqXHR, textStatus) {
              if (textStatus === 'abort')
                return;

              var stateId = (typeof Billing !== "undefined") ? Billing.selectedStateId : (typeof CheckoutBilling !== "undefined") ? CheckoutBilling.selectedStateId : 0;
              $('#' + stateProvince[0].id + ' option[value=' + stateId + ']').prop('selected', true);

              loading.hide();
              if (inCheckout) {
                $this.removeData('checkout-state-request');
                stateProvince.prop('disabled', false);
              }
              stateProvince.trigger('change');
            }
        });

        if (inCheckout)
            $this.data('checkout-state-request', request);
    }
    $.fn.countrySelect = function () {
        return this.off('change.nopCountrySelect').on('change.nopCountrySelect', countrySelectHandler);
    }
    $('select[data-trigger="country-select"]').countrySelect();
}(jQuery); 
