
var PrintInvoice = (function () {

    var printReceipt = function (_this, branchKey, ReceiptNumber, type, rebind) {
        $(".form-master").mLoading({ text: "Generating your print...", })
        $(_this).attr("disabled", true)
        var obj = {};
        obj.ReceiptNumber = ReceiptNumber;
        obj.BranchKey = branchKey;
        obj.PrintType = type;
        if (obj.PrintType) {
            $.ajax({
                type: "Get",
                url: $("#hdnPrintReciept").val(),
                datatype: "json",
                data: obj,
                success: function (result) {
                    var xmlDoc = $.parseXML(result);
                    result = AppCommon.Xml2Json(xmlDoc)
                    result = result.Receipt;
                    if (result.CompanyImageUrl)
                        result.CompanyImageUrl = getRootWebSitePath() + result.CompanyImageUrl
                    result.AmountInWords = AppCommon.AmounToWords(result.AmountToPay.toString())
                    result.BalanceAmount = (parseFloat(result.AccountAmount) - parseFloat(result.PaidAmount)).toFixed(2)
                    var url = $("#hdnReceiptPath").val();
                    $.ajax({
                        type: 'GET',
                        crossDomain: true,
                        url: url,
                        success: function (response) {

                            AppCommon.HandleBarHelpers();
                            var template = Handlebars.compile(response);
                            html = template(result);

                            var obj = {}

                            obj.PaperSize = result.PaperSize;
                            obj.PaperOrientation = result.PaperOrientation;
                            obj.CopiesPerPaper = result.CopiesPerPaper;
                            var PaperOrientation = obj.PaperOrientation == Resources.PaperOrientationLandscape ? "landscape" : "portrait";
                            $("").printArea({
                                html: html,
                                load: function (body) {
                                    obj.printContainer = $("#dvPrintContainer", body)
                                    obj.Rotate = $(obj.printContainer).data("rotate");
                                    ChangeSizeOrientation(obj)

                                },
                                rebind: rebind,
                                paperSize: obj.PaperSize,
                                paperOrientation: PaperOrientation
                            });

                        },
                        error: function (xhr) {

                        },
                        complete: function () {
                            $(_this).removeAttr("disabled")
                        }
                    })

                }


            });
            $(".form-master").mLoading('destroy')
        }
    }
    var printInvoice = function (_this, Id, type, rebind) {
        try {
            $(".section-content").mLoading({ text: "Generating your print...", })
            var obj = {};
            obj.Id = Id;
            obj.PrintType = type;
            if (obj.PrintType) {
                $.ajax({
                    type: "Get",
                    url: $("#hdnPrintInvoice").val() + "?no-cache=" + new Date().getTime(),
                    datatype: "json",
                    data: obj,
                    success: function (result) {
                        var xmlDoc = $.parseXML(result);
                        result = AppCommon.Xml2Json(xmlDoc)
                        result = result.Invoice;
                        if (result.CompanyLogo)
                            result.CompanyLogo = GlobalResources.FullPath + "/UploadFiles/Company/" + GlobalResources.CompanyKey + "/" + result.CompanyLogo;
                        result.TotalAmount = result.InvoiceDetails.reduce(function (sum, item) {
                            var CGSTAmount = parseFloat(item.CGSTAmount) ? parseFloat(item.CGSTAmount) : 0;
                            var SGSTAmount = parseFloat(item.SGSTAmount) ? parseFloat(item.SGSTAmount) : 0;
                            var IGSTAmount = parseFloat(item.IGSTAmount) ? parseFloat(item.IGSTAmount) : 0;
                            var CessAmount = parseFloat(item.CessAmount) ? parseFloat(item.CessAmount) : 0;
                            return sum + (parseFloat(item.RentTotal) + CGSTAmount + SGSTAmount + IGSTAmount + CessAmount);
                        }, 0);
                        result.CGSTAmount = result.InvoiceDetails.reduce(function (sum, item) {
                            var CGSTAmount = parseFloat(item.CGSTAmount) ? parseFloat(item.CGSTAmount) : 0;
                            return sum + CGSTAmount;
                        }, 0);
                        result.SGSTAmount = result.InvoiceDetails.reduce(function (sum, item) {
                            var SGSTAmount = parseFloat(item.SGSTAmount) ? parseFloat(item.SGSTAmount) : 0;
                            return sum + SGSTAmount;
                        }, 0);
                        result.IGSTAmount = result.InvoiceDetails.reduce(function (sum, item) {
                            var IGSTAmount = parseFloat(item.IGSTAmount) ? parseFloat(item.IGSTAmount) : 0;
                            return sum + IGSTAmount;
                        }, 0);
                        result.CessAmount = result.InvoiceDetails.reduce(function (sum, item) {
                            var CessAmount = parseFloat(item.CessAmount) ? parseFloat(item.CessAmount) : 0;
                            return sum + CessAmount;
                        }, 0);
                        result.InvoiceGstDetails = groupBySum(result.InvoiceDetails, "HSNSACCode", function (item) {
                            return { HSNCode: item.HSNSACCode, CGSTPer: item.CGSTPer, SGSTPer: item.SGSTPer, IGSTPer: item.IGSTPer, IsIGST: item.IsIGST };
                        },
                            function (item) {
                                return { CGSTAmount: null, SGSTAmount: null, IGSTAmount: null, RentTotal: null, TotalAmount: null }
                            }
                        );
                        debugger
                        result.IsIGST = result.InvoiceDetails.filter(function (item) {
                            var IsIGST = item.IsIGST;
                            return item.IsIGST;
                        }).map(function (item) {
                            return item.IsIGST;
                        });
                        var IsIGST = parseFloat(result.IsIGST) ? parseFloat(result.IsIGST) : 0;
                        if (IsIGST == 1) {
                            result.IsIGST = true;
                        } else {
                            result.IsIGST = false;
                        }
                        
                        if (result.IsIGST) {
                            result.SummaryStyle = "min-height:124px";
                            result.SummaryRowSpan = 4;
                        } else if (result.CessAmount) {
                            result.SummaryStyle = "min-height:180px";
                            result.SummaryRowSpan = 6;
                        }
                        else {
                            result.SummaryStyle = "min-height:140px";
                            result.SummaryRowSpan = 5;
                        }
                        result.AmountInWords = AppCommon.AmounToWords(result.TotalAmount.toString())
                        var url = $("#hdnInvoicePath").val() + "?no-cache=" + new Date().getTime();

                        $.ajax({
                            type: 'GET',
                            crossDomain: true,
                            url: url,
                            success: function (response) {


                                var template = Handlebars.compile(response);
                                AppCommon.HandleBarHelpers();
                                html = template(result);
                                //var OrderPrintContainer = $("<div id='OrderPrintContainer' style='width:100%;'/>")
                                //$(OrderPrintContainer).append(html)
                                //$("body").append(OrderPrintContainer);
                                var obj = {}
                                obj.PaperSize = result.PaperSize;
                                obj.PaperOrientation = result.PaperOrientation;
                                obj.CopiesPerPaper = result.CopiesPerPaper;
                                var PaperOrientation = obj.PaperOrientation == Resources.PaperOrientationLandscape ? "landscape" : "portrait";
                                $("").printArea({
                                    html: html,
                                    load: function (body) {
                                        obj.printContainer = $("#dvPrintContainer", body);

                                        var dataSet = $(obj.printContainer)[0].dataset;
                                        obj.maxHeight = dataSet.maxheight ? parseInt(dataSet.maxheight) : null;
                                        obj.Rotate = dataSet.rotate;
                                        obj.rowheight = 30;
                                        obj.PaperSize = "A4";
                                        AppCommon.ChangeSizeOrientation(obj)
                                        AppCommon.FormatCurrencyControl(obj.printContainer, GlobalResources.RoundToDecimalPoint);
                                        AppCommon.PrintPaging(obj)

                                        $(".section-content").mLoading("destroy")

                                    },
                                    rebind: rebind,
                                    paperSize: obj.PaperSize,
                                    paperOrientation: PaperOrientation
                                });
                                $(".form-master").mLoading('destroy')
                                //$(OrderPrintContainer).remove()

                            },
                            error: function (xhr) {

                            },
                            complete: function () {
                                if (_this)
                                    $(_this).removeAttr("disabled")
                            }
                        })

                    }


                });
            }
        }
        catch (e) {

        }
    }


    return {
        PrintReceipt: printReceipt,
        PrintInvoice: printInvoice
    }
}());

function groupBySum(array, baseKey, f, g) {
    var baseValues = array.map(function (a) { return a[baseKey] }).unique();
    var groups = {};
    baseValues.forEach(function (o) {
        var newObject = array.filter(function (n, p) {
            return n[baseKey] == o;
        })[0];
        var groupValues = g(array);
        var groupObject = jsonConcat(f(newObject), g(newObject));
        for (var key in groupValues) {
            if (!groupObject[key])
                groupObject[key] = array.filter(function (n, p) {
                    return n[baseKey] == o;
                }).reduce(function (sum, item) {
                    return sum + (parseFloat(item[key]) ? parseFloat(item[key]) : 0);
                }, 0).toFixed(GlobalResources.RoundToDecimalPoint);
        }

        groups[o] = groups[o] || [];
        groups[o].push(groupObject);
    });
    return Object.keys(groups).map(function (group) {
        return groups[group][0];
    })
}
function jsonConcat(o1, o2) {
    for (var key in o2) {
        o1[key] = o2[key];
    }
    return o1;
}


