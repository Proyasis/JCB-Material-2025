var Dashboard = (function () {
    var getWorkCount = function () {
        $("#dvWorkCount").mLoading();
        $("#dvWorkCount").css("min-height", "162px");
        var obj = {};
        obj.type = "count";
        obj.CustomerKey = $("#VehicleKey").val();
        obj.StaffKey = $("#StaffKey").val();

        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {
                    result = result[0];
                    result.DateToday = moment().format("YYYY-MM-DD");
                    result.DateTomorrow = moment().add(1, 'days').format("YYYY-MM-DD");

                    var url = $("#hdnWorkCountPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("#dvWorkCount").html(html);
                            AppCommon.FormatCurrencyControl($("#dvWorkCount"), GlobalResources.RoundToDecimalPoint)
                            $("#dvWorkCount").css("min-height", "0px");
                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                        }
                    })
                } else {
                    $("#dvWorkCount").mLoading("destroy");
                    $("#dvWorkCount").css("min-height", "0px");
                }

            }

        });
    }
    var getTotalAmount = function (label) {
        $("#dvTotalAmount").mLoading();
        $("#dvTotalAmount").css("min-height", "162px");
        var obj = {};
        obj.type = "amount";
        obj.CustomerKey = $("#VehicleKey").val();
        obj.StaffKey = $("#StaffKey").val();
        obj.FromDate = $('#reportrange').data('daterangepicker').startDate.format("YYYY-MM-DD");
        obj.ToDate = $('#reportrange').data('daterangepicker').endDate.format("YYYY-MM-DD");
        var prevLabel = "last range";
        switch (label) {
            case "Today":
                obj.PrevFromDate = moment(obj.FromDate).subtract(1, 'days').format("YYYY-MM-DD");
                obj.PrevToDate = moment(obj.ToDate).subtract(1, 'days').format("YYYY-MM-DD");
                prevLabel = "Yesterday"
                break
            case "Yesterday":
                obj.PrevFromDate = moment(obj.FromDate).subtract(1, 'days').format("YYYY-MM-DD");
                obj.PrevToDate = moment(obj.ToDate).subtract(1, 'days').format("YYYY-MM-DD");
                prevLabel = moment(obj.PrevFromDate).format('ddd');
                break
            case "This Month":
                obj.PrevFromDate = moment(obj.FromDate).subtract(1, 'months').startOf('month').format("YYYY-MM-DD");
                obj.PrevToDate = moment(obj.FromDate).subtract(1, 'months').endOf('month').format("YYYY-MM-DD");
                prevLabel = moment(obj.PrevFromDate).format('MMM');
                break
            case "Last Month":
                obj.PrevFromDate = moment(obj.FromDate).subtract(1, 'months').startOf('month').format("YYYY-MM-DD");
                obj.PrevToDate = moment(obj.FromDate).subtract(1, 'months').endOf('month').format("YYYY-MM-DD");
                prevLabel = moment(obj.PrevFromDate).format('MMM');
                break

            default:
                var days = moment(obj.ToDate).diff(moment(obj.FromDate), 'days')
                obj.PrevFromDate = moment(obj.ToDate).add(1, 'days').format("YYYY-MM-DD");
                obj.PrevToDate = moment(obj.PrevFromDate).add(days, 'months').endOf('month').format("YYYY-MM-DD");
                prevLabel = "last " + days + " days";
                break
        }
        if (label == "Custom Range") {
            label = moment(obj.FromDate).format('MMMM D, YYYY') + "-" + moment(obj.ToDate).format('MMMM D, YYYY');
        }
        obj.PrevFromDate = moment(obj.FromDate).subtract(1, 'months').startOf('month').format("YYYY-MM-DD");
        obj.PrevToDate = moment(obj.FromDate).subtract(1, 'months').endOf('month').format("YYYY-MM-DD");
        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {

                    var prevResult = result[1];
                    result = result[0];
                    result.FromTicks = moment(obj.FromDate).unix();
                    result.ToTicks = moment(obj.ToDate).unix();
                    $("#lblTotalAmount").html(label);
                    result.PrevLabel = prevLabel;
                    result.PrevWork = prevResult ? prevResult.CurrentWork : 0;
                    result.PrevIncome = prevResult ? prevResult.CurrentIncome : 0;
                    result.PrevExpense = prevResult ? prevResult.CurrentExpense : 0;

                    result.WorkDifferece = result.CurrentWork - result.PrevWork;
                    result.WorkPercent = result.WorkDifferece * 100 / (result.WorkDifferece >= 0 ? (result.CurrentWork ? result.CurrentWork : 1) : (result.PrevWork ? result.PrevWork : 1));
                    result.WorkPercent = result.CurrentWork ? result.WorkPercent : 0;

                    result.IncomeDifferece = result.CurrentIncome - result.PrevIncome;
                    result.IncomePercent = result.IncomeDifferece * 100 / (result.IncomeDifferece >= 0 ? (result.CurrentIncome ? result.CurrentIncome : 1) : (result.PrevIncome ? result.PrevIncome : 1));
                    result.IncomePercent = result.CurrentIncome ? result.IncomePercent : 0;
                    result.ExpenseDifferece = result.CurrentExpense - result.PrevExpense;
                    result.ExpensePercent = result.ExpenseDifferece * 100 / (result.ExpenseDifferece >= 0 ? (result.CurrentExpense ? result.CurrentExpense : 1) : (result.PrevExpense ? result.PrevExpense : 1));
                    result.ExpensePercent = result.CurrentExpense ? result.ExpensePercent : 0;

                    result.CurrentProfitLoss = result.CurrentIncome - result.CurrentExpense;
                    result.PrevProfitLoss = result.PrevIncome - result.PrevExpense;

                    result.ProfitLossDifferece = result.CurrentProfitLoss - result.PrevProfitLoss;
                    result.ProfitLossPercent = result.ProfitLossDifferece * 100 / (result.ProfitLossDifferece >= 0 ? (result.CurrentProfitLoss ? result.CurrentProfitLoss : 1) : (result.PrevProfitLoss ? result.PrevProfitLoss : 1));
                    result.ProfitLossPercent = result.CurrentProfitLoss ? result.ProfitLossPercent : 0;

                    var url = $("#hdnTotalAmountPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("#dvTotalAmount").html(html);
                            AppCommon.FormatCurrencyControl($("#dvTotalAmount"))
                            $("#dvTotalAmount").css("min-height", "0px");
                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                        }
                    })
                } else {
                    $("#dvTotalAmount").mLoading("destroy");
                    $("#dvTotalAmount").css("min-height", "0px");
                }

            }

        });
    }
    var expenseCompareChart = function () {
        $("#dvExpenseChart").mLoading();
        $("#dvExpenseChart").css("min-height", "400px");
        var obj = {};
        obj.type = "expense";
        obj.CustomerKey = $("#VehicleKey").val();
        obj.StaffKey = $("#StaffKey").val();
        //obj.FromDate = $("#FromDate").val();
        //obj.ToDate = $("#ToDate").val();
        //obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        //obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        //obj.PrevFromDate = $("#FromDate").val();
        //obj.PrevToDate = $("#ToDate").val();
        //obj.PrevFromDate = (obj.PrevFromDate && moment(obj.PrevFromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.PrevFromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.PrevFromDate);
        //obj.PrevToDate = (obj.PrevToDate && moment(obj.PrevToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.PrevToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.PrevToDate);
        var Selected = $("#hdnExpenseRange").val();
        obj.FromDate = moment(Selected).startOf('month').format("YYYY-MM-DD");
        obj.ToDate = moment(Selected).endOf('month').format("YYYY-MM-DD");
        obj.PrevFromDate = moment(obj.FromDate).subtract(1, 'months').startOf('month').format("YYYY-MM-DD");
        obj.PrevToDate = moment(obj.ToDate).subtract(1, 'months').endOf('month').format("YYYY-MM-DD");
        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {
                    var xLabels = [];
                    var data = [];
                    var Label1 = moment(obj.FromDate).format("MMMM");
                    var Label2 = moment(obj.PrevFromDate).format("MMMM");
                    var ExpenseTypes = result.filter(function (item) {
                        return item.RecordType == 0
                    }).map(function (item) {
                        return {
                            key: item.ExpenseTypeKey, value: item.ExpenseTypeName
                        };
                    });
                    var result = result.filter(function (item) {
                        return item.RecordType
                    })
                    var totalExpense = result.filter(function (item) {
                        return item.RecordType == 1
                    }).reduce(function (sum, item) {
                        return sum + item.Amount;
                    }, 0);
                    var totalprevExpense = result.filter(function (item) {
                        return item.RecordType == 2
                    }).reduce(function (sum, item) {
                        return sum + item.Amount;
                    }, 0)
                    if (result.length) {
                        $(ExpenseTypes).each(function () {
                            var expenseItem = this;
                            var newItem = {};
                            var currAmount = result.filter(function (item) {
                                return item.RecordType == 1 && item.ExpenseTypeKey == expenseItem.key;
                            }).map(function (item) {
                                return AppCommon.RoundTo((item.Amount * 100 / totalExpense), GlobalResources.RoundToDecimalPoint);
                            });
                            currAmount = parseFloat(currAmount) ? parseFloat(currAmount) : 0;
                            newItem[Label1] = currAmount;
                            expenseItem.currAmount = currAmount;
                            var prevAmount = result.filter(function (item) {
                                return item.RecordType == 2 && item.ExpenseTypeKey == expenseItem.key;
                            }).map(function (item) {
                                return AppCommon.RoundTo((item.Amount * 100 / totalprevExpense), GlobalResources.RoundToDecimalPoint);
                            });
                            prevAmount = parseFloat(prevAmount) ? parseFloat(prevAmount) : 0;
                            newItem[Label2] = prevAmount;
                            expenseItem.prevAmount = prevAmount;
                            if (prevAmount || currAmount)
                                data.push(newItem);
                        });

                        ExpenseTypes.forEach(function (item) {
                            if (item.prevAmount || item.currAmount)
                                xLabels.push(item.value)
                        });
                    }
                    $("#dvExpenseChart").mLoading("destroy");
                    var chart = c3.generate({
                        bindto: '#dvExpenseChart',
                        padding: {
                            right: 20
                        },
                        size: {
                            width: 300
                        },
                        data: {

                            json: data,
                            keys: {
                                value: [Label1, Label2],
                            },
                            type: 'bar',
                            labels: {
                                format: function (v, id, i, j) {
                                    return v ? v.toString() + " %" : "";
                                },

                            },

                            empty: { label: { text: "No Data Available" } },
                        },
                        bar: {
                            width: {
                                ratio: 0.3
                            }
                        },
                        axis: {
                            x: {
                                label: {
                                    show: false,
                                    position: 'outer-right'
                                    // inner-right : default
                                    // inner-center
                                    // inner-left
                                    // outer-right
                                    // outer-center
                                    // outer-left
                                },
                                type: 'category',
                                categories: xLabels,
                                tick: {
                                    rotate: 20,

                                },
                            },
                            y: {
                                min: 0,
                                max: 100,
                                padding: { top: 0, bottom: 0 },

                            },
                            rotated: true,
                        },
                        legend: {
                            position: 'bottom'
                        },

                    });
                    $("#dvExpenseChart").css("min-height", "0px");
                } else {
                    $("#dvExpenseChart").mLoading("destroy");
                    $("#dvExpenseChart").css("min-height", "0px");
                }
                setColumnHeight($("#dvColumn1"), $("#dvColumn2"))
            }

        });

    }
    var profitLossCompareChart = function () {
        $("#dvProfitLossChart").mLoading();
        $("#dvProfitLossChart").css("min-height", "400px");
        var obj = {};
        obj.type = "profitloss";
        obj.CustomerKey = $("#VehicleKey").val();
        obj.StaffKey = $("#StaffKey").val();
        var Selected = $('#hdnProfitLossRange').val();
        obj.FromDate = moment(Selected).startOf('year').format("YYYY-MM-DD");
        obj.ToDate = moment(Selected).endOf('year').format("YYYY-MM-DD");
        obj.PrevFromDate = moment(obj.FromDate).subtract(1, 'years').startOf('year').format("YYYY-MM-DD");
        obj.PrevToDate = moment(obj.ToDate).subtract(1, 'years').endOf('year').format("YYYY-MM-DD");
        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {
                    var xLabels = [];
                    var data = [];
                    var Label1 = moment(obj.PrevFromDate).format("YYYY");
                    var Label2 = moment(obj.FromDate).format("YYYY");
                    xLabels = getMonthArray().sort(function (a, b) { return a - b });
                    xLabels.forEach(function (month) {
                        var newItem = {};
                        var currAmount = result.filter(function (item) {
                            return item.RecordType == 1 && item.TransactionDate == month;
                        }).map(function (item) {

                            return AppCommon.RoundTo(item.TotalAmount, GlobalResources.RoundToDecimalPoint);
                        });
                        currAmount = parseFloat(currAmount) ? parseFloat(currAmount) : 0;
                        newItem[Label1] = currAmount;
                        var prevAmount = result.filter(function (item) {
                            return item.RecordType == 2 && item.TransactionDate == month;
                        }).map(function (item) {
                            return AppCommon.RoundTo(item.TotalAmount, GlobalResources.RoundToDecimalPoint);
                        });
                        prevAmount = parseFloat(prevAmount) ? parseFloat(prevAmount) : 0;
                        newItem[Label2] = prevAmount;
                        data.push(newItem);
                    })
                    xLabels = xLabels.map(function (item) {
                        return moment().month(item - 1).format("MMM")
                    })

                    $("#dvProfitLossChart").mLoading("destroy");
                    var chart = c3.generate({
                        bindto: '#dvProfitLossChart',

                      
                        data: {

                            json: data,
                            keys: {
                                value: [Label1, Label2],
                            },
                            type: 'line',
                            //labels: {
                            //    format: function (v, id, i, j) {
                            //        return v ? v.toString() : "";
                            //    },

                            //},

                            empty: { label: { text: "No Data Available" } },
                        },
                        padding: {
                            right: 20,
                        },
                        bar: {
                            width: {
                                ratio: 0.3
                            }
                        },
                        axis: {
                            x: {
                                label: {
                                    show: false,

                                    // inner-right : default
                                    // inner-center
                                    // inner-left
                                    // outer-right
                                    // outer-center
                                    // outer-left
                                },

                                type: 'category',
                                categories: xLabels,
                                tick: {
                                    culling: {
                                        max: 30 // the number of tick texts will be adjusted to less than this value
                                    },
                                    multiline: false
                                    // for normal axis, default on
                                    // for category axis, default off
                                }
                            },
                            y: {
                                padding: { bottom: 0 },
                                tick: {
                                    format: function (value) {
                                        return AppCommon.FormatCurrency(value)
                                    }
                                }
                            }
                        },
                        grid: {
                            y: {
                                lines: [{ value: 0 }]
                            },
                        },
                        legend: {
                            position: 'bottom'
                        },

                    });
                    $("#dvProfitLossChart").css("min-height", "0px");

                } else {
                    $("#dvProfitLossChart").mLoading("destroy");
                    $("#dvProfitLossChart").css("min-height", "0px");
                }
                setColumnHeight($("#dvColumn1"), $("#dvColumn2"))
            }

        });

    }
    var getRecentActivity = function () {
        $("#dvRecentActivity").mLoading();
        $("#dvRecentActivity").css("min-height", "460px");
        var obj = {};
        obj.type = "recent";

        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {

                    result = {
                        RecentActivities: result
                    }


                    var url = $("#hdnRecentActivityPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("#dvRecentActivity").html(html);
                            AppCommon.FormatCurrencyControl($("#dvRecentActivity"))
                            $("#dvRecentActivity").css("min-height", "0px");

                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                            setColumnHeight($("#dvColumn1"), $("#dvColumn2"))
                        }
                    })
                } else {
                    $("#dvRecentActivity").mLoading("destroy");
                    $("#dvRecentActivity").css("min-height", "0px");
                    setColumnHeight($("#dvColumn1"), $("#dvColumn2"))

                }

            }

        });
    }
    var getOutstandingReceipt = function () {
        $("#dvOutstandingReceipt").mLoading();
        $("#dvOutstandingReceipt").css("min-height", "174px");
        var obj = {};
        obj.type = "ocustomer";

        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {

                    result = {
                        OutstandingReceipts: result
                    }


                    var url = $("#hdnOutstandingReceiptPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("#dvOutstandingReceipt").html(html);
                            AppCommon.FormatCurrencyControl($("#dvOutstandingReceipt"))
                            $("#dvOutstandingReceipt").css("min-height", "0px");

                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                            setColumnHeight($("#dvColumn1"), $("#dvColumn2"))
                        }
                    })
                } else {
                    $("#dvOutstandingReceipt").mLoading("destroy");
                    $("#dvOutstandingReceipt").css("min-height", "0px");
                    setColumnHeight($("#dvColumn1"), $("#dvColumn2"))

                }

            }

        });
    }
    var getOutstandingPayment = function () {
        $("#dvOutstandingPayment").mLoading();
        $("#dvOutstandingPayment").css("min-height", "174px");
        var obj = {};
        obj.type = "osupplier";

        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {

                    result = {
                        OutstandingPayments: result
                    }


                    var url = $("#hdnOutstandingPaymentPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("#dvOutstandingPayment").html(html);
                            AppCommon.FormatCurrencyControl($("#dvOutstandingPayment"))
                            $("#dvOutstandingPayment").css("min-height", "0px");

                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                            setColumnHeight($("#dvColumn1"), $("#dvColumn2"))
                        }
                    })
                } else {
                    $("#dvOutstandingPayment").mLoading("destroy");
                    $("#dvOutstandingPayment").css("min-height", "0px");
                    setColumnHeight($("#dvColumn1"), $("#dvColumn2"))

                }

            }

        });
    }
    var getCashInStaffHand = function () {
        $("#dvCashInStaffHand").mLoading();
        $("#dvCashInStaffHand").css("min-height", "174px");
        var obj = {};
        obj.type = "ostaff";

        $.ajax({
            type: "Get",
            url: $("#hdnGetDashboardData").val(),
            data: obj,
            success: function (result) {
                if (result) {

                    result = {
                        CashInStaffHands: result
                    }


                    var url = $("#hdnCashInStaffHandPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("#dvCashInStaffHand").html(html);
                            AppCommon.FormatCurrencyControl($("#dvCashInStaffHand"))
                            $("#dvCashInStaffHand").css("min-height", "0px");

                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                            setColumnHeight($("#dvColumn1"), $("#dvColumn2"))
                        }
                    })
                } else {
                    $("#dvCashInStaffHand").mLoading("destroy");
                    $("#dvCashInStaffHand").css("min-height", "0px");
                    setColumnHeight($("#dvColumn1"), $("#dvColumn2"))

                }

            }

        });
    }
    return {
        GetWorkCount: getWorkCount,
        GetTotalAmount: getTotalAmount,
        ExpenseCompareChart: expenseCompareChart,
        ProfitLossCompareChart: profitLossCompareChart,
        GetRecentActivity: getRecentActivity,
        GetOutstandingReceipt: getOutstandingReceipt,
        GetOutstandingPayment: getOutstandingPayment,
        GetCashInStaffHand: getCashInStaffHand
    }
}());
function getMonthArray() {
    var month = 12;
    var arrMonths = [];

    while (month) {
        arrMonths.push(month);
        month--;
    }

    return arrMonths;
}

function setColumnHeight(fromDiv, ToDiv) {
    var height = $(fromDiv).height();
    $(ToDiv).height(height);
}