var VehicleSubType = (function () {
    
    var getAllVehicleSubType = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllVehicleSubType").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                VehicleType: function () {
                    return $('#VehicleTypeKey').val();
                },
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.VehicleSubTypeName, Resources.IsActive, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'VehicleSubTypeName', index: 'VehicleSubTypeName', editable: true, cellEdit: true, sortable: true, resizable: false },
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

        //$("#grid").jqGrid("setLabel", "VehicleTypeName", "", "thVehicleTypeName");
    }




    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        //return '<div class="divEditDelete"><a data-modal="" class="btn btn-primary btn-sm mx-1" data-href="' + $("#hdnAddEditVehicleSubType").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></a>' + '<a class="btn btn-danger btn-sm mx-1" href="#"   onclick="javascript:deleteVehicleSubType(' + temp + ');return false;"><i class="fa fa-trash" aria-hidden="true"></i></a></div>';

        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="VehicleSubType.EditPopup(this)" data-href="' + $("#hdnAddEditVehicleSubType").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
           + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteVehicleSubType(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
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
                    VehicleSubTypePopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    return {
        GetAllVehicleSubType: getAllVehicleSubType,
        //GetSelectedVehicleSubTypes: getSelectedVehicleSubTypes,
        EditPopup: editPopup
    }
}());

function deleteVehicleSubType(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_VehicleSubType,
        actionUrl: $("#hdnDeleteVehicleSubType").val(),
        actionValue: id,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function VehicleSubTypePopupLoad() {
    AppCommon.FormatInputCase();
    //$("#ddlCountry").on("change", function () {
    //    VehicleType.GetProvinceById($(this).val());
    //});
}