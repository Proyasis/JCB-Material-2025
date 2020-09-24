var VehicleRent = (function () {

    var getAllVehicleRent = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllVehicleRent").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                CustomerKey: function () {
                    return $('#CustomerKey').val();
                },
                VehicleTypeKey: function () {
                    return $('#VehicleTypeKey').val();
                },
                VehicleKey: function () {
                    return $('#VehicleKey').val();
                },

            },
            colNames: [Resources.RowKey, Resources.VehicleType, Resources.Vehicle, Resources.Customer, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'VehicleTypeName', index: 'VehicleTypeName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'VehicleName', index: 'VehicleName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'CustomerName', index: 'CustomerName', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: formatNull },
                { name: 'edit', search: false, index: 'RowKey', sortable: false, formatter: editLink, resizable: false },
            ],
            gridview: true,
            autoencode: true,
            pager: jQuery('#pager'),
            rowNum: 10,
            rowList: [5, 10, 15, 20],
            autowidth: true,
            height: '100%',
            viewrecords: true,
            emptyrecords: Resources.NoRecordsToDisplay,
            jsonReader: {
                root: "rows",
                page: "page",
                total: "total",
                records: "records",
                repeatitems: false,
                Id: "0"
            },
            multiselect: false,
            loadonce: true,
            ignoreCase: true,
            altRows: true,
            altclass: 'jqgrid-altrow',

        })
    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        // return '<div class="divEditDelete"><a data-modal="" class="btn btn-primary btn-sm mx-1" data-href="' + $("#hdnAddEditVehicleRent").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></a>' + '<a class="btn btn-danger btn-sm mx-1" href="#"   onclick="javascript:deleteVehicleRent(' + temp + ');return false;"><i class="fa fa-trash" aria-hidden="true"></i></a></div>';
        var url = "window.location.href='" + $("#hdnAddEditVehicleRent").val() + "/" + rowdata.RowKey + "'";
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="' + url + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteVehicleRent(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
    }
    function formatNull(cellValue, options, rowdata, action) {
        return cellValue ? Resources.Active : Resources.Deactive;
    }
    var getVehicleById = function () {
        var ddl = $("#VehicleKey");
        var obj = {};
        obj.VehicleTypeKey = $("#VehicleTypeKey").val();
        AppCommon.BindDropDownbyId(obj, $("#hdnFillVehicleById").val(), ddl, Resources.Vehicle);
    }

    var getVehicleRentDetail = function () {
        $("#dvVehicleRentDetail").html("");
        var obj = {};
        obj.CustomerKey = $('#CustomerKey').val();
        obj.CustomerKey = parseInt(obj.CustomerKey) ? parseInt(obj.CustomerKey) : 0;
        obj.VehicleTypeKey = $('#VehicleTypeKey').val();
        obj.VehicleTypeKey = parseInt(obj.VehicleTypeKey) ? parseInt(obj.VehicleTypeKey) : 0;
        obj.VehicleKey = $('#VehicleKey').val();
        obj.VehicleKey = parseInt(obj.VehicleKey) ? parseInt(obj.VehicleKey) : 0;
        if (obj.VehicleKey) {
            $.ajax({
                url: $("#hdnVehicleRentDetail").val(),
                type: "GET",
                data: obj,
                beforeSend: function () {
                    $("#dvVehicleRentDetail").mLoading();
                },
                success: function (result) {
                    $("#dvVehicleRentDetail").html(result);
                    $("RowKey").val(result.RowKey);
                    VehicleRentDetailLoad();
                }
            });
        }
    }
    var vehicleRentDetails = function () {
        $('#dvVehicleRents').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    $("[id*=RowKey]", this).val("0");
                    VehicleRent.UpdateRangeValidation();
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteVehicleRentDetail($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(remove);
                    }

                },
                repeatlist: 'VehicleRentDetails'

            });
    }
    var updateRangeValidation = function () {


        $("[data-repeater-item]", $('#dvVehicleRents')).each(function () {
            var nextItem = $(this).next();
            var Start = $("[id*=FromRange]", this).val();
            Start = parseFloat(Start) ? parseFloat(Start) : 0;
            var End = $("[id*=ToRange]", this).val();
            End = parseFloat(End) ? parseFloat(End) : 0;

            var nextStart = null;
            if (Start > End && End) {
                $("[id*=ToRange]", this).val(Start);
                End = $("[id*=ToRange]", this).val();
                End = parseFloat(End) ? parseFloat(End) : 0;
            }
            if (nextItem[0]) {
                nextStart = $("[id*=FromRange]", nextItem).val();
                nextStart = parseFloat(nextStart) ? parseFloat(nextStart) : 0;
                if (End >= nextStart) {
                    $("[id*=FromRange]", nextItem).val(End + 1);
                }
            }
        });

    }
    return {
        GetAllVehicleRent: getAllVehicleRent,
        GetVehicleById: getVehicleById,
        GetVehicleRentDetail: getVehicleRentDetail,
        VehicleRentDetails: vehicleRentDetails,
        UpdateRangeValidation: updateRangeValidation


    }
}());


function deleteVehicleRent(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_VehicleRent,
        actionUrl: $("#hdnDeleteVehicleRent").val(),
        actionValue: rowkey,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function deleteVehicleRentDetail(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_VehicleRent,
        actionUrl: $("#hdnDeleteVehicleRentDetail").val(),
        actionValue: rowkey,
        dataRefresh: function () { VehicleRent.GetVehicleRentDetail() }
    });
}

function VehicleRentDetailLoad() {
    AppCommon.FormatInputCase();
    AppCommon.FormatDateInput();

    $("form").removeData("validator");
    $("form").removeData("unobtrusiveValidation");
    $.validator.unobtrusive.parse("form");
    VehicleRent.VehicleRentDetails();
}