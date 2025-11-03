var request;


var Trip = (function () {

    var getTripDetails = function (resetPagination) {
        var JsonData = $("form").serializeToJSON({ associativeArrays: false })
        request = $.ajax({
            url: $("#hdnTripDetails").val(),
            data: JsonData,
            datatype: "json",
            type: "post",
            contenttype: 'application/json; charset=utf-8',
            async: true,
            beforeSend: function () {
                $("#tabContent").mLoading();
                if (request != null) {
                    request.abort();
                }
            },
            success: function (data) {
                $("#tabContent").html(data);
                AppCommon.FormatCurrencyControl($("#tabContent"));
                $("#TotalRecords").html($("#hdnTotalRecords").val());

                //$('#tab-trip li a[data-val=' + DbConstants.TripStatus.Pending + '] .badge').html($("#hdnNotStartedCount").val());
                //$('#tab-trip li a[data-val=' + DbConstants.TripStatus.Started + '] .badge').html($("#hdnStartedCount").val());
                //$('#tab-trip li a[data-val=' + DbConstants.TripStatus.Finished + '] .badge').html($("#hdnFinishedCount").val());

                if (resetPagination) {
                    TripPagination();
                }
                $("[id*='TripReceipt_']").on("shown.bs.collapse", function (e) {
                    Trip.TripReceiptDetails(this);
                }).on("hidden.bs.collapse", function () {
                    $(this).html("");

                });
                $("#tabContent").mLoading("destroy");
            },
            error: function (error) {
                if (error.statusText != "abort") {
                    console.log(JSON.stringify(error));
                    $("#dvScheduleContainer").mLoading("destroy");
                }
            }
        });
    }
    var startTrip = function (_this) {
        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    TripPopupLoad()
                }, 500);
            },
            submit: function () {
                Trip.FormUpdateTrip();
            }
        }, url);
    }
    var finishTrip = function (_this) {


        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    TripPopupLoad();
                    //$("#OtherChargeText").tagsinput();
                }, 500);
            },
            submit: function () {
                Trip.FormUpdateTrip();
            }
        }, url);
    }
    var tripExpensePopup = function (_this, trip, vehicle, driver, cleaner) {

        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {
                setTimeout(function () {
                    TripExpensePopupLoad(trip, vehicle, driver, cleaner);
                }, 500);
            },
            submit: function () {
                Expense.FormExpenseSubmit();
            }
        }, url);
    };
    var tripOtherCharges = function () {
        $('#dvTripOtherCharges').repeater(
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
                        deleteOtherCharge($(hidden).val(), $(this), remove);

                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()
                            Trip.CalculateTotalAmount();
                        });

                    }

                },
                repeatlist: 'OtherCharges'

            });
    }
    var tripExpenses = function () {
        $('#dvTripExpenses').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    AppCommon.FormatDateInput();
                    $("[id*=RowKey]", this).val("0");
                    $("[id*=VehicleKey]", this).val($("#VehicleKey").val());
                    $("input[id*=IsSpentByStaff][type=checkbox]", this).removeAttr("disabled")
                    $("input[id*=SpentByStaffKey]", this).val(GlobalResources.StaffKey);
                    if (!parseInt($("#RowKey").val()))
                        Trip.FillSpentByStaff(this);

                    AppCommon.CustomRepeaterRemoteMethod();
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteTripExpense($(hidden).val(), $(this), remove);

                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()
                            Trip.CalculateTotalAmount();
                        });

                    }

                },
                repeatlist: 'TripExpenses'

            });
        $("#dvTripExpenses [data-key=0]").remove();
    }
    var getCustomerById = function () {
        var ddl = $("#CustomerKey");
        var obj = {};
        obj.CustomerTypeKey = $("#CustomerTypeKey").val();
        Trip.ShowHideCustomerTypeColumns();
        if (obj.CustomerTypeKey == DbConstants.CustomerType.Regular) {
            AppCommon.BindDropDownbyId(obj, $("#hdnFillCustomerById").val(), ddl, Resources.Customer, null, null, Resources.New);
        }


    }
    var getCustomerDetailById = function (form) {
        var obj = {};
        obj.CustomerKey = $("#CustomerKey").val();
        $("#CustomerKey").closest(".form-row").mLoading();
        $.ajax({
            url: $("#hdnFillCustomerDetailById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                $("#CustomerName,#CustomerPhone,#CustomerAddress,#CustomerStateKey,#GSTINNumber,#CustomerOldBalance").val("");

                if (result && result.CustomerName) {
                    $("#CustomerName").val(result.CustomerName);
                    $("#CustomerPhone").val(result.MobileNumber);
                    $("#CustomerAddress").val(result.ContactAddress);
                    $("#CustomerStateKey").val(result.StateKey);
                    $("#GSTINNumber").val(result.GSTINNumber);
                    $("#CustomerOldBalance").val(result.OpeningBalance);
                    $("#CustomerName,#CustomerPhone,#CustomerAddress,#CustomerStateKey,#GSTINNumber").attr("disabled", true);

                } else {
                    $("#CustomerStateKey").val($("#CompanyStateKey").val());
                    $("#CustomerName,#CustomerPhone,#CustomerAddress,#CustomerStateKey,#GSTINNumber").removeAttr("disabled");
                }
                Trip.ShowHideOldBalance();
                $("#CustomerStateKey").selectpicker("refresh");
                $("#CustomerKey").closest(".form-row").mLoading("destroy");
            }
        });
    }
  

    var getSiteById = function () {
        var ddl = $("#SiteKey");
        var obj = {};
        obj.CustomerKey = $("#CustomerKey").val();
        Trip.ShowHideSite();
        AppCommon.BindDropDownbyId(obj, $("#hdnFillSiteById").val(), ddl, Resources.Site, null, true, Resources.New);
    }
    var getSiteDetailById = function () {
        var obj = {};
        obj.SiteKey = $("#SiteKey").val();
        $.ajax({
            url: $("#hdnFillSiteDetailById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                $("#SiteName,#SiteAddress").val("");
                if (result && result.SiteName) {
                    $("#SiteName").val(result.SiteName);
                    $("#SiteAddress").val(result.SiteAddress);
                    $("#SiteName,#SiteAddress").attr("disabled", true);
                } else {
                    $("#SiteName,#SiteAddress").removeAttr("disabled");
                }
            }
        });
    }

    var getVehicleById = function () {
        var ddl = $("#VehicleKey");
        var obj = {};
        obj.VehicleTypeKey = $("#VehicleTypeKey").val();

        AppCommon.BindDropDownbyId(obj, $("#hdnFillVehicleById").val(), ddl, Resources.Vehicle);

    };



    var getVehicleDetailById = function () {
        var obj = {};
        obj.id = $("#VehicleKey").val();
        obj.TripDate = $("#TripDate").val();
        obj.TripDate = (obj.TripDate && moment(obj.TripDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.TripDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.TripDate);
        var IsAllocated = $("#IsAllocated").val();
        IsAllocated = IsAllocated ? JSON.parse(IsAllocated.toLowerCase()) : false;
        $.ajax({
            url: $("#hdnGetVehicleDetailById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                if (obj.TripDate && IsAllocated && result.IsSuccessful) {
                    $.confirm({

                        animation: 'zoom',
                        closeAnimation: 'left',

                        title: Resources.Confirmation,
                        content: result.Message,
                        type: 'orange',
                        icon: 'fa fa-exclamation-circle',
                        buttons: {

                            confirm:
                            {
                                btnClass: "btn btn-success",
                                text: Resources.Yes,
                                action: function () {
                                    AssignVehicleDetails(result);
                                    event.preventDefault();
                                }
                            },

                            cancel:
                            {
                                btnClass: "btn btn-danger",
                                text: Resources.No,
                                action: function () {

                                    $("#VehicleKey").val("").trigger("change").selectpicker("refresh");
                                }
                            }
                        }
                    });
                }
                else {
                    AssignVehicleDetails(result);
                }
            }
        });
    }
    var getVehicleRentById = function () {
        //var obj = {};
        //obj.VehicleKey = $("#VehicleKey").val();
        //obj.CustomerKey = $("#CustomerKey").val();
        //obj.RentTypeUnit = $("#RentTypeUnit").val();
        //request = $.ajax({
        //    url: $("#hdnGetVehicleRentById").val(),
        //    type: "GET",
        //    dataType: "JSON",
        //    data: obj,
        //    beforeSend: function () {
        //        if (request != null) {
        //            request.abort();
        //        }
        //    },
        //    success: function (result) {
        //        var TaxRateKey = $("#TaxRateTypeKey:checked").val();
        //        if (DbConstants.TaxRateType.Inclusive == TaxRateKey) {
        //            if (result.RentWithGSTAmount)
        //                $("#RentWithGSTAmount").val(AppCommon.RoundTo(result.RentWithGSTAmount, GlobalResources.RoundToDecimalPoint));
        //        } else {
        //            if (result.RentAmount)
        //                $("#RentAmount").val(AppCommon.RoundTo(result.RentAmount, GlobalResources.RoundToDecimalPoint));
        //        }
        //        if (result.IsMinimum)
        //            $("#IsMinimum").val(result.IsMinimum);
        Trip.CalculateItemAmount();

        //}
        //});
    }

    var getGSTDetailsById = function () {
        var obj = {};
        obj.id = $("#GSTMasterKey").val();
        $.ajax({
            url: $("#hdnGetGSTDetailsById").val(),
            type: "GET",
            dataType: "JSON",
            data: obj,
            success: function (result) {
                $("#CGSTPer").val(result.CGSTPer);
                $("#SGSTPer").val(result.SGSTPer);
                $("#IGSTPer").val(result.IGSTPer);
                $("#CessPer").val(result.CessPer);
                $("#spnCGSTPer").html(result.CGSTPer);
                $("#spnSGSTPer").html(result.SGSTPer);
                $("#spnIGSTPer").html(result.IGSTPer);
                $("#spnCessPer").html(result.CessPer);
                Trip.CalculateItemAmount()
            }
        });
    }
    var showHideSite = function () {
        var CustomerKey = $("#CustomerKey").val();
        if (CustomerKey) {
            $("#SiteKey").closest("[data-hidden]").show();
        } else {
            $("#SiteKey").val("");
            $("#SiteKey").closest("[data-hidden]").hide();
        }
    }
    var showHideStatusColumns = function (_this) {
        var tripDate = $("TripDate").val();
        tripDate = tripDate ? moment(tripDate, "DD/MM/YYYY") : null;
        var now = new Date();
        if (tripDate && now > tripDate) {
            $(".dvStatusDetails").show();
        } else {
            $(".dvStatusDetails").hide();
        }
        if (_this) {
            Trip.RentTypeChange($("#RentTypeKey"));
        }
        else {
            var text = $("#RentTypeKey").find("option:selected").data("code");
            text = text ? text.replace("Per", "/") : text;
            $("#spnRentType").html(text);
        }
        var StatusKey = $("[id*=TripStatusKey]:checked").val();
        if (StatusKey == DbConstants.TripStatus.Pending) {
            $(".dvStarted,.dvFinished").hide();
            //$("#StartDate,#EndDate").val("")
        } else if (StatusKey == DbConstants.TripStatus.Started) {
            //$("#StartDate").val(moment().format("DD/MM/YYYY HH:mm A"))
            $(".dvFinished").hide();
            $(".dvStarted").show();
        } else {
            //if (!$("#StartDate").val())
            //    $("#StartDate").val(moment().format("DD/MM/YYYY HH:mm A"))
            //$("#EndDate").val(moment().format("DD/MM/YYYY HH:mm A"))
            $(".dvStarted,.dvFinished").show();

            var ShowMeterReading = $("#ShowMeterReading").val();
            ShowMeterReading = ShowMeterReading ? JSON.parse(ShowMeterReading.toLowerCase()) : false;
            if (ShowMeterReading) {
                $("#MeterStart,#MeterEnd").closest("[data-hidden]").show();
            } else {
                $("#MeterStart,#MeterEnd").closest("[data-hidden]").hide();
            }
            
        }

    }
    var showHideTaxColumns = function () {
        var IsIGST = $("#CustomerStateKey").val() != $("#CompanyStateKey").val();
        if (IsIGST) {
            $("#SGSTAmount").closest(".dvFinished").hide();
            $("#IGSTAmount").closest(".dvFinished").show();
        } else {
            $("#SGSTAmount").closest(".dvFinished").show();
            $("#IGSTAmount").closest(".dvFinished").hide();
            $("#GSTMasterKey").closest(".dvFinished").hide();

        }
    }
    var showHideDate = function () {
        var showDates = [DbConstants.TripScheduleStatus.Today, DbConstants.TripScheduleStatus.Tomorrow]

        var Status = $("#TripScheduleStatusKey").val();
        if (showDates.indexOf(parseInt(Status)) > -1) {
            $("#FromDate,#ToDate").val("")

            $("#FromDate,#ToDate").closest("[data-hidden]").hide();
        } else {
            $("#FromDate,#ToDate").closest("[data-hidden]").show();
        }
        if (Status == DbConstants.TripScheduleStatus.History) {
            $("#chkIsDueOnly").closest("[data-hidden]").show();
        } else {
            $("#chkIsDueOnly").prop("checked", false);
            $("#chkIsDueOnly").closest("[data-hidden]").hide();
        }
    }
    var showHideOldBalance = function () {

        var CustomerOldBalance = $("#CustomerOldBalance").val();
        CustomerOldBalance = parseFloat(CustomerOldBalance) ? parseFloat(CustomerOldBalance) : 0;
        if (CustomerOldBalance > 0) {
            $("#CustomerOldBalance,[for=CustomerOldBalance]").closest("[data-hidden]").show();
        } else {
            $("#CustomerOldBalance,[for=CustomerOldBalance]").closest("[data-hidden]").hide();
        }
        if (CustomerOldBalance >= 0) {
            $("[for=CustomerOldBalance]").html(Resources.OldBalance);
        } else {
            $("[for=CustomerOldBalance]").html(Resources.OldAdvance);
        }
    }
    var showHideRateColumns = function () {
        $("#FromDate,#ToDate").val("")
        var Status = $("[id*=TaxRateTypeKey]:checked").val();
        if (Status == DbConstants.TaxRateType.Inclusive) {
            $("#RentAmount,#RentTotal").hide();
            $("#RentWithGSTAmount,#RentWithGSTTotal").show();
        } else {
            $("#RentAmount,#RentTotal").show();
            $("#RentWithGSTAmount,#RentWithGSTTotal").hide();

        }
        if (Status == DbConstants.TaxRateType.NoTax) {
            $("#SGSTAmount").closest(".dvFinished").hide();
            $("#GSTMasterKey").closest("[data-hidden]").hide();
        } else {
            $("#SGSTAmount").closest(".dvFinished").show();
            $("#GSTMasterKey").closest("[data-hidden]").show();
        }
    }
    var showHideCustomerTypeColumns = function (IsLoad) {
        var CustomerTypeKey = $("#CustomerTypeKey").val();
        if (CustomerTypeKey == DbConstants.CustomerType.Regular) {
            $("#CustomerKey").closest("[data-hidden]").show();
            $("[data-site]").show();
        } else {
            $("#CustomerKey").closest("[data-hidden]").hide();
            $("[data-site]").hide();
            if (!IsLoad) {
                $("#CustomerName,#CustomerPhone,#CustomerAddress,#CustomerStateKey,#GSTINNumber").removeAttr("disabled");
                $("#CustomerName,#CustomerPhone,#CustomerAddress,#GSTINNumber,#CustomerOldBalance").val("");
            }
            Trip.ShowHideOldBalance();
            $("#CustomerStateKey").selectpicker("refresh");

        }
    }
    var validateMeterReading = function (event) {
        var Start = $("#MeterStart").val();
        Start = parseFloat(Start) ? parseFloat(Start) : 0;
        var End = $("#MeterEnd").val();
        End = parseFloat(End) ? parseFloat(End) : 0;
        if (event.type == "blur") {
            if (!$("#MeterStart").val()) {
                $("#MeterEnd").val("");
            }
            else if (End && Start > End) {
                $("#MeterEnd").val(Start);
            }
        }
        Trip.RentTypeChange($("#RentTypeKey"))
    }
    var calculateItemAmount = function (event) {
        var Rate = $("#RentAmount").val();
        Rate = parseFloat(Rate) ? parseFloat(Rate) : 0;
        //var Start = $("#MeterStart").val();
        //Start = parseInt(Start) ? parseInt(Start) : 0;
        //var End = $("#MeterEnd").val();
        //End = parseInt(End) ? parseInt(End) : 0;
        //var Unit = End - Start;
        var Unit = $("#RentTypeUnit").val();
        Unit = parseFloat(Unit) ? parseFloat(Unit) : 0;
        var IsMinimum = $("#IsMinimum").val();
        IsMinimum = IsMinimum ? JSON.parse(IsMinimum.toLowerCase()) : false;
        Unit = IsMinimum && Unit ? 1 : Unit;

        var obj = {};
        obj.Quantity = Unit;
        obj.Rate = $("#RentAmount").val();
        obj.Rate = parseFloat(obj.Rate) ? parseFloat(obj.Rate) : 0;
        obj.InclusiveRate = $("#RentWithGSTAmount").val();
        obj.InclusiveRate = parseFloat(obj.InclusiveRate) ? parseFloat(obj.InclusiveRate) : 0;
        obj.TaxRateKey = $("#TaxRateTypeKey:checked").val();
        obj.TaxRateKey = $("#CompanyGSTIN").val() ? obj.TaxRateKey : DbConstants.TaxRateType.NoTax;
        obj.TotalAmount = obj.Quantity * obj.Rate;
        obj.TotalAmount = obj.Quantity * obj.Rate;
        obj.CGSTPer = $("#CGSTPer").val();
        obj.CGSTPer = parseFloat(obj.CGSTPer) && obj.TaxRateKey != DbConstants.TaxRateType.NoTax ? parseFloat(obj.CGSTPer) : 0;
        obj.SGSTPer = $("#SGSTPer").val();
        obj.SGSTPer = parseFloat(obj.SGSTPer) && obj.TaxRateKey != DbConstants.TaxRateType.NoTax ? parseFloat(obj.SGSTPer) : 0;
        obj.IGSTPer = $("#IGSTPer").val();
        obj.IGSTPer = parseFloat(obj.IGSTPer) && obj.TaxRateKey != DbConstants.TaxRateType.NoTax ? parseFloat(obj.IGSTPer) : 0;
        obj.CessPer = $("#CessPer").val();
        obj.CessPer = parseFloat(obj.CessPer) && obj.TaxRateKey != DbConstants.TaxRateType.NoTax ? parseFloat(obj.CessPer) : 0;
        Trip.CalculateTaxAmount(obj);

        $("#RentTotal").val(AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint));
        $("#RentWithGSTTotal").val(AppCommon.RoundTo(obj.TotalAmount, GlobalResources.RoundToDecimalPoint));
        $("#CGSTAmount").val(AppCommon.RoundTo(obj.CGSTAmount, GlobalResources.RoundToDecimalPoint));
        $("#SGSTAmount").val(AppCommon.RoundTo(obj.SGSTAmount, GlobalResources.RoundToDecimalPoint));
        $("#IGSTAmount").val(AppCommon.RoundTo(obj.IGSTAmount, GlobalResources.RoundToDecimalPoint));
        $("#CessAmount").val(AppCommon.RoundTo(obj.CessAmount, GlobalResources.RoundToDecimalPoint));
        if (DbConstants.TaxRateType.Inclusive == obj.TaxRateKey) {

            $("#RentAmount").val(AppCommon.RoundTo(obj.InclusiveRate, GlobalResources.RoundToDecimalPoint));
        } else {
            $("#RentWithGSTAmount").val(AppCommon.RoundTo(obj.Rate, GlobalResources.RoundToDecimalPoint));
        }
        Trip.CalculateBattaAmount(event)

    }
    var calculateBattaAmount = function (event) {


        var RentTotal = $("#RentTotal").val();
        var TaxRateKey = $("#TaxRateTypeKey:checked").val();
        if (DbConstants.TaxRateType.Inclusive == TaxRateKey) {
            RentTotal = $("#RentWithGSTTotal").val();
            RentTotal = parseFloat(RentTotal) ? parseFloat(RentTotal) : 0;
        }
        var RentTypeUnit = $("#RentTypeUnit").val();
        RentTypeUnit = parseFloat(RentTypeUnit) ? parseFloat(RentTypeUnit) : 0;
        var DriverBattaUnit = $("#DriverBattaUnit").val();
        DriverBattaUnit = parseFloat(DriverBattaUnit) ? parseFloat(DriverBattaUnit) : 0;
        var DriverBattaTypeKey = $("#DriverBattaTypeKey").val();
        DriverBattaTypeKey = parseInt(DriverBattaTypeKey) ? parseInt(DriverBattaTypeKey) : 0;
        var CleanerBattaUnit = $("#CleanerBattaUnit").val();
        CleanerBattaUnit = parseFloat(CleanerBattaUnit) ? parseFloat(CleanerBattaUnit) : 0;
        var CleanerBattaTypeKey = $("#CleanerBattaTypeKey").val();
        CleanerBattaTypeKey = parseInt(CleanerBattaTypeKey) ? parseInt(CleanerBattaTypeKey) : 0;
        var DriverBatta = 0;
        var CleanerBatta = 0;
        if (DriverBattaTypeKey == DbConstants.BattaType.PerUnit) {
            DriverBatta = DriverBattaUnit * RentTypeUnit;
        } else if (DriverBattaTypeKey == DbConstants.BattaType.Percentage) {
            DriverBatta = DriverBattaUnit * RentTotal / 100;
        } else {
            DriverBatta = DriverBattaUnit;
        }
        if (CleanerBattaTypeKey == DbConstants.BattaType.PerUnit) {
            CleanerBatta = CleanerBattaUnit * RentTypeUnit;
        } else if (CleanerBattaTypeKey == DbConstants.BattaType.Percentage) {
            CleanerBatta = CleanerBattaUnit * RentTotal / 100;
        } else {
            CleanerBatta = CleanerBattaUnit;
        }
        $("#DriverBatta").val(AppCommon.RoundTo(DriverBatta, GlobalResources.RoundToDecimalPoint))
        $("#CleanerBatta").val(AppCommon.RoundTo(CleanerBatta, GlobalResources.RoundToDecimalPoint))
        Trip.CalculateTotalAmount(event)

    }
    var calculateTotalAmount = function (ev, _this) {
        var TotalAmountList = $("[data-amount]");
        var DiscountCntrl = $("#Discount")[0];
        var RoundOffCntrl = $("#RoundOff")[0];
        var IsAdvance = $("#IsAdvance").val();
        IsAdvance = IsAdvance ? JSON.parse(IsAdvance.toLowerCase()) : false;

        if (!IsAdvance) {
            var IsBattaIncluded = $("#IsBattaIncluded").prop("checked");
            IsBattaIncluded = $("#IsBattaIncluded:checkbox")[0]
                ? IsBattaIncluded
                : ($("#IsBattaIncluded").val()
                    ? JSON.parse($("#IsBattaIncluded").val().toLowerCase())
                    : false);

            var TotalAmount = $(TotalAmountList).toArray().reduce(function (sum, item) {
                var value = $(item).val();
                value = parseFloat(value) ? parseFloat(value) : 0;
                return sum + value;
            }, 0);

            var TotalBattaAmount = 0;
            if (!IsBattaIncluded) {
                TotalBattaAmount = $("[data-batta-amount]").toArray().reduce(function (sum, item) {
                    var value = $(item).val();
                    value = parseFloat(value) ? parseFloat(value) : 0;
                    return sum + value;
                }, 0);
            }

      

            TotalAmount = TotalAmount + TotalBattaAmount;
  
            $("#TotalAmount").val(AppCommon.RoundTo(TotalAmount, GlobalResources.RoundToDecimalPoint));
      
            var rounded = parseFloat(TotalAmount);
            var roundOff = AppCommon.RoundTo(
                TotalAmount.toFixed(GlobalResources.RoundToDecimalPoint) - rounded.toFixed(GlobalResources.RoundToDecimalPoint),
                GlobalResources.RoundToDecimalPoint
            );

            if (_this && _this.id == RoundOffCntrl.id) {
                roundOff = $(RoundOffCntrl).val();
                roundOff = parseFloat(roundOff) ? parseFloat(roundOff) : 0;
            } else if (parseFloat(roundOff)) {
                $(RoundOffCntrl).val(roundOff);
            } else {
                $(RoundOffCntrl).val("");
            }

            // Apply round off
            TotalAmount = TotalAmount - roundOff;

            // 🔹 Calculate TotalMaterialAmount (Amount × Unit)
            var amount = parseFloat($("#Amount").val()) || 0;
            var unit = parseFloat($("#TotalUnit").val()) || 0;
            var DriverBatta = parseFloat($("#DriverBatta").val()) || 0;
            var CleanerBatta = parseFloat($("#CleanerBatta").val()) || 0;
            var totalMaterialAmount = amount * unit;
            $("#TotalMaterialAmount").val(totalMaterialAmount.toFixed(2));
         
            var totalBattaAmount = DriverBatta + CleanerBatta;
            $("#BettaAmount").val(totalBattaAmount.toFixed(2)); // set total material
            // 🔹 Add TotalMaterialAmount into DueAmount
            var finalDue = TotalAmount + totalMaterialAmount + totalBattaAmount;
            $("#DueAmount").val(AppCommon.RoundTo(finalDue, GlobalResources.RoundToDecimalPoint));
            $("#BalanceAmount").val(AppCommon.RoundTo(finalDue, GlobalResources.RoundToDecimalPoint));
            var amountReceived = parseFloat($("#AmountReceived").val()) || 0;
            var totalReceived = finalDue - amountReceived;
            $("#TotalReceived").val(AppCommon.RoundTo(totalReceived, GlobalResources.RoundToDecimalPoint));
        }

        Trip.CalculateBalanceAmount(ev, _this);
    }



    var rentTypeChange = function (_this) {
        var text = $(_this).find("option:selected").data("code");
        text = text ? text.replace("Per", "/") : text;
        $("#spnRentType").html(text);
        var val = $(_this).val();
        if (val == DbConstants.RentType.Fixed) {
            $("#RentTypeUnit").val(1).trigger("change");
            $("#RentTypeUnit").closest("[data-hidden]").hide();
        }
        else {
            //$("#RentTypeUnit").val("");
            if (val == DbConstants.RentType.Hour) {
                var Rate = $("#RentAmount").val();
                Rate = parseFloat(Rate) ? parseFloat(Rate) : 0;
                var Start = $("#MeterStart").val();
                Start = parseFloat(Start) ? parseFloat(Start) : 0;
                var End = $("#MeterEnd").val();
                End = parseFloat(End) ? parseFloat(End) : 0;
                var Unit = AppCommon.RoundTo((End - Start), GlobalResources.RoundToDecimalPoint);
                $("#RentTypeUnit").val((Unit > 0 ? Unit : "")).trigger("change");
            }
            $("#RentTypeUnit").closest("[data-hidden]").show();
        }


    }

    var setDriverCleanerName = function () {
        var DriverName = $("#DriverKey").find("option:selected").text();
        var CleanerName = $("#CleanerKey").find("option:selected").text();
        DriverName = DriverName ? DriverName : $("#DriverName").val();
        CleanerName = CleanerName ? CleanerName : $("#CleanerName").val();
        $("#DriverName,#spnCleanerName").html("");
        if ($("#DriverKey").val()) {
            $("#DriverName").val(DriverName);
            $("#spnDriverName").closest("[data-hidden]").show();
            $("#spnDriverName").html(DriverName);
        } else {
            $("#DriverBatta,#DriverName").val("")
            $("#spnDriverName").html("");
            $("#spnDriverName").closest("[data-hidden]").hide();
        }
        if ($("#CleanerKey").val()) {
            $("#CleanerName").val(CleanerName);
            $("#spnCleanerName").closest("[data-hidden]").show();
            $("#spnCleanerName").html(CleanerName);
        }
        else {
            $("#CleanerBatta,#CleanerName").val("")
            $("#spnCleanerName").html("");
            $("#spnCleanerName").closest("[data-hidden]").hide();
        }
        Trip.CalculateTotalAmount();
        Trip.FillSpentByStaff();

    }
    var formTripSubmit = function () {
        var form = $('form');

        var TotalReceived = $("#TotalReceived").val() ? $("#TotalReceived").val() : $("#AmountReceived").val();
        var DueAmount = $("#DueAmount").val();
        var validator = $(form).validate();
        var validate = $(form).valid();
        if (validate) {

            $("[disabled]", $(form)).removeAttr("disabled");
            var obj = $(form).serializeToJSON({
                associativeArrays: false
            });
            $(form).mLoading();
            obj.StartDate = (obj.StartDate && moment(obj.StartDate.toUpperCase(), ["DD/MM/YYYY  hh:mm A"]).isValid() ? moment(obj.StartDate.toUpperCase(), ["DD/MM/YYYY hh:mm A"]).format("YYYY-MM-DD HH:mm:ss") : obj.StartDate);
            obj.EndDate = (obj.EndDate && moment(obj.EndDate.toUpperCase(), ["DD/MM/YYYY  hh:mm A"]).isValid() ? moment(obj.EndDate.toUpperCase(), ["DD/MM/YYYY hh:mm A"]).format("YYYY-MM-DD HH:mm:ss") : obj.EndDate);
            //obj.TripDate = (obj.TripDate && moment(obj.TripDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.TripDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.TripDate);
            obj.MeterStart = obj.MeterStart ? obj.MeterStart : 0;
            obj.MeterEnd = obj.MeterEnd ? obj.MeterEnd : 0;
            if (obj.TripExpenses)
                obj.TripExpenses = obj.TripExpenses.filter(function (item) {
                    return item.RowKey
                });
            $.ajax({
                url: $(form)[0].action,
                type: $(form)[0].method,
                data: { Trip: obj },
                success: function (result) {
                    if (result.IsSuccessful) {
                        var url = $("#hdnTripList").val();
                        if (!obj.Rowkey) {
                            url = url + "/" + DbConstants.TripStatus.Pending;
                        }
                        window.location.href = url;
                    } else {
                        $('.modal-content').html(result);

                    }
                    $(form).mLoading("destroy");

                },
                error: function (request, status, error) {
                    $(form).mLoading("destroy");
                    console.log(request.responseText);

                }
            });
        } else {
            validator.focusInvalid();
        }


        return false;
    }
    var formUpdateTrip = function () {
        var form = $('form[id]');

        var validator = $(form).validate();
        var validate = $(form).valid();
        if (validate) {

            $("[disabled]", $(form)).removeAttr("disabled");
            var obj = $(form).serializeToJSON({
                associativeArrays: false
            });


            $(form).mLoading();
            obj.StartDate = (obj.StartDate && moment(obj.StartDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.StartDate.toUpperCase(), ["DD/MM/YYYY hh:mm A"]).format("YYYY-MM-DD HH:mm:ss") : obj.StartDate);
            obj.EndDate = (obj.EndDate && moment(obj.EndDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.EndDate.toUpperCase(), ["DD/MM/YYYY hh:mm A"]).format("YYYY-MM-DD HH:mm:ss") : obj.EndDate);
            //obj.TripDate = (obj.TripDate && moment(obj.TripDate.toUpperCase(), ["DD/MM/YYYY"]).isValid() ? moment(obj.TripDate.toUpperCase(), ["DD/MM/YYYY"]).format("YYYY-MM-DD") : obj.TripDate);
            obj.MeterStart = obj.MeterStart ? obj.MeterStart : 0;
            obj.MeterEnd = obj.MeterEnd ? obj.MeterEnd : 0;
            if (obj.TripExpenses) {
                obj.TripExpenses = obj.TripExpenses.filter(function (item) {
                    return item.RowKey
                })
            }

            $.ajax({
                url: $(form)[0].action,
                type: $(form)[0].method,
                data: { Trip: obj },
                success: function (result) {
                    if (result.IsSuccessful) {
                        Trip.GetTripDetails(true);
                        $(".modal").modal("hide");
                    } else {
                        $('.modal-content').html(result);

                    }
                    $(form).mLoading("destroy");
                },
                error: function (request, status, error) {
                    $(form).mLoading("destroy");
                    console.log(request.responseText);

                }
            });


        } else {
            validator.focusInvalid();
        }
        return false;
    }
    var calculateBalanceAmount = function (ev, _this) {
        var TripStatusKey = $("#TripStatusKey").val();
        TripStatusKey = parseInt(TripStatusKey) ? parseInt(TripStatusKey) : 0;
        var CustomerTypeKey = $("#CustomerTypeKey").val();
        CustomerTypeKey = parseInt(CustomerTypeKey) ? parseInt(CustomerTypeKey) : 0;

        var DueAmount = $("#DueAmount").val();
        DueAmount = parseFloat(DueAmount) ? parseFloat(DueAmount) : 0;
        var CustomerOldBalance = 0;// $("#CustomerOldBalance").val();
        CustomerOldBalance = parseFloat(CustomerOldBalance) ? parseFloat(CustomerOldBalance) : 0;
        var OldTotalReceived = $("#OldTotalReceived").val();
        OldTotalReceived = parseFloat(OldTotalReceived) ? parseFloat(OldTotalReceived) : 0;
        var AmountReceived = $("#AmountReceived").val();
        AmountReceived = parseFloat(AmountReceived) ? parseFloat(AmountReceived) : 0;
        var Discount = $("#Discount").val();
        Discount = parseFloat(Discount) ? parseFloat(Discount) : 0;
        DueAmount = DueAmount + CustomerOldBalance;
      
        var BalanceAmount = DueAmount - Discount - AmountReceived - OldTotalReceived;
        if (!ev || ($(ev.currentTarget).data("discount"))) {
            if (BalanceAmount < 0) {
                Discount = (DueAmount - AmountReceived - OldTotalReceived);
                $("#Discount").val(Discount > 0 ? AppCommon.RoundTo(Discount, GlobalResources.RoundToDecimalPoint) : "");
                Discount = 0;
            } else {
                BalanceAmount = BalanceAmount;
            }
        }
        BalanceAmount = DueAmount - Discount - AmountReceived - OldTotalReceived;

        if (BalanceAmount < 0 && TripStatusKey && TripStatusKey == DbConstants.TripStatus.Finished && CustomerTypeKey == DbConstants.CustomerType.OneTime) {
            AmountReceived = (DueAmount - Discount - OldTotalReceived);
            $("#AmountReceived:not([disabled])").val(AmountReceived > 0 ? AppCommon.RoundTo(AmountReceived, GlobalResources.RoundToDecimalPoint) : "");
            BalanceAmount = 0;
        } else {
            BalanceAmount = BalanceAmount;
        }
        if (OldTotalReceived >= 0)
            OldTotalReceived = OldTotalReceived + AmountReceived;
        if (OldTotalReceived > (DueAmount - Discount)) {
            OldTotalReceived = (DueAmount - Discount);
        }
      //  $("#TotalReceived").val(AppCommon.RoundTo(OldTotalReceived, GlobalResources.RoundToDecimalPoint));
        BalanceAmount = BalanceAmount < 0 ? 0 : BalanceAmount;
        $("#BalanceAmount").val(AppCommon.RoundTo(BalanceAmount, GlobalResources.RoundToDecimalPoint));
        Trip.ClearBattaAmount();
    }
    var calculateTaxAmount = function (obj) {

        obj.IsExclusive = DbConstants.TaxRateType.Inclusive != obj.TaxRateKey ? true : false;
        var Quantity = obj.Quantity;
        Quantity = parseFloat(Quantity) ? parseFloat(Quantity) : 0;
        var Rate = obj.Rate;
        var TotalAmount = Quantity * Rate;
        TotalAmount = AppCommon.RoundTo(TotalAmount, GlobalResources.RoundToDecimalPoint);
        TotalAmount = parseFloat(TotalAmount) ? parseFloat(TotalAmount) : 0;
        obj.IsIgst = $("#CustomerStateKey").val() != $("#CompanyStateKey").val();

        var IsCess = !obj.IsIgst && !$("#GSTINNumber").val();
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

            GstRate = (obj.Rate * GSTPer / 100);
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
                    obj.CessAmount = (obj.Rate * obj.CessPer / 100);
                }
            }
            obj.InclusiveRate = obj.Rate + obj.IGSTAmount + obj.CGSTAmount + obj.SGSTAmount + obj.CessAmount;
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


        }
        else {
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
    var clearBattaAmount = function () {
        var DriverKey = $("#DriverKey").val();
        DriverKey = parseInt(DriverKey) ? parseInt(DriverKey) : 0;
        var CleanerKey = $("#CleanerKey").val();
        CleanerKey = parseInt(CleanerKey) ? parseInt(CleanerKey) : 0;

        var AmountReceived = $("#AmountReceived").val();
        AmountReceived = parseFloat(AmountReceived) ? parseFloat(AmountReceived) : 0;
        var DriverBatta = $("#DriverBatta").val();
        DriverBatta = parseFloat(DriverBatta) ? parseFloat(DriverBatta) : 0;
        var CleanerBatta = $("#CleanerBatta").val();
        CleanerBatta = parseFloat(CleanerBatta) ? parseFloat(CleanerBatta) : 0;
        var AmountCreatedBy = $("#AmountCreatedBy").val();
        if ((DriverKey == GlobalResources.StaffKey || CleanerKey == GlobalResources.StaffKey) && (!AmountCreatedBy || AmountCreatedBy == GlobalResources.UserKey)) {
            if (AmountReceived >= DriverBatta) {
                $("#IsDriverBattaClear").val(true);
                AmountReceived = AmountReceived - DriverBatta;
            } else {
                $("#IsDriverBattaClear").val(false);
            }
            if (AmountReceived >= CleanerBatta) {
                $("#IsCleanerBattaClear").val(true);

            } else {
                $("#IsCleanerBattaClear").val(false);
            }
        }

    }


    var customerOldReceiptPopup = function (CustomerKey, TripKey) {
        var obj = {};
        obj.id = 0;
        obj.CustomerKey = CustomerKey ? CustomerKey : $("#CustomerKey").val();

        obj.TripKey = TripKey;
        //obj.DueAmount = $("#CustomerOldBalance").val();
        var url = $("#hdnAddEditCustomerReceipt").val() + "?" + $.param(obj);

        $.customPopupform.CustomPopup({
            modalsize: "modal-lg",
            load: function (dailog) {
                CustomerAccount.CustomerReceiptDetails();
                setTimeout(function () {
                    AppCommon.FormatDateInput();
                    if (TripKey) {
                        $("#IsDeductionAutomatic", dailog).prop("checked", false);
                        $("[name*=TripKey]", $("#dvAdvances", dailog)).each(function (i, item) {
                            if (TripKey) {
                                var closestItem = $(item).closest("[data-repeater-item]");
                                $("[id*=IsSelected]", closestItem).prop("checked", $(item).val() == TripKey);

                            }
                        });
                        CustomerAccount.CalculateDeductionTotal($('#dvAdvances'));
                    }
                }, 500);
            },
            rebind: function (result) {
                if ($("#tabContent")[0])
                    Trip.GetTripDetails(true);
                else
                    Trip.GetCustomerDetailById();
            }
        }, url);
    }

    var tripReceiptDetails = function (_this) {
        $(_this).mLoading();
        var dataset = _this.dataset;
        var obj = {};
        obj.id = dataset.trip;
        obj.CustomerKey = dataset.customer;
        var url = $("#hdnReceiptList").val() + "?" + $.param(obj);

        $(_this).load(url, function () { AppCommon.FormatCurrencyControl(this, GlobalResources.RoundToDecimalPoint); });


    }
    var customerAutoComplete = function (_this) {

        $(_this).typeahead({
            hint: true,
            highlight: true, /* Enable substring highlighting */
            minLength: 1,/* Specify minimum characters required for showing suggestions */
            source: function (query, process) {
                $.ajax({
                    url: $("#hdnFillCustomersByText").val(),
                    data: { query: query },
                    dataType: "json",
                    type: "GET",
                    contentType: "application/json; charset=utf-8",
                    success: function (data) {
                        var resultList = data.map(function (item) {

                            var aItem = {
                                val: item.RowKey,
                                name: item.CustomerName + (item.MobileNumber ? "(" + item.MobileNumber + ")" : ""),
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
                    $('#CustomerTypeKey').val(DbConstants.CustomerType.Regular).selectpicker("refresh");
                    $('#CustomerKey').val(item.val).selectpicker("refresh");
                    Trip.GetCustomerDetailById();
                }

            }
        });
    }
    var fillSpentByStaff = function (item) {
        var options = $("select#DriverKey option:selected,select#CleanerKey option:selected").filter(function (i, item) {
            return item.value
        }).map(function (i, item) {
            return $(item).clone(true)[0]
        });
        item = item ? item : $("#dvTripExpenses");
        if ($("select#DriverKey option:selected,select#CleanerKey option:selected").length) {
            $("select[id*=SpentByStaffKey]", item).each(function () {
                $(this).children('option:not(:first)').remove();
                $(this).append(options).selectpicker('refresh');
            });
        }
    }

    var printWork = function (TripKey, CustomerKey) {

        var obj = {};
        obj.RowKey = CustomerKey ? CustomerKey : 0;
        obj.FilterTypeKey = 4;
        obj.PeriodOnly = false;

        AjaxHelper.ajaxAsync("POST", $("#hdnCustomerAccountStatement").val(), { model: obj, TripKey: TripKey }, function () {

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
            result.Party = result.Customer;
            result.TransactionName = "Received";
            result.PrintHeading = "Statement of Work";
            if (result.Party && result.Customer.CustomerName)
                result.Party.PartyName = result.Customer.CustomerName;

            var Statements = [];
            $(result.CustomerStatements).filter(function (i, item) {
                return item.TotalAmount
            }).each(function (i, item) {
                var newItem = $.extend(true, {}, item);
                var xmlString = item.OtherDetails;
                if (xmlString) {
                    xmlString = "<Root>" + xmlString + "</Root>"
                    var xmlDoc = $.parseXML(xmlString);
                    var OtherDetails = AppCommon.Xml2Json(xmlDoc)
                    OtherDetails = OtherDetails.Root.OtherDetails;
                    $(OtherDetails).each(function (index) {
                        if (index) {
                            newItem.Remarks = this.Remarks;
                            newItem.RentAmount = null;
                            newItem.RentTypeUnit = null;
                            newItem.RentTypeName = null;

                            newItem.RemarkIndent = 15;
                        } else {
                            newItem.Remarks = item.Remarks;
                            newItem.RentAmount = item.RentAmount;
                            newItem.RentTypeUnit = item.RentTypeUnit;
                            newItem.RentTypeName = item.RentTypeName;
                            newItem.RemarkIndent = null;
                        }
                        newItem.StartDate = item.StartDate;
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
            var filterStatements = result.Statements.map(function (item, i) {


                if (i == 0 || (moment(result.Statements[i].StartDate).format('YYYY-MM-DD') != moment(result.Statements[i - 1].StartDate).format('YYYY-MM-DD'))) {
                    item.RowSpan = result.Statements.filter(function (filteritem) {

                        return moment(item.StartDate).format('YYYY-MM-DD') == moment(filteritem.StartDate).format('YYYY-MM-DD')
                    }).length;

                }
                if (item.TotalAmount) {
                    item.CreditAmount = item.TotalAmount >= 0 ? Math.abs(item.TotalAmount) : null;
                    item.DebitAmount = item.TotalAmount < 0 ? Math.abs(item.TotalAmount) : null;
                }
                return item;
            });
            result.Statements = filterStatements;
            result.TotalCreditAmount = (result.CreditAmount ? result.CreditAmount : 0) + result.Statements.reduce(function (sum, item) {
                return sum + (parseFloat(item.CreditAmount) ? parseFloat(item.CreditAmount) : 0);
            }, 0)
            result.TotalDebitAmount = (result.DebitAmount ? result.DebitAmount : 0) + result.Statements.reduce(function (sum, item) {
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
                                CustomerAccount.CalculateStatementBalance(obj.printContainer);
                                var dataSet = $(obj.printContainer)[0].dataset;
                                obj.maxHeight = dataSet.maxheight ? parseInt(dataSet.maxheight) : null;
                                obj.Rotate = dataSet.rotate;

                                obj.showFooter = dataSet.footer ? true : false;
                                obj.rowheight = 30;
                                obj.PaperSize = dataSet.paper ? dataSet.paper : "A4";
                                AppCommon.ChangeSizeOrientation(obj);
                                AppCommon.FormatCurrencyControl(obj.printContainer, GlobalResources.RoundToDecimalPoint);
                                AppCommon.PrintPaging(obj);

                                $("#dvCustomerStatement").mLoading("destroy");
                            }
                        });

                    },
                    error: function (xhr) {

                    },
                    complete: function () {
                    }
                })
            } else {
                $("#dvCustomerStatement").mLoading("destroy");
            }

        });



    }
    return {
        GetTripDetails: getTripDetails,
        StartTrip: startTrip,
        FinishTrip: finishTrip,
        TripExpensePopup: tripExpensePopup,
        TripOtherCharges: tripOtherCharges,
        TripExpenses: tripExpenses,
        GetCustomerById: getCustomerById,
        GetCustomerDetailById: getCustomerDetailById,
        GetSiteById: getSiteById,
        GetSiteDetailById: getSiteDetailById,
        //GetVehicleSubTypeById: getVehicleSubTypeById,
        GetVehicleById: getVehicleById,
        ShowHideSite: showHideSite,
        ShowHideStatusColumns: showHideStatusColumns,
        ShowHideDate: showHideDate,
        ShowHideOldBalance: showHideOldBalance,
        ShowHideRateColumns: showHideRateColumns,
        ShowHideTaxColumns: showHideTaxColumns,
        ShowHideCustomerTypeColumns: showHideCustomerTypeColumns,
        GetVehicleDetailById: getVehicleDetailById,
        GetGSTDetailsById: getGSTDetailsById,
        ValidateMeterReading: validateMeterReading,
        CalculateItemAmount: calculateItemAmount,
        CalculateBattaAmount: calculateBattaAmount,
        CalculateTotalAmount: calculateTotalAmount,
        CalculateTaxAmount: calculateTaxAmount,
        RentTypeChange: rentTypeChange,
        FormTripSubmit: formTripSubmit,
        FormUpdateTrip: formUpdateTrip,
        GetVehicleRentById: getVehicleRentById,
        SetDriverCleanerName: setDriverCleanerName,
        CalculateBalanceAmount: calculateBalanceAmount,
        ClearBattaAmount: clearBattaAmount,
        CustomerOldReceiptPopup: customerOldReceiptPopup,
        TripReceiptDetails: tripReceiptDetails,
        CustomerAutoComplete: customerAutoComplete,
        FillSpentByStaff: fillSpentByStaff,
        PrintWork: printWork
    }
}());

function TripPagination() {

    $('#page-selection-up,#page-selection-down').empty();
    var totalRecords = $("#hdnTotalRecords").val();
    totalRecords = totalRecords != "" ? parseInt(totalRecords) : 0;
    var Size = $("#PageSize").val();
    var totalPages = Math.floor(totalRecords % Size == 0 ? totalRecords / Size : (totalRecords / Size) + 1);
    var page = $("#PageIndex").val();
    page = parseInt(page) ? (parseInt(page) <= totalPages ? parseInt(page) : totalPages) : 1;
    $('#page-selection-up,#page-selection-down').bootpag({
        total: totalPages,
        page: page,
        maxVisible: 10
    })
    $('#page-selection-up').off("page").on("page", function (event, num) {
        $("#PageIndex").val(num);
        $('#page-selection-up,#page-selection-down').bootpag({ page: num })
        Trip.GetTripDetails(false);


    });

}
function deleteTrip(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Trip,
        actionUrl: $("#hdnDeleteTrip").val(),
        actionValue: rowkey,
        dataRefresh: function () {

            Trip.GetTripDetails(true)
        }
    });
}
function deleteOtherCharge(rowkey, _this, remove) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_OtherCharge,
        actionUrl: $("#hdnDeleteOtherCharge").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                $(_this).remove()
                Trip.CalculateTotalAmount()
            });
        }
    });
}
function deleteTripExpense(rowkey, _this, remove) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Expense,
        actionUrl: $("#hdnDeleteExpense").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                $(_this).remove()
                Trip.CalculateTotalAmount()
            });
        }
    });
}
function TripPopupLoad() {
    $("#StartDate,#EndDate").each(function () {
        var val = moment($(this).val(), ["DD/MM/YYYY HH:mm:ss"]).format("DD/MM/YYYY hh:mm A");
        $(this).val(val);
    });
    $("[id*=TaxRateTypeKey]:checked").closest("label").addClass("active");
    $("[id*=TaxRateTypeKey]").change(function () {
        if (!$(this).is(":checked")) {
            $(this).prop("checked", true);
        }
        Trip.ShowHideRateColumns();
        Trip.GetVehicleRentById()
    });
    AppCommon.FormatInputCase();
    AppCommon.FormatDateInput();
    AppCommon.CustomRepeaterRemoteMethod();
    Trip.SetDriverCleanerName();
    Trip.RentTypeChange($("#RentTypeKey"))
    Trip.TripOtherCharges();
    Trip.TripExpenses();
    Trip.ShowHideTaxColumns();
    Trip.ShowHideOldBalance();

    Trip.ShowHideRateColumns();
    Trip.ShowHideOldBalance();
    Trip.ClearBattaAmount();
    $("#CleanerBattaUnit,#DriverBattaUnit,#RentAmount,#RentWithGSTAmount").each(function () {
        $(this).val($(this).val() ? parseFloat($(this).val()).toString() : "");
    });

    var validator = $("#frmFinishTrip,#frmStartTrip").validate({


    });
    $('#MeterStart,#MeterEnd', $("#frmFinishTrip,#frmStartTrip")).each(function (i, v) {
        validator.element(v) && validator.element(v);
    });
}

