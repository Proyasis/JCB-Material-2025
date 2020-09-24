var Shared = (function () {
    var changePassword = function (_this) {
        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {

                }, 500);
            },
            rebind: function (result) {

            }
        }, url);
    }
    var viewTrip = function (_this) {
        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-xl trip-view",
            headerText: Resources.Trip,
            load: function (dailog) {
                setTimeout(function () {
                    $("[data-hidden]", dailog).show();
                    $("#btnSave", dailog).closest(".form-row").show();
                    TripFromLoad();
                }, 500);
            },
            rebind: function (result) {

            }
        }, url);
    }
    return {
        ChangePassword: changePassword,
        ViewTrip: viewTrip
    }
}());
