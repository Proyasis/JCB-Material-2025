var Vehicle = (function () {

    var getAllVehicle = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllVehicle").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                searchText: function () {
                    return $('#txtsearch').val();
                },
                VehicleType: function () {
                    return $('#VehicleTypeKey').val();
                }

            },
         //   colNames: [Resources.RowKey, Resources.VehicleName, Resources.RegistrationNumber, Resources.IsActive, Resources.Action],
            colNames: ['RowKey', 'Vehicle Type Name', 'Vehicle Category','Registration Number', 'Is Active?', 'Action'],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'VehicleName', index: 'VehicleName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'VehicleCategory', index: 'VehicleCategory', editable: true, cellEdit: true, sortable: true, resizable: false },
                //  { key: false, name: 'VehicleName', index: 'VehicleName', editable: true, cellEdit: true, sortable: true, resizable: false },
                // { key: false, name: 'VehicleName', index: 'VehicleName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'RegistrationNumber', index: 'RegistrationNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'ChassisNumber', index: 'ChassisNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'EngineNumber', index: 'EngineNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'PurchaseDate', index: 'PurchaseDate', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'InsuranceDate', index: 'InsuranceDate', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'IsActive', index: 'IsActive', editable: true, formatter: formatActive, cellEdit: true, sortable: true, resizable: false },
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
            //loadComplete: function (data) {
            //    $("#grid a[data-modal='']").each(function () {
            //        AppCommon.EditGridPopup($(this))
            //    })

            //}
        })

        //$("#grid").jqGrid("setLabel", "VehicleName", "", "thVehicleName");
    }

    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        // return '<div class="divEditDelete"><a data-modal="" class="btn btn-primary btn-sm mx-1" data-href="' + $("#hdnAddEditVehicle").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></a>' + '<a class="btn btn-danger btn-sm mx-1" href="#"   onclick="javascript:deleteVehicle(' + temp + ');return false;"><i class="fa fa-trash" aria-hidden="true"></i></a></div>';

        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="Vehicle.EditPopup(this)" data-href="' + $("#hdnAddEditVehicle").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteVehicle(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
    }

    function formatActive(cellValue, options, rowdata, action) {
        return cellValue ? Resources.Active : Resources.Deactive;
    }
    var editPopup = function (_this) {


        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    VehiclePopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }

    var getVehicleSubTypeById = function (form) {
        var obj = {};
        obj.VehicleTypeKey = $("#VehicleTypeKey", form).val();
        AppCommon.BindDropDownbyId(obj, $("#hdnFillVehicleSubTypeById").val(), $("#VehicleSubTypeKey", form), Resources.VehicleSubType);
    }
    var calculateInclusiveExclusiveRate = function (type) {
        var UnitPrice = $("#RentAmount").val()
        UnitPrice = parseFloat(UnitPrice) ? parseFloat(UnitPrice) : 0;
        var UnitPriceInclusive = $("#RentWithGSTAmount").val()
        UnitPriceInclusive = parseFloat(UnitPriceInclusive) ? parseFloat(UnitPriceInclusive) : 0;
        var IGSTPer = $("#GSTPer").val();
        IGSTPer = parseFloat(IGSTPer) ? parseFloat(IGSTPer) : 0;


        if (type == "I") {
            UnitPriceInclusive = UnitPrice + (UnitPrice * (IGSTPer / 100));
            $("#RentWithGSTAmount").val((UnitPriceInclusive != 0 ? AppCommon.RoundTo(UnitPriceInclusive, GlobalResources.RoundToDecimalPoint) : ""));

        }
        else {
            UnitPrice = UnitPriceInclusive - (UnitPriceInclusive * IGSTPer / (100 + IGSTPer));
            $("#RentAmount").val((UnitPrice != 0 ? AppCommon.RoundTo(UnitPrice, 2) : ""));
        }

    }

    return {
        GetAllVehicle: getAllVehicle,
        EditPopup: editPopup,
        GetVehicleSubTypeById: getVehicleSubTypeById,
        CalculateInclusiveExclusiveRate: calculateInclusiveExclusiveRate


    }
}());


function deleteVehicle(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Vehicle,
        actionUrl: $("#hdnDeleteVehicle").val(),
        actionValue: rowkey,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function VehiclePopupLoad() {
    AppCommon.FormatInputCase();
    AppCommon.FormatDateInput();
    //$("input[data-inputmask]").inputmask();


}