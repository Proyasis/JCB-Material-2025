var StaffAccount = (function () {
    var getAllStaffAccount = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllStaffAccounts").val(),
            datatype: 'json',
            mtype: 'POST',
            postData: {
                searchText: function () {
                    return $('#txtsearch').val();
                },
                FromDate: function () {
                    return $('#FromDate').val();
                },
                ToDate: function () {
                    return $('#ToDate').val();
                },
                IsBalanceDue: function () {
                    return $('#chkDueOnly').prop("checked");
                }
            },
            colNames: [Resources.RowKey, Resources.Staff, Resources.MobileNumber,
            //Resources.TotalAmount, Resources.Discount,
            //Resources.AmountReceived, Resources.PaidAmount,
            Resources.Balance,
            Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'StaffName', index: 'StaffName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'Phone1', index: 'Phone1', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalAmount', index: 'TotalAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalDiscount', index: 'TotalDiscount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalReceivedAmount', index: 'TotalReceivedAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalPaidAmount', index: 'TotalPaidAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'TotalBalanceAmount', index: 'TotalBalanceAmount', formatter: formatBalanceAmount, editable: true, cellEdit: true, sortable: true, resizable: false },
                { name: 'edit', search: false, index: 'RowKey', sortable: false, formatter: editPaymentLink, resizable: false, width: 340 },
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

        })
    }
    function editPaymentLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        return '<a class="btn btn-primary btn-sm mx-1" href="ViewStaffAccount/' + rowdata.RowKey + '" ><i class="fa fa-eye pointer" aria-hidden="true"></i>' + Resources.View + '</a>'
            + '<button type="button" class="btn btn-success btn-sm mx-1" onclick="StaffAccount.StaffReceiptPopup(0, ' + rowdata.RowKey + ', ' + rowdata.TotalBalanceAmount + ') "><i class="fa fa-credit-card" aria-hidden="true"></i>' + Resources.Receive + '</button>'
            + '<button type="button" class="btn btn-warning btn-sm mx-1" onclick="StaffAccount.StaffAdvancePopup(0, ' + rowdata.RowKey + ') "><i class="fa fa-credit-card" aria-hidden="true"></i>' + Resources.Advance + '</button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="StaffAccount.StaffPaymentPopup(0, ' + rowdata.RowKey + ') "><i class="fa fa-credit-card" aria-hidden="true"></i>' + Resources.Pay + '</button>'
    }
    function formatBalanceAmount(cellValue, options, rowdata, action) {
        cellValue = parseFloat(cellValue) ? parseFloat(cellValue) : null;
        var cellValueText = cellValue ? AppCommon.FormatCurrency(Math.abs(cellValue)) : cellValue;
        if (cellValue)
            return cellValue < 0 ? '<i class="fa fa-arrow-down w3-text-green  m-2" aria-hidden="true"></i>' + cellValueText
                : '<i class="fa fa-arrow-up w3-text-red  m-2" aria-hidden="true"></i>' + cellValueText;
        else
            return "";
    }


    var getAllStaffTransaction = function () {
        var type = $("#tab-accounttype li a.active").data("val");
        if (type == 1) {
            $("#dvStaffStatement").show();
            $("#dvStaffAccounts").hide()
            StaffAccount.GetStaffAccounts();
        } else {
            var url = "";
            if (type == 2) {
                url = $("#hdnGetAllStaffReceipts").val();
            } else if (type == 3) {
                url = $("#hdnGetAllStaffPayments").val();
            } else if (type == 4) {
                url = $("#hdnGetAllStaffAdvances").val();
            }
            $("#dvStaffStatement").hide();
            $("#dvStaffAccounts").show()
            $("#grid").GridUnload();
            $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            $("#grid").jqGrid({
                url: url,
                datatype: 'json',
                mtype: 'Get',
                postData: {
                    StaffKey: function () {
                        return $('#RowKey').val();
                    },
                    FromDate: function () {
                        FromDate = $("#FromDate").val();
                        FromDate = (FromDate && moment(FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : FromDate);

                        return FromDate;
                    },
                    ToDate: function () {
                        ToDate = $("#ToDate").val();
                        ToDate = (ToDate && moment(ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : ToDate);

                        return ToDate;
                    }
                },
                colNames: [Resources.RowKey, Resources.Date, Resources.Amount,
                Resources.Remarks,
                Resources.Action],
                colModel: [
                    { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                    { key: false, name: 'PaymentDate', index: 'PaymentDate', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'date', formatoptions: { newformat: 'd/m/Y' } },
                    { key: false, name: 'AmountPaid', index: 'AmountPaid', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'currencyFmatter' },
                    { key: false, name: 'Remarks', index: 'Remarks', editable: true, cellEdit: true, sortable: true, resizable: false },

                    { name: 'edit', search: false, index: 'RowKey', sortable: false, formatter: editTransactionLink, resizable: false, width: 200 },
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

            })
        }
    }
    function editTransactionLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="StaffAccount.StaffTransactionPopup(' + temp + ')" ><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteStaffTransaction(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
    }

    var getStaffAccounts = function () {
        $("#dvStaffStatement").show().mLoading();
        var obj = {};
        obj.RowKey = $("#RowKey").val();
        obj.FilterTypeKey = $("#hdnActiveTab").val();
        obj.FromDate = $("#FromDate").val();
        obj.ToDate = $("#ToDate").val();
        obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        obj.PeriodOnly = $("#chkPeriodOnly").prop("checked");
        AjaxHelper.ajaxAsync("POST", $("#hdnStaffAccountDetails").val(), { model: obj }, function () {
            var response = this;
            $("#dvStaffStatement").html(response)
            StaffAccount.AppendStatmentDetails();
            AppCommon.FormatCurrencyControl($("#dvStaffStatement"), GlobalResources.RoundToDecimalPoint);
        });

    }
    var showHideFromDate = function () {
        var periodOnly = $("#chkPeriodOnly[type=checkbox]")[0].checked;
        if (!$("#FromDate").val() || !periodOnly) {
            $("#FromDate").val($("#ToDate").val());
        }
    }
    var staffTransactionPopup = function (id) {
        var StaffKey = $("#RowKey").val()
        var type = $("#tab-accounttype li a.active").data("val");

        if (type == 2) {
            StaffAccount.StaffReceiptPopup(id, StaffKey)
        } else if (type == 3) {
            StaffAccount.StaffPaymentPopup(id, StaffKey)
        } else if (type == 4) {
            StaffAccount.StaffAdvancePopup(id, StaffKey)
        }


    }
    var staffReceiptPopup = function (id, staffKey, DueAmount) {
        var obj = {};
        obj.id = (id ? id : 0);
        obj.StaffKey = (staffKey ? staffKey : 0);
        if (DueAmount)
            obj.DueAmount = DueAmount;
        var url = $("#hdnAddEditStaffReceipt").val() + "?" + $.param(obj);

        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    AppCommon.FormatDateInput();

                    StaffAccount.EnableDisableCheckbox($('#dvAdvances'), true);
                }, 500);
            },
            rebind: function (result) {
                if ($("#grid")[0])
                    $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
                else
                    window.location.reload();
            }
        }, url);
    }

    var staffAdvancePopup = function (id, staffKey) {
        var obj = {};
        obj.id = (id ? id : 0);
        obj.StaffKey = (staffKey ? staffKey : 0);
        var url = $("#hdnAddEditStaffAdvance").val() + "?" + $.param(obj);

        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    AppCommon.FormatDateInput();
                    StaffAccount.EnableDisableCheckbox($('#dvAdvances'), true);
                }, 500);
            },
            rebind: function (result) {
                if ($("#grid")[0])
                    $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
                else
                    window.location.reload();
            }
        }, url);
    }
    var staffPaymentPopup = function (id, staffKey) {
        var obj = {};
        obj.id = (id ? id : 0);
        obj.StaffKey = (staffKey ? staffKey : 0);
        var url = $("#hdnAddEditStaffPayment").val() + "?" + $.param(obj);

        $.customPopupform.CustomPopup({
            modalsize: "modal-lg",
            load: function () {
                setTimeout(function () {
                    StaffAccountPopupLoad();
                    var RowKey = $("#RowKey", $("#frmStaffReceipt")).val();
                    var IsDeductionAutomatic = $("#IsAdvanceAutomatic", $("#frmStaffReceipt")).val();
                    if (!parseInt(RowKey) || IsDeductionAutomatic)
                        StaffAccount.EnableDisableCheckbox($('#dvAdvances'));
                }, 500);
            },
            rebind: function (result) {
                if ($("#grid")[0])
                    $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
                else
                    window.location.reload();
            }
        }, url);
    }
    var calculateBalanceAmount = function (ev, _this) {
        var DueAmount = $("#DueAmount").val();
        DueAmount = parseFloat(DueAmount) ? parseFloat(DueAmount) : 0;
        var AmountReceived = $("#AmountReceived").val();
        AmountReceived = parseFloat(AmountReceived) ? parseFloat(AmountReceived) : 0;
        var Discount = $("#Discount").val();
        Discount = parseFloat(Discount) ? parseFloat(Discount) : 0;
        var BalanceAmount = DueAmount - Discount - AmountReceived;
        if (!ev || ev.type == "change") {
            if (BalanceAmount < 0) {
                //$("#AmountReceived").val(DueAmount - Discount);
                $("#BalanceAmount").val(0);
            } else {
                $("#BalanceAmount").val(BalanceAmount);
            }
        }

    }

    var getAllStaffWages = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllStaffWages").val(),
            datatype: 'json',
            mtype: 'GET',
            postData: {
                FromDate: function () {
                    return $('#FromDate').val();
                },
                ToDate: function () {
                    return $('#ToDate').val();
                },
                StaffKey: function () {
                    return $('#StaffKey').val();
                }
            },
            colNames: [Resources.RowKey, Resources.StaffName,
            //Resources.MobileNumber,
            Resources.TotalWage,
            Resources.BattaAmount,
            Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'StaffName', index: 'StaffName', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'MobileNumber', index: 'MobileNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'TotalWage', index: 'TotalWage', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'BattaDue', index: 'BattaDue', editable: true, cellEdit: true, sortable: true, resizable: false },
                { name: 'edit', search: false, index: 'RowKey', sortable: false, formatter: editWageLink, resizable: false, width: 100 },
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
            subGrid: true,
            subGridRowExpanded: function (subgrid_id, row_id) {
                var subgrid_table_id = subgrid_id + "_t";

                $("#" + subgrid_id).html("<table id='" + subgrid_table_id + "'></table>");
                $("#" + subgrid_table_id).jqGrid({
                    url: $("#hdnGetStaffWageDetailsById").val() + "/" + row_id,
                    datatype: 'json',
                    mtype: 'GET',
                    colNames: [Resources.WageType, Resources.BasicWage, Resources.Unit, Resources.Amount],
                    colModel: [
                        { name: "WageTypeName", key: true },
                        { name: "BasicWage" },
                        { name: "WageUnit" },
                        { name: "TotalWage", formatter: formatAmount }
                    ],
                    rowNum: 100,
                    autowidth: true,
                    gridview: true,
                    height: "auto"
                });
            }
        })
    }
    var staffWagePopup = function (id) {
        var obj = {};
        obj.id = id;
        var url = $("#hdnAddEditStaffWage").val() + "?" + $.param(obj);
        $.customPopupform.CustomPopup({
            modalsize: "modal-lg",
            load: function (form) {
                setTimeout(function () {
                    AppCommon.FormatDateInput();
                    AppCommon.CustomRepeaterRemoteMethod();
                    StaffAccount.StaffWageDetails();
                    StaffAccount.StaffOtherEarningDetails();
                    StaffAccount.StaffOtherDeductionDetails();
                    StaffAccount.CalculateBalanceAmount();
                    StaffAccount.ShowHideOldBalance();
                    $("[data-repeater-item]", $('#dvStaffWageDetails')).each(function () {
                        $("[id*=spnWageType]", this).html($("[id*=WageTypeKey] option:selected", this).text());
                    })

                    $("#FromDate,#ToDate,#StaffKey", form).on("change", function () {
                        $("[data-repeater-item]", $('#dvStaffWageDetails')).each(function () {
                            StaffAccount.GetWageTypeDetailById(this, true)
                        })
                    });
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    function editWageLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="StaffAccount.StaffWagePopup(' + temp + ') "><i class="fa fa-pencil" aria-hidden="true"></i>' + Resources.Edit + '</button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="deleteStaffWage(' + temp + ') "><i class="fa fa-trash" aria-hidden="true"></i>' + Resources.Delete + '</button>'

    }
    function formatAmount(cellValue, options, rowdata, action) {
        if (cellValue) {
            cellValue = AppCommon.FormatCurrency(cellValue);
            return rowdata.IsAddition ? '<span class="w3-text-green">' + cellValue + '</span>' : '<span class="w3-text-red">' + "-" + cellValue + '</span>';
        } else
            return null
    }
    var staffWageDetails = function () {
        $('#dvStaffWageDetails').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    $("[id*=RowKey]", this).val("0");
                    AppCommon.CustomRepeaterRemoteMethod();

                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteStaffWageDetail($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            remove.call();
                            StaffAccount.CalculateWageTotalAmount();
                        });

                    }

                },
                repeatlist: 'StaffWageDetails',

            });
    }
    var staffWageOtherAmounts = function () {
        $('#dvStaffOtherAmounts').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    $("[id*=RowKey]", this).val("0");
                    AppCommon.CustomRepeaterRemoteMethod();
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteStaffWageOther($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()
                            StaffAccount.CalculateWageTotalAmount();
                        });

                    }

                },
                repeatlist: 'OtherAmounts',

            });
    }

    var getWageTypeDetailById = function (item, IsStaff) {
        var form = $(item).closest("form");
        var data = $(form).serializeToJSON({ associativeArrays: false })
        var obj = {};
        obj.FromDate = data.FromDate;
        obj.ToDate = data.ToDate;
        obj.StaffKey = data.StaffKey;
        obj.WageTypeKey = $("[id*=WageTypeKey]", item).val();
        $("[id*=spnWageType]", item).html($("[id*=WageTypeKey] option:selected", item).text());
        if (obj.StaffKey && obj.FromDate && obj.ToDate && obj.WageTypeKey) {
            $.ajax({
                url: $("#hdnGetWageTypeDetailById").val(),
                type: "GET",
                dataType: "JSON",
                data: obj,
                success: function (result) {
                    if (IsStaff)
                        $("#StaffOldAmount").val(result.StaffOldAmount ? AppCommon.RoundTo(-result.StaffOldAmount, GlobalResources.RoundToDecimalPoint) : 0);
                    result = result.model;
                    $("[id*=BasicWage]", item).val(result.BasicWage ? result.BasicWage : "");
                    $("#BattaDue").val(result.BattaAmount ? result.BattaAmount : "");
                    $("[id*=WageUnit]", item).val(result.WageUnit ? AppCommon.RoundTo(result.WageUnit, GlobalResources.RoundToDecimalPoint) : "");
                    StaffAccount.ShowHideOldBalance();
                    StaffAccount.CalculateWageTypeAmount(item);
                }
            });
        }
    }
    var checkWageOtherAmountTypeIsAddtion = function (_this) {
        var item = $(_this).closest("[data-repeater-item]")
        var obj = {};
        obj.id = $(_this).val();

        $.ajax({
            url: $("#hdnCheckOtherAmountTypeIsAddtion").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                $("[id*=IsAddition]", item).val(result);

                StaffAccount.CalculateWageTotalAmount();
            }
        });

    }

    var calculateWageTypeAmount = function (item) {
        var BasicWage = $("[id*=BasicWage]", item).val();
        BasicWage = parseFloat(BasicWage) ? parseFloat(BasicWage) : 0;
        var WageUnit = $("[id*=WageUnit]", item).val();
        WageUnit = parseFloat(WageUnit) ? parseFloat(WageUnit) : 0;
        var WageTypeKey = $("[id*=WageTypeKey]", item).val();
        WageTypeKey = parseInt(WageTypeKey) ? parseInt(WageTypeKey) : 0;
        var TotalWage = 0;
        if (WageTypeKey == DbConstants.WageType.Percent) {
            TotalWage = BasicWage * WageUnit / 100
        } else {
            TotalWage = BasicWage * WageUnit;
        }
        $("[id*=TotalWage]", item).val(AppCommon.RoundTo(TotalWage, GlobalResources.RoundToDecimalPoint));
        StaffAccount.CalculateSalaryDetailAmount()
    }
    var calculateWageTotalAmount = function () {
        var TotalAmount = $("[data-amount]", $("[data-repeater-item]")).toArray().reduce(function (sum, _this) {
            var item = $(_this).closest("[data-repeater-item]")
            var IsAddition = $("[id*=IsAddition]", item).val();
            IsAddition = IsAddition ? JSON.parse(IsAddition.toString().toLowerCase()) : true;

            var Amount = $(_this).val();
            Amount = parseFloat(Amount) ? parseFloat(Amount) : 0;
            return sum + (IsAddition ? Amount : -Amount)
        }, 0);

        $("input#TotalWage").val(Math.round(TotalAmount));
        var StaffOldAmount = $("#StaffOldAmount").val();
        StaffOldAmount = parseFloat(StaffOldAmount) ? parseFloat(StaffOldAmount) : 0;
        var BattaAmount = $("#BattaDue").val();
        BattaAmount = parseFloat(BattaAmount) ? parseFloat(BattaAmount) : 0;
        var NetAmount = TotalAmount + StaffOldAmount + BattaAmount;
        if (NetAmount > 0)
            $("input#PaidAmount").val(Math.round(NetAmount));
        StaffAccount.CalculateWageBalanceAmount();
    }
    var calculateWageBalanceAmount = function (ev) {
        var TotalWage = $("#TotalWage").val();
        TotalWage = parseFloat(TotalWage) ? parseFloat(TotalWage) : 0;
        var StaffOldAmount = $("#StaffOldAmount").val();
        StaffOldAmount = parseFloat(StaffOldAmount) ? parseFloat(StaffOldAmount) : 0;
        var PaidAmount = $("#PaidAmount").val();
        PaidAmount = parseFloat(PaidAmount) ? parseFloat(PaidAmount) : 0;
        var BattaAmount = $("#BattaDue").val();
        BattaAmount = parseFloat(BattaAmount) ? parseFloat(BattaAmount) : 0;
        TotalWage = TotalWage + StaffOldAmount + BattaAmount;
        var BalanceAmount = TotalWage - PaidAmount;
        //if (!ev || ev.type == "change") {
        if (BalanceAmount < 0) {
            $("#PaidAmount").val((TotalWage > 0 ? TotalWage : ""));
            $("#BalanceAmount").val(0);
        } else {
            $("#BalanceAmount").val(BalanceAmount);
        }
        //}

    }


    var getAllStaffSalaries = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllStaffSalaries").val(),
            datatype: 'json',
            mtype: 'GET',
            postData: {
                SalaryMonth: function () {
                    return $('#SalaryMonth').val() ? moment($('#SalaryMonth').val().toUpperCase(), ["MMM YYYY"], true).format("YYYY-MM-DD") : null;
                },
                StaffKey: function () {
                    return $('#StaffKey').val();
                },
                SalaryTypeKey: function () {
                    return $('#SalaryTypeKey').val();
                },
                FromDate: function () {
                    FromDate = $("#FromDate").val();
                    FromDate = (FromDate && moment(FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : FromDate);

                    return FromDate;
                },
                ToDate: function () {
                    ToDate = $("#ToDate").val();
                    ToDate = (ToDate && moment(ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : ToDate);

                    return ToDate;
                },
            },
            colNames: [Resources.RowKey,
            Resources.BlankSpace,
            Resources.BlankSpace,
            Resources.BlankSpace,
            Resources.BlankSpace,
            Resources.BlankSpace,
            Resources.StaffName,
            Resources.Date,
            //Resources.MobileNumber,
            Resources.TotalSalary,

            Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, hidden: true, name: 'MonthlySalary', index: 'MonthlySalary', editable: true },
                { key: false, hidden: true, name: 'BattaPaid', index: 'BattaPaid', editable: true },
                { key: false, hidden: true, name: 'ReimbursePaid', index: 'ReimbursePaid', editable: true },
                { key: false, hidden: true, name: 'AdvanceDeducted', index: 'AdvanceDeducted', editable: true },
                { key: false, hidden: true, name: 'LossOfPayAmount', index: 'LossOfPayAmount', editable: true },
                { key: false, name: 'StaffName', index: 'StaffName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'FromDate', index: 'FromDate', formatter: formatSalaryDate, editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'MobileNumber', index: 'MobileNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'TotalSalary', index: 'TotalSalary', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'currencyFmatter' },
                { name: 'edit', search: false, index: 'RowKey', sortable: false, formatter: editSalaryLink, resizable: false },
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
            subGrid: true,
            subGridRowExpanded: function (subgrid_id, row_id) {
                var subgrid_table_id = subgrid_id + "_t";
                var item = $("#grid").jqGrid("getRowData", row_id);
                $("#" + subgrid_id).html("<table id='" + subgrid_table_id + "'></table>");
                $("#" + subgrid_table_id).jqGrid({
                    url: $("#hdnGetStaffSalaryDetailsById").val() + "/" + row_id,
                    datatype: 'json',
                    mtype: 'GET',
                    colNames: [Resources.SalaryType, Resources.Amount, Resources.TotalAmount],
                    colModel: [
                        { name: "WageTypeName", key: true },
                        { name: "BasicWage" },
                        { name: "TotalWage", formatter: formatAmount }
                    ],
                    rowNum: 100,
                    beforeProcessing: function (data) {
                        var rows = [];
                        var model = $.extend(true, {}, StaffWageDetailModel);
                        if (parseFloat(item.MonthlySalary)) {
                            model.WageTypeName = Resources.BasicSalary;
                            model.TotalWage = item.MonthlySalary;
                            model.IsAddition = true;
                            rows.push(model)
                        }
                        if (parseFloat(item.BattaPaid)) {
                            model = $.extend(true, {}, StaffWageDetailModel);
                            model.WageTypeName = Resources.BattaAmount;
                            model.TotalWage = item.BattaPaid;
                            model.IsAddition = true;
                            rows.push(model)
                        }
                        if (parseFloat(item.ReimbursePaid)) {
                            model = $.extend(true, {}, StaffWageDetailModel);
                            model.WageTypeName = Resources.Reimburse;
                            model.TotalWage = item.ReimbursePaid;
                            model.IsAddition = true;
                            rows.push(model)
                        }
                        if (parseFloat(item.AdvanceDeducted)) {
                            model = $.extend(true, {}, StaffWageDetailModel);
                            model.WageTypeName = Resources.Advance;
                            model.TotalWage = item.AdvanceDeducted;
                            model.IsAddition = false;
                            rows.push(model)
                        }
                        if (parseFloat(item.LossOfPayAmount)) {
                            model = $.extend(true, {}, StaffWageDetailModel);
                            model.WageTypeName = Resources.LOP;
                            model.TotalWage = item.LossOfPayAmount;
                            model.IsAddition = false;
                            rows.push(model)
                        }
                        data.rows = $(data.rows).map(function (n, item) {
                            item.WageTypeName = item.WageUnit ? item.WageUnit + " " + item.WageTypeName : item.WageTypeName;
                            return item;
                        }).toArray();
                        data.rows = rows.concat(data.rows);
                        data.rows.sort(function (a, b) {
                            return a.IsAddition ? -1 : 1;
                        });
                    },
                    autowidth: true,
                    gridview: true,
                    height: "auto"
                });
            }
        })
    }
    var staffSalaryPopup = function (id) {
        var obj = {};
        obj.id = id;
        var url = $("#hdnAddEditStaffSalary").val() + "?" + $.param(obj);
        $.customPopupform.CustomPopup({
            modalsize: "modal-lg",
            load: function (form) {
                setTimeout(function () {
                    AppCommon.FormatDateInput();
                    AppCommon.FormatMonthInput();
                    AppCommon.CustomRepeaterRemoteMethod();
                    StaffAccount.StaffSalaryOtherAmounts();
                    StaffAccount.ShowHideOldBalance();
                    StaffAccount.CalculateSalaryBalanceAmount();
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }

    function editSalaryLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'"
        var editUrl = "window.location.href='" + $("#hdnAddEditStaffSalary").val() + "/" + rowdata.RowKey + "'"
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="' + editUrl + '"><i class="fa fa-pencil" aria-hidden="true"></i>' + Resources.Edit + '</button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="deleteStaffSalary(' + temp + ') "><i class="fa fa-trash" aria-hidden="true"></i>' + Resources.Delete + '</button>'

    }

    function formatSalaryDate(cellValue, options, rowdata, action) {
        if (rowdata.ToDate) {
            if (rowdata.FromDate == rowdata.ToDate)
                return moment(rowdata.FromDate.toUpperCase()).format('DD/MM/YYYY');
            else
                return moment(rowdata.FromDate.toUpperCase()).format('DD/MM/YYYY') + " - " + moment(rowdata.ToDate.toUpperCase()).format('DD/MM/YYYY');

        }
        else {

            return moment(rowdata.FromDate.toUpperCase()).format('MMM YYYY');

        }
    }
    var getSalaryDetailById = function (data) {
        var SalaryTypeKey = $("#StaffKey").find("option:selected").data("type");
        $("#SalaryTypeKey").val(SalaryTypeKey);
        StaffAccount.ShowHideSalaryTypeColumns();
        var form = $("#frmStaffSalary");
        var data = data ? data : $(form).serializeToJSON({ associativeArrays: false });
        var obj = {};
        if (SalaryTypeKey == DbConstants.SalaryType.Salary) {
            data.FromDate = moment(data.SalaryMonth.toUpperCase(), "MMM YYYY").isValid() ? moment(data.SalaryMonth.toUpperCase(), "MMM YYYY").startOf('month').format('YYYY-MM-DD') : data.FromDate;
            data.ToDate = moment(data.SalaryMonth.toUpperCase(), "MMM YYYY").isValid() ? moment(data.SalaryMonth.toUpperCase(), "MMM YYYY").endOf('month').format('YYYY-MM-DD') : data.ToDate;
            if (obj.FromDate) {
                $("#SalaryMonth").val(moment(obj.FromDate, "YYYY-MM-DD").format('MMM YYYY'));
                data.SalaryMonth = data.FromDate;
            }
        }
        if (!data) {
            obj.FromDate = data.FromDate;
            obj.ToDate = data.ToDate;
            obj.StaffKey = data.StaffKey;
            obj.SalaryMonth = data.SalaryMonth;
            data = obj;
        }
        if (data.StaffKey && data.FromDate && data.ToDate) {
            $("#dvSalaryDetails").mLoading();
            $.ajax({
                url: $("#hdnStaffSalaryDetail").val(),
                type: "POST",
                data: data,
                success: function (result) {
                    $("#dvSalaryDetails").html(result);
                    $("form").removeData("validator");
                    $("form").removeData("unobtrusiveValidation");
                    $.validator.unobtrusive.parse("form");
                    AppCommon.FormatInputCase();
                    AppCommon.FormatDateInput();
                    //StaffAccount.CalculateSalaryDetailAmount();

                    $("select", $("#dvSalaryDetails")).selectpicker().on('hide.bs.select', function () {
                        $(this).trigger("focusout");
                    });
                    StaffAccount.StaffWageDetails();
                    StaffAccount.StaffOtherEarningDetails();
                    StaffAccount.StaffOtherDeductionDetails();
                    $("#dvStaffWageDetails [data-repeater-item]").each(function () {

                        //  StaffAccount.GetWageTypeDetailById($(this));

                        StaffAccount.CalculateWageTypeAmount(this);
                    })

                },
                error: function (xhr) {
                    console.log(xhr.responseText)
                    $("#dvSalaryDetails").mLoading("destroy");
                }
            });
        }
    }

    var calculateSalaryDetailAmount = function () {
        var TotalEarnings = $("[data-earnings]").map(function () {
            return this.value
        }).get().reduce(function (sum, n) {
            return sum += (parseFloat(n) ? parseFloat(n) : 0)
        }, 0)
        var TotalDeductions = $("[data-deductions]").map(function () {
            return this.value
        }).get().reduce(function (sum, n) {
            return sum += (parseFloat(n) ? parseFloat(n) : 0)
        }, 0)
        TotalEarnings = TotalEarnings ? TotalEarnings : 0;
        TotalDeductions = TotalDeductions ? TotalDeductions : 0;
        $("#TotalEarnings").val(parseFloat(TotalEarnings.toFixed(GlobalResources.RoundToDecimalPoint)).toString())
        $("#TotalDeductions").val(parseFloat(TotalDeductions.toFixed(GlobalResources.RoundToDecimalPoint)).toString())
        StaffAccount.CalculateSalaryTotalAmount();
    }
    var calculateSalaryTotalAmount = function (ev, _this) {
        var RowKey = $("#RowKey").val();
        var RoundOffCntrl = $("#RoundOff")[0];
        var TotalEarnings = $("#TotalEarnings").val();
        TotalEarnings = parseFloat(TotalEarnings) ? parseFloat(TotalEarnings) : 0;
        var TotalDeductions = $("#TotalDeductions").val();
        TotalDeductions = parseFloat(TotalDeductions) ? parseFloat(TotalDeductions) : 0;
        var NetAmount = TotalEarnings - TotalDeductions;
        $("input#NetSalary").val(parseFloat(NetAmount.toFixed(GlobalResources.RoundToDecimalPoint)).toString());
        var rounded = parseFloat(Math.round(NetAmount));
        var roundOff = AppCommon.RoundTo(NetAmount.toFixed(GlobalResources.RoundToDecimalPoint) - rounded.toFixed(GlobalResources.RoundToDecimalPoint), GlobalResources.RoundToDecimalPoint);
        if (_this && _this.id == RoundOffCntrl.id) {
            roundOff = $(RoundOffCntrl).val();
            roundOff = parseFloat(roundOff) ? parseFloat(roundOff) : 0;
        } else if (parseFloat(roundOff)) {
            $(RoundOffCntrl).val(roundOff);
        } else {
            $(RoundOffCntrl).val("");
        }
        NetAmount = NetAmount - roundOff;
        $("#TotalSalary").val(AppCommon.RoundTo(NetAmount, GlobalResources.RoundToDecimalPoint));
        if (!parseInt(RowKey))
            $("#PaidAmount").val(AppCommon.RoundTo(NetAmount, GlobalResources.RoundToDecimalPoint));
        StaffAccount.CalculateSalaryBalanceAmount();
    }
    var calculateSalaryBalanceAmount = function (ev) {
        var TotalSalary = $("#TotalSalary").val();
        TotalSalary = parseFloat(TotalSalary) ? parseFloat(TotalSalary) : 0;
        var StaffOldAmount = $("#StaffOldAmount").val();
        StaffOldAmount = parseFloat(StaffOldAmount) ? parseFloat(StaffOldAmount) : 0;
        var OldTotalPaid = $("#OldTotalPaid").val();
        OldTotalPaid = parseFloat(OldTotalPaid) ? parseFloat(OldTotalPaid) : 0;
        var PaidAmount = $("#PaidAmount").val();
        PaidAmount = parseFloat(PaidAmount) ? parseFloat(PaidAmount) : 0;
        var BattaAmount = $("#BattaDue").val();
        BattaAmount = parseFloat(BattaAmount) ? parseFloat(BattaAmount) : 0;
        TotalSalary = TotalSalary + StaffOldAmount + BattaAmount;
        var BalanceAmount = TotalSalary - PaidAmount - OldTotalPaid;
        //if (!ev || ev.type == "change") {
        if (BalanceAmount < 0) {
            PaidAmount = TotalSalary - OldTotalPaid;
            $("#PaidAmount").val((PaidAmount > 0 ? PaidAmount : ""));
            $("#BalanceAmount").val(0);

        } else {
            $("#BalanceAmount").val(BalanceAmount);
        }
        OldTotalPaid = OldTotalPaid + PaidAmount;
        $("#TotalPaid").val(AppCommon.RoundTo(OldTotalPaid, GlobalResources.RoundToDecimalPoint));
        //}

    }
    var checkSalaryOtherAmountTypeIsAddtion = function (_this) {
        var item = $(_this).closest("[data-repeater-item]")
        var obj = {};
        obj.id = $(_this).val();

        $.ajax({
            url: $("#hdnCheckOtherAmountTypeIsAddtion").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                $("[id*=IsAddition]", item).val(result);

                StaffAccount.CalculateSalaryTotalAmount();
            }
        });

    }
    var staffSalaryOtherAmounts = function () {
        $('#dvStaffOtherAmounts').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    $("[id*=RowKey]", this).val("0");
                    AppCommon.CustomRepeaterRemoteMethod();
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteStaffSalaryOther($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()
                            StaffAccount.CalculateSalaryTotalAmount();
                        });

                    }

                },
                repeatlist: 'OtherAmounts',

            });
    }

    var showHideOldBalance = function () {

        var StaffOldAmount = $("#StaffOldAmount").val();
        StaffOldAmount = parseFloat(StaffOldAmount) ? parseFloat(StaffOldAmount) : 0;
        if (StaffOldAmount) {
            $("#StaffOldAmount,[for=StaffOldAmount]").closest("[data-hidden]").show();
        } else {
            $("#StaffOldAmount,[for=StaffOldAmount]").closest("[data-hidden]").hide();
        }
        if (StaffOldAmount >= 0) {
            $("[for=StaffOldAmount]").html(Resources.OldBalance);
        } else {
            $("[for=StaffOldAmount]").html(Resources.OldAdvance);
        }


        var BattaDue = $("#BattaDue").val();
        BattaDue = parseFloat(BattaDue) ? parseFloat(BattaDue) : 0;
        if (BattaDue) {
            $("#BattaDue,[for=BattaDue]").closest("[data-hidden]").show();
        } else {
            $("#BattaDue,[for=BattaDue]").closest("[data-hidden]").hide();
        }
    }

    var enableDisableCheckbox = function (item, IsLoad) {
        var IsAutomatic = $("[data-automatic]", item).prop("checked");
        var chks = $("[id*=chkSelected]", item);

        $(chks).each(function () {
            var closest = $(this).closest("[data-repeater-item]")
            var AmountReceived = $("[name*=AmountReceived]", closest).val();
            AmountReceived = parseFloat(AmountReceived) ? parseFloat(AmountReceived) : 0;
            if (AmountReceived && IsLoad) {
                $(this).prop("checked", true)
            }

        });
        if (IsAutomatic) {
            chks.prop("checked", true).attr("disabled", true);
        }
        else {
            chks.removeAttr("disabled");
        }
        StaffAccount.CalculateRepaymentTotal(item)
    }
    var calculateRepaymentTotal = function (container) {
        var AmountReceived = $("[data-amount]").val();
        AmountReceived = parseFloat(AmountReceived) ? parseFloat(AmountReceived) : 0;
        var AmountCalculated = AmountReceived;
        var TotalDue = 0;
        var TotalAmountReceived = $("[id*=chkSelected]", container).toArray().reduce(function (sum, _this) {

            var item = $(_this).closest("tr")
            if (_this.checked) {
                var DueAmount = $("[name*=DueAmount]", item).val();
                DueAmount = parseFloat(DueAmount) ? parseFloat(DueAmount) : 0;
                TotalDue = TotalDue + DueAmount;
                if (AmountCalculated) {
                    AmountCalculated = AmountCalculated - DueAmount;
                    if (AmountCalculated >= 0) {
                        sum = sum + DueAmount;
                        $("[name*=AmountReceived]", item).val(AppCommon.RoundTo(DueAmount, GlobalResources.RoundToDecimalPoint));
                    } else {
                        sum = sum + AmountCalculated + DueAmount;
                        $("[name*=AmountReceived]", item).val(AppCommon.RoundTo(AmountCalculated + DueAmount, GlobalResources.RoundToDecimalPoint));
                        AmountCalculated = 0;
                    }
                } else {
                    $("[name*=AmountReceived]", item).val("");
                }
            } else {
                $("[name*=AmountReceived]", item).val("");
            }
            return sum;
        }, 0);
        $("#txtTotalPaidAmount", container).val(AppCommon.RoundTo(TotalAmountReceived, GlobalResources.RoundToDecimalPoint));
        if (TotalDue < AmountReceived) {
            $("[data-amount]").val(AppCommon.RoundTo(TotalDue, GlobalResources.RoundToDecimalPoint));
            StaffAccount.CalculateRepaymentTotal(container);
        }

    }

    var showHideSalaryTypeColumns = function () {
        var SalaryTypeKey = $("#SalaryTypeKey").val();
        if (SalaryTypeKey == DbConstants.SalaryType.Salary) {
            $(".dvSalary").show();
            $(".dvWage").hide();
        } else {
            $(".dvSalary").hide();
            $(".dvWage").show();
        }
    }
    var staffOtherEarningDetails = function () {
        $('#dvOtherEarnings').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    $("[id*=RowKey]", this).val("0");
                    $("[id*=IsAddition]", this).val(true);
                    AppCommon.CustomRepeaterRemoteMethod();

                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteStaffSalaryOther($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            remove.call();
                            StaffAccount.CalculateWageTotalAmount();
                        });

                    }

                },
                repeatlist: 'OtherEarnings',

            });
    }
    var staffOtherDeductionDetails = function () {
        $('#dvOtherDeductions').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    $("[id*=RowKey]", this).val("0");
                    $("[id*=IsAddition]", this).val(false);
                    AppCommon.CustomRepeaterRemoteMethod();

                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteStaffSalaryOther($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            remove.call();
                            StaffAccount.CalculateWageTotalAmount();
                        });

                    }

                },
                repeatlist: 'OtherDeductions',

            });
    }

    var calculateLOP = function () {

        var $form = $("form");
        var SalaryTypeKey = $("#SalaryTypeKey").val();
        var BasicSalary = $("input#MonthlySalary").val();
        BasicSalary = parseFloat(BasicSalary) ? parseFloat(BasicSalary) : 0;
        var NoOfWorkingDays = $("input#NoOfDaysWorked").val();
        NoOfWorkingDays = parseFloat(NoOfWorkingDays) ? parseFloat(NoOfWorkingDays) : 0;
        var month = AppCommon.ParseMMMYYYYDate($("input#SalaryMonth").val());
        var MonthKey = moment(month).month() + 1;
        var YearKey = moment(month).year();
        var totalDays = $("input#TotalWorkingDays").val();
        totalDays = parseFloat(totalDays) ? parseFloat(totalDays) : 0;
        var BaseWorkingDays = $("input#BaseWorkingDays").val();
        BaseWorkingDays = parseFloat(BaseWorkingDays) ? parseFloat(BaseWorkingDays) : 0;
        var SalaryAdvance = $("input#SalaryAdvance").val();
        SalaryAdvance = parseFloat(SalaryAdvance) ? parseFloat(SalaryAdvance) : 0;
        var PerDayAmount = BasicSalary / BaseWorkingDays;
        PerDayAmount = parseFloat(PerDayAmount) ? parseFloat(PerDayAmount) : 0;
        var LOP = (totalDays - NoOfWorkingDays) * PerDayAmount;
        LOP = parseFloat(LOP) ? parseFloat(LOP) : 0;
        if (SalaryTypeKey == DbConstants.SalaryType.Salary) {
            $("#LossOfPayAmount").val(parseFloat(LOP.toFixed(2)).toString())
        }
        StaffAccount.CalculateSalaryDetailAmount();
    }
    var formSalarySubmit = function () {
        var form = $('#frmStaffSalary');
        var validator = $(form).validate();
        var validate = $(form).valid();
        if (validate) {
            $(form).mLoading();
            $("[disabled]", $(form)).removeAttr("disabled");
            var data = $(form).serializeToJSON({
                associativeArrays: false
            });
            if (data.SalaryTypeKey == DbConstants.SalaryType.Salary) {
                data.FromDate = moment(data.SalaryMonth.toUpperCase(), "MMM YYYY").startOf('month').format('YYYY-MM-DD');
                data.ToDate = moment(data.SalaryMonth.toUpperCase(), "MMM YYYY").endOf('month').format('YYYY-MM-DD');
            } else {
                if (data.FromDate) {
                    $("#SalaryMonth").val(moment(data.FromDate, "YYYY-MM-DD").format('MMM YYYY'));
                    data.SalaryMonth = data.FromDate;
                }
            }
            $.ajax({
                url: $(form)[0].action,
                type: $(form)[0].method,
                data: { model: data },
                success: function (result) {
                    if (result.IsSuccessful) {
                        toastr.success(result.Message, Resources.Success)
                        var obj = {};
                        obj.month = moment(data.SalaryMonth).format("M");
                        obj.year = moment(data.SalaryMonth).format("YYYY");
                        window.location.href = $("#hdnStaffSalaryList").val() + "?" + $.param(obj);
                    } else {
                        toastr.error(result.Message, Resources.Failed)
                    }
                    $(form).mLoading("destroy");

                },
                error: function (request, status, error) {
                    $(form).mLoading("destroy");
                    console.log(request.responseText);

                }
            });

        }
        else {
            validator.focusInvalid();
        }
        return false;
    }
    var adjustAmount = function (container, resultKey) {


        var TotalAmountReceived = $("[data-amount]", container).toArray().reduce(function (sum, _this) {

            var item = $(_this).closest("tr")
            var DueAmount = $("[name*=DueAmount]", item).val();
            DueAmount = parseFloat(DueAmount) ? parseFloat(DueAmount) : 0;
            var Amount = $(_this).val();
            Amount = parseFloat(Amount) ? parseFloat(Amount) : 0;
            if (Amount > DueAmount) {
                sum = sum + DueAmount;
                $("[data-amount]", item).val(DueAmount);
            } else {
                sum = sum + Amount;
            }

            return sum;
        }, 0);
        $(resultKey).val(TotalAmountReceived);
        $("#txtTotalPaidAmount", container).val(TotalAmountReceived);
        StaffAccount.CalculateSalaryDetailAmount();
    }

    var resetSearch = function () {
        var type = $("#tab-accounttype li a.active").data("val");
        $("#FromDate,#ToDate").val("");
        if (type == 1) {
            $("#ToDate").val(moment().format("DD/MM/YYYY"))
        }
        StaffAccount.GetAllStaffTransaction();
    }
    var appendStatmentDetails = function () {

        var url = $("#hdnStatementDetailPath").val() + "?no-cache=" + new Date().getTime();
        $.ajax({
            type: 'GET',
            crossDomain: true,
            url: url,
            success: function (response) {

                AppCommon.HandleBarHelpers();
                $("[data-details]").each(function () {
                    var xmlString = $(this).data("details");
                    if (xmlString) {
                        xmlString = "<Root>" + xmlString + "</Root>"
                        var xmlDoc = $.parseXML(xmlString);
                        var result = AppCommon.Xml2Json(xmlDoc)
                        result = result.Root;
                        var template = Handlebars.compile(response);
                        html = template(result);
                        $(this).append(html);
                        $(this).removeAttr("data-details");
                    }
                })


            },
            error: function (xhr) {

            },
            complete: function () {

            }
        })
    }

    return {

        GetAllStaffAccount: getAllStaffAccount,
        GetStaffAccounts: getStaffAccounts,
        GetAllStaffTransaction: getAllStaffTransaction,
        ShowHideFromDate: showHideFromDate,
        StaffTransactionPopup: staffTransactionPopup,
        StaffReceiptPopup: staffReceiptPopup,
        StaffPaymentPopup: staffPaymentPopup,
        StaffAdvancePopup: staffAdvancePopup,
        CalculateBalanceAmount: calculateBalanceAmount,
        GetAllStaffWages: getAllStaffWages,
        StaffWagePopup: staffWagePopup,
        StaffWageDetails: staffWageDetails,
        StaffWageOtherAmounts: staffWageOtherAmounts,
        GetWageTypeDetailById: getWageTypeDetailById,
        CheckWageOtherAmountTypeIsAddtion: checkWageOtherAmountTypeIsAddtion,
        CalculateWageTypeAmount: calculateWageTypeAmount,
        CalculateWageTotalAmount: calculateWageTotalAmount,
        CalculateWageBalanceAmount: calculateWageBalanceAmount,
        GetAllStaffSalaries: getAllStaffSalaries,
        GetSalaryDetailById: getSalaryDetailById,
        StaffSalaryPopup: staffSalaryPopup,
        StaffSalaryOtherAmounts: staffSalaryOtherAmounts,
        CalculateSalaryDetailAmount: calculateSalaryDetailAmount,
        CalculateSalaryTotalAmount: calculateSalaryTotalAmount,
        CalculateSalaryBalanceAmount: calculateSalaryBalanceAmount,
        CheckSalaryOtherAmountTypeIsAddtion: checkSalaryOtherAmountTypeIsAddtion,
        ShowHideOldBalance: showHideOldBalance,
        EnableDisableCheckbox: enableDisableCheckbox,
        CalculateRepaymentTotal: calculateRepaymentTotal,
        ShowHideSalaryTypeColumns: showHideSalaryTypeColumns,
        StaffOtherEarningDetails: staffOtherEarningDetails,
        StaffOtherDeductionDetails: staffOtherDeductionDetails,
        CalculateLOP: calculateLOP,
        FormSalarySubmit: formSalarySubmit,
        AdjustAmount: adjustAmount,
        ResetSearch: resetSearch,
        AppendStatmentDetails: appendStatmentDetails
    }
}());

