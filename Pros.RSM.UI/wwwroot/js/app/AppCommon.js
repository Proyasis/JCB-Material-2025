var agent = navigator.userAgent;
var AppCommon = (function () {

    var formatString = function (str, col) {
        col = typeof col === 'object' ? col : Array.prototype.slice.call(arguments, 1);

        return str.replace(/\{\{|\}\}|\{(\w+)\}/g, function (m, n) {
            if (m == "{{") { return "{"; }
            if (m == "}}") { return "}"; }
            return col[n];
        });
    };

    var toString = function (data) {
        return JSON.parse(data).toString();
    }

    var emptyGuid = function () {
        return "00000000-0000-0000-0000-000000000000";
    }

    var isValidStringInput = function (e, inputData) {
        var isValid = true;
        if (inputData.length > 0) {
            var regExp = /^[0-9a-zA-Z\-\s]*$/
            if (!regExp.test(inputData)) {
                e.preventDefault();
                isValid = false;
            }
        }
        return isValid;
    }

    var addMonths = function (date, months) {
        date.setMonth(date.getMonth() + months);
        return date;
    }
    var addHours = function (date, hours) {
        date.setHours(date.getHours() + hours);
        return date;
    }


    // Read a page's GET URL variables and return them as an associative array.
    var getQueryStringParams = function (sParam) {

        var sPageURL = window.location.search.substring(1);
        var sURLVariables = sPageURL.split('&');
        for (var i = 0; i < sURLVariables.length; i++) {
            var sParameterName = sURLVariables[i].split('=');
            if (sParameterName[0] == sParam) {
                return sParameterName[1];
            }
        }
    }

    var formatTimeAMPM = function (inputTime) {
        var hours = inputTime.getHours();
        var minutes = inputTime.getMinutes();
        var ampm = hours >= 12 ? 'PM' : 'AM';
        hours = hours % 12;
        hours = hours ? hours : 12; // the hour '0' should be '12'
        hours = hours.toString().length == 2 ? hours : '0' + hours;
        minutes = minutes < 10 ? '0' + minutes : minutes;
        var strTime = hours + ':' + minutes + ' ' + ampm;
        return strTime;
    }

    var formatObjectToTimeAMPM = function (inputTime) {
        var hours = inputTime.Hours;
        var minutes = inputTime.Minutes;
        var seconds = inputTime.Seconds;
        var ampm = hours >= 12 ? 'PM' : 'AM';
        hours = hours % 12;
        hours = hours ? hours : 12; // the hour '0' should be '12'
        hours = hours.toString().length == 2 ? hours : '0' + hours;
        minutes = minutes < 10 ? '0' + minutes : minutes;
        var strTime = hours + ':' + minutes + ' ' + ampm;
        return strTime;
    }

    var formatAMPMTo24Hrs = function (inputTime) {
        var time = inputTime
        var hours = Number(time.match(/^(\d+)/)[1]);
        var minutes = Number(time.match(/:(\d+)/)[1]);
        var seconds = Number(time.match(/:(\d+ )/)[1]);
        var AMPM = time.match(/\s(.*)$/)[1];
        if (AMPM == "PM" && hours < 12) hours = hours + 12;
        if (AMPM == "AM" && hours == 12) hours = hours - 12;
        var sHours = hours.toString();
        var sMinutes = minutes.toString();
        var sSeconds = seconds.toString();
        if (hours < 10) sHours = "0" + sHours;
        if (minutes < 10) sMinutes = "0" + sMinutes;
        if (seconds < 10) sSeconds = "0" + sSeconds;
        return sHours + ":" + sMinutes + ":" + sSeconds;
    }

    function timeFromJavascriptDate(date) {
        var hh = date.getHours()
        var mm = date.getMinutes()
        var ss = date.getSeconds()

        return hh + ":" + mm + ":" + ss;

    }
    function timeAMPMFromJavascriptDate(date) {
        var hours = date.getHours()
        var minutes = date.getMinutes()
        var seconds = date.getSeconds()
        var ampm = hours >= 12 ? 'PM' : 'AM';
        hours = hours % 12;
        hours = hours ? hours : 12; // the hour '0' should be '12'
        hours = hours.toString().length == 2 ? hours : '0' + hours;
        minutes = minutes < 10 ? '0' + minutes : minutes;
        seconds = seconds < 10 ? '0' + seconds : seconds;
        var strTime = hours + ':' + minutes + ':' + seconds + ' ' + ampm;
        return strTime;
    }

    var validateGuid = function (guid) {
        return /[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}/.test(guid);
    }


    var jsonDateToNormalDate2 = function (value) {
        var pattern = /Date\(([^)]+)\)/;
        var results = pattern.exec(value);
        if (results != null) {
            var dt = new Date(parseFloat(results[1]));
            return dt.getDate() + "/" + ((dt.getMonth() + 1) < 10 ? ("0" + (dt.getMonth() + 1)) : (dt.getMonth() + 1)) + "/" + dt.getFullYear();
        }
        return value;
    }

    var formatDateInput = function () {
        if (agent.toLowerCase().search("mobile") > 0) {
            $("input[data-input-type=date],input[data-input-type=datetime]").removeAttr("readonly");
            $("input[data-input-type=date]").each(function () {
                if (moment($(this).val(), ["DD/MM/YYYY"]).isValid()) {
                    this.setAttribute("data-date", this.value)
                    var val = moment($(this).val(), ["DD/MM/YYYY"]).local().format("YYYY-MM-DD")
                    $(this).val(val);

                } else {
                    if (this.value) {
                        this.setAttribute(
                            "data-date",
                            moment(this.value)
                                .format(this.getAttribute("data-date-format"))
                        )
                    }
                }
            });
            $("input[data-input-type=datetime]").each(function () {
                if (moment($(this).val(), ["DD/MM/YYYY"]).isValid()) {
                    this.setAttribute("data-date", this.value)
                    var val = moment($(this).val(), ["DD/MM/YYYY HH:mm:ss"]).format("YYYY-MM-DDTHH:mm")
                    $(this).val(val);

                } else {
                    if (this.value) {
                        this.setAttribute(
                            "data-date",
                            moment(this.value)
                                .format(this.getAttribute("data-date-format"))
                        )
                    }
                }
            })
            $("input[data-input-type=date]").attr("type", "date");
            $("input[data-input-type=datetime]").attr("type", "datetime-local");
            $("input[data-input-type=date]").attr("data-date-format", "DD/MM/YYYY");
            $("input[data-input-type=datetime]").attr("data-datetime-format", "DD/MM/YYYY hh:mm A");

            $("input[data-input-type=date]").on("change", function () {
                if (!moment($(this).val(), ["DD/MM/YYYY"]).isValid()) {
                    this.setAttribute(
                        "data-date",
                        moment(this.value)
                            .format(this.getAttribute("data-date-format"))
                    )
                }
            });
            $("input[data-input-type=datetime]").on("change", function () {
                if (!moment($(this).val(), ["DD/MM/YYYY hh:mm A"]).isValid()) {
                    this.setAttribute(
                        "data-date",
                        moment(this.value)
                            .format(this.getAttribute("data-datetime-format"))
                    )
                }
            });


        }
        else {
            $("input[data-input-type=date],input[data-input-type=datetime]").inputmask();
            $("input[data-input-type=date]").datepicker({ autoclose: true, format: 'dd/mm/yyyy', todayHighlight: true });
            $("input[data-input-type=datetime]").datetimepicker({ format: 'DD-MM-YYYY LT' });


        }
        if (jQuery.validator != undefined) {
            jQuery.validator.methods.date = function (value, element) {
                var d = value.split("/");
                return this.optional(element) || !/Invalid|NaN/.test(new Date((/chrom(e|ium)|opera|safari|firefox|msie/.test(navigator.userAgent.toLowerCase())) && d.length === 3 ? d[1] + "/" + d[0] + "/" + d[2] : value));
            };
        }

    }
    var formatTimeInput = function () {

        if (agent.toLowerCase().search("mobile") > 0) {
            $("input[data-input-type=time]").attr("type", "time");

        }
        else {
            $('input[data-input-type=time]').each(function () {
                $(this)
                    //.timepicker({
                    //    defaultTime: "",
                    //    secondStep: 1,
                    //    minuteStep: 1,
                    //    showSeconds:true
                    //})
                    .inputmask({
                        insertMode: false,
                        showMaskOnHover: false,
                        hourFormat: 12
                    });
            })
        }


    }

    var formatDurationInput = function () {
        $("input[data-input-type=duration]").timesetter({
            hour: {
                value: 0,
                min: 0,
                max: 24,
                step: 1,
                symbol: "hrs"
            },
            minute: {
                value: 0,
                min: 0,
                max: 60,
                step: 1,
                symbol: "mins"
            },
            second: {
                value: 0,
                min: 0,
                max: 60,
                step: 1,
                symbol: "secs"
            },
            direction: "increment", // increment or decrement
            inputHourTextbox: null, // hour textbox
            inputMinuteTextbox: null, // minutes textbox
            postfixText: "", // text to display after the input fields
            numberPaddingChar: '0' // number left padding character ex: 00052
        });
    }


    var formatYearInput = function () {
        $('input[data-input-type=year]').datepicker({
            startView: 2,
            format: 'yyyy',
            minViewMode: 2,
            autoclose: true,
        }).inputmask({
            insertMode: false,
            showMaskOnHover: false,
            mask: "y"
        });


    }
    var formatMonthInput = function () {
        $('input[data-input-type=month]').datepicker({
            format: "M yyyy",
            startView: "months",
            minViewMode: "months",
            autoclose: true,
        })
    }
    var formatDayInput = function () {
        $('input[data-input-type=day]').datepicker({
            format: "M dd",
            weekStart: 1,
            startView: 1,
            maxViewMode: 1,
            autoclose: true
        })
    }
    var formatSelect2 = function (item) {
        var mobile = agent.toLowerCase().search("mobile") > 0;

        $("select:not(.ui-pg-selbox)", item).each(function () {
            var header = "";
            if (this.dataset && this.dataset.refresh) {
                header += '<i class="fa fa-refresh p-1 cursor-pointer" aria-hidden="true" onclick="{0}"></i>'
                header = header.format(this.dataset.refresh);
            }
            if (this.dataset && this.dataset.add) {
                header += '<i class="fa fa-plus  p-1 cursor-pointer float-right" aria-hidden="true" onclick="{0}"></i>'
                header = header.format(this.dataset.add)
            }
            $(this).selectpicker({
                header: header,
                mobile: mobile
            }).on('hide.bs.select', function () {
                    $(this).trigger("focusout");
                })
        });

    }

    var formatMultiSelect = function (ctnrl) {
        ctnrl = ctnrl ? ctnrl : ('.multiselect');
        $(ctnrl).each(function () {
            $(this).multiselect({
                includeSelectAllOption: true,
                buttonWidth: '100%',
                buttonClass: $(this).attr("class"),
                nonSelectedText: $(this).data("placeholder")
            });
        });
    }

    var formatInputCase = function () {
        $("input[type=text]").on('input', function (evt) {

            var input = $(this);
            var start = input[0].selectionStart;
            var maxLength = $(this).data("maxValue");

            var value = $(this).val();


            $(this).val(function (_, val) {
                if (val != "") {
                    var firstLetter = val.split("")[0].toUpperCase().trim();
                    var subStr = val.substring(1);

                    if (maxLength < val.length)
                        return (firstLetter + subStr).substring(0, maxLength);
                    else
                        return firstLetter + subStr;
                }
            });
            if (maxLength < value.length) {
                evt.preventDefault();
            }
            if (input[0].selectionStart != undefined)
                input[0].selectionStart = input[0].selectionEnd = start;
        });
        $("input[data-val-regex-pattern='^[0-9]+$'],input[data-val-regex-pattern='^[0-9 +]+$']").on('paste', function (evt) {
            var _this = this;
            var pattern = $(this).data("val-regex-pattern")
            catchPaste(evt, this, function (clipData) {
                $(_this).val(function (_, val) {
                    if (clipData != "") {

                        var matches = clipData.split('').filter(function (item) {
                            var regex = new RegExp(pattern, 'g');
                            var result = regex.test(item)
                            return result;
                        });
                        return matches.join('');
                    }
                });

            });
            evt.preventDefault();

        });
        $("textarea").on('input', function (evt) {
            var input = $(this);
            var start = input[0].selectionStart;
            $(this).val(function (_, val) {
                var returnStr = "";
                if (val != "") {
                    var arr = val.split(/\n/g) || [];
                    arr.forEach(function (part, index, theArray) {
                        var firstLetter = part.split("")[0].toUpperCase().trim();
                        var subStr = part.substring(1);
                        theArray[index] = firstLetter + subStr;
                    })
                }
                return arr.join('\n');
            });
            input[0].selectionStart = input[0].selectionEnd = start;
        });
        $("input[data-convert=uppercase] , textarea[data-convert=uppercase]").on('input', function (evt) {
            var input = $(this);
            var start = input[0].selectionStart;
            $(this).val(function (_, val) {
                return val.toUpperCase();
            });
            input[0].selectionStart = input[0].selectionEnd = start;
        });
        $("input[data-convert=lowercase] , textarea[data-convert=lowercase]").on('input', function (evt) {
            var input = $(this);
            var start = input[0].selectionStart;
            $(this).val(function (_, val) {
                return val.toLowerCase();
            });
            input[0].selectionStart = input[0].selectionEnd = start;
        });
        $("input[data-convert=none] , textarea[data-convert=none]").off('input').on('input', function (evt) {
            var input = $(this);
            var start = input[0].selectionStart;
            var maxLength = $(this).data("maxValue");
            $(this).val(function (_, val) {
                if (val != "") {
                    var firstLetter = val.split("")[0].trim();
                    var subStr = val.substring(1);

                    if (maxLength < val.length)
                        return (firstLetter + subStr).substring(0, maxLength);
                    else
                        return firstLetter + subStr;
                }
            });
            input[0].selectionStart = input[0].selectionEnd = start;
        });
        autoExpand();
    }
    var formatCurrencyControl = function (_this, round) {
        $("[data-currency]", _this).each(function () {
            var value = $(this).val();
            if (parseFloat(value)) {
                value = AppCommon.FormatCurrency(value, round);
                $(this).val(value);
            } else {
                value = $(this).html();
                if (parseFloat(value)) {
                    value = AppCommon.FormatCurrency(value, round);
                    $(this).html(value);
                }
            }

        });
    }


    //var customRepeaterRemoteMethod = function () {

    //    if (jQuery.validator != undefined) {
    //        jQuery.validator.methods.remote = function (value, element, param) {
    //            var data = param.data;
    //            var newData = {};
    //            var repeater = $(element).closest("div.repeater")[0];
    //            var container = $(element).closest("div[data-repeater-item]")[0];
    //            var name = $(element).attr('name').match(/\].*/) ? $(element).attr('name').match(/\].*/)[0].replace("].", "") : name;
    //            var similarCntrls = [], similarCntrlElements = [];
    //            $("input[name*=" + name + "],select[name*=" + name + "],textarea[name*=" + name + "]", repeater).each(function () {
    //                if (this.name != element.name) {
    //                    similarCntrls.push($(this).val());
    //                    similarCntrlElements.push($(this)[0]);
    //                }
    //            });

    //            var unique = $(element).data('unique');
    //            var checkmultiple = $(element).data('checkmultiple');
    //            var remoteType = $(element).data('remote-server');
    //            var notnull = $(element).data('notnull');
    //            $.each(data, function (key, value) {
    //                key = key.match(/\].*/) ? key.match(/\].*/)[0].replace("].", "") : key;
    //                var newValue = $("#" + key).val();
    //                if (newValue == undefined)
    //                    newValue = $("input[name*=" + key + "],select[name*=" + key + "],textarea[name*=" + key + "]", container).val();
    //                newData[key] = function () {
    //                    return newValue != "" ? newValue : "0";
    //                }

    //            });


    //            param.data = newData;
    //            if (this.optional(element) && !notnull) {
    //                return "dependency-mismatch";
    //            }

    //            var previous = this.previousValue(element);
    //            if (!this.settings.messages[element.name]) {
    //                this.settings.messages[element.name] = {};
    //            }
    //            previous.originalMessage = this.settings.messages[element.name].remote;
    //            this.settings.messages[element.name].remote = previous.message;

    //            param = typeof param === "string" && { url: param } || param;

    //            //if (previous.old === value) {
    //            //    return previous.valid;
    //            //}

    //            previous.old = value;
    //            var validator = this;
    //            this.startRequest(element);
    //            var data = {};
    //            data[element.name] = value;
    //            var valid = true;
    //            if (checkmultiple && similarCntrlElements.length > 0) {
    //                for (var i = 0; i < similarCntrlElements.length; i++) {
    //                    var similarElement = similarCntrlElements[i];
    //                    var item = $(similarElement).closest("div[data-repeater-item]")[0];
    //                    if (similarElement.name != element.name) {
    //                        for (var key in param.data) {
    //                            key = key.match(/\].*/) ? key.match(/\].*/)[0].replace("].", "") : key;
    //                            var newCheckValue = $("#" + key).val();
    //                            if (newCheckValue == undefined)
    //                                newCheckValue = $("input[name*=" + key + "],select[name*=" + key + "],textarea[name*=" + key + "]", container).val();
    //                            var newCheckableValue = $("#" + key).val();
    //                            if (newCheckableValue == undefined)
    //                                newCheckableValue = $("input[name*=" + key + "],select[name*=" + key + "],textarea[name*=" + key + "]", item).val();
    //                            if (newCheckValue === newCheckableValue) {
    //                                valid = false;
    //                            }
    //                            else {
    //                                valid = true;
    //                                break
    //                            }

    //                        }
    //                        if (!valid) {
    //                            break;
    //                        }
    //                    }
    //                }
    //                return valid;
    //            }
    //            else if (similarCntrls.indexOf($(element).val()) > -1) {
    //                //var errors = {};
    //                //var message = validator.defaultMessage(element, "remote");
    //                //errors[element.name] = previous.message = $.isFunction(message) ? message(value) : message;
    //                //validator.invalid[element.name] = true;
    //                //validator.showErrors(errors);
    //                valid = false;
    //                return valid;
    //                //previous.valid = valid;
    //                // validator.stopRequest(element, valid);
    //            }
    //            else if (unique) {
    //                $.ajax($.extend(true, {
    //                    url: param,
    //                    mode: "abort",
    //                    port: "validate" + element.name,
    //                    dataType: "json",
    //                    async: true,
    //                    data: data,
    //                    success: function (response) {
    //                        //validator.settings.messages[element.name].remote = previous.originalMessage;
    //                        valid = response === true || response === "true";
    //                        //return valid;
    //                        //previous.valid = valid;
    //                        //validator.stopRequest(element, valid);
    //                        return valid;
    //                    }
    //                }, param));
    //                return "pending";
    //            }
    //            else {
    //                //var submitted = validator.formSubmitted;
    //                //validator.prepareElement(element);
    //                //validator.formSubmitted = submitted;
    //                //validator.successList.push(element);
    //                //delete validator.invalid[element.name];
    //                //validator.showErrors();
    //                //return "pending";
    //                return valid;
    //            }
    //            //if (!valid) {
    //            //    var errors = {};
    //            //    var message = validator.defaultMessage(element, "remote");
    //            //    errors[element.name] = previous.message = $.isFunction(message) ? message(value) : message;
    //            //    validator.invalid[element.name] = true;
    //            //    validator.showErrors(errors);
    //            //    valid = false;
    //            //    previous.valid = valid;
    //            //    validator.stopRequest(element, valid);

    //            //}
    //            //else {
    //            //    var submitted = validator.formSubmitted;
    //            //    validator.prepareElement(element);
    //            //    validator.formSubmitted = submitted;
    //            //    validator.successList.push(element);
    //            //    delete validator.invalid[element.name];
    //            //    validator.showErrors();

    //            //}
    //            return "pending";


    //        };

    //    }
    //}
    var customRepeaterRemoteMethod = function () {

        if (jQuery.validator != undefined) {
            jQuery.validator.methods.remote = function (value, element, param) {
                var data = param.data;
                var newData = {};
                var repeater = $(element).closest(".repeater")[0];
                var container = $(element).closest("[data-repeater-item]")[0];
                var name = $(element).attr('name').match(/\].*/) ? $(element).attr('name').match(/\].*/)[0].replace("].", "") : name;
                var similarCntrls = [], similarCntrlElements = [];
                $("input[type=" + element.type + "][name*=" + name + "],select[name*=" + name + "],textarea[name*=" + name + "]", repeater).each(function () {
                    if (this.name != element.name) {
                        similarCntrls.push($(this).val());
                        similarCntrlElements.push($(this)[0]);
                    }
                });

                var unique = $(element).data('unique');
                unique = unique ? JSON.parse(unique.toLowerCase()) : false;
                var checkmultiple = $(element).data('checkmultiple');
                var remoteType = $(element).data('remote-server');
                var notnull = $(element).data('notnull');
                $.each(data, function (key, value) {
                    key = key.match(/\].*/) ? key.match(/\].*/)[0].replace("].", "") : key;
                    var newValue = $("#" + key).val();
                    if (newValue == undefined || container)
                        newValue = $("input[name*=" + key + "],select[name*=" + key + "],textarea[name*=" + key + "]", container).val();
                    newData[key] = function () {
                        return newValue != "" ? newValue : "0";
                    }
                });


                param.data = newData;
                if (this.optional(element) && !notnull) {
                    return "dependency-mismatch";
                }

                var previous = this.previousValue(element);
                if (!this.settings.messages[element.name]) {
                    this.settings.messages[element.name] = {};
                }
                previous.originalMessage = this.settings.messages[element.name].remote;
                this.settings.messages[element.name].remote = previous.message;

                param = typeof param === "string" && { url: param } || param;

                if (previous.old === value && unique && similarCntrlElements.length == 0) {
                    return previous.valid;
                }

                previous.old = value;
                var validator = this;
                this.startRequest(element);
                var data = {};
                data[element.name] = value;
                var valid = true;
                if (checkmultiple && similarCntrlElements.length > 0) {
                    for (var i = 0; i < similarCntrlElements.length; i++) {
                        var similarElement = similarCntrlElements[i];
                        var item = $(similarElement).closest("div[data-repeater-item]")[0];
                        if (similarElement.name != element.name) {
                            for (var key in param.data) {
                                key = key.match(/\].*/) ? key.match(/\].*/)[0].replace("].", "") : key;
                                var newCheckValue = $("#" + key).val();
                                if (newCheckValue == undefined)
                                    newCheckValue = $("input[name*=" + key + "],select[name*=" + key + "],textarea[name*=" + key + "]", container).val();
                                var newCheckableValue = $("#" + key).val();
                                if (newCheckableValue == undefined)
                                    newCheckableValue = $("input[name*=" + key + "],select[name*=" + key + "],textarea[name*=" + key + "]", item).val();
                                if (newCheckValue === newCheckableValue) {
                                    valid = false;
                                }
                                else {
                                    valid = true;
                                    break
                                }

                            }
                            if (!valid) {
                                break;
                            }
                        }
                    }
                    return valid;
                }
                else if (similarCntrls.indexOf($(element).val()) > -1) {
                    valid = false;
                    return valid;
                }
                else if (unique) {
                    $.ajax($.extend(true, {
                        url: param,
                        mode: "abort",
                        port: "validate" + element.name,
                        dataType: "json",
                        async: true,
                        data: data,
                        success: function (response) {
                            validator.settings.messages[element.name].remote = previous.originalMessage;
                            var valid = response === true || response === "true";

                            if (valid) {
                                var submitted = validator.formSubmitted;
                                validator.prepareElement(element);
                                validator.formSubmitted = submitted;
                                validator.successList.push(element);
                                delete validator.invalid[element.name];
                                validator.showErrors();
                            } else {
                                var errors = {};
                                var message = response || validator.defaultMessage(element, "remote");
                                errors[element.name] = previous.message = $.isFunction(message) ? message(value) : message;
                                validator.invalid[element.name] = true;
                                validator.showErrors(errors);
                            }
                            previous.valid = valid;
                            validator.stopRequest(element, valid);
                        }
                    }, param));
                    return "pending";
                }
                else {
                    //var submitted = validator.formSubmitted;
                    //validator.prepareElement(element);
                    //validator.formSubmitted = submitted;
                    //validator.successList.push(element);
                    //delete validator.invalid[element.name];
                    //validator.showErrors();
                    //return "pending";
                    return valid;
                }
                //if (!valid) {
                //    var errors = {};
                //    var message = validator.defaultMessage(element, "remote");
                //    errors[element.name] = previous.message = $.isFunction(message) ? message(value) : message;
                //    validator.invalid[element.name] = true;
                //    validator.showErrors(errors);
                //    valid = false;
                //    previous.valid = valid;
                //    validator.stopRequest(element, valid);

                //}
                //else {
                //    var submitted = validator.formSubmitted;
                //    validator.prepareElement(element);
                //    validator.formSubmitted = submitted;
                //    validator.successList.push(element);
                //    delete validator.invalid[element.name];
                //    validator.showErrors();

                //}
                return "pending";

            };
        }
    }

    var customRemoteMethod = function () {
        if (jQuery.validator != undefined) {
            jQuery.validator.methods.remote = function (value, element, param) {
                if (this.optional(element)) {
                    return "dependency-mismatch";
                }

                var previous = this.previousValue(element);
                if (!this.settings.messages[element.name]) {
                    this.settings.messages[element.name] = {};
                }
                previous.originalMessage = this.settings.messages[element.name].remote;
                this.settings.messages[element.name].remote = previous.message;

                param = typeof param === "string" && { url: param } || param;

                if (previous.old === value) {
                    return previous.valid;
                }

                previous.old = value;
                var validator = this;
                this.startRequest(element);
                var data = {};
                data[element.name] = value;
                $.ajax($.extend(true, {
                    url: param,
                    mode: "abort",
                    port: "validate" + element.name,
                    dataType: "json",
                    data: data,
                    success: function (response) {
                        validator.settings.messages[element.name].remote = previous.originalMessage;
                        var valid = response === true || response === "true";
                        if (valid) {
                            var submitted = validator.formSubmitted;
                            validator.prepareElement(element);
                            validator.formSubmitted = submitted;
                            validator.successList.push(element);
                            delete validator.invalid[element.name];
                            validator.showErrors();
                        } else {
                            var errors = {};
                            var message = response || validator.defaultMessage(element, "remote");
                            errors[element.name] = previous.message = $.isFunction(message) ? message(value) : message;
                            validator.invalid[element.name] = true;
                            validator.showErrors(errors);
                        }
                        previous.valid = valid;
                        validator.stopRequest(element, valid);
                    }
                }, param));
                return "pending";
            }
        }
    }


    //var jsonDateToNormalDate = function (value) {
    //    var pattern = /Date\(([^)]+)\)/;
    //    var results = pattern.exec(value);
    //    if (results != null) {
    //        var dt = new Date(parseFloat(results[1]));
    //        return ("0" + (dt.getMonth() + 1)).slice(-2) + "/" + ("0" + dt.getDate()).slice(-2) + "/" + dt.getFullYear();
    //    }
    //    return value;
    //}

    var jsonDateToNormalDate = function (value) {
        var pattern = /Date\(([^)]+)\)/;
        var results = pattern.exec(value);
        if (results != null) {
            var dt = new Date(parseFloat(results[1]));
            var month = (parseInt(dt.getMonth()) + 1);
            var day = (parseInt(dt.getDate()));

            return (day < 10 ? "0" + day : day) + "/" + (month < 10 ? "0" + month : month) + "/" + dt.getFullYear();
        }
        return value;
    }

    var jsonDateToServerDate = function (value) {
        var pattern = /Date\(([^)]+)\)/;
        var results = pattern.exec(value);
        if (results != null) {
            var dt = new Date(parseFloat(results[1]));
            return ("0" + dt.getDate()).slice(-2) + "/" + ("0" + (dt.getMonth() + 1)).slice(-2) + "/" + dt.getFullYear();
        }
        return value;
    }

    var getAccountBalanceById = function (label, Id) {
        $label = $(label);
        $label.html(""); // clear before appending new list 
        $label.removeClass("full-rndbracket")
        if (Id != "") {
            $.ajax({
                url: Resources.ServerPath + "BankAccount/GetAccountBalanceByAccount/" + Id,
                type: "GET",
                dataType: "JSON",
                data: { id: Id },
                success: function (result) {
                    $label.html(result.BankAccountBalance);
                    if (result.BankAccountBalance < 0) {
                        $label.removeClass("text-green").addClass("text-red");
                    }
                    else {
                        $label.removeClass("text-red").addClass("text-green");
                    }
                    $label.addClass("full-rndbracket")
                }
            });
        }
    }

    function objectifyForm(formArray) {//serialize data function

        var returnArray = {};
        for (var i = 1; i < formArray.length; i++) {
            var name = formArray[i]['name'];
            if ($("input[name='" + name + "']")[0] && $($("input[name='" + name + "']")[0]).is(':checkbox')) {

                returnArray[formArray[i]['name']] = $($("input[name='" + name + "']")[0]).prop('checked');
            }
            else {
                returnArray[formArray[i]['name']] = formArray[i]['value'];
            }

        }
        return returnArray;
    }
    var digitalClock = function (IsTime) {
        var today = new Date();
        //changed by khaleefa forQuick Attendance on 08 Apr 2019 start
        var date = !IsTime ? moment(today, ["DD/MM/YYYY"]).format("DD/MM/YYYY") : "";

        //changed by khaleefa forQuick Attendance on 08 Apr 2019 End

        var h = today.getHours();
        var m = today.getMinutes();
        var s = today.getSeconds();
        m = checkTime(m);
        s = checkTime(s);
        var ampm = h >= 12 ? 'PM' : 'AM';
        h = h % 12;
        h = h ? h : 12; // the hour '0' should be '12'
        h = h.toString().length == 2 ? h : '0' + h;
        m = m < 10 ? m : m;
        $("[data-digital-clock]").html(h + ":" + m + ":" + s + " " + ampm);
        //changed by khaleefa forQuick Attendance on 08 Apr 2019
        $("[data-digital-clock-date]").html(date + " " + h + ":" + m + ":" + s + " " + ampm);
        //changed by khaleefa forQuick Attendance on 08 Apr 2019 End

        var t = setTimeout(digitalClock, 500);
    }


    function setPhoneInputAddOn(_this) {
        var parentDiv = $(_this).closest("div")[0];
        var width = $(_this).html().length * 5;
        $(parentDiv).find("input").css('text-indent', (width).toString() + 'px');
    }
    var getDefaultById = function (uid) {
        userStorage = JSON.parse(localStorage.getItem('userDefault_' + uid));
        if (userStorage === null)
            userStorage = {};
        return userStorage;
    }

    var setDefaultById = function (uid, key, value) {
        userStorage = JSON.parse(localStorage.getItem('userDefault_' + uid));
        if (userStorage === null)
            userStorage = {};

        userStorage[key] = value;
        localStorage.setItem('userDefault_' + uid, JSON.stringify(userStorage));
    }

    var getUserData = function () {
        var userData = [];
        $.ajaxSetup({ async: false });
        $.get(Resources.GetUserDataURL, function (response) { userData = response });
        return userData;
    }
    var setDefaultToControls = function () {
        var userData = AppCommon.GetUserData();
        if (userData) {
            var Default = AppCommon.GetDefaultById(userData.UserKey);
            $.each(Default, function (key) {
                var existValue = $("[name=" + key + "]").val();
                if (existValue == "")
                    $("[name=" + key + "]").val(this.valueOf()).trigger('change');
            })
        }
    }
    var defaultBranchPopup = function () {
        var UserData = AppCommon.GetUserData();
        if (UserData) {
            var uid = UserData.UserKey;
            var userDefault = AppCommon.GetDefaultById(uid);
            var branch = userDefault != null ? userDefault["BranchKey"] : "";
            $.get(Resources.GetBranchesURL, function (response) {
                var span = $("<span/>").addClass("radio-largebox");
                $.each(response, function (i, Branch) {
                    $(span).append(
                        $('<input type="radio" id="branch' + i + '"  name="branch"></input>').val(Branch.RowKey).attr("checked", Branch.RowKey == branch ? true : false)).append(
                            $('<label for="branch' + i + '"></input>').html(Branch.Text));
                });
                $.confirm({
                    closeIcon: true,
                    title: Resources.SetDefaultBranch,
                    content: $(span)[0].outerHTML,
                    buttons: {
                        Default: {
                            text: Resources.SetAsDefault,
                            btnClass: 'btn-primary',
                            action: function () {
                                var Id = $('[id*=branch]:checked').val();
                                AppCommon.SetDefaultById(uid, "BranchKey", Id);
                                window.location.reload();
                            }
                        }
                        ,
                        Reset: {
                            text: Resources.Reset,
                            btnClass: 'btn-warning',
                            action: function () {
                                AppCommon.SetDefaultById(uid, "BranchKey", "");
                                window.location.reload();
                            }
                        }
                        ,
                        Cancel: {
                            text: Resources.Cancel,
                            btnClass: 'btn-danger',
                            action: function () {

                            }
                        }
                    }

                });
            });
        }
    }
    var editPopupWithRebind = function (_this, rebindFun) {
        $.ajaxSetup({ cache: false });
        $(_this).popupform({
            load: function () {
                AppCommon.FormatInputCase();
            },
            rebind: function () {
                rebindFun;
            }
        });

    }

    var editGridPopup = function (_this, loadFun) {
        $.ajaxSetup({ cache: false });
        $(_this).popupform({
            load: function () {
                if (loadFun) {
                    setTimeout(function () {
                        loadFun.call()
                    }, 500)
                }
                else {
                    setTimeout(function () {
                        AppCommon.FormatInputCase();
                    }, 500)
                }

            },
            rebind: function () {
                $("#grid").jqGrid("setGridParam", { datatype: 'json' }).trigger("reloadGrid");
            }
        });

    }
    var drodownPopupWindow = function (_this, action, rebindFun) {
        $.ajaxSetup({ cache: false });
        $(_this).popupform({
            formAction: action,
            load: function () {
                AppCommon.FormatInputCase();
            },
            rebind: function () {
                rebindFun;
            }
        });
    }
    var paymentPopupWindow = function (_this, action, header) {
        $.ajaxSetup({ cache: false });
        $(_this).popupform({
            headerText: header,
            formAction: action,
            submit: function () {

            }
        });
    }
    var setInputAddOn = function (_this) {
        var gap = 3;
        var gapattr = $(_this).data("gap");
        gap = gapattr && parseInt(gapattr) ? gapattr : gap;
        var html_org = $(_this).html().trim();
        var html_calc = '<span style="display:block">' + html_org.replace(/\s/g, '|'); + '</span>';
        $(_this).html(html_calc);
        var width = $(_this).find('span:first').width();
        width = width + gap;
        $(_this).html(html_org);

        var parentDiv = $(_this).closest("div")[0];
        //var width = $(_this).html().length * 5;
        if ($(_this).hasClass('input-group-addon-end'))
            $(parentDiv).find("input").css('padding-right', (width).toString() + 'px');
        else
            $(parentDiv).find("input").css('padding-left', (width).toString() + 'px');

    }
    var generateRandomCode = function () {
        var text = "";
        var possible = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        for (var i = 0; i < 5; i++)
            text += possible.charAt(Math.floor(Math.random() * possible.length));

        return text;
    }

    var amounToWords = function (n) {

        /*function for amount convert into english words */

        var iWords = [' ZERO', ' ONE', ' TWO', ' THREE', ' FOUR', ' FIVE', ' SIX', ' SEVEN', ' EIGHT', ' NINE'];
        var ePlace = [' TEN', ' ELEVEN', ' TWELVE', ' THIRTEEN', ' FOURTEEN', ' FIFTEEN', ' SIXTEEN', ' SEVENTEEN', ' EIGHTEEN', ' NINETEEN'];
        var tensPlace = ['', ' TEN', ' TWENTY', ' THIRTY', ' FORTY', ' FIFTY', ' SIXTY', ' SEVENTY', ' EIGHTY', ' NINETY'];
        var inWords = [];

        var numReversed, inWords, actnumber, i, j;

        function tensComplication() {
            if (actnumber[i] == 0) {
                inWords[j] = '';
            } else if (actnumber[i] == 1) {
                inWords[j] = ePlace[actnumber[i - 1]];
            } else {
                inWords[j] = tensPlace[actnumber[i]];
            }
        }

        var numericValue = n;

        numericValue = parseFloat(numericValue);
        var amount = numericValue.toString().split('.');
        var taka = amount[0];
        var paisa = amount[1];
        return convert(taka) + " RUPEES" + (paisa ? (" AND" + convert(paisa) + " PAISA") : "") + " ONLY";
        function convert(numericValue) {
            inWords = []
            if (numericValue == "00" || numericValue == "0") {
                return ' ZERO';
            }
            var obStr = numericValue.toString();
            numReversed = obStr.split('');
            actnumber = numReversed.reverse();

            if (Number(numericValue) == 0) {
                return 'TOTAL ZERO';
            }

            var iWordsLength = numReversed.length;
            var finalWord = '';
            j = 0;
            for (i = 0; i < iWordsLength; i++) {
                switch (i) {
                    case 0:
                        if (actnumber[i] == '0' || actnumber[i + 1] == '1') {
                            inWords[j] = '';
                        } else {
                            inWords[j] = iWords[actnumber[i]];
                        }
                        inWords[j] = inWords[j] + '';
                        break;
                    case 1:
                        tensComplication();
                        break;
                    case 2:
                        if (actnumber[i] == '0') {
                            inWords[j] = '';
                        } else if (actnumber[i - 1] !== '0' && actnumber[i - 2] !== '0') {
                            inWords[j] = iWords[actnumber[i]] + ' HUNDRED';
                        } else {
                            inWords[j] = iWords[actnumber[i]] + ' HUNDRED';
                        }
                        break;
                    case 3:
                        if (actnumber[i] == '0' || actnumber[i + 1] == '1') {
                            inWords[j] = '';
                        } else {
                            inWords[j] = iWords[actnumber[i]];
                        }
                        if (actnumber[i + 1] !== '0' || actnumber[i] > '0') {
                            inWords[j] = inWords[j] + ' THOUSAND';
                        }
                        break;
                    case 4:
                        tensComplication();
                        break;
                    case 5:
                        if (actnumber[i] == '0' || actnumber[i + 1] == '1') {
                            inWords[j] = '';
                        } else {
                            inWords[j] = iWords[actnumber[i]];
                        }
                        if (actnumber[i + 1] !== '0' || actnumber[i] > '0') {
                            inWords[j] = inWords[j] + ' LAKH';
                        }
                        break;
                    case 6:
                        tensComplication();
                        break;
                    case 7:
                        if (actnumber[i] == '0' || actnumber[i + 1] == '1') {
                            inWords[j] = '';
                        } else {
                            inWords[j] = iWords[actnumber[i]];
                        }
                        inWords[j] = inWords[j] + ' CRORE';
                        break;
                    case 8:
                        tensComplication();
                        break;
                    default:
                        break;
                }
                j++;
            }


            inWords.reverse();
            for (i = 0; i < inWords.length; i++) {
                finalWord += inWords[i];
            }
            return finalWord.toUpperCase();
        }



    }

    var bindDropDownbyId = function (obj, url, dropdDownControl, labelName, ListName, selected, PrefText, success) {
        url = url + "?" + $.param(obj);

        var values = $(dropdDownControl).toArray().map(function (item) {
            return { key: $(item).prop("id"), value: $(item).val() }
        });
        $.ajax({
            type: "GET",
            url: url,
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            beforeSend: function () {
                if (!$(dropdDownControl).hasClass("multiselect")) {
                    $(dropdDownControl).empty();
                    $(dropdDownControl).append($("<option loading></option>").val("").html("<span class='spinner-border spinner-border-sm' role='status' aria-hidden='true'></span>  Loading...</span>"));
                    $(dropdDownControl).selectpicker('refresh');
                }
            },
            success: function (response) {
                response = ListName ? response[ListName] : response;
                if (labelName)
                    $(dropdDownControl).append($("<option></option>").val("").html((PrefText ? PrefText : Resources.Select) + Resources.BlankSpace + labelName));
                $.each(response, function () {
                    $(dropdDownControl).append($("<option></option>").val(this['RowKey']).html(this['Text']));
                });

                $(values).each(function () {
                    var dropdown = $("select[id='" + this.key + "']");
                    var dataset = dropdown[0].dataset;
                    if (response.length == 1 && (dataset.valRequired || dataset.valRequiredif)) {
                        $(dropdown).val(response[0].RowKey);
                    } else {
                        dropdown.val(this.value);
                    }
                })
                if ($(dropdDownControl).hasClass("multiselect")) {
                    $(dropdDownControl).find("option:not([loading])").eq(0).remove();
                }
                if (success)
                    success.call();

            },
            complete: function () {
                $(dropdDownControl).find("option[loading]").remove();
                $(dropdDownControl).selectpicker('refresh');
                $(dropdDownControl).trigger("change");
            }
        })
    }

    var bindControlsbyId = function (obj, url, container, success) {
        url = url + "?" + $.param(obj);

        $.ajax({
            type: "GET",
            url: url,
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                for (var key in response) {
                    if (response[key]) {
                        if ($("[id*='" + key + "']", container).is(':checkbox')) {
                            var value = response[key] ? JSON.parse(response[key].toString().toLowerCase()) : false;
                            $("[id*='" + key + "'][type=checkbox]", container).prop("checked", value);
                        } else if ($("[id*='" + key + "']", container).is(':radio')) {
                            $("[id*='" + key + "'][type=radio][value=" + response[key] + "]", container).prop("checked", true);
                        } else {
                            $("[id*='" + key + "']", container).val(response[key]);
                        }
                    }
                }
                success.call();
            },
            complete: function () {

            }
        })
    }


    var bindDropDownbyObj = function (obj, url, dropdDownControl, labelName, type) {
        var response = AjaxHelper.ajax((type ? type : "GET"), url, obj)
        $(dropdDownControl).empty()
        $.each(response, function () {
            $(dropdDownControl).append($("<option></option>").val(this['RowKey']).html(this['Text']));

        });
        $(dropdDownControl).selectpicker('refresh');
    }

    var getAge = function (birthDate) {
        var today = new Date();
        var age = today.getFullYear() - birthDate.getFullYear();
        var m = today.getMonth() - birthDate.getMonth();
        if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
            age--;
        }
        return age;
    }

    var yearNumberToText = function (i) {
        i = i && i != "" ? parseInt(i) : 0;
        var j = i % 10,
            k = i % 100;
        if (j == 1 && k != 11) {
            return i + "st Year";
        }
        if (j == 2 && k != 12) {
            return i + "nd Year";
        }
        if (j == 3 && k != 13) {
            return i + "rd Year";
        }
        return i + "th Year";
    }
    var blobToFile = function (theBlob, fileName, fileType) {
        //A Blob() is almost a File() - it's just missing the two properties below which we will add
        theBlob.lastModifiedDate = new Date();
        theBlob = new File([theBlob], fileName, { type: fileType })
        return theBlob;
    }
    var dataURItoBlob = function (dataURI) {
        // convert base64 to raw binary data held in a string
        // doesn't handle URLEncoded DataURIs - see SO answer #6850276 for code that does this
        var byteString = atob(dataURI.split(',')[1]);

        // separate out the mime component
        var mimeString = dataURI.split(',')[0].split(':')[1].split(';')[0];

        // write the bytes of the string to an ArrayBuffer
        var ab = new ArrayBuffer(byteString.length);
        var ia = new Uint8Array(ab);
        for (var i = 0; i < byteString.length; i++) {
            ia[i] = byteString.charCodeAt(i);
        }

        //Old Code
        //write the ArrayBuffer to a blob, and you're done
        //var bb = new BlobBuilder();
        //bb.append(ab);
        //return bb.getBlob(mimeString);

        //New Code
        return new Blob([ab], { type: mimeString });


    }

    var encodeQueryString = function (queryString) {
        $.ajaxSetup({ async: false });
        $.post(Resources.EncryptQueryStringURL, { query: queryString }, function (response) {
            queryString = response;
        });
        return queryString;
    }


    var autoHideDropdown = function () {
        $("select.autohide-select").each(function () {
            var name = $(this).attr("name");
            if (Resources[name] && Resources[name] != "") {
                var id = $(this).attr("id");
                var parent = $(this).parent()
                var hidden = $('<input>').attr('type', 'hidden').attr('id', id).attr('name', name).val(Resources[name]).appendTo($(parent));
                $(this).closest('*[class^="col"]').hide();
                //$(parent).find("span").remove();
                $(this).remove();
            }
            else if (this.childElementCount == 2) {
                if ($(this).val() == "") {
                    $(this).val(this.options[this.options.length - 1].value)
                    $(this).trigger("change");
                }
                $(this).closest('*[class^="col"]').hide();
            }
        });

        $("select.autoselect-select").each(function () {
            if (this.childElementCount == 2) {
                if ($(this).val() == "") {
                    $(this).val(this.options[this.options.length - 1].value).trigger("change");
                }
                //$(this).closest('*[class^="col"]').hide();
            }
        });
    }
    var jsonToExcel = function (data, Columns) {

        $(document).ready(function () {
            if (Columns == null) {
                $("body").excelexportjs({

                    datatype: 'json'
                    , dataset: data
                    , columns: getColumns(data)
                });
            }
            else {
                $("body").excelexportjs({

                    datatype: 'json'
                    , dataset: data
                    , columns: getColumnsArray(Columns)
                });
            }

        });
    }
    var jsonToPrint = function (data, Columns) {

        $(document).ready(function () {
            if (Columns == null) {
                $("body").excelexportjs({

                    datatype: 'printtable'
                    , dataset: data
                    , columns: getColumns(data)
                });
            }
            else {
                $("body").excelexportjs({

                    datatype: 'printtable'
                    , dataset: data
                    , columns: getColumnsArray(Columns)
                });
            }

        });

    }

    //added on 22 Jan 2019
    var parseMMMYYYYDate = function (input) {
        var map = {
            jan: 1, feb: 2, mar: 3, apr: 4, may: 5, jun: 6,
            jul: 7, aug: 8, sep: 9, oct: 10, nov: 11, dec: 12
        };
        input = input.split(" ");
        return new Date(input[1], (map[input[0].toLowerCase()] || input[0]) - 1, 01);
    }
    //added on 06 Feb 2019 for Employee Attendance
    var getDayNameFromDate = function (date, dayLen) {
        var days = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
        if (dayLen) {
            return days[date.getDay()].substring(0, dayLen);
        }
        return days[date.getDay()];
    }
    var javascriptDateToServerDate = function (date) {
        var dd = date.getDate();
        var mm = date.getMonth() + 1; //January is 0!
        var yyyy = date.getFullYear();

        if (dd < 10) {
            dd = '0' + dd
        }

        if (mm < 10) {
            mm = '0' + mm
        }

        return dd + '/' + mm + '/' + yyyy;
    }

    var exportTableToExcel = function (obj) {

        if ($(obj.ContainerId)[0]) {
            //this will remove the blank-spaces from the title and replace it with an underscore
            obj.FileName = obj.FileName ? obj.FileName.replace(/ /g, '') : "";
            var uri = $("").excelexportjs({
                containerid: obj.ContainerId
                , datatype: 'table'
                , returnUri: true
                , worksheetName: obj.FileName
                , headerbg: "yellow"
                , title: obj.Title
                , subtitle: obj.SubTitle
            });
            var link = document.createElement("a");
            link.href = uri;

            //set the visibility hidden so it will not effect on your web-layout
            link.style = "visibility:hidden";
            link.download = obj.FileName + ".xls";

            //this part will append the anchor tag and remove it after automatic click
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        }

    }
    var exportMultipleTablesToExcel = function (obj) {
        var tables = $(obj.ContainerId).find("table");
        var uri = 'data:application/vnd.ms-excel;base64,'
            , tmplWorkbookXML = '<?xml version="1.0"?><?mso-application progid="Excel.Sheet"?><Workbook xmlns="urn:schemas-microsoft-com:office:spreadsheet" xmlns:ss="urn:schemas-microsoft-com:office:spreadsheet">'
                + '<DocumentProperties xmlns="urn:schemas-microsoft-com:office:office"><Author>Axel Richter</Author><Created>{created}</Created></DocumentProperties>'
                + '<Styles>'
                + '<Style ss:ID="Currency"><NumberFormat ss:Format="Currency"></NumberFormat></Style>'
                + '<Style ss:ID="Date"><NumberFormat ss:Format="dd-mmm-yyyy"></NumberFormat></Style>'
                + '<Style ss:ID="Number"><NumberFormat ss:Format="#,##0.00"></NumberFormat></Style>'
                + '</Styles>'
                + '{worksheets}</Workbook>'
            , tmplWorksheetXML = '<Worksheet ss:Name="{nameWS}"><Table>{rows}</Table></Worksheet>'
            , tmplCellXML = '<Cell{attributeStyleID}{attributeFormula}><Data ss:Type="{nameType}">{data}</Data></Cell>'
            , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
            , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }
        var ctx = "";
        var workbookXML = "";
        var worksheetsXML = "";
        var rowsXML = "";

        for (var i = 0; i < tables.length; i++) {
            if (!tables[i].nodeType) tables[i] = document.getElementById(tables[i]);
            for (var j = 0; j < tables[i].rows.length; j++) {
                rowsXML += '<Row>'
                for (var k = 0; k < tables[i].rows[j].cells.length; k++) {
                    var dataType = tables[i].rows[j].cells[k].getAttribute("data-type");
                    var dataStyle = tables[i].rows[j].cells[k].getAttribute("data-style");
                    var dataValue = tables[i].rows[j].cells[k].getAttribute("data-value");
                    dataValue = (dataValue) ? dataValue : tables[i].rows[j].cells[k].innerText.trim();
                    var dataFormula = tables[i].rows[j].cells[k].getAttribute("data-formula");
                    dataFormula = (dataFormula) ? dataFormula : null;
                    ctx = {
                        attributeStyleID: (dataStyle) ? ' ss:StyleID="' + dataStyle + '"' : ''
                        , nameType: (dataType == 'Number' || dataType == 'DateTime' || dataType == 'Boolean' || dataType == 'Error') ? dataType : 'String'
                        , data: (dataFormula) ? '' : dataValue
                        , attributeFormula: (dataFormula) ? ' ss:Formula="' + dataFormula + '"' : ''
                    };
                    rowsXML += format(tmplCellXML, ctx);
                }
                rowsXML += '</Row>'
            }
            ctx = { rows: rowsXML, nameWS: obj.WorkSheets[i] || 'Sheet' + i };
            worksheetsXML += format(tmplWorksheetXML, ctx);
            rowsXML = "";
        }

        ctx = { created: (new Date()).getTime(), worksheets: worksheetsXML };
        workbookXML = format(tmplWorkbookXML, ctx);




        var link = document.createElement("a");
        uri = dataURIToBlob(uri + base64(workbookXML))
        var url = URL.createObjectURL(uri);
        link.href = url;

        //set the visibility hidden so it will not effect on your web-layout
        link.style = "visibility:hidden";
        link.download = obj.FileName + ".xls";

        //this part will append the anchor tag and remove it after automatic click
        document.body.appendChild(link);
        //link.click();

        link.onclick = function () {
            requestAnimationFrame(function () {
                URL.revokeObjectURL(url);
            })
        };
        link.click();
        document.body.removeChild(link);


    }
    var exportJSONToExcel = function (obj) {
        if (obj.ColumnNames.length > 0 && obj.JSONData.length > 0) {
            //this will remove the blank-spaces from the title and replace it with an underscore
            obj.FileName = obj.FileName ? obj.FileName.replace(/ /g, '') : "";
            var uri = $("").excelexportjs({
                datatype: 'json'
                , returnUri: true
                , dataset: obj.JSONData
                , columns: obj.ColumnNames
                , worksheetName: obj.FileName
                , headerbg: "yellow"
                , reporttitle: obj.Title
                , subtitle: obj.SubTitle
            });
            var link = document.createElement("a");
            link.href = uri;

            //set the visibility hidden so it will not effect on your web-layout
            link.style = "visibility:hidden";
            link.download = obj.FileName + ".xls";

            //this part will append the anchor tag and remove it after automatic click
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        }

    }


    var exportPrintJqGrid = function (obj, type) {
        var $grid = $(obj.ContainerId);
        //obj.JSONData = $.extend([], true, $grid.jqGrid('getRowData'));
        obj.JSONData = $.extend([], true, $grid.jqGrid('getGridParam', 'data'));
        var columnModel = $.extend([], true, $grid.jqGrid('getGridParam', 'colModel'));
        var columnNames = $.extend([], true, $grid.jqGrid('getGridParam', 'colNames'));
        var remove = 0;
        var removeCols = ["subgrid", "edit"]
        for (var i = columnModel.length - 1; i >= 0; i--) {
            if ((columnModel[i].hidden || removeCols.indexOf(columnModel[i].name) > -1)) {
                columnModel.splice(i, 1);
            }
            else {
                columnModel[i]["headertext"] = columnNames[i];
            }
        }
        //columnModel.splice(columnModel.length - 1, 1);
        //var str = JSON.stringify(columnModel);
        //str = str.replace(/\"name\":/g, "\"datafield\":");
        obj.ColumnNames = columnModel;
        if (type == "P")
            AppCommon.PrintJSON(obj);
        else if (type == "E")
            AppCommon.ExportJSONToExcel(obj);
        else
            AppCommon.ExportJSONToPDF(obj);
    }
    var exportPrintAjax = function (obj, type) {
        var $grid = $(obj.ContainerId);
        $.ajax({
            type: obj.ajaxType,
            url: obj.ajaxUrl,
            dataType: "json",
            async: true,
            data: obj.ajaxData,
            success: function (response) {
                obj.JSONData = response.rows;
                var columnModel = $.extend([], true, $grid.jqGrid('getGridParam', 'colModel'));
                var columnNames = $.extend([], true, $grid.jqGrid('getGridParam', 'colNames'));
                var userDatas = $.extend([], true, $grid.jqGrid('getGridParam', 'userData'));
                var remove = 0;
                var removeCols = ["subgrid", "edit"]
                for (var i = columnModel.length - 1; i >= 0; i--) {
                    if ((columnModel[i].hidden || removeCols.indexOf(columnModel[i].name) > -1)) {
                        columnModel.splice(i, 1);
                    }
                    else {
                        columnModel[i]["headertext"] = columnNames[i];
                    }
                    if (columnModel[i] && userDatas[columnModel[i].name]) {
                        columnModel[i]["footertext"] = userDatas[columnModel[i].name];
                    }
                }
                //columnModel.splice(columnModel.length - 1, 1);
                //var str = JSON.stringify(columnModel);
                //str = str.replace(/\"name\":/g, "\"datafield\":");
                obj.ColumnNames = columnModel;
                if (type == "P")
                    AppCommon.PrintJSON(obj);
                else if (type == "E")
                    AppCommon.ExportJSONToExcel(obj);
                else
                    AppCommon.ExportJSONToPDF(obj);
            }
        });


    }


    var exportHtmlToPDF = function (obj) {
        if ($(obj.HtmlCntrl).html().trim() != "") {
            var cntrl = $(obj.HtmlCntrl).clone();
            var styles = document.styleSheets;
            var res = $.map(styles, function (v, index) {
                return v.href;
            });
            if (obj.SubTitle) {
                $(cntrl).prepend("<h5 style='text-align:center'>" + obj.SubTitle + "<h5>");
            }
            if (obj.Title) {
                $(cntrl).prepend("<h3 style='text-align:center'>" + obj.Title + "<h3>");
            }
            var req = new XMLHttpRequest();
            req.open("POST", Resources.ExportToPDFUrl, true);
            var param = JSON.stringify({ Html: $(cntrl).html(), fileName: obj.FileName, cssList: res });
            req.setRequestHeader('Content-Type', 'application/json')
            req.responseType = "blob";
            req.onload = function (event) {
                var blob = req.response;
                var fileName = req.getResponseHeader("fileName") //if you have the fileName header available
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = obj.FileName + ".pdf";
                link.click();
            };

            req.send(param);
        }
    }

    var exportJSONToPDF = function (obj) {
        if (obj.JSONData.length > 0 && obj.ColumnNames.length > 0) {
            var html = $("").excelexportjs({
                datatype: 'json'
                , returnHtml: true
                , dataset: obj.JSONData
                , columns: obj.ColumnNames
                , worksheetName: obj.Title.replace(/ /g, '')
                , headerbg: "yellow"
                , title: obj.Title
                , subtitle: obj.SubTitle
            });
            var styles = document.styleSheets;
            var res = $.map(styles, function (v, index) {
                return v.href;
            });
            if (obj.SubTitle) {
                $(html).before("<h5 style='text-align:center'>" + obj.SubTitle + "<h5>");
            }
            if (obj.Title) {
                $(html).before("<h3 style='text-align:center'>" + obj.Title + "<h3>");
            }
            var req = new XMLHttpRequest();
            req.open("POST", Resources.ExportToPDFUrl, true);
            var param = JSON.stringify({ Html: html, fileName: obj.FileName, cssList: res });
            req.setRequestHeader('Content-Type', 'application/json')
            req.responseType = "blob";
            req.onload = function (event) {
                var blob = req.response;
                var fileName = req.getResponseHeader("fileName") //if you have the fileName header available
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = obj.FileName + ".pdf";
                link.click();
            };

            req.send(param);
        }
    }

    var printHtml = function (obj) {

        if ($(obj.HtmlCntrl).html().trim() != "") {
            var mode = 'iframe'; //popup
            //var close = mode == "popup";
            var styles = document.styleSheets;
            var res = $.map(styles, function (v, index) {
                return v.href;
            });
            var options = { mode: mode, popClose: close, extraCss: res.join(","), printTitle: obj.Title, printSubTitle: obj.SubTitle, extraHead: obj.ExtraHead };
            $(obj.HtmlCntrl).printArea(options);
        }
    }
    var printJSON = function (obj) {
        if (obj.JSONData.length > 0 && obj.ColumnNames.length > 0) {
            var html = $("").excelexportjs({
                datatype: 'json'
                , returnHtml: true
                , dataset: obj.JSONData
                , columns: obj.ColumnNames
                , worksheetName: obj.Title.replace(/ /g, '')
                , headerbg: "yellow"
                , title: obj.Title
                , subtitle: obj.SubTitle
            });
            var html = html +
                '<style type="text/css">' +
                'table {'
                + 'border-collapse: collapse;'
                + '}' +
                'table, th, td {'
                + 'border: 1px solid black;padding:3px'
                + '}' +
                '</style>';
            $("").printArea({ html: html })
        }
    }
    var enterKeyToTab = function (_this) {
        $('input,select,textarea', $(_this)).on("keypress", function (e) {
            /* ENTER PRESSED*/
            if (e.shiftKey && e.keyCode == 13) {
                /* FOCUS ELEMENT */
                var idx = inputs.index(this);

                inputs[idx - 1].focus(); //  handles submit buttons
                inputs[idx - 1].select();

                return false;
            }
            else if (e.keyCode == 13) {
                /* FOCUS ELEMENT */
                var inputs = $("input:not([readonly]):not([disabled]):not(:hidden),select:not(readonly):not([disabled]):not(hidden)", _this);
                var idx = inputs.index(this);
                inputs[idx + 1].focus(); //  handles submit buttons

                return false;
            }

        });
    }

    var checkUrlExists = function (url) {
        var http = new XMLHttpRequest();
        http.open('HEAD', url, false);
        http.send();
        return http.status != 404;
    }

    var districtAutoComplete = function (inp) {
        $.getJSON(Resources.ServerPath + "Templates/District.json", function (data) {
            // var arr = ["Bagalkot(Karnataka)", "Bellary(Karnataka)", "Belgaum(Karnataka)", "Bangalore Rural(Karnataka)", "Bangalore Urban(Karnataka)", "Bidar(Karnataka)", "Chamarajanagar(Karnataka)", "Chikballapur(Karnataka)", "Chikmagalur(Karnataka)", "Chitradurga(Karnataka)", "Dakshina Kannada(Karnataka)", "Davangere(Karnataka)", "Dharwad(Karnataka)", "Gadag(Karnataka)", "Hassan(Karnataka)", "Haveri(Karnataka)", "Gulbarga(Karnataka)", "Kodagu(Karnataka)", "Kolar(Karnataka)", "Koppal(Karnataka)", "Mandya(Karnataka)", "Mysore(Karnataka)", "Raichur(Karnataka)", "Ramanagara(Karnataka)", "Shimoga(Karnataka)", "Tumkur(Karnataka)", "Udupi(Karnataka)", "Karwar(Karnataka)", "Bijapur(Karnataka)", "Yadgir(Karnataka)", "Alappuzha(Kerala)", "Ernakulam(Kerala)", "Idukki(Kerala)", "Kannur(Kerala)", "Kasaragod(Kerala)", "Kollam(Kerala)", "Kottayam(Kerala)", "Kozhikode(Kerala)", "Malappuram(Kerala)", "Palakkad(Kerala)", "Pathanamthitta(Kerala)", "Thiruvananthapuram(Kerala)", "Thrissur(Kerala)", "Wayanad(Kerala)", "Ariyalur(Tamil Nadu)", "Chennai(Tamil Nadu)", "Coimbatore(Tamil Nadu)", "Cuddalore(Tamil Nadu)", "Dharmapuri(Tamil Nadu)", "Dindigul(Tamil Nadu)", "Erode(Tamil Nadu)", "Kanchipuram(Tamil Nadu)", "Kanyakumari(Tamil Nadu)", "Karur(Tamil Nadu)", "Krishnagiri(Tamil Nadu)", "Madurai(Tamil Nadu)", "Nagapattinam(Tamil Nadu)", "Namakkal(Tamil Nadu)", "Nilgiris(Tamil Nadu)", "Perambalur(Tamil Nadu)", "Pudukkottai(Tamil Nadu)", "Ramanathapuram(Tamil Nadu)", "Salem(Tamil Nadu)", "Sivaganga(Tamil Nadu)", "Thanjavur(Tamil Nadu)", "Theni(Tamil Nadu)", "Thoothukudi (Tamil Nadu)", "Tiruchirappalli(Tamil Nadu)", "Tirunelveli(Tamil Nadu)", "Tiruppur(Tamil Nadu)", "Tiruvallur(Tamil Nadu)", "Tiruvannamalai(Tamil Nadu)", "Tiruvarur(Tamil Nadu)", "Vellore(Tamil Nadu)", "Viluppuram(Tamil Nadu)", "Virudhunagar(Tamil Nadu)"]
            var arr = data["DistrictWithState"];
            /*the autocomplete function takes two arguments,
            the text field element and an array of possible autocompleted values:*/
            var currentFocus;
            /*execute a function when someone writes in the text field:*/
            inp.addEventListener("input", function (e) {
                var a, b, i, val = this.value;
                /*close any already open lists of autocompleted values*/
                closeAllLists();
                if (!val) { return false; }
                currentFocus = -1;
                /*create a DIV element that will contain the items (values):*/

                /*append the DIV element as a child of the autocomplete container:*/
                /*for each item in the array...*/
                var ul = $("<ul id='auc" + this.id + "' class='autocomplete-items dropdown-menu list-group' style='display:block'/>");

                this.parentNode.appendChild(ul[0]);

                for (i = 0; i < arr.length; i++) {
                    /*check if the item starts with the same letters as the text field value:*/
                    if (arr[i].toUpperCase().includes(val.toUpperCase())) {
                        /*create a DIV element for each matching element:*/
                        /*make the matching letters bold:*/
                        var li = $("<li clas='list-item'/>")
                        var a = $("<a href='#' />")
                        // b.innerHTML = "<strong>" + arr[i].substr(0, val.length) + "</strong>";
                        var innerHTML = arr[i].replace(val, "<strong>" + val + "</strong>");
                        /*insert a input field that will hold the current array item's value:*/
                        innerHTML += "<input type='hidden' value='" + arr[i].split("(")[0] + "'>";
                        $(a).html(innerHTML)

                        /*execute a function when someone clicks on the item value (DIV element):*/
                        $(a).on("click", function (e) {
                            /*insert the value for the autocomplete text field:*/
                            inp.value = this.getElementsByTagName("input")[0].value;
                            $(inp).trigger("change");
                            /*close the list of autocompleted values,
                            (or any other open lists of autocompleted values:*/
                            closeAllLists();
                        });
                        $(li).append(a);
                        $(ul).append(li);
                    }

                }
                if ($(ul).find("li").length == 0) {
                    var li = $("<li class='text-center' />")
                    $(li).html("No results found")
                    $(ul).append(li);
                }
            });
            /*execute a function presses a key on the keyboard:*/
            inp.addEventListener("keydown", function (e) {
                var x = document.getElementById("auc" + this.id);
                if (x) x = x.getElementsByTagName("li");
                if (e.keyCode == 40) {
                    /*If the arrow DOWN key is pressed,
                    increase the currentFocus variable:*/
                    currentFocus++;
                    /*and and make the current item more visible:*/
                    addActive(x);
                } else if (e.keyCode == 38) { //up
                    /*If the arrow UP key is pressed,
                    decrease the currentFocus variable:*/
                    currentFocus--;
                    /*and and make the current item more visible:*/
                    addActive(x);
                } else if (e.keyCode == 13) {
                    /*If the ENTER key is pressed, prevent the form from being submitted,*/
                    e.preventDefault();
                    if (currentFocus > -1) {
                        /*and simulate a click on the "active" item:*/
                        if (x) $(x[currentFocus]).find("a").click();
                    }
                }
            });

            function addActive(x) {
                /*a function to classify an item as "active":*/
                if (!x) return false;
                /*start by removing the "active" class on all items:*/
                removeActive(x);
                if (currentFocus >= x.length) currentFocus = 0;
                if (currentFocus < 0) currentFocus = (x.length - 1);
                /*add class "autocomplete-active":*/
                x[currentFocus].classList.add("active");
            }
            function removeActive(x) {
                /*a function to remove the "active" class from all autocomplete items:*/
                for (var i = 0; i < x.length; i++) {
                    x[i].classList.remove("active");
                }
            }
            function closeAllLists(elmnt) {
                /*close all autocomplete lists in the document,
                except the one passed as an argument:*/
                var x = document.getElementsByClassName("autocomplete-items");
                for (var i = 0; i < x.length; i++) {
                    if (elmnt != x[i] && elmnt != inp) {
                        x[i].parentNode.removeChild(x[i]);
                    }
                }
            }
            /*execute a function when someone clicks in the document:*/
            document.addEventListener("click", function (e) {
                closeAllLists(e.target);
            });
        })

    }
    var clearArray = function (_this) {
        Object.keys(_this).forEach(function (k) {
            if ($.isArray(_this[k])) {
                _this[k] = [];
            }
        });
        return _this;
    };
    var setColorByBackgroundIntensity = function (color) {
        var r = 0, g = 0, b = 0, a = 1, yiq = 0;
        if (/rgba/.test(color)) {
            color = color.replace('rgba(', '').replace(')', '').split(/,/);
            r = color[0];
            g = color[1];
            b = color[2];
            a = color[3];
        } else if (/rgb/.test(color)) {
            color = color.replace('rgb(', '').replace(')', '').split(/,/);
            r = color[0];
            g = color[1];
            b = color[2];
        } else if (/#/.test(color)) {
            color = color.replace('#', '');
            if (color.length == 3) {
                var _t = '';
                _t += color[0] + color[0];
                _t += color[1] + color[1];
                _t += color[2] + color[2];
                color = _t;
            }
            r = parseInt(color.substr(0, 2), 16);
            g = parseInt(color.substr(2, 2), 16);
            b = parseInt(color.substr(4, 2), 16);
        }
        yiq = ((r * 299) + (g * 587) + (b * 114)) / 1000;
        return (yiq >= 128) ? 'black' : 'white';
    }
    var roundTo = function (n, digits) {
        var negative = false;
        if (digits === undefined) {
            digits = 0;
        }
        if (n < 0) {
            negative = true;
            n = n * -1;
        }
        var multiplicator = Math.pow(10, digits);
        n = parseFloat((n * multiplicator).toFixed(11));
        n = (Math.round(n) / multiplicator).toFixed(2);
        if (negative) {
            n = (n * -1).toFixed(2);
        }
        n = n * 1;
        return parseFloat(n).toString();
    }
    var formatCurrency = function (n, round) {
        var x = n;
        x = x.toString();
        var sign = parseFloat(x) && parseFloat(x) < 0 ? "-" : "";
        x = parseFloat(x) ? Math.abs(x) : x;
        x = x.toString();
        x = parseFloat(x) && round ? parseFloat(x).toFixed(round) : x;
        var afterPoint = '';
        if (x.indexOf('.') > 0)
            afterPoint = x.substring(x.indexOf('.'), x.length);
        x = Math.floor(x);
        x = x.toString();
        var lastThree = x.substring(x.length - 3);
        var otherNumbers = x.substring(0, x.length - 3);
        if (otherNumbers != '')
            lastThree = ',' + lastThree;
        var res = otherNumbers.replace(/\B(?=(\d{2})+(?!\d))/g, ",") + lastThree + afterPoint;

        return sign + res;

    }
    var xml2Json = function (xml, tab) {
        tab = tab ? tab : "";
        var X = {
            toObj: function (xml) {
                var o = {};
                if (xml.nodeType == 1) {   // element node ..
                    if (xml.attributes.length)   // element with attributes  ..
                        for (var i = 0; i < xml.attributes.length; i++)
                            o["@" + xml.attributes[i].nodeName] = (xml.attributes[i].nodeValue || "").toString();
                    if (xml.firstChild) { // element has child nodes ..
                        var textChild = 0, cdataChild = 0, hasElementChild = false;
                        for (var n = xml.firstChild; n; n = n.nextSibling) {
                            if (n.nodeType == 1) hasElementChild = true;
                            else if (n.nodeType == 3 && n.nodeValue.match(/[^ \f\n\r\t\v]/)) textChild++; // non-whitespace text
                            else if (n.nodeType == 4) cdataChild++; // cdata section node
                        }
                        if (hasElementChild) {
                            if (textChild < 2 && cdataChild < 2) { // structured element with evtl. a single text or/and cdata node ..
                                X.removeWhite(xml);
                                var regex = new RegExp(/\_(.*?)\_/);
                                for (var n = xml.firstChild; n; n = n.nextSibling) {
                                    var nodeName = n.nodeName.replace(/_/g, "");
                                    if (n.nodeType == 3)  // text node
                                        o["#text"] = X.escape(n.nodeValue);
                                    else if (n.nodeType == 4)  // cdata node
                                        o["#cdata"] = X.escape(n.nodeValue);
                                    else if (o[nodeName] || regex.test(n.nodeName)) {  // multiple occurence of element ..

                                        if (o[nodeName] instanceof Array) {
                                            var value = X.toObj(n);
                                            if (value)
                                                o[nodeName][o[nodeName].length] = value;
                                        }
                                        else
                                            o[nodeName] = [o[nodeName], X.toObj(n)].filter(function (el) {
                                                return el != null;
                                            });
                                    }
                                    else  // first occurence of element..
                                    {
                                        var value = X.toObj(n);
                                        o[nodeName] = value;
                                    }
                                }
                            }
                            else { // mixed content
                                if (!xml.attributes.length)
                                    o = X.escape(X.innerXml(xml));
                                else
                                    o["#text"] = X.escape(X.innerXml(xml));
                            }
                        }
                        else if (textChild) { // pure text
                            if (!xml.attributes.length)
                                o = X.escape(X.innerXml(xml));
                            else
                                o["#text"] = X.escape(X.innerXml(xml));
                        }
                        else if (cdataChild) { // cdata
                            if (cdataChild > 1)
                                o = X.escape(X.innerXml(xml));
                            else
                                for (var n = xml.firstChild; n; n = n.nextSibling)
                                    o["#cdata"] = X.escape(n.nodeValue);
                        }
                    }
                    if (!xml.attributes.length && !xml.firstChild) o = null;
                }
                else if (xml.nodeType == 9) { // document.node
                    o = X.toObj(xml.documentElement);
                }
                else
                    alert("unhandled node type: " + xml.nodeType);
                return o;
            },
            toJson: function (o, name, ind) {
                var json = name ? ("\"" + name + "\"") : "";
                if (o instanceof Array) {
                    for (var i = 0, n = o.length; i < n; i++)
                        o[i] = X.toJson(o[i], "", ind + "\t");
                    json += (name ? ":[" : "[") + (o.length > 1 ? ("\n" + ind + "\t" + o.join(",\n" + ind + "\t") + "\n" + ind) : o.join("")) + "]";
                }
                else if (o == null)
                    json += (name && ":") + "null";
                else if (typeof (o) == "object") {
                    var arr = [];
                    for (var m in o)
                        arr[arr.length] = X.toJson(o[m], m, ind + "\t");
                    json += (name ? ":{" : "{") + (arr.length > 1 ? ("\n" + ind + "\t" + arr.join(",\n" + ind + "\t") + "\n" + ind) : arr.join("")) + "}";
                }
                else if (typeof (o) == "string")
                    json += (name && ":") + "\"" + o.toString() + "\"";
                else
                    json += (name && ":") + o.toString();
                return json;
            },
            innerXml: function (node) {
                var s = ""
                if ("innerHTML" in node)
                    s = node.innerHTML;
                else {
                    var asXml = function (n) {
                        var s = "";
                        if (n.nodeType == 1) {
                            s += "<" + n.nodeName;
                            for (var i = 0; i < n.attributes.length; i++)
                                s += " " + n.attributes[i].nodeName + "=\"" + (n.attributes[i].nodeValue || "").toString() + "\"";
                            if (n.firstChild) {
                                s += ">";
                                for (var c = n.firstChild; c; c = c.nextSibling)
                                    s += asXml(c);
                                s += "</" + n.nodeName + ">";
                            }
                            else
                                s += "/>";
                        }
                        else if (n.nodeType == 3)
                            s += n.nodeValue;
                        else if (n.nodeType == 4)
                            s += "<![CDATA[" + n.nodeValue + "]]>";
                        return s;
                    };
                    for (var c = node.firstChild; c; c = c.nextSibling)
                        s += asXml(c);
                }
                return s;
            },
            escape: function (txt) {
                return txt.replace(/[\\]/g, "\\\\")
                    .replace(/[\"]/g, '\\"')
                    .replace(/[\n]/g, '\\n')
                    .replace(/[\r]/g, '\\r');
            },
            removeWhite: function (e) {
                e.normalize();
                for (var n = e.firstChild; n;) {
                    if (n.nodeType == 3) {  // text node
                        if (!n.nodeValue.match(/[^ \f\n\r\t\v]/)) { // pure whitespace text node
                            var nxt = n.nextSibling;
                            e.removeChild(n);
                            n = nxt;
                        }
                        else
                            n = n.nextSibling;
                    }
                    else if (n.nodeType == 1) {  // element node
                        X.removeWhite(n);
                        n = n.nextSibling;
                    }
                    else                      // any other node
                        n = n.nextSibling;
                }
                return e;
            }
        };
        if (xml.nodeType == 9) // document node
            xml = xml.documentElement;
        var json = X.toJson(X.toObj(X.removeWhite(xml)), xml.nodeName, "\t");
        return JSON.parse("{\n" + tab + (tab ? json.replace(/\t/g, tab) : json.replace(/\t|\n/g, "")) + "\n}");
    }
    //var calculateItemAmount = function (obj) {
    //    obj.TaxRateKey = $("#TaxRateTypeKey:checked").val();
    //    obj.IsExclusive = Resources.ETRKey != obj.TaxRateKey ? false : true;
    //    var Quantity = obj.RateType == Resources.NumbersRateType ? obj.Quantity : obj.SoldUnit;
    //    Quantity = parseFloat(Quantity) ? parseFloat(Quantity) : 0;
    //    var Rate = obj.IsExclusive ? obj.Rate : obj.InclusiveRate;
    //    var TotalAmount = Quantity * Rate;
    //    TotalAmount = AppCommon.RoundTo(TotalAmount, GlobalResources.RoundToDecimalPoint);
    //    TotalAmount = parseFloat(TotalAmount) ? parseFloat(TotalAmount) : 0;
    //    var IsIgst = $("#IsIGST").val();
    //    obj.IsIgst = IsIgst ? JSON.parse(IsIgst.toLowerCase()) : false;

    //    var IsCess = !obj.IsIgst && !$("#PartyGSTInNumber").val();;


    //    var CessPer = $("#CessPer").val();
    //    CessPer = parseFloat(CessPer) ? parseFloat(CessPer) : 0;
    //    var CessApplicableRates = $("#CessApplicableRates").val();
    //    CessApplicableRates = CessApplicableRates ? $.map(CessApplicableRates.split(','), function (value) {
    //        return parseFloat(value);
    //    }) : [];

    //    var GSTPer = obj.IsIgst ? obj.IGSTPer : (obj.CGSTPer + obj.SGSTPer);
    //    if (Resources.NTRKey == obj.TaxRateKey) {
    //        GSTPer = 0;
    //    }
    //    var GstRate = 0;
    //    obj.IGSTAmt = 0;
    //    obj.CGSTAmt = 0;
    //    obj.SGSTAmt = 0;
    //    obj.CessAmt = 0;
    //    if (obj.IsExclusive) {

    //        GstRate = (obj.Rate * GSTPer / 100);
    //        if (obj.IsIgst) {
    //            obj.IGSTAmt = GstRate;
    //            obj.IGSTAmt = AppCommon.RoundTo(obj.IGSTAmt, GlobalResources.RoundToDecimalPoint);
    //            obj.IGSTAmt = parseFloat(obj.IGSTAmt) ? parseFloat(obj.IGSTAmt) : 0;
    //        }
    //        else {
    //            obj.CGSTAmt = GstRate / 2;
    //            obj.CGSTAmt = AppCommon.RoundTo(obj.CGSTAmt, GlobalResources.RoundToDecimalPoint);
    //            obj.CGSTAmt = parseFloat(obj.CGSTAmt) ? parseFloat(obj.CGSTAmt) : 0;
    //            obj.SGSTAmt = obj.CGSTAmt;

    //            if (CessApplicableRates.indexOf(GSTPer) > -1 && IsCess) {
    //                obj.CessAmt = (obj.Rate * CessPer / 100);
    //            }
    //        }
    //        obj.InclusiveRate = obj.Rate + obj.IGSTAmt + obj.CGSTAmt + obj.SGSTAmt + obj.CessAmt;
    //        obj.InclusiveRate = AppCommon.RoundTo(obj.InclusiveRate, GlobalResources.RoundToDecimalPoint);
    //        obj.InclusiveRate = parseFloat(obj.InclusiveRate) ? parseFloat(obj.InclusiveRate) : 0;

    //        GstRate = obj.IGSTAmt + obj.CGSTAmt + obj.SGSTAmt;
    //        obj.RowTotalGST = GstRate * Quantity;
    //        obj.CGSTAmt = obj.CGSTAmt * Quantity;
    //        obj.SGSTAmt = obj.SGSTAmt * Quantity;
    //        obj.IGSTAmt = obj.IGSTAmt * Quantity;
    //        obj.CessAmt = obj.CessAmt * Quantity;

    //        obj.TaxableAmount = obj.Rate * Quantity;
    //        obj.TotalAmount = obj.InclusiveRate * Quantity;


    //    }
    //    else {
    //        obj.TotalAmount = obj.InclusiveRate * Quantity;




    //        if (obj.IsIgst) {
    //            obj.TaxableAmount = (obj.TotalAmount * 100 / (100 + GSTPer));
    //            obj.TaxableAmount = AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint);
    //            obj.TaxableAmount = parseFloat(obj.TaxableAmount) ? parseFloat(obj.TaxableAmount) : 0;

    //            obj.RowTotalGST = obj.TotalAmount - obj.TaxableAmount;
    //            obj.IGSTAmt = obj.RowTotalGST;
    //            obj.IGSTAmt = AppCommon.RoundTo(obj.IGSTAmt, GlobalResources.RoundToDecimalPoint);
    //            obj.IGSTAmt = parseFloat(obj.IGSTAmt) ? parseFloat(obj.IGSTAmt) : 0;
    //        }
    //        else {
    //            var GstCessPer = GSTPer;
    //            if (CessApplicableRates.indexOf(GSTPer) > -1 && IsCess) {
    //                GstCessPer = (GSTPer + CessPer);
    //            }
    //            obj.TaxableAmount = (obj.TotalAmount * 100 / (100 + GstCessPer));
    //            obj.TaxableAmount = AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint);
    //            obj.TaxableAmount = parseFloat(obj.TaxableAmount) ? parseFloat(obj.TaxableAmount) : 0;

    //            obj.RowTotalGST = obj.TaxableAmount * GSTPer / 100;

    //            obj.CGSTAmt = obj.RowTotalGST / 2;
    //            obj.CGSTAmt = AppCommon.RoundTo(obj.CGSTAmt, GlobalResources.RoundToDecimalPoint);
    //            obj.CGSTAmt = parseFloat(obj.CGSTAmt) ? parseFloat(obj.CGSTAmt) : 0;
    //            obj.SGSTAmt = obj.CGSTAmt;
    //            if (CessApplicableRates.indexOf(GSTPer) > -1) {
    //                obj.CessAmt = obj.TaxableAmount * CessPer / 100;
    //            }


    //        }


    //        obj.Rate = obj.TaxableAmount / Quantity;
    //        obj.Rate = AppCommon.RoundTo(obj.Rate, GlobalResources.RoundToDecimalPoint);
    //        obj.Rate = parseFloat(obj.Rate) ? parseFloat(obj.Rate) : 0;

    //        obj.InclusiveRate = AppCommon.RoundTo(obj.InclusiveRate, GlobalResources.RoundToDecimalPoint);
    //        obj.InclusiveRate = parseFloat(obj.InclusiveRate) ? parseFloat(obj.InclusiveRate) : 0;

    //        obj.CessAmt = AppCommon.RoundTo(obj.CessAmt, GlobalResources.RoundToDecimalPoint);
    //        obj.CessAmt = parseFloat(obj.CessAmt) ? parseFloat(obj.CessAmt) : 0;

    //        obj.TaxableAmount = ((obj.TaxableAmount + obj.CGSTAmt + obj.SGSTAmt + obj.IGSTAmt + obj.CessAmt) != obj.TotalAmount) ? (obj.TotalAmount - (obj.CGSTAmt + obj.SGSTAmt + obj.IGSTAmt + obj.CessAmt)) : obj.TaxableAmount;
    //    }

    //    obj.RowTotalGST = AppCommon.RoundTo(obj.RowTotalGST, GlobalResources.RoundToDecimalPoint);
    //    obj.RowTotalGST = parseFloat(obj.RowTotalGST) ? parseFloat(obj.RowTotalGST) : 0;

    //    obj.CGSTAmt = AppCommon.RoundTo(obj.CGSTAmt, GlobalResources.RoundToDecimalPoint);
    //    obj.CGSTAmt = parseFloat(obj.CGSTAmt) ? parseFloat(obj.CGSTAmt) : 0;
    //    obj.SGSTAmt = AppCommon.RoundTo(obj.SGSTAmt, GlobalResources.RoundToDecimalPoint);
    //    obj.SGSTAmt = parseFloat(obj.SGSTAmt) ? parseFloat(obj.SGSTAmt) : 0;
    //    obj.IGSTAmt = AppCommon.RoundTo(obj.IGSTAmt, GlobalResources.RoundToDecimalPoint);
    //    obj.IGSTAmt = parseFloat(obj.IGSTAmt) ? parseFloat(obj.IGSTAmt) : 0;

    //    obj.CessAmt = AppCommon.RoundTo(obj.CessAmt, GlobalResources.RoundToDecimalPoint);
    //    obj.CessAmt = parseFloat(obj.CessAmt) ? parseFloat(obj.CessAmt) : 0;


    //    obj.TaxableAmount = AppCommon.RoundTo(obj.TaxableAmount, GlobalResources.RoundToDecimalPoint);
    //    obj.TaxableAmount = parseFloat(obj.TaxableAmount) ? parseFloat(obj.TaxableAmount) : 0;

    //    obj.TotalAmount = AppCommon.RoundTo(obj.TotalAmount, GlobalResources.RoundToDecimalPoint);
    //    obj.TotalAmount = parseFloat(obj.TotalAmount) ? parseFloat(obj.TotalAmount) : 0;

    //}
    //var printPaging = function (obj) {
    //    var headerHeight = $(obj.printContainer).find("[printheader]").height();
    //    headerHeight = headerHeight ? headerHeight : 0;
    //    var footerHeight = $(obj.printContainer).find("[printtotal]").height();
    //    footerHeight = footerHeight ? footerHeight : 0;
    //    var conatinerHeight = $(obj.printContainer).height();
    //    obj.maxHeight = obj.maxHeight ? obj.maxHeight : $(obj.printContainer).height() - headerHeight - footerHeight - (obj.addHeight ? obj.addHeight : 0);
    //    //var maxHeight = 324;
    //    //var isPopup = false
    //    //var printContainer = $("#dvPrintContainer");
    //    var printContainerCopy = $(obj.printContainer).clone(true);
    //    var rows = $(obj.printContainer).find("[printitem]").find("tr");
    //    var currHeight = $(obj.printContainer).find("[printitem]").parent().height();
    //    var Appender = $(obj.printContainer).closest("body");
    //    if (obj.isPopup) {
    //        Appender = $(obj.printContainer).closest("div");
    //    }
    //    currHeight = parseInt(currHeight) ? parseInt(currHeight) : 0;
    //    var TotalPages = currHeight / (obj.maxHeight);
    //    var currCount = 0;
    //    var IsExtra = false;
    //    TotalPages = parseInt(TotalPages) < TotalPages ? parseInt(TotalPages) + 1 : parseInt(TotalPages);
    //    TotalPages = (!obj.showFooter && currHeight > obj.maxHeight ? ((TotalPages - 1) * obj.maxHeight + (obj.maxHeight + footerHeight)) : TotalPages * obj.maxHeight) / obj.maxHeight;
    //    TotalPages = parseInt(TotalPages) < TotalPages ? parseInt(TotalPages) + 1 : parseInt(TotalPages);
    //    obj.rowheight = obj.rowheight ? obj.rowheight : $(obj.printContainer).find("[printitem]").eq(0).height();

    //    if (TotalPages >= 1) {
    //        for (var i = 0; i < TotalPages; i++) {
    //            if (!IsExtra) {
    //                $(printContainerCopy).css({ "page-break-after": "always" })
    //                $(printContainerCopy).prop("id", $(printContainerCopy).prop("id") + i.toString())

    //                $(Appender).append(printContainerCopy);

    //                $("[data-pageno]", $(printContainerCopy)).html((i + 1).toString());
    //                var printBody = $(printContainerCopy).find("[printitem]");
    //                printBody.html("");
    //                var newHeight = 0;
    //                var checkHeight = obj.maxHeight;
    //                while (newHeight < (checkHeight) && (obj.rowheight <= (checkHeight - newHeight))) {
    //                    var currRow = $(rows[currCount]).clone(true);
    //                    if (rows[currCount]) {
    //                        $(printBody).append(currRow);
    //                    }
    //                    else {
    //                        currRow = $(rows[0]).clone(true);
    //                        $("td[rowspan]", currRow).removeAttr("rowspan")
    //                        $("td[colspan]", currRow).removeAttr("colspan")
    //                        $(currRow).find("td").html("");
    //                        $(printBody).append(currRow);
    //                        rowheight = $(currRow).height();
    //                        IsExtra = true;
    //                    }
    //                    newHeight = $(printBody).height()
    //                    currCount++;

    //                }
    //                currRow = $(rows[0]).clone(true);
    //                $(currRow).find("td").html("");
    //                var rowheight = $(currRow).height();
    //                if (!IsExtra && !obj.showFooter && i < TotalPages - 1) {

    //                    checkHeight = obj.maxHeight + footerHeight + (obj.addHeight ? obj.addHeight : 0);
    //                    while (newHeight < (checkHeight) && (obj.rowheight <= (checkHeight - newHeight))) {
    //                        var currRow = $(rows[currCount]).clone(true);

    //                        if (rows[currCount]) {
    //                            $(printBody).append(currRow);
    //                        }
    //                        else {
    //                            currRow = $(rows[0]).clone(true);
    //                            $("td[rowspan]", currRow).removeAttr("rowspan")
    //                            $("td[colspan]", currRow).removeAttr("colspan")
    //                            $(currRow).find("td").html("");
    //                            $(printBody).append(currRow);
    //                        }
    //                        newHeight = $(printBody).height()
    //                        currCount++;

    //                    }

    //                }
    //                if (i < TotalPages - 1 && !IsExtra) {
    //                    if (!obj.showFooter) {
    //                        $(printContainerCopy).find("[printtotal]").hide();
    //                        $(printContainerCopy).find("[printtotal],[printitemtotal]").find("td").html("");
    //                        $(printContainerCopy).find("[printtotal]").height(footerHeight)
    //                    }


    //                }

    //            }
    //            printContainerCopy = $(obj.printContainer).clone(true);
    //        }

    //        $(obj.printContainer).remove();
    //    }
    //}
    var printPaging = function (obj) {

        var rows = $(obj.printContainer).find("[reportitem]");
        var pages = 1;
        var currCount = 0;
        var Appender = $(obj.printContainer).closest("body");
        if (obj.isPopup) {
            Appender = $(obj.printContainer).closest("div");
        }
        var currRow;
        var totalCols = Math.max.apply(Math, rows.map(function (i, item) {
            return $(item).find("td").length;
        }).toArray());
        var isRowSpan = false;
        var lastRowSpanIndex = 0;
        for (var i = 0; i < pages; i++) {
            var pageContainer = $(obj.printContainer).clone(true);
            $(pageContainer).css({ "page-break-after": "always" })
            $(pageContainer).prop("id", $(pageContainer).prop("id") + i.toString())
            $(Appender).append(pageContainer);
            if (i > 0) {
                $(pageContainer).find("[reportheader]").remove();
            }
            var pageBody = $(pageContainer).find("[pagebody]");
            $(pageBody).html("")
            var containerHeight = $(pageContainer).height();
            var remainingHeight = $(pageContainer).find("[reportheader],[reportfooter],[pageheader],[pagefooter]").toArray().reduce(function (sum, item) {
                return sum + (parseFloat($(item).height()) ? parseFloat($(item).height()) : 0);
            }, 0);
            var checkHeight = containerHeight - remainingHeight;
            var newHeight = 0;
            calculateItemHeight();
            if (rows[currCount]) {
                pages++;
                var parent = $(pageContainer).find("[reportfooter]").parent();
                checkHeight = checkHeight + $(pageContainer).find("[reportfooter]").toArray().reduce(function (sum, item) {
                    return sum + (parseFloat($(item).height()) ? parseFloat($(item).height()) : 0);
                }, 0);
                $(pageContainer).find("[reportfooter]").remove();
                calculateItemHeight(true);
                $(currRow).find("td").eq(0).removeAttr("rowspan")
            }

        }

        $(obj.printContainer).remove();

        function calculateItemHeight(IsRepeat) {
            var j = 0;
            while (newHeight < (checkHeight) && ((obj.rowheight + 1) <= (checkHeight - newHeight))) {
                currRow = $(rows[currCount]).clone(true);

                if (rows[currCount]) {
                    $(pageBody).append(currRow);
                    $(currRow).find("td").height(obj.rowheight)
                }
                else {
                    currRow = $(rows[0]).clone(true);
                    $("td[rowspan]", currRow).removeAttr("rowspan")
                    $("td[colspan]", currRow).removeAttr("colspan")
                    $(currRow).find("td").html("");
                    $(currRow).find("td").height(obj.rowheight)
                    $(pageBody).append(currRow);
                    rowheight = $(currRow).height();
                    IsExtra = true;
                }

                var currentColLength = $(currRow).find("td").length;
                if (totalCols > currentColLength) {
                    if (j == 0 && !IsRepeat) {
                        isRowSpan = true;
                        var cloneCol = $(rows[lastRowSpanIndex]).find("td").eq(0).clone(true);
                        var rowSpan = $(cloneCol).attr("rowspan");
                        if (rowSpan) {
                            $(cloneCol).attr("rowspan", parseInt(rowSpan) - (lastRowSpanIndex ? (currCount - lastRowSpanIndex) : 0))
                        }

                        $(currRow).prepend(cloneCol)
                    }

                }
                else if (totalCols == currentColLength) {

                    isRowSpan = false;
                    lastRowSpanIndex = currCount;
                }
                newHeight += $(currRow).height()
                currCount++;
                j++;
            }


        }
    }
    function changeSizeOrientation(obj) {



        obj.PaperOrientation = parseInt(obj.PaperOrientation) ? parseInt(obj.PaperOrientation) : 0;
        obj.CopiesPerPaper = parseInt(obj.CopiesPerPaper) ? parseInt(obj.CopiesPerPaper) : 1;


        if (obj.PaperSize) {
            var objSize = AppCommon.GetPaperSizeFromName(obj.PaperSize);
            obj.width = objSize.width;
            obj.height = objSize.height;
            obj.margin = objSize.margin;
            obj.unit = objSize.unit;
            var dedMargin = 0;
            dedMargin = objSize.margin;
            dedMargin = obj.CopiesPerPaper > 1 ? dedMargin : 0;
            if (obj.PaperOrientation == Resources.PaperOrientationLandscape || obj.Rotate) {
                var height = (((parseFloat(objSize.width) - parseFloat(objSize.margin) * 2) / obj.CopiesPerPaper) - dedMargin).toString() + objSize.unit;
                var width = parseFloat(objSize.height) + objSize.unit;
                if (obj.Rotate) {
                    height = (objSize.width - dedMargin) + objSize.unit
                    width = (((parseFloat(objSize.height)) / obj.CopiesPerPaper)).toString() + objSize.unit;
                }
                $(obj.printContainer).height(height)
                $(obj.printContainer).width(width)
            }
            else {
                var height = ((parseFloat(objSize.height) + ((obj.CopiesPerPaper == 1 ? parseFloat(objSize.margin) * 2 : 0))) / obj.CopiesPerPaper).toString() + objSize.unit;
                var width = (objSize.width) + objSize.unit
                $(obj.printContainer).height(height)
                $(obj.printContainer).width(width)
            }
        }

    }
    var handleBarHelpers = function () {
        Handlebars.registerHelper('ifCond', function (v1, operator, v2, options) {

            switch (operator) {
                case '==':
                    return (v1 == v2) ? options.fn(this) : options.inverse(this);
                case '===':
                    return (v1 === v2) ? options.fn(this) : options.inverse(this);
                case '!=':
                    return (v1 != v2) ? options.fn(this) : options.inverse(this);
                case '!==':
                    return (v1 !== v2) ? options.fn(this) : options.inverse(this);
                case '<':
                    return (v1 < v2) ? options.fn(this) : options.inverse(this);
                case '<=':
                    return (v1 <= v2) ? options.fn(this) : options.inverse(this);
                case '>':
                    return (v1 > v2) ? options.fn(this) : options.inverse(this);
                case '>=':
                    return (v1 >= v2) ? options.fn(this) : options.inverse(this);
                case '&&':
                    return (v1 && v2) ? options.fn(this) : options.inverse(this);
                case '||':
                    return (v1 || v2) ? options.fn(this) : options.inverse(this);
                default:
                    return options.inverse(this);
            }
        });
        Handlebars.registerHelper('math', function (lvalue, operator, rvalue) {
            lvalue = parseFloat(lvalue) ? parseFloat(lvalue) : 0;
            rvalue = parseFloat(rvalue) ? parseFloat(rvalue) : 0;
            return {
                "+": lvalue + rvalue,
                "-": lvalue - rvalue,
                "*": lvalue * rvalue,
                "/": lvalue / rvalue,
                "%": lvalue % rvalue
            }[operator];
        });
        Handlebars.registerHelper('G29', function (value) {
            return (value && parseFloat(value) != undefined ? parseFloat(parseFloat(value).toFixed(GlobalResources.RoundToDecimalPoint)) : value)
        });

        Handlebars.registerHelper('sum', function (item, key) {
            if (item) {
                var total = item.reduce(function (sum, item) {
                    return sum + (parseFloat(item[key]) ? parseFloat(item[key]) : 0);
                }, 0);
                return (total ? parseFloat(parseFloat(total).toFixed(GlobalResources.RoundToDecimalPoint)).toString() : total)
            } else {
                return 0;
            }
        });
        Handlebars.registerHelper('sumsub', function (item, sub, key) {
            if (item) {
                var total = item.reduce(function (sum, item) {
                    if (item[sub]) {
                        return sum + item[sub].reduce(function (sumsub, subitem) {
                            return sumsub + (parseFloat(subitem[key]) ? parseFloat(subitem[key]) : 0);

                        }, 0);
                    } else {
                        return sum + 0;
                    }
                }, 0);
                return (total ? parseFloat(total).toFixed(GlobalResources.RoundToDecimalPoint) : total)
            }
            else {
                return 0;
            }
        });
        Handlebars.registerHelper('dateformat', function (item, format) {

            return moment(item).format(format);
        });
        Handlebars.registerHelper('breaklines', function (text) {
            text = Handlebars.Utils.escapeExpression(text);
            text = text.replace(/(\r\n|\n|\r)/gm, '<br>');
            return new Handlebars.SafeString(text);
        });
        Handlebars.registerHelper('fullpath', function (path) {
            return GlobalResources.FullPath + path;
        });
        Handlebars.registerHelper('dbconstants', function (obj, key) {
            return DbConstants[obj][key];
        });
        Handlebars.registerHelper('abs', function (value) {
            return Math.abs((value && parseFloat(value) != undefined ? parseFloat(parseFloat(value).toFixed(GlobalResources.RoundToDecimalPoint)) : value));
        });
        Handlebars.registerHelper('fromnow', function (value) {
            return (value ? moment(value).fromNow() : value);
        });
    }
    var getPaperSizeFromName = function (name) {
        var arr = [
            { name: "4A0", width: "1682", height: "2338", margin: "20", unit: "mm" },
            { name: "2A0", width: "1189", height: "1642", margin: "20", unit: "mm" },
            { name: "A0", width: "841", height: "1149", margin: "20", unit: "mm" },
            { name: "A1", width: "594", height: "801", margin: "20", unit: "mm" },
            { name: "A2", width: "420", height: "554", margin: "20", unit: "mm" },
            { name: "A3", width: "297", height: "380", margin: "20", unit: "mm" },
            { name: "A4", width: "210", height: "257", margin: "20", unit: "mm" },
            { name: "A5", width: "148", height: "170", margin: "20", unit: "mm" },
            { name: "A6", width: "105", height: "108", margin: "20", unit: "mm" },
            { name: "A7", width: "74", height: "65", margin: "20", unit: "mm" },
            { name: "A8", width: "52", height: "34", margin: "20", unit: "mm" },
            { name: "A9", width: "37", height: "12", margin: "20", unit: "mm" },
            { name: "A10", width: "26", height: "37", margin: "20", unit: "mm" },]
        var obj = arr.filter(function (n, p) {
            return n.name === name
        })[0]
        return obj;
    }
    return {
        FormatString: formatString,
        toString: toString,
        emptyGuid: emptyGuid,
        IsValidStringInput: isValidStringInput,
        AddMonths: addMonths,
        AddHours: addHours,
        GetQueryStringParams: getQueryStringParams,
        FormatTimeAMPM: formatTimeAMPM,
        FormatObjectToTimeAMPM: formatObjectToTimeAMPM,
        TimeFromJavascriptDate: timeFromJavascriptDate,
        ValidateGuid: validateGuid,
        FormatDateInput: formatDateInput,
        FormatTimeInput: formatTimeInput,
        FormatSelect2: formatSelect2,
        FormatMultiSelect: formatMultiSelect,
        JsonDateToNormalDate: jsonDateToNormalDate,
        FormatYearInput: formatYearInput,
        FormatMonthInput: formatMonthInput,
        FormatDayInput: formatDayInput,
        FormatInputCase: formatInputCase,
        FormatCurrencyControl: formatCurrencyControl,
        CustomRepeaterRemoteMethod: customRepeaterRemoteMethod,
        CustomRemoteMethod: customRemoteMethod,
        GetAccountBalanceById: getAccountBalanceById,
        ObjectifyForm: objectifyForm,
        FormatAMPMTo24Hrs: formatAMPMTo24Hrs,
        TimeAMPMFromJavascriptDate: timeAMPMFromJavascriptDate,
        DigitalClock: digitalClock,
        SetPhoneInputAddOn: setPhoneInputAddOn,
        GetDefaultById: getDefaultById,
        SetDefaultById: setDefaultById,
        GetUserData: getUserData,
        SetDefaultToControls: setDefaultToControls,
        DefaultBranchPopup: defaultBranchPopup,
        EditPopupWithRebind: editPopupWithRebind,
        EditGridPopup: editGridPopup,
        PaymentPopupWindow: paymentPopupWindow,
        DrodownPopupWindow: drodownPopupWindow,
        SetInputAddOn: setInputAddOn,
        GenerateRandomCode: generateRandomCode,
        AmounToWords: amounToWords,
        BindDropDownbyId: bindDropDownbyId,
        BindControlsbyId: bindControlsbyId,
        JsonDateToServerDate: jsonDateToServerDate,
        GetAge: getAge,
        JsonDateToNormalDate2: jsonDateToNormalDate2,
        YearNumberToText: yearNumberToText,
        BlobToFile: blobToFile,
        DataURItoBlob: dataURItoBlob,
        EncodeQueryString: encodeQueryString,
        AutoHideDropdown: autoHideDropdown,
        BindDropDownbyObj: bindDropDownbyObj,
        JsonToExcel: jsonToExcel,
        JsonToPrint: jsonToPrint,
        ParseMMMYYYYDate: parseMMMYYYYDate,
        GetDayNameFromDate: getDayNameFromDate,
        JavascriptDateToServerDate: javascriptDateToServerDate,
        FormatDurationInput: formatDurationInput,
        ExportTableToExcel: exportTableToExcel,
        ExportMultipleTablesToExcel: exportMultipleTablesToExcel,
        ExportJSONToExcel: exportJSONToExcel,
        ExportHtmlToPDF: exportHtmlToPDF,
        ExportJSONToPDF: exportJSONToPDF,
        PrintHtml: printHtml,
        PrintJSON: printJSON,
        ExportPrintJqGrid: exportPrintJqGrid,
        ExportPrintAjax: exportPrintAjax,
        EnterKeyToTab: enterKeyToTab,
        CheckUrlExists: checkUrlExists,
        DistrictAutoComplete: districtAutoComplete,
        ClearArray: clearArray,
        SetColorByBackgroundIntensity: setColorByBackgroundIntensity,
        RoundTo: roundTo,
        Xml2Json: xml2Json,
        FormatCurrency: formatCurrency,
        PrintPaging: printPaging,
        ChangeSizeOrientation: changeSizeOrientation,
        HandleBarHelpers: handleBarHelpers,
        GetPaperSizeFromName: getPaperSizeFromName
    };

}());

