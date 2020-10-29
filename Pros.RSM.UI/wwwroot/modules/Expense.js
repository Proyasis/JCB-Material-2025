var Expense = (function () {

    var getAllExpense = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllExpense").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                searchText: function () {
                    return $('#txtsearch').val();
                },
                ExpenseType: function () {
                    return $('#ExpenseTypeKey').val();
                },
                StaffKey: function () {
                    return $('#SpentByStaffKey').val();
                },

            },
            colNames: [Resources.RowKey, Resources.ExpenseType, Resources.ExpenseDate, Resources.ExpenseAmount, Resources.Vehicle, Resources.SpendBy, Resources.Remarks, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'ExpenseTypeName', index: 'ExpenseTypeName', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'ExpenseName', index: 'ExpenseName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'ExpenseDate', index: 'ExpenseDate', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'date', formatoptions: { newformat: 'd/m/Y' } },
                { key: false, name: 'Amount', index: 'Amount', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'currencyFmatter' },
                { key: false, name: 'VehicleName', index: 'VehicleName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'SpentByStaffName', index: 'SpentByStaffName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'Remarks', index: 'Remarks', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'InsuranceDate', index: 'InsuranceDate', editable: true, cellEdit: true, sortable: true, resizable: false },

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
            //loadComplete: function (data) {
            //    $("#grid a[data-modal='']").each(function () {
            //        AppCommon.EditGridPopup($(this))
            //    })

            //}
        })

        //$("#grid").jqGrid("setLabel", "ExpenseName", "", "thExpenseName");
    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        // return '<div class="divEditDelete"><a data-modal="" class="btn btn-primary btn-sm mx-1" data-href="' + $("#hdnAddEditExpense").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></a>' + '<a class="btn btn-danger btn-sm mx-1" href="#"   onclick="javascript:deleteExpense(' + temp + ');return false;"><i class="fa fa-trash" aria-hidden="true"></i></a></div>';

        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="Expense.EditPopup(this)" data-href="' + $("#hdnAddEditExpense").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteExpense(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
    }
    var editPopup = function (_this) {

        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    ExpensePopupLoad();
                }, 500);
            },
            submit: function () {
                Expense.FormExpenseSubmit();
            }
        }, url);
    };
    var getExpenseTypeDetailById = function (_this) {
        var obj = {};
        obj.ExpenseTypeKey = $("[id*=ExpenseTypeKey]", _this).val();
        $.ajax({
            url: $("#hdnGetExpenseTypeDetailById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                if (result) {
                    $("[id*=IsVehicleExpense]", _this).val(result.IsVehicleExpense);
                    if ($("#VehicleKey").val())
                        if (result.IsVehicleExpense)
                            $("[id*=VehicleKey]", _this).val($("#VehicleKey").val());
                        else
                            $("[id*=VehicleKey]", _this).val("");
                }
                Expense.ShowHideVehicle(_this);
            }
        });

    };
    var showHideVehicle = function (_this) {
        var div = $("#VehicleKey", _this).closest("[data-hidden]");
        var IsVehicle = $("#IsVehicleExpense", _this).val();
        IsVehicle = IsVehicle ? JSON.parse(IsVehicle.toLowerCase()) : false;
        if (IsVehicle) {
            $(div).show();

        } else {
            $(div).hide();
            $("select", div).val("");
        }
    };
    var formExpenseSubmit = function () {
        var form = $('#frmExpense');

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
                data: { Expense: obj },
                success: function (result) {
                    if (result.IsSuccessful) {
                        toastr.success(result.Message, Resources.Success)
                        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
                        $(".modal").modal("hide");
                    } else {
                        $('.modal-content').html(result);

                    }
                    $(form).mLoading("destroy");

                }
                ,
                error: function (request, status, error) {
                    $(form).mLoading("destroy");
                    console.log(request.responseText);

                }
            });

        }
        return false;
    }
    return {
        GetAllExpense: getAllExpense,
        EditPopup: editPopup,
        GetExpenseTypeDetailById: getExpenseTypeDetailById,
        ShowHideVehicle: showHideVehicle,
        FormExpenseSubmit: formExpenseSubmit


    };
}());


function deleteExpense(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Expense,
        actionUrl: $("#hdnDeleteExpense").val(),
        actionValue: rowkey,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function ExpensePopupLoad(dialog, vehicleKey) {
    AppCommon.FormatInputCase();
    AppCommon.FormatDateInput();

    Expense.ShowHideVehicle()
}