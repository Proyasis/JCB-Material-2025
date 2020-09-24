var CustomerType = (function () {

    var getAllCustomerType = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllCustomerType").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.CustomerTypeName, Resources.IsActive, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'CustomerTypeName', index: 'CustomerTypeName', editable: true, cellEdit: true, sortable: true, resizable: false },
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
            altclass: 'jqgrid-altrow'
        })

        //$("#grid").jqGrid("setLabel", "CustomerTypeName", "", "thCustomerTypeName");
    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="CustomerType.EditPopup(this)" data-href="' + $("#hdnAddEditCustomerType").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteCustomerType(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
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
                    CustomerTypePopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    return {
        GetAllCustomerType: getAllCustomerType,
        EditPopup: editPopup
    }
}());

function deleteCustomerType(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_CustomerType,
        actionUrl: $("#hdnDeleteCustomerType").val(),
        actionValue: rowkey,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function CustomerTypePopupLoad() {
    AppCommon.FormatInputCase();
    //$("#ddlCountry").on("change", function () {
    //    CustomerType.GetProvinceById($(this).val());
    //});
}