function checkTime(i) {
    if (i < 10) { i = "0" + i };  // add zero in front of numbers < 10
    return i;
}


function autoExpand() {
    var minHeight = 30;
    $("textarea").each(function () {
        var scroll_height = $(this).get(0).scrollHeight;
        if (minHeight <= scroll_height)
            $(this).css('height', scroll_height + 'px');
        else
            $(this).css('height', minHeight + 'px');
    });


    $("textarea").on('input blur', function () {

        if ($(this).val() != "") {
            var scroll_height = $(this).get(0).scrollHeight;
            if (minHeight <= scroll_height)
                $(this).css('height', scroll_height + 'px');
            else
                $(this).css('height', minHeight + 'px');
        } else {
            $(this).css('height', minHeight + 'px');
        }
    });
}
function dataURIToBlob(dataURI, callback) {

    var binStr = atob(dataURI.split(',')[1]),
        len = binStr.length,
        arr = new Uint8Array(len),
        mimeString = dataURI.split(',')[0].split(':')[1].split(';')[0]

    for (var i = 0; i < len; i++) {
        arr[i] = binStr.charCodeAt(i);
    }

    return new Blob([arr], {
        type: mimeString
    });

}
function catchPaste(evt, elem, callback) {
    if (navigator.clipboard && navigator.clipboard.readText) {
        // modern approach with Clipboard API
        navigator.clipboard.readText().then(callback);
    } else if (evt.originalEvent && evt.originalEvent.clipboardData) {
        // OriginalEvent is a property from jQuery, normalizing the event object
        callback(evt.originalEvent.clipboardData.getData('text'));
    } else if (evt.clipboardData) {
        // used in some browsers for clipboardData
        callback(evt.clipboardData.getData('text/plain'));
    } else if (window.clipboardData) {
        // Older clipboardData version for Internet Explorer only
        callback(window.clipboardData.getData('Text'));
    } else {
        // Last resort fallback, using a timer
        setTimeout(function () {
            callback(elem.value)
        }, 100);
    }
}
