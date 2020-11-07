var DailyCollection = (function () {

    var getAllDailyCollection = function () {
        var Type = $("#tab-collection li a[data-toggle=tab].active").data("val");
        $("#grid").GridUnload();
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllDailyCollection").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                Type: function () {
                    return Type;
                },
                StaffKey: function () {
                    return $('#ddlStaff').val();
                },
                CustomerKey: function () {
                    return $('#ddlCustomer').val();
                },
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.RowKey, Resources.RowKey, Resources.Staff, Resources.Date, ((Type == DbConstants.TripScheduleStatus.Pending) ? Resources.Balance : Resources.Amount), Resources.Expense, Resources.Action],
            colModel: [
                { key: (Type == DbConstants.TripScheduleStatus.Pending), hidden: true, name: 'StaffKey', index: 'StaffKey', editable: true },
                { key: (Type != DbConstants.TripScheduleStatus.Pending), hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, hidden: true, name: 'Type', index: 'Type', editable: true },
                { key: false, name: 'StaffName', index: 'StaffName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, hidden: (Type == DbConstants.TripScheduleStatus.Pending), name: 'CollectionDate', index: 'CollectionDate', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'date', formatoptions: { newformat: 'd/m/Y' } },
                { key: false, name: 'Amount', index: 'Amount', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'currencyFmatter' },
                { key: false, hidden: (Type == DbConstants.TripScheduleStatus.Pending), name: 'ExpenseAmount', index: 'ExpenseAmount', formatter: 'currencyFmatter', editable: true, cellEdit: true, sortable: true, resizable: false },
                { name: 'edit', search: false, index: 'StaffKey', sortable: false, formatter: editLink, resizable: false },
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
            loadonce: (Type != DbConstants.TripScheduleStatus.Pending),
            ignoreCase: true,
            altRows: true,
            altclass: 'jqgrid-altrow',
            sortname: 'RowKey',
            sortorder: 'desc',
            gridComplete: function () {
                var width = $(this).closest(".jqGrid_wrapper").width();
                $(this).jqGrid('setGridWidth', width);
            },

        })
    }




    function editLink(cellValue, options, rowdata, action) {
        var obj = {};
        if (rowdata.Type == DbConstants.TripScheduleStatus.Pending) {
            obj.StaffKey = rowdata.StaffKey;
            var url = $("#hdnAddEditDailyCollection").val() + '?' + $.param(obj);
            return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="DailyCollection.EditPopup(this)" data-href="' + url + '"><i class="fa fa-inr" aria-hidden="true"></i>' + Resources.Collect + '</button>'
        } else {
            var temp = "'" + rowdata.RowKey + "'";
            return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="DailyCollection.EditPopup(this)" data-href="' + $("#hdnAddEditDailyCollection").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
                + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteDailyCollection(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>'

        }
    }

    var editPopup = function (_this) {


        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-xl",
            load: function (dailog) {

                setTimeout(function () {
                    DailyCollectionPopupLoad(dailog)
                }, 500);
            },
            rebind: function (result) {
                if ($("#dvOutstandingPayment")[0]) {
                    Dashboard.GetCashInStaffHand();
                    Dashboard.GetRecentActivity();
                }
                else {
                    $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
                }
              
            }
        }, url);
    }

    var invoiceDetails = function () {
        $('#dvDailyCollectionDetails').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    AppCommon.CustomRepeaterRemoteMethod();
                    DailyCollection.GetTripById(this);
                    $("[id*=RowKey]", this).val(0)
                    $("[id*=TripKey]", this).removeAttr("disabled");
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteDailyCollectionDetail($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()

                        });

                    }

                },
                repeatlist: 'DailyCollectionDetails',

            });
    }
    var formDailyCollectionSubmit = function () {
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
                        if ($("#dvOutstandingPayment")[0]) {
                            Dashboard.GetCashInStaffHand();
                        }
                        else {
                            var url = $("#hdnDailyCollectionList").val();
                            window.location.href = url;
                        }
                    } else {
                        toastr.error(result.Message)

                    }

                    $(form).mLoading("destroy");
                },
                error: function (request, status, error) {
                    $(form).mLoading("destroy");
                    console.log(request.responseText);

                }
            });

        }
        return false;
    }
    var calculateBalanceAmount = function (item) {
        var NetAmount = 0;
        DailyCollection.CalculateExpenseTotal();
        var ExpenseAmount = $("#ExpenseAmount").val();
        ExpenseAmount = parseFloat(ExpenseAmount) ? parseFloat(ExpenseAmount) : 0;
        if (item) {
            var IsSelected = $("[name*=IsSelected]", item).prop("checked");
            var TotalAmount = $("[name*=TotalAmount]", item).val();
            TotalAmount = parseFloat(TotalAmount) ? parseFloat(TotalAmount) : 0;
            var BattaAmount = $("[name*=BattaAmount]", item).val();
            BattaAmount = parseFloat(BattaAmount) ? parseFloat(BattaAmount) : 0;
            TotalAmount = TotalAmount - BattaAmount;
            if (IsSelected) {
                $("[name*=AmountReceived]", item).removeAttr("readonly");

                var AmountReceived = $("[name*=AmountReceived]", item).val();
                AmountReceived = parseFloat(AmountReceived) ? parseFloat(AmountReceived) : 0;
                var BalanceAmount = TotalAmount - AmountReceived;
                if (BalanceAmount < 0) {
                    BalanceAmount = 0;
                    $("[name*=AmountReceived]", item).val(TotalAmount);
                }
                $("[name*=BalanceAmount]", item).val(BalanceAmount);
            } else {
                $("[name*=AmountReceived]", item).val("").attr("readonly", true);
                $("[name*=BalanceAmount]", item).val(TotalAmount);
            }
        }
        NetAmount = $("[name*=AmountReceived]").toArray().reduce(function (sum, item) {
            var val = $(item).val();
            val = parseFloat(val) ? parseFloat(val) : 0;
            return sum + val;
        }, 0);
        $("#TotalAmount").val(AppCommon.RoundTo(NetAmount, GlobalResources.RoundToDecimalPoint));
        var BalanceAmount = NetAmount - ExpenseAmount;
        if (BalanceAmount < 0) {

            //$("#ExpenseAmount").val(AppCommon.RoundTo(NetAmount, GlobalResources.RoundToDecimalPoint));
            BalanceAmount = 0;
        }
        $("#Amount").val(AppCommon.RoundTo(BalanceAmount, GlobalResources.RoundToDecimalPoint));
    }
    var calculateExpenseTotal = function () {
        var TotalExpense = $("[id*=IsSelected]:checked", $("#DailyExpenseModal")).toArray().reduce(function (sum, _this) {
            var item = $(_this).closest("tr")
            var Amount = $("[name*=Amount]", item).val();
            Amount = parseFloat(Amount) ? parseFloat(Amount) : 0;
            sum = sum + Amount;
            return sum;
        }, 0);
        $("#ExpenseAmount").val(AppCommon.RoundTo(TotalExpense, GlobalResources.RoundToDecimalPoint));

    }
    return {
        GetAllDailyCollection: getAllDailyCollection,
        EditPopup: editPopup,
        DailyCollectionDetails: invoiceDetails,
        FormDailyCollectionSubmit: formDailyCollectionSubmit,
        CalculateBalanceAmount: calculateBalanceAmount,
        CalculateExpenseTotal: calculateExpenseTotal
    }
}());

function deleteDailyCollection(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_DailyCollection,
        actionUrl: $("#hdnDeleteDailyCollection").val(),
        actionValue: id,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}


function DailyCollectionPopupLoad(dailog) {

    AppCommon.FormatDateInput();
    AppCommon.CustomRepeaterRemoteMethod();
    DailyCollection.DailyCollectionDetails();
    DailyCollection.CalculateBalanceAmount();
}