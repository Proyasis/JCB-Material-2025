var PurchaseInvoice = (function () {

    var getAllPurchaseInvoice = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllPurchaseInvoice").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                SupplierKey: function () {
                    return $('#ddlSupplier').val();
                },
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.Supplier, Resources.VoucherNumber, Resources.InvoiceNumber, Resources.InvoiceDate, Resources.ItemCount, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'SupplierName', index: 'SupplierName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'VoucherNumber', index: 'VoucherNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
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
        var tempPrint = "this,'" + rowdata.RowKey + "','" + DbConstants.PrintType.PurchaseInvoice + "'";
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="PurchaseInvoice.EditPopup(this)" data-href="' + $("#hdnAddEditPurchaseInvoice").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deletePurchaseInvoice(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>'

    }

    var editPopup = function (_this) {


        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {

                setTimeout(function () {
                    PurchaseInvoicePopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }

    var invoiceDetails = function () {
        $('#dvPurchaseInvoiceDetails').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    AppCommon.CustomRepeaterRemoteMethod();
                    PurchaseInvoice.GetTripById(this);
                    $("[id*=RowKey]", this).val(0)
                    $("[id*=TripKey]", this).removeAttr("disabled");
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deletePurchaseInvoiceDetail($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()

                        });

                    }

                },
                repeatlist: 'PurchaseInvoiceDetails',

            });
    }
    var getTripById = function (item) {
        var ddls = $("[id*=TripKey]", item);
        var obj = {};
        obj.SupplierKey = $("#SupplierKey").val();
        AppCommon.BindDropDownbyId(obj, $("#hdnFillPurchaseInvoiceTripById").val(), ddls, Resources.Trip);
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
    var formPurchaseInvoiceSubmit = function () {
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
                        var url = $("#hdnPurchaseInvoiceList").val();
                        window.location.href = url;
                    } else {
                        toastr.error(result.Message)

                    }


                }
            });

        }
        return false;
    }
    var getSupplierById = function () {
        var ddl = $("#SupplierKey");
        var obj = {};
        PurchaseInvoice.ShowHideSupplierTypeColumns();
        if (obj.SupplierTypeKey == DbConstants.CustomerType.Regular) {
            AppCommon.BindDropDownbyId(obj, $("#hdnFillSuppliers").val(), ddl, Resources.Supplier);
        }


    }
    var getSupplierDetailById = function (form) {
        var obj = {};
        obj.SupplierKey = $("#SupplierKey").val();
        $("#SupplierKey").closest(".form-row").mLoading();
        $.ajax({
            url: $("#hdnFillSupplierDetailById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                $("#SupplierName,#SupplierPhone,#SupplierAddress,#SupplierStateKey,#GSTINNumber,#SupplierOldBalance").val("");

                if (result && result.SupplierName) {
                    $("#SupplierName").val(result.SupplierName);
                    $("#SupplierPhone").val(result.MobileNumber);
                    $("#SupplierAddress").val(result.ContactAddress);
                    $("#SupplierStateKey").val(result.StateKey);
                    $("#GSTINNumber").val(result.GSTINNumber);
                    $("#SupplierOldBalance").val(result.OpeningBalance);
                    $("#SupplierName,#SupplierPhone,#SupplierAddress,#SupplierStateKey,#GSTINNumber").attr("disabled", true);

                } else {
                    $("#SupplierStateKey").val($("#CompanyStateKey").val());
                    $("#SupplierName,#SupplierPhone,#SupplierAddress,#SupplierStateKey,#GSTINNumber").removeAttr("disabled");
                }
                //Trip.ShowHideOldBalance();
                $("#SupplierStateKey").selectpicker("refresh");
                $("#SupplierKey").closest(".form-row").mLoading("destroy");
            }
        });

    }
    var getExpenseDetailById = function (item) {
        var obj = {};
        obj.id = $("[id*=ExpenseTypeKey]", item).val();
        $.ajax({
            url: $("#hdnGetExpenseTypeDetailById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                $("#spnGSTPercent").html("")
                if (result.IGSTPer) {
                    $("[id*=CGSTPer]", item).val(result.CGSTPer);
                    $("[id*=SGSTPer]", item).val(result.SGSTPer);
                    $("[id*=IGSTPer]", item).val(result.IGSTPer);
                    $("#spnGSTPercent").html(Resources.AtSymbol + AppCommon.RoundTo(result.IGSTPer, GlobalResources.RoundToDecimalPoint) + Resources.PercentageSymbol)

                }
                if (result.UnitOfMeasureKey)
                    $("[id*=UnitOfMeasureKey]", item).val(result.UnitOfMeasureKey).selectpicker("refresh");
                PurchaseInvoice.CalculateItemAmount(item);
            }
        });

    }

    var showHideRateColumns = function () {
        var Status = $("[id*=TaxRateTypeKey]:checked").val();
        if (Status == DbConstants.TaxRateType.Inclusive) {
            $("[id*=ExclusiveRate],[id*=ExclusiveAmount]").hide();
            $("[id*=InclusiveRate],[id*=InclusiveAmount]").show();
        } else {
            $("[id*=ExclusiveRate],[id*=ExclusiveAmount]").show();
            $("[id*=InclusiveRate],[id*=InclusiveAmount]").hide();

        }
    }
    var showHideSupplierTypeColumns = function (IsLoad) {
        var SupplierTypeKey = $("#SupplierTypeKey").val();
        if (SupplierTypeKey == DbConstants.CustomerType.Regular) {
            $("#SupplierKey").closest("[data-hidden]").show();
            $("[data-site]").show();
        } else {
            $("#SupplierKey").closest("[data-hidden]").hide();
            $("[data-site]").hide();
            if (!IsLoad) {
                $("#SupplierName,#SupplierPhone,#SupplierAddress,#SupplierStateKey,#GSTINNumber").removeAttr("disabled");
                $("#SupplierName,#SupplierPhone,#SupplierAddress,#GSTINNumber,#SupplierOldBalance").val("");
            }
            //Trip.ShowHideOldBalance();
            $("#SupplierStateKey").selectpicker("refresh");

        }
    }
    var supplierAutoComplete = function (_this) {

        $(_this).typeahead({
            hint: true,
            highlight: true, /* Enable substring highlighting */
            minLength: 1,/* Specify minimum characters required for showing suggestions */
            source: function (query, process) {
                $.ajax({
                    url: $("#hdnFillSuppliersByText").val(),
                    data: { query: query },
                    dataType: "json",
                    type: "GET",
                    contentType: "application/json; charset=utf-8",
                    success: function (data) {
                        var resultList = data.map(function (item) {

                            var aItem = {
                                val: item.RowKey,
                                name: item.SupplierName + (item.MobileNumber ? "(" + item.MobileNumber + ")" : ""),
                            };
                            return JSON.stringify(aItem);
                        });

                        return process(resultList);
                    },
                    error: function (response) {
                        console.log(response.responseText);
                    },
                    failure: function (response) {
                        console.log(response.responseText);
                    }
                })
            },
            matcher: function (obj) {
                var item = JSON.parse(obj);
                return ~item.name.toLowerCase().indexOf(this.query.toLowerCase())
            },

            sorter: function (items) {
                var beginswith = [], caseSensitive = [], caseInsensitive = [], item;
                while (aItem = items.shift()) {
                    var item = JSON.parse(aItem);
                    if (!item.name.toLowerCase().indexOf(this.query.toLowerCase())) beginswith.push(JSON.stringify(item));
                    else if (~item.name.indexOf(this.query)) caseSensitive.push(JSON.stringify(item));
                    else caseInsensitive.push(JSON.stringify(item));
                }

                return beginswith.concat(caseSensitive, caseInsensitive)

            },


            highlighter: function (obj) {
                var item = JSON.parse(obj);
                var query = this.query.replace(/[\-\[\]{}()*+?.,\\\^$|#\s]/g, '\\$&')
                return item.name.replace(new RegExp('(' + query + ')', 'ig'), function ($1, match) {
                    return '<strong>' + match + '</strong>'
                })
            },

            updater: function (obj) {
                var item = JSON.parse(obj);
                if (item.val != 0) {
                    $('#SupplierTypeKey').val(DbConstants.CustomerType.Regular).selectpicker("refresh");
                    $('#SupplierKey').val(item.val).selectpicker("refresh");
                    PurchaseInvoice.GetSupplierDetailById();
                }

            }
        });
    }
    var calculateItemAmount = function (item, IsAmount) {
        var Unit = $("[id*=PurchasedUnit]", item).val();
        Unit = parseFloat(Unit) ? parseFloat(Unit) : 0;

        var LockRate = $("[id*=LockRate]", item).prop("checked");

        var obj = {};
        obj.Quantity = Unit;
        obj.Rate = $("[id*=ExclusiveRate]", item).val();
        obj.Rate = parseFloat(obj.Rate) ? parseFloat(obj.Rate) : 0;
        obj.InclusiveRate = $("[id*=InclusiveRate]", item).val();
        obj.InclusiveRate = parseFloat(obj.InclusiveRate) ? parseFloat(obj.InclusiveRate) : 0;

        if (IsAmount) {
            var Amount = $("[id*=ExclusiveAmount]", item).val();
            Amount = parseFloat(Amount) ? parseFloat(Amount) : 0;
            if (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey) {
                Amount = $("[id*=InclusiveAmount]", item).val();
                Amount = parseFloat(Amount) ? parseFloat(Amount) : 0;
            }
            if (LockRate && (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey ? obj.InclusiveRate : obj.Rate)) {
                var Quantity = Amount / (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey ? obj.InclusiveRate : obj.Rate);
                if (Quantity) {
                    $("[id*=PurchasedUnit]", item).val(AppCommon.RoundTo(Quantity, GlobalResources.RoundToDecimalPoint))
                }
            } else if (obj.Quantity) {
                var rate = Amount / obj.Quantity;
                if (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey) {
                    $("[id*=InclusiveRate]", item).val(AppCommon.RoundTo(rate, GlobalResources.RoundToDecimalPoint))
                } else {
                    $("[id*=ExclusiveRate]", item).val(AppCommon.RoundTo(rate, GlobalResources.RoundToDecimalPoint))
                }
            }
        } else {
            var Rate = $("[id*=ExclusiveRate]", item).val();
            Rate = parseFloat(Rate) ? parseFloat(Rate) : 0;
            if (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey) {
                Rate = $("[id*=InclusiveRate]", item).val();
                Rate = parseFloat(Rate) ? parseFloat(Rate) : 0;
            }
            var Amount = Rate * obj.Quantity;
            if (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey) {
                $("[id*=InclusiveAmount]", item).val(AppCommon.RoundTo(Amount, GlobalResources.RoundToDecimalPoint))
            } else {
                $("[id*=ExclusiveAmount]", item).val(AppCommon.RoundTo(Amount, GlobalResources.RoundToDecimalPoint))
            }

        }
        obj.Rate = $("[id*=ExclusiveRate]", item).val();
        obj.Rate = parseFloat(obj.Rate) ? parseFloat(obj.Rate) : 0;
        obj.InclusiveRate = $("[id*=InclusiveRate]", item).val();
        obj.InclusiveRate = parseFloat(obj.InclusiveRate) ? parseFloat(obj.InclusiveRate) : 0;
        obj.TaxRateKey = $("#TaxRateTypeKey:checked").val();
        obj.TaxRateKey = $("#CompanyStateKey").val() ? obj.TaxRateKey : DbConstants.TaxRateType.NoTax;
        obj.TaxableAmount = $("[id*=ExclusiveAmount]", item).val();
        obj.TaxableAmount = parseFloat(obj.TaxableAmount) ? parseFloat(obj.TaxableAmount) : 0;
        obj.TotalAmount = $("[id*=InclusiveAmount]", item).val();
        obj.TotalAmount = parseFloat(obj.TotalAmount) ? parseFloat(obj.TotalAmount) : 0;


        obj.CGSTPer = $("[id*=CGSTPer]", item).val();
        obj.CGSTPer = parseFloat(obj.CGSTPer) && obj.TaxRateKey != DbConstants.TaxRateType.NoTax ? parseFloat(obj.CGSTPer) : 0;
        obj.SGSTPer = $("[id*=SGSTPer]", item).val();
        obj.SGSTPer = parseFloat(obj.SGSTPer) && obj.TaxRateKey != DbConstants.TaxRateType.NoTax ? parseFloat(obj.SGSTPer) : 0;
        obj.IGSTPer = $("[id*=IGSTPer]", item).val();
        obj.IGSTPer = parseFloat(obj.IGSTPer) && obj.TaxRateKey != DbConstants.TaxRateType.NoTax ? parseFloat(obj.IGSTPer) : 0;
        PurchaseInvoice.CalculateTaxAmount(obj);
        $("[id*=CGSTAmount]", item).val(AppCommon.RoundTo(obj.CGSTAmount, GlobalResources.RoundToDecimalPoint));
        $("[id*=SGSTAmount]", item).val(AppCommon.RoundTo(obj.SGSTAmount, GlobalResources.RoundToDecimalPoint));
        $("[id*=IGSTAmount]", item).val(AppCommon.RoundTo(obj.IGSTAmount, GlobalResources.RoundToDecimalPoint));
        $("[id*=CessAmount]", item).val(AppCommon.RoundTo(obj.CessAmount, GlobalResources.RoundToDecimalPoint));
        if (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey) {
            if (obj.InclusiveRate)
                $("[id*=ExclusiveRate]", item).val(AppCommon.RoundTo(obj.Rate, GlobalResources.RoundToDecimalPoint));
            else
                $("[id*=ExclusiveRate]", item).val("");

            if (obj.TaxableAmount)
                $("[id*=ExclusiveAmount]", item).val(AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint));
            else
                $("[id*=ExclusiveAmount]", item).val("");

        } else {
            if (obj.Rate && obj.InclusiveRate)
                $("[id*=InclusiveRate]", item).val(AppCommon.RoundTo(obj.InclusiveRate, GlobalResources.RoundToDecimalPoint));
            else
                $("[id*=InclusiveRate]", item).val("");
            if (obj.TotalAmount)
                $("[id*=InclusiveAmount]", item).val(AppCommon.RoundTo(obj.TotalAmount, GlobalResources.RoundToDecimalPoint));
            else
                $("[id*=InclusiveAmount]", item).val("");

        }
        $("[id*=TotalGSTAmount]", item).val(AppCommon.RoundTo(obj.RowTotalGST, GlobalResources.RoundToDecimalPoint));
    }
    var calculateTaxAmount = function (obj) {

        obj.IsExclusive = DbConstants.TaxRateType.Inclusive != obj.TaxRateKey ? true : false;
        var Quantity = obj.Quantity;
        Quantity = parseFloat(Quantity) ? parseFloat(Quantity) : 0;

        var Rate = obj.Rate;
        var TotalAmount = Quantity * Rate;
        TotalAmount = AppCommon.RoundTo(TotalAmount, GlobalResources.RoundToDecimalPoint);
        TotalAmount = parseFloat(TotalAmount) ? parseFloat(TotalAmount) : 0;
        obj.Rate = Quantity ? obj.Rate : obj.TotalAmount;
        obj.IsIgst = $("#SupplierStateKey").val() != $("#CompanyStateKey").val();

        var IsCess = false;
        if (obj.IsIgst) {
            obj.CGSTPer = null;
            obj.SGSTPer = null;
            obj.CessPer = null;
        } else {
            obj.IGSTPer = null;

        }

        var CessPer = $("#CessPer").val();
        CessPer = parseFloat(CessPer) ? parseFloat(CessPer) : 0;
        //var CessApplicableRates = $("#CessApplicableRates").val();
        //CessApplicableRates = CessApplicableRates ? $.map(CessApplicableRates.split(','), function (value) {
        //    return parseFloat(value);
        //}) : [];

        var GSTPer = obj.IsIgst ? obj.IGSTPer : (obj.CGSTPer + obj.SGSTPer);
        var GstRate = 0;
        obj.IGSTAmount = 0;
        obj.CGSTAmount = 0;
        obj.SGSTAmount = 0;
        obj.CessAmount = 0;
        if (obj.IsExclusive) {
            Rate = Quantity ? Rate : obj.TaxableAmount;
            GstRate = (Rate * GSTPer / 100);
            if (obj.IsIgst) {
                obj.IGSTAmount = GstRate;
                //obj.IGSTAmount = AppCommon.RoundTo(obj.IGSTAmount, GlobalResources.RoundToDecimalPoint);
                obj.IGSTAmount = parseFloat(obj.IGSTAmount) ? parseFloat(obj.IGSTAmount) : 0;
            }
            else {
                obj.CGSTAmount = GstRate / 2;
                //obj.CGSTAmount = AppCommon.RoundTo(obj.CGSTAmount, GlobalResources.RoundToDecimalPoint);
                obj.CGSTAmount = parseFloat(obj.CGSTAmount) ? parseFloat(obj.CGSTAmount) : 0;
                obj.SGSTAmount = obj.CGSTAmount;

                if (IsCess) {
                    obj.CessAmount = (Rate * obj.CessPer / 100);
                }
            }

            if (Quantity) {
                obj.InclusiveRate = Rate + obj.IGSTAmount + obj.CGSTAmount + obj.SGSTAmount + obj.CessAmount;
                obj.InclusiveRate = AppCommon.RoundTo(obj.InclusiveRate, GlobalResources.RoundToDecimalPoint);
                obj.InclusiveRate = parseFloat(obj.InclusiveRate) ? parseFloat(obj.InclusiveRate) : 0;

                GstRate = obj.IGSTAmount + obj.CGSTAmount + obj.SGSTAmount;
                obj.RowTotalGST = GstRate * Quantity;
                obj.CGSTAmount = obj.CGSTAmount * Quantity;
                obj.SGSTAmount = obj.SGSTAmount * Quantity;
                obj.IGSTAmount = obj.IGSTAmount * Quantity;
                obj.CessAmount = obj.CessAmount * Quantity;

                obj.TaxableAmount = obj.Rate * Quantity;
                obj.TotalAmount = obj.InclusiveRate * Quantity;
            } else {
                obj.RowTotalGST = obj.IGSTAmount + obj.CGSTAmount + obj.SGSTAmount;
                obj.TotalAmount = Rate + obj.RowTotalGST + obj.CessAmount;
                obj.TotalAmount = AppCommon.RoundTo(obj.TotalAmount, GlobalResources.RoundToDecimalPoint);
                obj.TotalAmount = parseFloat(obj.TotalAmount) ? parseFloat(obj.TotalAmount) : 0;

            }


        }
        else {
            if (Quantity)
                obj.TotalAmount = obj.InclusiveRate * Quantity;




            if (obj.IsIgst) {
                obj.TaxableAmount = (obj.TotalAmount * 100 / (100 + GSTPer));
                //obj.TaxableAmount = AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint);
                obj.TaxableAmount = parseFloat(obj.TaxableAmount) ? parseFloat(obj.TaxableAmount) : 0;

                obj.RowTotalGST = obj.TotalAmount - obj.TaxableAmount;
                obj.IGSTAmount = obj.RowTotalGST;
                //obj.IGSTAmount = AppCommon.RoundTo(obj.IGSTAmount, GlobalResources.RoundToDecimalPoint);
                obj.IGSTAmount = parseFloat(obj.IGSTAmount) ? parseFloat(obj.IGSTAmount) : 0;
            }
            else {
                var GstCessPer = GSTPer;
                if (IsCess) {
                    GstCessPer = (GSTPer + obj.CessPer);
                }
                obj.TaxableAmount = (obj.TotalAmount * 100 / (100 + GstCessPer));
                //obj.TaxableAmount = AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint);
                obj.TaxableAmount = parseFloat(obj.TaxableAmount) ? parseFloat(obj.TaxableAmount) : 0;

                obj.RowTotalGST = obj.TaxableAmount * GSTPer / 100;

                obj.CGSTAmount = obj.RowTotalGST / 2;
                //obj.CGSTAmount = AppCommon.RoundTo(obj.CGSTAmount, GlobalResources.RoundToDecimalPoint);
                obj.CGSTAmount = parseFloat(obj.CGSTAmount) ? parseFloat(obj.CGSTAmount) : 0;
                obj.SGSTAmount = obj.CGSTAmount;
                if (IsCess) {
                    obj.CessAmount = obj.TaxableAmount * obj.CessPer / 100;
                }


            }


            obj.Rate = obj.TaxableAmount / Quantity;
            obj.Rate = AppCommon.RoundTo(obj.Rate, GlobalResources.RoundToDecimalPoint);
            obj.Rate = parseFloat(obj.Rate) ? parseFloat(obj.Rate) : 0;

            obj.InclusiveRate = AppCommon.RoundTo(obj.InclusiveRate, GlobalResources.RoundToDecimalPoint);
            obj.InclusiveRate = parseFloat(obj.InclusiveRate) ? parseFloat(obj.InclusiveRate) : 0;

            obj.CessAmount = AppCommon.RoundTo(obj.CessAmount, GlobalResources.RoundToDecimalPoint);
            obj.CessAmount = parseFloat(obj.CessAmount) ? parseFloat(obj.CessAmount) : 0;

            obj.TaxableAmount = ((obj.TaxableAmount + obj.CGSTAmount + obj.SGSTAmount + obj.IGSTAmount + obj.CessAmount) != obj.TotalAmount) ? (obj.TotalAmount - (obj.CGSTAmount + obj.SGSTAmount + obj.IGSTAmount + obj.CessAmount)) : obj.TaxableAmount;
        }

        obj.RowTotalGST = AppCommon.RoundTo(obj.RowTotalGST, GlobalResources.RoundToDecimalPoint);
        obj.RowTotalGST = parseFloat(obj.RowTotalGST) ? parseFloat(obj.RowTotalGST) : 0;

        obj.CGSTAmount = AppCommon.RoundTo(obj.CGSTAmount, GlobalResources.RoundToDecimalPoint);
        obj.CGSTAmount = parseFloat(obj.CGSTAmount) ? parseFloat(obj.CGSTAmount) : 0;
        obj.SGSTAmount = AppCommon.RoundTo(obj.SGSTAmount, GlobalResources.RoundToDecimalPoint);
        obj.SGSTAmount = parseFloat(obj.SGSTAmount) ? parseFloat(obj.SGSTAmount) : 0;
        obj.IGSTAmount = AppCommon.RoundTo(obj.IGSTAmount, GlobalResources.RoundToDecimalPoint);
        obj.IGSTAmount = parseFloat(obj.IGSTAmount) ? parseFloat(obj.IGSTAmount) : 0;

        obj.CessAmount = AppCommon.RoundTo(obj.CessAmount, GlobalResources.RoundToDecimalPoint);
        obj.CessAmount = parseFloat(obj.CessAmount) ? parseFloat(obj.CessAmount) : 0;


        obj.TaxableAmount = AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint);
        obj.TaxableAmount = parseFloat(obj.TaxableAmount) ? parseFloat(obj.TaxableAmount) : 0;

        obj.TotalAmount = AppCommon.RoundTo(obj.TotalAmount, GlobalResources.RoundToDecimalPoint);
        obj.TotalAmount = parseFloat(obj.TotalAmount) ? parseFloat(obj.TotalAmount) : 0;

    }

    return {
        GetAllPurchaseInvoice: getAllPurchaseInvoice,
        EditPopup: editPopup,
        PurchaseInvoiceDetails: invoiceDetails,
        GetTripById: getTripById,
        GetTripDetailById: getTripDetailById,
        FormPurchaseInvoiceSubmit: formPurchaseInvoiceSubmit,
        GetSupplierById: getSupplierById,
        GetSupplierDetailById: getSupplierDetailById,
        GetExpenseDetailById: getExpenseDetailById,
        ShowHideRateColumns: showHideRateColumns,
        ShowHideSupplierTypeColumns: showHideSupplierTypeColumns,
        SupplierAutoComplete: supplierAutoComplete,
        CalculateItemAmount: calculateItemAmount,
        CalculateTaxAmount: calculateTaxAmount

    }
}());

function deletePurchaseInvoice(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_PurchaseInvoice,
        actionUrl: $("#hdnDeletePurchaseInvoice").val(),
        actionValue: id,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function deletePurchaseInvoiceDetail(rowkey, _this, remove) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_PurchaseInvoiceDetail,
        actionUrl: $("#hdnDeletePurchaseInvoiceDetail").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                $(_this).remove()
            });
        }
    });
}

function PurchaseInvoicePopupLoad() {

    AppCommon.FormatDateInput();
    AppCommon.CustomRepeaterRemoteMethod();
    PurchaseInvoice.PurchaseInvoiceDetails();

}