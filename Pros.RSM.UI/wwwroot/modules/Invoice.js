var Invoice = (function () {

    var getAllInvoice = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllInvoice").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                CustomerKey: function () {
                    return $('#ddlCustomer').val();
                },
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.Customer, Resources.InvoiceNumber, Resources.InvoiceDate, Resources.ItemCount, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'CustomerName', index: 'CustomerName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'InvoiceNumber', index: 'InvoiceNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'InvoiceDate', index: 'InvoiceDate', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'date', formatoptions: { newformat: 'd/m/Y' } },
                { key: false, name: 'ItemCount', index: 'ItemCount', editable: true, cellEdit: true, sortable: true, resizable: false },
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
            altclass: 'jqgrid-altrow',
            sortname: 'RowKey',
            sortorder: 'desc',

        })
    }




    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        var tempPrint = "this,'" + rowdata.RowKey + "','" + DbConstants.PrintType.Invoice + "'";
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="Invoice.EditPopup(this)" data-href="' + $("#hdnAddEditInvoice").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteInvoice(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-success btn-sm mx-1" onclick="PrintInvoice.PrintInvoice(' + tempPrint + ');return false;" ><i class="fa fa-print pointer" aria-hidden="true"></i></button>'

    }

    var editPopup = function (_this) {


        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {

                setTimeout(function () {
                    InvoicePopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }

    var invoiceDetails = function () {
        $('#dvInvoiceDetails').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    AppCommon.CustomRepeaterRemoteMethod();
                    Invoice.GetTripById(this);
                    $("[id*=RowKey]", this).val(0)
                    $("[id*=TripKey]", this).removeAttr("disabled");
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteInvoiceDetail($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()

                        });

                    }

                },
                repeatlist: 'InvoiceDetails',

            });
    }
    var getTripById = function (item) {
        var ddls = $("[id*=TripKey]", item);
        var obj = {};
        obj.CustomerKey = $("#CustomerKey").val();
        AppCommon.BindDropDownbyId(obj, $("#hdnFillInvoiceTripById").val(), ddls, Resources.Trip);
    }
    var getTripDetailById = function (item) {
        var obj = {};
        obj.id = $("[id*=TripKey]", item).val();
        $.ajax({
            url: $("#hdnGetTripDetailById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                if (result) {
                    $("[id*=TaxableAmount]", item).val(result.TaxableAmount);
                    $("[id*=GSTAmount]", item).val(result.GSTAmount)
                }


            }
        });
    }
    var formInvoiceSubmit = function () {
        var form = $('form');

        var validate = $(form).valid();
        if (validate) {
            $(form).mLoading();
            $("[disabled]", $(form)).removeAttr("disabled");
            var obj = $(form).serializeToJSON({
                associativeArrays: false
            });

            $.ajax({
                url: $(form)[0].action,
                type: $(form)[0].method,
                data: { model: obj },
                success: function (result) {
                    if (result.IsSuccessful) {
                        var url = $("#hdnInvoiceList").val();
                        window.location.href = url;
                    } else {
                        toastr.error(result.Message)

                    }


                }
            });

        }
        return false;
    }
    return {
        GetAllInvoice: getAllInvoice,
        EditPopup: editPopup,
        InvoiceDetails: invoiceDetails,
        GetTripById: getTripById,
        GetTripDetailById: getTripDetailById,
        FormInvoiceSubmit: formInvoiceSubmit
    }
}());

function deleteInvoice(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Invoice,
        actionUrl: $("#hdnDeleteInvoice").val(),
        actionValue: id,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function deleteInvoiceDetail(rowkey, _this, remove) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_InvoiceDetail,
        actionUrl: $("#hdnDeleteInvoiceDetail").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                $(_this).remove()
            });
        }
    });
}

function InvoicePopupLoad() {

    AppCommon.FormatDateInput();
    AppCommon.CustomRepeaterRemoteMethod();
    Invoice.InvoiceDetails();

}