function deleteStaffAdvance(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffAdvance,
        actionUrl: $("#hdnDeleteStaffAdvance").val(),
        actionValue: id,
        dataRefresh: function () {
            window.location.reload();
        }
    });
}
function deleteStaffReceipt(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffReceipt,
        actionUrl: $("#hdnDeleteStaffReceipt").val(),
        actionValue: id,
        dataRefresh: function () {
            window.location.reload();
        }
    });
}

function deleteStaffTransaction(id) {
    var type = $("#tab-accounttype li a.active").data("val");
    if (type == 2) {
        url = $("#hdnDeleteStaffReceipt").val();
    } else if (type == 3) {
        url = $("#hdnDeleteStaffPayment").val();
    } else if (type == 4) {
        url = $("#hdnDeleteStaffAdvance").val();
    }
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffTransactions,
        actionUrl: url,
        actionValue: id,
        dataRefresh: function () {
            $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        }
    });
}
function StaffAccountPopupLoad() {
    AppCommon.FormatInputCase();
    AppCommon.FormatDateInput();
    var RowKey = $("#RowKey", $("#frmStaffReceipt")).val();
    StaffAccount.EnableDisableCheckbox($('#dvAdvances'), true);

}
function deleteStaffWage(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffWage,
        actionUrl: $("#hdnDeleteStaffWage").val(),
        actionValue: id,
        dataRefresh: function () {
            $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        }
    });
}
function deleteStaffWageDetail(rowkey, _this, remove) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffWageDetail,
        actionUrl: $("#hdnDeleteStaffWageDetail").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                remove.call();
                $(_this).remove()
                StaffAccount.CalculateSalaryDetailAmount();
            });
        }
    });
}

function deleteStaffWageOther(rowkey, _this, remove) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffWageOther,
        actionUrl: $("#hdnDeleteStaffWageOther").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                remove.call();
                $(_this).remove()
                StaffAccount.CalculateWageTotalAmount();
            });
        }
    });
}
function deleteStaffSalary(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffSalary,
        actionUrl: $("#hdnDeleteStaffSalary").val(),
        actionValue: id,
        dataRefresh: function () {
            $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        }
    });
}
function deleteStaffSalaryOther(rowkey, _this, remove) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffSalaryOther,
        actionUrl: $("#hdnDeleteStaffSalaryOther").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                remove.call();
                $(_this).remove()
                StaffAccount.CalculateSalaryDetailAmount();
            });
        }
    });
}