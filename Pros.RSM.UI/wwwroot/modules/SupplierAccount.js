var SupplierAccount = (function () {
    var getAllSupplierAccount = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllSupplierAccounts").val(),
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
            colNames: [Resources.RowKey, Resources.SupplierName, Resources.MobileNumber,
            //Resources.TotalAmount, Resources.Discount,
            //Resources.AmountPaid, Resources.PaidAmount,
            Resources.Balance,
            Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'SupplierName', index: 'SupplierName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'MobileNumber', index: 'MobileNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalAmount', index: 'TotalAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalDiscount', index: 'TotalDiscount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalReceivedAmount', index: 'TotalReceivedAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                //{ key: false, name: 'TotalPaidAmount', index: 'TotalPaidAmount', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'TotalBalanceAmount', index: 'TotalBalanceAmount', formatter: formatBalanceAmount, editable: true, cellEdit: true, sortable: true, resizable: false },
                { name: 'edit', search: false, index: 'RowKey', sortable: false, formatter: editPaymentLink, resizable: false, width: 200 },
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
        return '<a class="btn btn-primary btn-sm mx-1" href="ViewSupplierAccount/' + rowdata.RowKey + '" ><i class="fa fa-eye pointer" aria-hidden="true"></i>' + Resources.View + '</a>'
            //+ '<button type="button" class="btn btn-success btn-sm mx-1" onclick="SupplierAccount.SupplierReceiptPopup(0, ' + rowdata.RowKey + ') "><i class="fa fa-credit-card" aria-hidden="true"></i>' + Resources.Receive + '</button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="SupplierAccount.SupplierPaymentPopup(0, ' + rowdata.RowKey + ',null, ' + rowdata.TotalBalanceAmount + ') "><i class="fa fa-credit-card" aria-hidden="true"></i>' + Resources.Pay + '</button>'

    }
    function formatBalanceAmount(cellValue, options, rowdata, action) {
        cellValue = parseFloat(cellValue) ? parseFloat(cellValue) : null;
        var cellValueText = cellValue ? AppCommon.FormatCurrency(Math.abs(cellValue)) : cellValue;
        if (cellValue)
            return cellValue >= 0 ? '<i class="fa fa-arrow-up w3-text-red m-2" aria-hidden="true"></i>' + cellValueText
                : '<i class="fa fa-arrow-down w3-text-green  m-2" aria-hidden="true"></i>' + cellValueText;
        else
            return "";
    }
    var getAllSupplierTransaction = function () {
        var type = $("#tab-accounttype li a.active").data("val");
        if (type == 1) {
            $("#dvSupplierStatement").show();
            $("#dvSupplierAccounts").hide()
            SupplierAccount.GetSupplierAccounts();
        } else {
            var url = "";
            if (type == 2) {
                url = $("#hdnGetAllSupplierReceipts").val();
            } else if (type == 3) {
                url = $("#hdnGetAllSupplierPayments").val();
            }
            $("#dvSupplierStatement").hide();
            $("#dvSupplierAccounts").show()
            $("#grid").GridUnload();
            $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            $("#grid").jqGrid({
                url: url,
                datatype: 'json',
                mtype: 'Get',
                postData: {
                    SupplierKey: function () {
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

                Resources.Action],
                colModel: [
                    { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                    { key: false, name: 'PaymentDate', index: 'PaymentDate', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'date', formatoptions: { newformat: 'd/m/Y' } },
                    { key: false, name: 'AmountPaid', index: 'AmountPaid', editable: true, cellEdit: true, sortable: true, resizable: false, formatter: 'currencyFmatter' },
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
        if (!rowdata.IsReadOnly) {
            return (!rowdata.IsEditDisabled ? '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="SupplierAccount.SupplierTransactionPopup(' + temp + ')" ><i class="fa fa-pencil" aria-hidden="true"></i></button>' : "")
                + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteSupplierTransaction(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>';
        }
        else {
            return ""
        }
    }
    var getSupplierAccounts = function (IsPrint) {
        $("#dvSupplierStatement").mLoading();
        var obj = {};
        obj.RowKey = $("#RowKey").val();
        obj.FilterTypeKey = $("#hdnActiveTab").val();
        obj.FromDate = $("#FromDate").val();
        obj.ToDate = $("#ToDate").val();
        obj.FromDate = (obj.FromDate && moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.FromDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.FromDate);
        obj.ToDate = (obj.ToDate && moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.ToDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.ToDate);
        obj.PeriodOnly = $("#chkPeriodOnly").prop("checked");
        if (!IsPrint) {
            AjaxHelper.ajaxAsync("POST", $("#hdnSupplierAccountDetails").val(), { model: obj }, function () {
                var response = this;
                $("#dvSupplierStatement").html(response);
                SupplierAccount.AppendStatmentDetails();
                AppCommon.FormatCurrencyControl($("#dvSupplierStatement"), GlobalResources.RoundToDecimalPoint);
            });
        } else {

            AjaxHelper.ajaxAsync("POST", $("#hdnSupplierAccountStatement").val(), { model: obj }, function () {

                var result = this;
                result.FromDate = obj.FromDate;
                result.ToDate = moment(obj.FromDate).isSame(moment(obj.ToDate)) ? null : obj.ToDate;
                if (result.Company.CompanyLogo)
                    result.Company.CompanyLogo = GlobalResources.FullPath + "/UploadFiles/Company/" + GlobalResources.CompanyKey + "/" + result.Company.CompanyLogo + "?no-cache=" + new Date().getTime();
                result.OpeningBalance = result.OpeningBalance ? result.OpeningBalance : null;
                result.DebitAmount = result.OpeningBalance < 0 ? Math.abs(result.OpeningBalance) : null;
                result.CreditAmount = result.OpeningBalance >= 0 ? Math.abs(result.OpeningBalance) : null;
                if (result.OpeningBalance < 0) {
                    result.OpeningBalanceText = "Old Advance";
                } else {
                    result.OpeningBalanceText = "Old Balance";
                }
                var Statements = [];
                $(result.SupplierStatements).filter(function (i, item) {
                    return item.TotalAmount
                }).each(function (i, item) {
                    var newItem = $.extend(true, {}, item);
                    var xmlString = item.OtherDetails;
                    if (xmlString) {
                        xmlString = "<Root>" + xmlString + "</Root>"
                        var xmlDoc = $.parseXML(xmlString);
                        var OtherDetails = AppCommon.Xml2Json(xmlDoc)
                        OtherDetails = OtherDetails.Root.OtherDetails;
                        $(OtherDetails).each(function (index, subitem) {
                            if (!index) {
                                newItem.Remarks = item.Remarks + " " + this.Remarks;
                            } else {
                                newItem.Remarks = this.Remarks;
                            }

                            newItem.RentTypeUnit = this.RentTypeUnit;
                            newItem.RentTypeName = this.RentTypeName;
                            newItem.StartDate = this.StartDate;
                            newItem.RentTotal = parseFloat(this.TotalAmount);
                            newItem.TotalAmount = null;
                            newItem.CreditAmount = null;
                            newItem.DebitAmount = null;
                            newItem.IsSubItem = true;
                            Statements.push(newItem);
                            newItem = $.extend(true, {}, item);
                        });
                        if (OtherDetails && OtherDetails.length) {
                            newItem.Remarks = "Total";
                            newItem.RentAmount = null;
                            newItem.RentTypeUnit = null;
                            newItem.RentTypeName = null;
                        }
                        Statements.push(newItem);
                    }
                    else {
                        Statements.push(newItem);
                    }


                });
                result.Statements = Statements;
                result.Party = result.Supplier;
                result.TransactionName = "Paid";
                if (result.Party && result.Supplier.SupplierName)
                    result.Party.PartyName = result.Supplier.SupplierName;

                var filterStatements = result.Statements.map(function (item, i) {
                    if (i == 0 || !moment(result.Statements[i].InvoiceDate).isSame(moment(result.Statements[i - 1].InvoiceDate), "day")) {
                        item.RowSpan = result.Statements.filter(function (filteritem) {
                            return moment(item.InvoiceDate).isSame(moment(filteritem.InvoiceDate), "day")
                        }).length;

                    }
                    item.CreditAmount = item.TotalAmount >= 0 ? Math.abs(item.TotalAmount) : null;
                    item.DebitAmount = item.TotalAmount < 0 ? Math.abs(item.TotalAmount) : null;
                    item.StartDate = item.InvoiceDate;
                    return item;
                })
                result.Statements = filterStatements;
                result.TotalCreditAmount = (result.CreditAmount ? result.CreditAmount : 0) + result.Statements.reduce(function (sum, item) {
                    return sum + (parseFloat(item.CreditAmount) ? parseFloat(item.CreditAmount) : 0);
                }, 0)
                result.TotalDebitAmount = (result.CreditAmount ? result.CreditAmount : 0) + result.Statements.reduce(function (sum, item) {
                    return sum + (parseFloat(item.DebitAmount) ? parseFloat(item.DebitAmount) : 0);
                }, 0)
                result.TotalCreditAmount = AppCommon.RoundTo(result.TotalCreditAmount, GlobalResources.RoundToDecimalPoint);
                result.TotalDebitAmount = AppCommon.RoundTo(result.TotalDebitAmount, GlobalResources.RoundToDecimalPoint)
                if (result.Statements.length > 0) {
                    url = $("#hdnStatementPath").val() + "?no-cache=" + new Date().getTime();
                    $.ajax({
                        type: 'GET',

                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);
                            $("").printArea({
                                html: html,
                                load: function (body) {

                                    obj.printContainer = $("#dvPrintContainer", body);
                                    SupplierAccount.CalculateStatementBalance(obj.printContainer);
                                    var dataSet = $(obj.printContainer)[0].dataset;
                                    obj.maxHeight = dataSet.maxheight ? parseInt(dataSet.maxheight) : null;
                                    obj.Rotate = dataSet.rotate;

                                    obj.showFooter = dataSet.footer ? true : false;
                                    obj.rowheight = 30;
                                    obj.PaperSize = dataSet.paper ? dataSet.paper : "A4";
                                    AppCommon.ChangeSizeOrientation(obj)
                                    AppCommon.PrintPaging(obj)
                                    AppCommon.FormatCurrencyControl(obj.printContainer, GlobalResources.RoundToDecimalPoint);
                                    $("#dvSupplierStatement").mLoading("destroy");
                                }
                            });

                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                        }
                    })
                } else {
                    $("#dvSupplierStatement").mLoading("destroy");
                }

            });

        }

    }
    var calculateStatementBalance = function (container) {
        var ClosingBalance = 0;
        $("[data-credit]", container).each(function () {
            var item = $(this).closest("tr");
            var credit = $("[data-credit]", item).data("credit");
            credit = parseFloat(credit) ? parseFloat(credit) : 0;
            var debit = $("[data-debit]", item).data("debit");
            debit = parseFloat(debit) ? parseFloat(debit) : 0;
            ClosingBalance = ClosingBalance + (credit - debit);
            $("[data-balance]", item).html(AppCommon.FormatCurrency(AppCommon.RoundTo(ClosingBalance, GlobalResources.RoundToDecimalPoint)));
        });
        var AmountInWords = AppCommon.AmounToWords(AppCommon.RoundTo(Math.abs(ClosingBalance), GlobalResources.RoundToDecimalPoint))
        if (ClosingBalance < 0) {
            ClosingBalance = AppCommon.FormatCurrency(AppCommon.RoundTo(Math.abs(ClosingBalance), GlobalResources.RoundToDecimalPoint));
            $("[data-closing-credit],[data-closing]", container).html(ClosingBalance);
            $("[data-closingtext]", container).html(Resources.Advance);
        }
        else {
            ClosingBalance = AppCommon.FormatCurrency(AppCommon.RoundTo(ClosingBalance, GlobalResources.RoundToDecimalPoint));
            $("[data-closing-debit],[data-closing]", container).html(ClosingBalance);
            $("[data-closingtext]", container).html(Resources.Balance);
        }

        $("[data-amountwords]", container).html(AmountInWords);
    }
    var showHideFromDate = function () {
        var periodOnly = $("#chkPeriodOnly[type=checkbox]")[0].checked;
        if (!$("#FromDate").val() || !periodOnly) {
            $("#FromDate").val($("#ToDate").val());
        }
    }
    var supplierTransactionPopup = function (id) {
        var SupplierKey = $("#RowKey").val()
        var type = $("#tab-accounttype li a.active").data("val");

        if (type == 2) {
            SupplierAccount.SupplierReceiptPopup(id, SupplierKey)
        } else if (type == 3) {
            SupplierAccount.SupplierPaymentPopup(id, SupplierKey)
        } else if (type == 4) {
            SupplierAccount.SupplierAdvancePopup(id, SupplierKey)
        }


    }
    var supplierPaymentPopup = function (id, supplierKey, PurchaseInvoiceKey, DueAmount) {
        var obj = {};
        obj.id = (id ? id : 0);
        obj.SupplierKey = supplierKey;
        obj.PurchaseInvoiceKey = PurchaseInvoiceKey;
        if (DueAmount)
            obj.DueAmount = DueAmount;
        var url = $("#hdnAddEditSupplierPayment").val() + "?" + $.param(obj);

        $.customPopupform.CustomPopup({
            modalsize: "modal-lg",
            load: function (dailog) {
                SupplierAccount.SupplierPaymentDetails();
            },
            rebind: function (result) {
                if ($("#dvSupplierStatement")[0])
                    SupplierAccount.GetAllSupplierTransaction();
                else if ($("#dvOutstandingPayment")[0]) {
                    Dashboard.GetOutstandingPayment();
                    Dashboard.GetRecentActivity();
                }
                else
                    $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    var supplierPaymentDetails = function () {
        $("#dvSupplierPaymentDetails").mLoading();
        var form = $("#frmSupplierPayment");
        var url = $("#hdnSupplierPaymentDetails").val();
        var obj = {};
        obj.RowKey = $("#RowKey", form).val();
        obj.SupplierKey = $("#SupplierKey", form).val();
        obj.PurchaseInvoiceKey = $("#PurchaseInvoiceKey", form).val();
        obj.PaymentDate = $("#PaymentDate", form).val();
        obj.PaymentDate = (obj.PaymentDate && moment(obj.PaymentDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.PaymentDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.PaymentDate);
        obj.IsDeductionAutomatic = $("#hdnIsAutomatic").val();
        obj.IsDeductionAutomatic = obj.IsDeductionAutomatic ? JSON.parse(obj.IsDeductionAutomatic.toLowerCase()) : false;
        url = url + "?" + $.param(obj);
        $("#dvSupplierPaymentDetails").load(url, function () {
            AppCommon.FormatDateInput();
            SupplierAccount.CalculateDeductionTotal($('#dvAdvances'));
            SupplierAccount.EnableDisableCheckbox($('#dvAdvances'), true);
        });
    }
    var supplierReceiptPopup = function (id, supplierKey) {
        var obj = {};
        obj.id = (id ? id : 0);
        obj.SupplierKey = (supplierKey ? supplierKey : 0);
        var url = $("#hdnAddEditSupplierReceipt").val() + "?" + $.param(obj);

        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    AppCommon.FormatDateInput();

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
        var AmountPaid = $("#AmountPaid").val();
        AmountPaid = parseFloat(AmountPaid) ? parseFloat(AmountPaid) : 0;
        var Discount = $("#Discount").val();
        Discount = parseFloat(Discount) ? parseFloat(Discount) : 0;
        var BalanceAmount = DueAmount - Discount - AmountPaid;
        if (!ev || ($(ev.currentTarget).data("discount"))) {
            if (BalanceAmount < 0) {
                Discount = (DueAmount - AmountPaid);
                $("#Discount").val(Discount > 0 ? AppCommon.RoundTo(Discount, GlobalResources.RoundToDecimalPoint) : "");
                BalanceAmount = 0;
            } else {
                BalanceAmount = BalanceAmount;
            }
        }
        BalanceAmount = DueAmount - Discount - AmountPaid;
        if (!ev || ev.type == "change") {
            if (BalanceAmount < 0) {
                AmountPaid = (DueAmount - Discount);
                $("#AmountPaid").val(AmountPaid > 0 ? AppCommon.RoundTo(AmountPaid, GlobalResources.RoundToDecimalPoint) : "");
                BalanceAmount = 0;
            } else {
                BalanceAmount = BalanceAmount;
            }

        }

        $("#BalanceAmount").val(AppCommon.RoundTo(BalanceAmount, GlobalResources.RoundToDecimalPoint));

    }
    var enableDisableCheckbox = function (item, IsLoad) {
        var form = $("#frmSupplierPayment");
        var IsAutomatic = $("[data-automatic]", item).prop("checked");
        var chks = $("[id*=IsSelected],#chkSelectAll", item).filter(function (i, _this) {
            var closestitem = $(_this).closest("[data-repeater-item]");
            var checkTrip = $("[name*=PurchaseInvoiceKey]", closestitem).val() != $("#PurchaseInvoiceKey", form).val();
            if (!checkTrip)
                $(_this).prop("checked", true).attr("disabled", true);
            return checkTrip;
        });

        if (IsAutomatic) {
            chks.prop("checked", true).attr("disabled", true);
        }
        else {
            chks.removeAttr("disabled");
        }
        SupplierAccount.CalculateDeductionTotal(item);
    }
    var calculateDeductionTotal = function (container) {
        var form = $("#frmSupplierPayment");
        var PurchaseInvoiceKey = $("#PurchaseInvoiceKey", form).val();
        var PurchaseInvoiceKeys = $("[name*=PurchaseInvoiceKey]", $("#dvAdvances")).toArray().filter(function (item) {

            return $(item).val() != PurchaseInvoiceKey
        });

        if (!PurchaseInvoiceKeys.length) {

            $("#dvAdvances").hide();
        }

        SupplierAccount.CalculatePrevAdvanceTotal($("#dvAdvanceDetails"));
        var SupplierKey = $("#SupplierKey", form).val();
        var AmountPaid = $("#AmountPaid", form).val();
        AmountPaid = parseFloat(AmountPaid) ? parseFloat(AmountPaid) : 0;
        var PreviousAdvance = $("#PreviousAdvance", form).val();
        PreviousAdvance = parseFloat(PreviousAdvance) ? parseFloat(PreviousAdvance) : 0;
        var AdvanceAdjusted = $("#AdvanceAdjusted", form).val();
        AdvanceAdjusted = parseFloat(AdvanceAdjusted) ? parseFloat(AdvanceAdjusted) : 0;

        var AmountCalculated = AmountPaid + AdvanceAdjusted;

        var TotalDue = 0;
        var TotalAmountPaid = $("[id*=IsSelected]", container).toArray().reduce(function (sum, _this) {

            var item = $(_this).closest("tr")
            if (_this.checked) {
                var DueAmount = $("[name*=DueAmount]", item).val();
                DueAmount = parseFloat(DueAmount) ? parseFloat(DueAmount) : 0;
                var Discount = $("[name*=Discount]", item).val();
                Discount = parseFloat(Discount) ? parseFloat(Discount) : 0;
                DueAmount = DueAmount - Discount;
                TotalDue = TotalDue + DueAmount;
                if (AmountCalculated) {
                    AmountCalculated = AmountCalculated - DueAmount;
                    if (AmountCalculated >= 0) {
                        sum = sum + DueAmount;
                        $("[name*=AmountPaid]", item).val(AppCommon.RoundTo(DueAmount, GlobalResources.RoundToDecimalPoint));
                    } else {
                        sum = sum + AmountCalculated + DueAmount;
                        $("[name*=AmountPaid]", item).val(AppCommon.RoundTo(AmountCalculated + DueAmount, GlobalResources.RoundToDecimalPoint));
                        AmountCalculated = 0;
                    }
                } else {
                    $("[name*=AmountPaid]", item).val("");
                }
            } else {
                $("[name*=AmountPaid]", item).val("");
            }

            return sum;
        }, 0);
        $("#DueAmount", form).val(AppCommon.RoundTo(TotalDue, GlobalResources.RoundToDecimalPoint));
        $("#SupplierOldBalance", container).val(AppCommon.RoundTo(TotalAmountPaid, GlobalResources.RoundToDecimalPoint));
        if (TotalDue < (AmountPaid + AdvanceAdjusted)) {
            if (!SupplierKey) {
                $("#AmountPaid", form).val(TotalDue ? AppCommon.RoundTo(TotalDue, GlobalResources.RoundToDecimalPoint) : "");
                $("#BalanceAmount", form).closest("[data-hidden]").show();
            } else {
                $("#AdvanceAmount", form).val(AppCommon.RoundTo(Math.abs(TotalDue - AmountPaid - AdvanceAdjusted), GlobalResources.RoundToDecimalPoint)).closest("[data-hidden]").show();
            }
            $("#BalanceAmount", form).val("").closest("[data-hidden]").hide();;

        } else {
            $("#BalanceAmount", form).val(AppCommon.RoundTo((TotalDue - AmountPaid - AdvanceAdjusted), GlobalResources.RoundToDecimalPoint)).closest("[data-hidden]").show();
            $("#AdvanceAmount", form).val("").closest("[data-hidden]").hide();
        }
        if (PreviousAdvance && TotalDue) {
            $("#PreviousAdvance", form).closest("[data-hidden]").show();
        } else {
            $("#PreviousAdvance", form).closest("[data-hidden]").hide();
        }

    }
    var calculatePrevAdvanceTotal = function (container) {
        var form = $("#frmSupplierPayment");
        var AmountPaid = $("#AdvanceAdjusted", form).val();
        AmountPaid = parseFloat(AmountPaid) ? parseFloat(AmountPaid) : 0;
        var AmountCalculated = AmountPaid;

        var TotalDue = 0;
        $("[id*=DueAmount]", container).toArray().reduce(function (sum, _this) {

            var item = $(_this).closest("[data-repeater-item]")
            var DueAmount = $("[name*=DueAmount]", item).val();
            DueAmount = parseFloat(DueAmount) ? parseFloat(DueAmount) : 0;
            DueAmount = DueAmount;
            TotalDue = TotalDue + DueAmount;
            if (AmountCalculated) {
                AmountCalculated = AmountCalculated - DueAmount;
                if (AmountCalculated >= 0) {
                    sum = sum + DueAmount;
                    $("[name*=AmountPaid]", item).val(AppCommon.RoundTo(DueAmount, GlobalResources.RoundToDecimalPoint));
                } else {
                    sum = sum + AmountCalculated + DueAmount;
                    $("[name*=AmountPaid]", item).val(AppCommon.RoundTo(AmountCalculated + DueAmount, GlobalResources.RoundToDecimalPoint));
                    AmountCalculated = 0;
                }
            } else {
                $("[name*=AmountPaid]", item).val("");
            }
            return sum;
        }, 0);
        $("#PreviousAdvance", form).val(AppCommon.RoundTo(TotalDue, GlobalResources.RoundToDecimalPoint));
        if (TotalDue < AmountPaid) {
            $("#AdvanceAdjusted", form).val(AppCommon.RoundTo(TotalDue, GlobalResources.RoundToDecimalPoint));
        }


    }
    var preventDiscountExcess = function (_this) {
        var item = $(_this).closest("tr")
        var DueAmount = $("[name*=DueAmount]", item).val();
        DueAmount = parseFloat(DueAmount) ? parseFloat(DueAmount) : 0;
        var Discount = $("[name*=Discount]", item).val();
        Discount = parseFloat(Discount) ? parseFloat(Discount) : 0;
        if (Discount > DueAmount) {
            $("[name*=Discount]", item).val(DueAmount);
        }
        SupplierAccount.EnableDisableCheckbox($('#dvAdvances'));
    }
    var resetSearch = function () {
        var type = $("#tab-accounttype li a.active").data("val");
        $("#FromDate,#ToDate").val("");
        if (type == 1) {
            $("#ToDate").val(moment().format("DD/MM/YYYY"))
        }
        SupplierAccount.GetAllSupplierTransaction();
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
    var checkUncheckAllCheckBox = function (IsAll) {
        var form = $("#frmSupplierPayment");
        var chkAll = $("#chkSelectAll", form)
        if (IsAll) {
            if (chkAll.prop("checked")) {
                $("[id*=IsSelected]:checkbox", form).prop("checked", true);
            } else {
                $("[id*=IsSelected]:checkbox", form).prop("checked", false);

            }
        }
        var chkAllCheckboxes = $("[id*=IsSelected]:checkbox", form);
        var chkSelected = $("[id*=IsSelected]:checked", form);
        if (chkAllCheckboxes.length == chkSelected.length) {
            chkAll.prop("checked", true);
        } else {
            chkAll.prop("checked", false);
        }
        SupplierAccount.CalculateDeductionTotal($("#dvAdvances"));
    }
    var showHideSpendByStaff = function (form) {
        var IsSpentByStaff = $("#IsSpentByStaff", form).prop("checked");
        if (IsSpentByStaff) {
            $("#SpentByStaffKey,[for=SpentByStaffKey]", form).closest("[data-hidden]").show();
        }
        else {
            $("select#SpentByStaffKey", form).val("")
            $("#SpentByStaffKey,[for=SpentByStaffKey]", form).closest("[data-hidden]").hide();
        }
    }
    return {

        GetAllSupplierAccount: getAllSupplierAccount,
        GetAllSupplierTransaction: getAllSupplierTransaction,
        GetSupplierAccounts: getSupplierAccounts,
        CalculateStatementBalance: calculateStatementBalance,
        ShowHideFromDate: showHideFromDate,
        SupplierTransactionPopup: supplierTransactionPopup,
        SupplierPaymentPopup: supplierPaymentPopup,
        SupplierPaymentDetails: supplierPaymentDetails,
        SupplierReceiptPopup: supplierReceiptPopup,
        CalculateBalanceAmount: calculateBalanceAmount,
        EnableDisableCheckbox: enableDisableCheckbox,
        CalculateDeductionTotal: calculateDeductionTotal,
        CalculatePrevAdvanceTotal: calculatePrevAdvanceTotal,
        PreventDiscountExcess: preventDiscountExcess,
        ResetSearch: resetSearch,
        AppendStatmentDetails: appendStatmentDetails,
        CheckUncheckAllCheckBox: checkUncheckAllCheckBox,
        ShowHideSpendByStaff: showHideSpendByStaff
    }
}());

function deleteSupplierPayment(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_SupplierPayment,
        actionUrl: $("#hdnDeleteSupplierPayment").val(),
        actionValue: id,
        dataRefresh: function () {
            window.location.reload();
        }
    });
}
function deleteSupplierReceipt(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_SupplierReceipt,
        actionUrl: $("#hdnDeleteSupplierReceipt").val(),
        actionValue: id,
        dataRefresh: function () {
            if ($("#grid")[0])
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            else
                window.location.reload();
        }
    });
}
function deleteSupplierTransaction(id) {
    var type = $("#tab-accounttype li a.active").data("val");
    if (type == 2) {
        url = $("#hdnDeleteSupplierReceipt").val();
    } else if (type == 3) {
        url = $("#hdnDeleteSupplierPayment").val();
    }
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_SupplierTransactions,
        actionUrl: url,
        actionValue: id,
        dataRefresh: function () {
            $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        }
    });
}
function SupplierAccountPopupLoad() {
    AppCommon.FormatInputCase();
    SupplierAccount.ShowHideSpendByStaff($('#frmSupplierPayment'));
}