function TripExpensePopupLoad(tripKey, vehicleKey, driverKey, cleanerKey) {
    AppCommon.FormatInputCase();
    AppCommon.FormatDateInput();
    $("select#VehicleKey").closest("[data-hidden]").addClass("d-none");

    $("select#SpentByStaffKey option").each(function () {
        if (!(this.value == driverKey || this.value == cleanerKey)) {
            this.remove();
        }
    });
    $("select#SpentByStaffKey").selectpicker("refresh")
    $("select#VehicleKey").val(vehicleKey).selectpicker("refresh");
    $("#TripKey").val(tripKey);

}

function AssignVehicleDetails(result) {
    var TaxRateKey = $("#TaxRateTypeKey:checked").val();
    if (DbConstants.TaxRateType.Inclusive == TaxRateKey) {
        if (result.RentWithGSTAmount)
            $("#RentWithGSTAmount").val(AppCommon.RoundTo(result.RentWithGSTAmount, GlobalResources.RoundToDecimalPoint));
    } else {
        if (result.RentAmount)
            $("#RentAmount").val(AppCommon.RoundTo(result.RentAmount, GlobalResources.RoundToDecimalPoint));
    }
    if (result.IsMinimum)
        $("#IsMinimum").val(result.IsMinimum);
    if (!parseInt($("#RowKey").val()) && $("[id*=TripStatusKey]:checked").val() == DbConstants.TripStatus.Finished) {
        $("#MeterStart").val(result.MeterStart ? result.MeterStart : 0);
        if (!result.ShowMeterReading) {
            $("#MeterStart,#MeterEnd").closest("[data-hidden]").hide();
        } else {
            $("#MeterStart,#MeterEnd").closest("[data-hidden]").show();
        }
    }
    $("#GSTMasterKey").val((result.GSTMasterKey ? result.GSTMasterKey : "")).selectpicker("refresh");
    $("#RentTypeKey").val((result.RentTypeKey ? result.RentTypeKey : "")).selectpicker("refresh");
    var text = $("#RentTypeKey").find("option:selected").data("code");
    text = text ? text.replace("Per", "/") : text;
    $("#spnRentType").html(text);
    $("#CGSTPer").val(result.CGSTPer);
    $("#SGSTPer").val(result.SGSTPer);
    $("#IGSTPer").val(result.IGSTPer);
    $("#CessPer").val(result.CessPer);
    $("#spnCGSTPer").html(result.CGSTPer);
    $("#spnSGSTPer").html(result.SGSTPer);
    $("#spnIGSTPer").html(result.IGSTPer);
    $("#spnCessPer").html(result.CessPer);
    Trip.CalculateItemAmount(event)
}