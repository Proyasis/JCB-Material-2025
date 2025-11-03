var Report = (function () {

    var getDaybook = function () {
        $("#dvDaybook").mLoading();
        var obj = {};
        obj.RowKey = $("#RowKey").val();
        obj.FromDate = $("#FromDate").val();
        obj.ToDate = $("#ToDate").val();
        obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        obj.PeriodOnly = $("#chkPeriodOnly").prop("checked");
        AjaxHelper.ajaxAsync("POST", $("#hdnGetDaybook").val(), { model: obj }, function () {
            var response = this;
            $("#dvDaybook").html(response);
            Report.CalculateDaybookBalance();
            AppCommon.FormatCurrencyControl($("#dvDaybook"), GlobalResources.RoundToDecimalPoint)
        });

    }
    var showHideFromDate = function () {
        //var periodOnly = $("#chkPeriodOnly[type=checkbox]")[0].checked;
        //if (!$("#FromDate").val() || !periodOnly) {
        //    $("#FromDate").val($("#ToDate").val());
        //}
    }
    var getIncomeStatement = function () {
        $("#dvIncomeStatement").mLoading();
        var Type = $("#tab-incomestatement li a[data-toggle=tab].active").data("val");
        var obj = {};
        //if (Type == 1) {
            obj.CustomerKey = $("#CustomerKey").val();
            obj.EmployeeKey = $("#EmployeeKey").val();
        //}
        obj.VehicleKey = $("#VehicleKey").val();
        obj.FromDate = $("#FromDate").val();
        obj.ToDate = $("#ToDate").val();
        obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        if (Type == 1) {
            AjaxHelper.ajaxAsync("GET", $("#hdnGetIncomeStatement").val(), obj, function () {
                var response = this;
                $("#dvIncomeStatement").html(response);
                AppCommon.FormatCurrencyControl($("#dvIncomeStatement"), GlobalResources.RoundToDecimalPoint)
            });
        } else {
            AjaxHelper.ajaxAsync("GET", $("#hdnGetVehicleSummary").val(), obj, function () {
                $("#dvIncomeStatement").html("");
                var response = this;
                if (response.length > 0) {
                    //response = response.filter(function (item) {
                    //    return item.VehicleKey
                    //});
                    var result = {
                        IncomeStatements: $.extend(true, [], response)
                    };
                    var ExpenseTypes = [];
                  
                    var vehicles = result.IncomeStatements.filter(function (item) {
                        return item.VehicleKey
                    }).map(function (item) {
                        return item.VehicleKey
                    }).unique();
                    result.ExpenseTypes = result.IncomeStatements.map(function (item) {
                        if (ExpenseTypes.indexOf(item.ExpenseTypeKey) == -1) {
                            ExpenseTypes.push(item.ExpenseTypeKey)
                            var Total = result.IncomeStatements.filter(function (totalitem) {
                                return totalitem.ExpenseTypeKey == item.ExpenseTypeKey;
                            }).reduce(function (sum, totalitem) {
                                return sum + totalitem.Amount
                            }, 0);
                            return { key: item.ExpenseTypeKey, value: item.ExpenseTypeName, Total: Math.abs(Total), type: Total }
                        } else
                            return null;
                    }).filter(function (item) {
                        return item;
                    }).sort(function (a, b) { return a.key - b.key });;

                    result.ClosingBalance = result.IncomeStatements.reduce(function (sum, item) {
                        return sum + item.Amount
                    }, 0);
                    result.ClosingIconClass = result.ClosingBalance >= 0 ? 'fa-arrow-up w3-text-green' : 'fa-arrow-down w3-text-red';
                    result.ClosingClassName = result.ClosingBalance >= 0 ? "w3-text-green" : "w3-text-red";
                    result.ClosingBalance = Math.abs(result.ClosingBalance);
                    result.ColSpan = result.ExpenseTypes.length + 3;

                    result.Vehicles = vehicles.map(function (vehicle, index) {
                        var vehcileitem = {};
                        vehcileitem.TotalIncome = 0;
                        vehcileitem.Style = !index && vehicles.length == 1 ? "display: table-row-group;" : null;
                        vehcileitem.VehicleName = result.IncomeStatements.filter(function (item) {
                            return item.VehicleKey == vehicle;
                        }).map(function (item) {
                            return item.VehicleName + (item.RegistrationNumber ? " " + item.RegistrationNumber : "");
                        })[0];
                        var vehicleItems = result.IncomeStatements.filter(function (item) {
                            return item.VehicleKey && item.VehicleKey == vehicle
                        });
                        vehcileitem.IncomeStatements = vehicleItems.map(function (item, i) {
                            item["ExpenseTypes"] = [];


                            $(result.ExpenseTypes).each(function (i, _this) {
                                var value = null;
                                if (!_this.key) {
                                    if (_this.key == item.ExpenseTypeKey) {
                                        item.Income = Math.abs(item.Amount);
                                        vehcileitem.TotalIncome += (parseFloat(item.Income) ? parseFloat(item.Income) : 0)
                                    }
                                }
                                else if (_this.key == item.ExpenseTypeKey) {
                                    value = Math.abs(item.Amount)
                                    item["ExpenseTypes"].push(value);
                                } else {
                                    item["ExpenseTypes"].push("");
                                }

                            });

                            return item;
                        });
                        vehcileitem.ExpenseTypes = result.ExpenseTypes.map(function (item) {

                            var Total = vehcileitem.IncomeStatements.filter(function (totalitem) {
                                return totalitem.ExpenseTypeKey == item.key;
                            }).reduce(function (sum, totalitem) {
                                return sum + totalitem.Amount
                            }, 0);
                            return { key: item.key, value: item.name, Total: Math.abs(Total) }

                        }).filter(function (item) {
                            return item && item.key;
                        }).sort(function (a, b) { return a.key - b.key });

                        //vehcileitem.Income = vehcileitem.IncomeStatements.filter(function (totalitem) {
                        //    return totalitem.Amount > 0;
                        //}).reduce(function (sum, item) {
                        //    return sum + item.Amount
                        //}, 0);

                        vehcileitem.TotalExpense = vehcileitem.IncomeStatements.filter(function (totalitem) {
                            return totalitem.Amount < 0;
                        }).reduce(function (sum, item) {
                            return sum + item.Amount
                        }, 0);
                        vehcileitem.TotalExpense = Math.abs(vehcileitem.TotalExpense);
                        vehcileitem.ClosingBalance = vehcileitem.IncomeStatements.reduce(function (sum, item) {
                            return sum + item.Amount
                        }, 0);
                        vehcileitem.ClosingIconClass = vehcileitem.ClosingBalance >= 0 ? 'fa-arrow-up w3-text-green' : 'fa-arrow-down w3-text-red';
                        vehcileitem.ClosingClassName = vehcileitem.ClosingBalance >= 0 ? "w3-text-green" : "w3-text-red";
                        vehcileitem.ClosingBalance = Math.abs(vehcileitem.ClosingBalance);
                        return vehcileitem;
                    });

                    var nonVehicleExpense ={};
                    nonVehicleExpense.TotalIncome = 0;
                    nonVehicleExpense.VehicleName = "Overhead Expeses";
                    var noVehicleItems = result.IncomeStatements.filter(function (item) {
                        return !item.VehicleKey
                    });
                    nonVehicleExpense.IncomeStatements = noVehicleItems.map(function (item, i) {
                        item["ExpenseTypes"] = [];


                        $(result.ExpenseTypes).each(function (i, _this) {
                            var value = null;
                           
                            if (_this.key == item.ExpenseTypeKey) {
                                value = Math.abs(item.Amount)
                                item["ExpenseTypes"].push(value);
                            } else {
                                item["ExpenseTypes"].push("");
                            }

                        });

                        return item;
                    });
                    nonVehicleExpense.ExpenseTypes = result.ExpenseTypes.map(function (item) {

                        var Total = nonVehicleExpense.IncomeStatements.filter(function (totalitem) {
                            return totalitem.ExpenseTypeKey == item.key;
                        }).reduce(function (sum, totalitem) {
                            return sum + totalitem.Amount
                        }, 0);
                        return { key: item.key, value: item.name, Total: Math.abs(Total) }

                    }).filter(function (item) {
                        return item && item.key;
                    }).sort(function (a, b) { return a.key - b.key });
                    nonVehicleExpense.TotalExpense = nonVehicleExpense.IncomeStatements.filter(function (totalitem) {
                        return totalitem.Amount < 0;
                    }).reduce(function (sum, item) {
                        return sum + item.Amount
                    }, 0);
                    nonVehicleExpense.TotalExpense = Math.abs(nonVehicleExpense.TotalExpense);
                    nonVehicleExpense.ClosingBalance = nonVehicleExpense.IncomeStatements.reduce(function (sum, item) {
                        return sum + item.Amount
                    }, 0);
                    nonVehicleExpense.ClosingIconClass = nonVehicleExpense.ClosingBalance >= 0 ? 'fa-arrow-up w3-text-green' : 'fa-arrow-down w3-text-red';
                    nonVehicleExpense.ClosingClassName = nonVehicleExpense.ClosingBalance >= 0 ? "w3-text-green" : "w3-text-red";
                    nonVehicleExpense.ClosingBalance = Math.abs(nonVehicleExpense.ClosingBalance);
                    result.Vehicles.push(nonVehicleExpense);
                    result.ExpenseTypes = result.ExpenseTypes.filter(function (item) {
                        return item.key;
                    });
                    var url = $("#hdnVehicleSummaryPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("#dvIncomeStatement").html(html);
                            AppCommon.FormatCurrencyControl($("#dvIncomeStatement"), GlobalResources.RoundToDecimalPoint)

                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                        }
                    })
                } else {
                    $("#dvIncomeStatement").mLoading("destroy");
                }

            });
        }

    }
    var getGSTFiling = function () {
        $("#dvGSTFiling").mLoading();
        var obj = {};
        obj.GSTType = $("#tab-gstfiling li a[data-toggle=tab].active").data("val");
        ExpenseDate = $("#ExpenseDate").val();
        obj.Month = (ExpenseDate && moment(ExpenseDate.toUpperCase(), ["MMM YYYY"]).isValid() ? moment(ExpenseDate.toUpperCase(), ["MMM YYYY"]).format("M") : ExpenseDate);
        obj.Year = (ExpenseDate && moment(ExpenseDate.toUpperCase(), ["MMM YYYY"]).isValid() ? moment(ExpenseDate.toUpperCase(), ["MMM YYYY"]).format("YYYY") : ExpenseDate);

        $.ajax({
            type: "Get",
            url: $("#hdnGetGSTFiling").val(),
            datatype: "json",
            data: obj,
            success: function (result) {
                var xmlDoc = $.parseXML(result);
                result = AppCommon.Xml2Json(xmlDoc)
                result = result.GSTEFiling;

                if (parseInt(obj.GSTType)) {
                    var url = $("#hdnGSTEFilingPath").val();
                    if (obj.GSTType == DbConstants.GSTFilingType.GSTR1) {
                        url = $("#hdnGSTR1Path").val();
                    } else if (obj.GSTType == DbConstants.GSTFilingType.GSTR2) {
                        url = $("#hdnGSTR2Path").val();
                    }
                    else if (obj.GSTType == DbConstants.GSTFilingType.KeralaFloodCess) {
                        url = $("#hdnFloodCessPath").val();
                    }
                } else {
                    var url = $("#hdnOverviewPath").val();
                    result.TotalInputSGST = 0;
                    result.TotalInputCGST = 0;
                    result.TotalInputIGST = 0;
                    result.TotalOutputSGST = 0;
                    result.TotalOutputCGST = 0;
                    result.TotalOutputIGST = 0;
                    $(result.InvoiceTypes).each(function (i, item) {
                        if (item.InvoiceDetails) {

                            result.TotalInputSGST += item.InvoiceDetails.reduce(function (sum, subitem) {
                                return sum + (subitem.GSTFlow == 2 && subitem.SGSTAmount ? parseFloat(subitem.SGSTAmount) : 0);
                            }, 0);
                            result.TotalInputCGST += item.InvoiceDetails.reduce(function (sum, subitem) {
                                return sum + (subitem.GSTFlow == 2 && subitem.CGSTAmount ? parseFloat(subitem.CGSTAmount) : 0);
                            }, 0);
                            result.TotalInputIGST += item.InvoiceDetails.reduce(function (sum, subitem) {
                                return sum + (subitem.GSTFlow == 2 && subitem.IGSTAmount ? parseFloat(subitem.IGSTAmount) : 0);
                            }, 0);
                            result.TotalOutputSGST += item.InvoiceDetails.reduce(function (sum, subitem) {
                                return sum + (subitem.GSTFlow == 1 && subitem.SGSTAmount ? parseFloat(subitem.SGSTAmount) : 0);
                            }, 0);
                            result.TotalOutputCGST += item.InvoiceDetails.reduce(function (sum, subitem) {
                                return sum + (subitem.GSTFlow == 1 && subitem.CGSTAmount ? parseFloat(subitem.CGSTAmount) : 0);
                            }, 0);
                            result.TotalOutputIGST += item.InvoiceDetails.reduce(function (sum, subitem) {
                                return sum + (subitem.GSTFlow == 1 && subitem.IGSTAmount ? parseFloat(subitem.IGSTAmount) : 0);
                            }, 0);
                        }
                    });
                    result.SGSTFromSGST = 0;
                    result.SGSTReceivable = result.TotalInputSGST;
                    result.IGSTReceivable = result.TotalInputIGST;
                    result.CGSTReceivable = result.TotalInputCGST;
                    result.SGSTPayable = result.TotalOutputSGST;
                    result.IGSTPayable = result.TotalOutputIGST;
                    result.CGSTPayable = result.TotalOutputCGST;
                    if (result.TotalInputSGST || result.TotalOutputSGST) {
                        result.SGSTFromSGST = result.TotalInputSGST - result.TotalOutputSGST
                        result.SGSTFromSGST = result.SGSTFromSGST < 0 ? result.TotalInputSGST : result.TotalOutputSGST;
                        result.SGSTReceivable -= result.SGSTFromSGST;
                        result.SGSTPayable -= result.SGSTFromSGST;
                    }
                    if (result.TotalInputIGST) {
                        if (result.TotalOutputIGST) {
                            result.IGSTFromIGST = result.TotalInputIGST - result.TotalOutputIGST
                            result.IGSTFromIGST = result.IGSTFromIGST < 0 ? result.TotalInputIGST : result.TotalOutputIGST;
                            result.IGSTReceivable -= result.IGSTFromIGST;
                            result.IGSTPayable -= result.IGSTFromIGST;
                        }
                    }
                    if (result.TotalInputIGST && result.IGSTReceivable) {
                        if (result.TotalOutputIGST) {
                            result.IGSTFromIGST = result.TotalInputIGST - result.TotalOutputCGST
                            result.CGSTFromIGST = result.IGSTFromIGST < 0 ? result.TotalInputIGST : result.TotalOutputCGST;
                            result.IGSTReceivable -= result.IGSTFromIGST;
                            result.CGSTPayable -= result.CGSTFromIGST;
                        }
                    }
                    if (result.TotalInputCGST) {
                        if (result.TotalOutputCGST) {
                            result.CGSTFromCGST = result.TotalInputCGST - result.TotalOutputCGST
                            result.CGSTFromCGST = result.CGSTFromCGST < 0 ? result.TotalInputCGST : result.TotalOutputCGST;
                            result.CGSTReceivable -= result.CGSTFromCGST;
                            result.CGSTPayable -= result.CGSTFromCGST;
                        }
                    }

                }
                url = url + "?no-cache=" + new Date().getTime();
                $.ajax({
                    type: 'GET',
                    crossDomain: true,
                    url: url,
                    success: function (response) {

                        AppCommon.HandleBarHelpers();
                        var template = Handlebars.compile(response);
                        html = template(result);
                        $("#dvGSTFiling").html(html);
                        AppCommon.FormatCurrencyControl($("#dvGSTFiling"))


                    },
                    error: function (xhr) {

                    },
                    complete: function () {

                    }
                })

            }


        });

    }
    var calculateDaybookBalance = function () {
        var groups = $("[data-group]").toArray();
        $("[data-balance]").each(function () {
            var debitTotal = $("[data-debit-total]", this).data("debit-total");
            debitTotal = parseFloat(debitTotal) ? parseFloat(debitTotal) : 0;
            var creditTotal = $("[data-credit-total]", this).data("credit-total");
            creditTotal = parseFloat(creditTotal) ? parseFloat(creditTotal) : 0;
            var totalDataSet = this.dataset;
            var totalData = creditTotal - debitTotal;
            var openingData = $(this).prevAll("[data-opening]")[0].dataset;
            var OpeingBalance = openingData && parseFloat(openingData.opening) ? parseFloat(openingData.opening) : 0;

            if (OpeingBalance >= 0) {
                creditTotal = creditTotal + Math.abs(OpeingBalance);
            } else {
                debitTotal = debitTotal + Math.abs(OpeingBalance);
            }
            var TotalBalance = totalData && parseFloat(totalData) ? parseFloat(totalData) : 0;

            $("[data-credit-total]", this).html(AppCommon.RoundTo(creditTotal, GlobalResources.RoundToDecimalPoint));
            $("[data-debit-total]", this).html(AppCommon.RoundTo(debitTotal, GlobalResources.RoundToDecimalPoint));


            var currentClosing = groups.filter(function (item) {
                var itemData = item.dataset;
                return itemData.group == totalDataSet.group && itemData.closing;
            })[0];
            var nextOpening = groups.filter(function (item) {
                var itemData = item.dataset;
                return itemData.group == totalDataSet.group && itemData.opening;
            })[0];
            //var netClosing = groups.filter(function (item) {
            //    var itemData = item.dataset;
            //    return itemData.group == totalData.group && itemData.netbalance;
            //})[0];
            //var staffBatta = groups.filter(function (item) {
            //    var itemData = item.dataset;
            //    return itemData.group == totalData.group && itemData.batta;
            //})[0];
            //var staffHand = groups.filter(function (item) {
            //    var itemData = item.dataset;
            //    return itemData.group == totalData.group && itemData.hand;
            //})[0];

            //var staffBattaAmount = staffBatta ? staffBatta.dataset.batta : 0;
            //staffBattaAmount = parseFloat(staffBattaAmount) ? parseFloat(staffBattaAmount) : 0;
            //var staffHandAmount = staffHand ? staffHand.dataset.hand : 0;
            //staffHandAmount = parseFloat(staffHandAmount) ? -parseFloat(staffHandAmount) : 0;




            var closingBalance = OpeingBalance + TotalBalance;
            if (currentClosing) {
                $(currentClosing).attr("data-closing", closingBalance);
                if (closingBalance < 0) {
                    $("[data-credit]", currentClosing).html(Math.abs(closingBalance));
                } else {
                    $("[data-debit]", currentClosing).html(Math.abs(closingBalance));
                }
            }
            if (nextOpening) {
                $(nextOpening).attr("data-opening", closingBalance);
                if (closingBalance < 0) {
                    $("[data-debit]", nextOpening).html(Math.abs(closingBalance));
                } else {
                    $("[data-credit]", nextOpening).html(Math.abs(closingBalance));
                    ;
                }
            }

        });
    }
    var getBattaSummary = function () {

        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetBattaSummary").val(),
            datatype: 'json',
            mtype: 'GET',
            postData: {
                CustomerKey: function () {
                    return $('#CustomerKey').val();
                },
                StaffKey: function () {
                    return $('#StaffKey').val();
                },
                SiteKey: function () {
                    return $('#SiteKey').val();
                },
                FromDate: function () {
                    var FromDate = $("#FromDate").val();
                    FromDate = (FromDate && moment(FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : FromDate);
                    return FromDate


                },
                ToDate: function () {
                    var ToDate = $("#ToDate").val();

                    ToDate = (ToDate && moment(ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : ToDate);
                    return ToDate
                }
            },
            colNames: [Resources.RowKey, Resources.Staff, Resources.Customer, Resources.Date, Resources.Site,
            Resources.Amount, Resources.PaidAmount],
            colModel: [
                { key: true, hidden: true, name: 'DriverKey', index: 'DriverKey', editable: true },
                { key: false, name: 'DriverName', index: 'DriverName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'CustomerName', index: 'CustomerName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'TripDate', index: 'TripDate', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'date', formatoptions: { newformat: 'd/m/Y' } },
                { key: false, name: 'SiteName', index: 'SiteName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'TotalAmount', index: 'TotalAmount', editable: true, cellEdit: true, sortable: true, resizable: false, align: 'right', formatter: 'currencyDecimalFmatter' },
                { key: false, name: 'AmountReceived', index: 'AmountReceived', editable: true, cellEdit: true, sortable: true, resizable: false, align: 'right', formatter: 'currencyDecimalFmatter' },


            ],
            gridview: true,
            autoencode: true,
            pager: jQuery('#pager'),
            rowNum: 10,
            rowList: [5, 10, 15, 20],
            autowidth: true,
            height: '100%',
            viewrecords: true,
            footerrow: true,
            userDataOnFooter: true,
            emptyrecords: Resources.NoRecordsToDisplay,
            jsonReader: {
                root: "rows",
                page: "page",
                total: "total",
                records: "records",
                userdata: "userData",
                repeatitems: false,
                Id: "0"
            },
            multiselect: false,
            loadonce: false,
            ignoreCase: true,
            altRows: true,
            sortname: 'StaffName',
            sortorder: 'asc',
            altclass: 'jqgrid-altrow',

        })
    }
    var getWorkFlowReport = function () {
        $("#dvWorkFlow").mLoading();
        var obj = {};
        
        obj.VehicleTypeKey = $("#VehicleTypeKey").val();
        obj.VehicleKey = $("#VehicleKey").val();
        obj.FromDate = $("#FromDate").val();
        obj.CustomerKey = $("#CustomerKey").val();
        obj.SiteKey = $("#SiteKey").val();
        obj.ToDate = $("#ToDate").val();
        obj.MaterialTypeKey = $("#MaterialTypeKey").val();
        obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        AjaxHelper.ajaxAsync("GET", $("#hdnGetVehicleSummary").val(), obj, function () {
            $("#dvWorkFlow").html("");
            var response = this;
            if (response.length > 0) {
                var result = {
                    WorkFlows: $.extend(true, [], response)
                };
                result.TotalRentUnit = result.WorkFlows.reduce(function (sum, item) {
                    return sum + item.RentUnit
                }, 0);
                result.TotalRent = result.WorkFlows.reduce(function (sum, item) {
                    return sum + item.RentTotal
                }, 0);
                var vehicles = result.WorkFlows.map(function (item) {
                    return item.VehicleKey
                }).unique();
                result.Vehicles = vehicles.map(function (vehicle, index) {
                    var vehcileitem = {};
                    vehcileitem.Style = !index && vehicles.length == 1 ? "display: table-row-group;" : null;
                    vehcileitem.MeterEnd = result.WorkFlows.filter(function (item) {
                        return item.VehicleKey == vehicle;
                    }).map(function (item) {
                        return item.MeterEnd;
                    }).sort((a, b) => (a > b ? -1 : 1))[0];
                    vehcileitem.VehicleName = result.WorkFlows.filter(function (item) {
                        return item.VehicleKey == vehicle;
                    }).map(function (item) {
                        return item.VehicleName + (item.RegistrationNumber ? " " + item.RegistrationNumber : "");
                    })[0];
                    var vehicleItems = result.WorkFlows.filter(function (item) {
                        return item.VehicleKey == vehicle
                    });
                    vehcileitem.WorkFlows = vehicleItems.map(function (item, i) {
                        var MeterStart = item.MeterStart;
                        var MeterEnd = vehicleItems[i - 1] ? vehicleItems[i - 1].MeterEnd : 0;
                        MeterEnd = MeterEnd ? MeterEnd : 0;
                        item.Difference = MeterEnd ? MeterStart - MeterEnd : null;
                        //item.CheckDate = item.EndDate;
                        //if (i == 0 || !(moment(vehicleItems[i].CheckDate).date() == moment(vehicleItems[i - 1].CheckDate).date() && moment(vehicleItems[i].EndDate).month() == moment(vehicleItems[i - 1].CheckDate).month() && moment(vehicleItems[i].CheckDate).year() == moment(vehicleItems[i - 1].CheckDate).year()))
                        //    item.RowSpan = vehicleItems.filter(function (filteritem) {
                        //        return filteritem.VehicleKey == vehicle
                        //            && moment(item.CheckDate).date() == moment(filteritem.EndDate).date() && moment(item.CheckDate).month() == moment(filteritem.EndDate).month() && moment(item.CheckDate).year() == moment(filteritem.EndDate).year()
                        //    }).length;
                        //else
                        //    item.EndDate = null;
                        return item;
                    })
                    return vehcileitem;
                });
                var url = $("#hdnWorkFlowReportPath").val() + "?no-cache=" + new Date().getTime();
                $.ajax({
                    type: 'GET',
                    crossDomain: true,
                    url: url,
                    success: function (response) {

                        AppCommon.HandleBarHelpers();
                        var template = Handlebars.compile(response);
                        html = template(result);
                        $("#dvWorkFlow").html(html);
                        AppCommon.FormatCurrencyControl($("#dvWorkFlow"), GlobalResources.RoundToDecimalPoint)

                    },
                    error: function (xhr) {

                    },
                    complete: function () {
                    }
                })
            } else {
                $("#dvWorkFlow").mLoading("destroy");
            }

        });
       
    }
    var getWorkReport = function () {
        $("#dvWorkReport").mLoading();
        var obj = {};
        obj.CustomerKey = $("#CustomerKey").val();
        obj.CustomerName = $("#txtsearch").val();
        obj.FromDate = $("#FromDate").val();
        obj.ToDate = $("#ToDate").val();
        obj.SiteKey = $("#SiteKey").val();
        obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        $.ajax({
            type: "Get",
            url: $("#hdnGetWorkReport").val(),
            data: obj,
            success: function (response) {
                $("#dvWorkReport").html(response);   
                Report.AppendStatmentDetails();
                Report.CalculateDaybookBalance();
                AppCommon.FormatCurrencyControl($("#dvWorkReport"), GlobalResources.RoundToDecimalPoint)
            }

        });

    }
    var getPurchaseReport = function () {
        $("#dvPurchaseReport").mLoading();
        var obj = {};
        obj.SupplierKey = $("#SupplierKey").val();
        obj.SupplierName = $("#txtsearch").val();
        obj.FromDate = $("#FromDate").val();
        obj.ToDate = $("#ToDate").val();
        obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        $.ajax({
            type: "Get",
            url: $("#hdnGetPurchaseReport").val(),
            data: obj,
            success: function (response) {
                $("#dvPurchaseReport").html(response);
                Report.AppendStatmentDetails();
                AppCommon.FormatCurrencyControl($("#dvPurchaseReport"), GlobalResources.RoundToDecimalPoint)
            }

        });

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
                        AppCommon.FormatCurrencyControl(this)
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
        GetDaybook: getDaybook,
        ShowHideFromDate: showHideFromDate,
        GetIncomeStatement: getIncomeStatement,
        GetGSTFiling: getGSTFiling,
        CalculateDaybookBalance: calculateDaybookBalance,
        GetBattaSummary: getBattaSummary,
        GetWorkFlowReport: getWorkFlowReport,
        GetWorkReport: getWorkReport,
        GetPurchaseReport: getPurchaseReport,
        AppendStatmentDetails: appendStatmentDetails
    }
}());
