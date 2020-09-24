var Customer = (function () {

    var getAllCustomer = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllCustomer").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {

                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.CustomerName, Resources.MobileNumber, Resources.ContactAddress, Resources.GSTINUIN, Resources.IsActive,
            //Resources.TotalAmount, Resources.Discount, Resources.AmountReceived, Resources.Balance,
            Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'CustomerName', index: 'CustomerName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'MobileNumber', index: 'MobileNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'ContactAddress', index: 'ContactAddress', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'GSTINNumber', index: 'GSTINNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'IsActive', index: 'IsActive', editable: true, formatter: formatActive, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalAmount', index: 'TotalAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalDiscount', index: 'TotalDiscount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalPaidAmount', index: 'TotalPaidAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalBalanceAmount', index: 'TotalBalanceAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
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
            loadonce: false,
            ignoreCase: true,
            altRows: true,
            sortname: 'RowKey',
            sortorder: 'asc',
            altclass: 'jqgrid-altrow',
            //loadComplete: function (data) {
            //    $("#grid a[data-modal='']").each(function () {
            //        AppCommon.EditGridPopup($(this))
            //    })

            //}
        })
        //    .contextMenu({
        //    selector: ".jqgrow .context-menu",
        //    trigger: 'left',
        //    build: function ($trigger, e) {
        //        // this callback is executed every time the menu is to be shown
        //        // its results are destroyed every time the menu is hidden
        //        // e is the original contextmenu event
        //        var $tr = $(e.target).closest("tr.jqgrow"),
        //            rowid = $tr.attr("id"),
        //            item = $("#grid").jqGrid("getRowData", rowid);
        //        return {
        //            callback: function (key, options) {

        //                var href = "";
        //                switch (key) {
        //                    case "E":
        //                        Customer.EditPopup(rowid)
        //                        break;
        //                    case "V":
        //                        href = "ViewCustomer/" + rowid
        //                        window.location.href = href;
        //                        break;
        //                    //case "R":
        //                    //    Customer.CustomerPayment(0, rowid, item.TotalBalanceAmount)
        //                    //    break;
        //                    case "D":
        //                        deleteCustomer(rowid);
        //                        break;

        //                    default:
        //                        href = "";

        //                }
        //            },
        //            items: {
        //                E: { name: Resources.Edit, icon: "fa-edit" },
        //                V: { name: Resources.View, icon: "fa-eye" },
        //                //R: { name: Resources.Receipt, icon: "fa-credit-card" },
        //                D: { name: Resources.Delete, icon: "fa-trash" }

        //            }
        //        }

        //    }
        //});

        //$("#grid").jqGrid("setLabel", "VehicleTypeName", "", "thVehicleTypeName");
    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        // return '<div class="divEditDelete"><a data-modal="" class="btn btn-primary btn-sm mx-1" data-href="' + $("#hdnAddEditCustomer").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></a>' + '<a class="btn btn-danger btn-sm mx-1" href="#"   onclick="javascript:deleteCustomer(' + temp + ');return false;"><i class="fa fa-trash" aria-hidden="true"></i></a></div>';

        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="Customer.EditPopup(this)" data-href="' + $("#hdnAddEditCustomer").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteCustomer(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
        //return '<div class="divEditDelete"><button type="button" class="btn btn-outline-primary btn-sm context-menu"><i class="fa fa-bars" />' + Resources.Action + '</button></div>'
    }
    function formatActive(cellValue, options, rowdata, action) {
        return cellValue ? Resources.Active : Resources.Deactive;
    }
    var editPopup = function (_this) {


        var url = $(_this).data("href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {

                setTimeout(function () {
                    CustomerPopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }


    return {
        GetAllCustomer: getAllCustomer,
        EditPopup: editPopup
    }
}());

function deleteCustomer(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Customer,
        actionUrl: $("#hdnDeleteCustomer").val(),
        actionValue: id,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function CustomerPopupLoad() {
    AppCommon.FormatInputCase();
    $("#ddlCountry").on("change", function () {
        VehicleType.GetProvinceById($(this).val());
    });
}