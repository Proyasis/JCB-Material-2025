(function ($) {
    'use strict';
    $.customPopupform = (function () {

        var customPopup = function (fig, url) {

            var modalsize = fig.modalsize || "modal-md";
            var templates = fig.templates || {
                modal: $('<div class="modal fade in" />'),
                modalDailog: $('<div class="modal-dialog modal-dialog-zoom ' + modalsize + '" />'),
                modalContent: $('<div class="modal-content" />'),
                modalBody: $('<div class="modal-body" />'),
                modalFooter: $('<div class="modal-footer" />'),
                modalHeader: $('<div class="modal-header"><h4 class="modal-title">Loading...</h4> <button type="button" class="modal-close" data-dismiss="modal" aria-label="Close"><i class="fa fa-close"></i></button></div>'),
            }

            var form = fig.form || null;

            var formAction = fig.formAction || null;

            var headerText = fig.headerText || "";
            var footerText = fig.footerText || "";
            var currentModal = null;
            var currentDailog = null;
            var modalLoadForm = null;

            var ajaxType = fig.ajaxType || "Get";
            var ajaxData = fig.ajaxData || {};

            var load = fig.load || function () {
            };
            var close = fig.close || function () {
            };

            var rebind = fig.rebind || function () {
            };
            var submit = fig.submit || function (form) {
                formSubmit();
            };

            var bindFormDailog = function (Dailog) {
                if (form) {
                    $("#" + $(form).prop("id"), $(Dailog)).off("submit").on("submit", function (e) {
                        var btn = $(form).find("input.btnSubmit,input:submit");
                        $(btn).attr("disabled", true);
                        var doSomething = setTimeout(function () {
                            clearTimeout(doSomething);
                            $(btn).removeAttr("disabled");
                        }, 2000);
                        submit();
                        e.preventDefault();
                        return false;
                    })
                }
            }
            var formSubmit = function () {
                var validator = $(form).validate();
                var validate = $(form).valid();
                if (validate) {

                    $(currentDailog).mLoading();
                    $("[disabled]", $(form)).removeAttr("disabled");
                    var data = $(form).serializeToJSON({
                        associativeArrays: false
                    });
                    $.ajax({
                        url: $(form)[0].action,
                        type: $(form)[0].method,
                        data: data,
                        success: function (result) {
                            if (result.IsSuccessful) {
                                rebind(result);
                                $(currentModal).modal('hide');

                            } else {
                                $(modalLoadForm).html(result);
                                form = $("form", $(modalLoadForm));
                                form = null;
                                form = form ? form : $(modalLoadForm).find("form");
                                if (formAction) {
                                    $(form).attr("action", formAction);
                                }

                                if (form)
                                    $.validator.unobtrusive.parse($(form)[0]);
                                load(currentDailog);
                                $('select:not(.ui-pg-selbox)').selectpicker().on('hide.bs.select', function () {
                                    $(this).trigger("focusout");
                                });
                                bindFormDailog($(currentDailog)[0]);
                            }
                            $(currentDailog).mLoading("destroy");
                        },
                        error: function (xhr) {
                            console.log(xhr.responseText);
                            $(currentDailog).mLoading("destroy");
                        }
                    });
                }
                else {
                    validator.focusInvalid();
                }

            }
            var generateModal = function (url) {

                var modal = templates.modal;
                var modalDailog = templates.modalDailog;
                var modalContent = templates.modalContent;
                var modalBody = templates.modalBody;
                modalLoadForm = !headerText && !footerText ? $(modalContent) : $(modalBody);
                var modalHeader = templates.modalHeader;
                var modalFooter = templates.modalFooter;

                if (headerText)
                    $(modalHeader).find(".modal-title").html(headerText);
                if (footerText)
                    $(modalFooter).html(footerText);



                if (!headerText && !footerText) {
                    $(modalDailog).append($(modalLoadForm))
                }
                else {
                    $(modalContent).append($(modalHeader))
                    $(modalContent).append($(modalLoadForm))
                    $(modalContent).append($(modalFooter))
                    $(modalDailog).append($(modalContent));
                }
                currentDailog = $(modalDailog);
                $(modal).append($(modalDailog))
                currentModal = $(modal);

                try {
                    $(modal).one('show.bs.modal', function () {
                        $(modalLoadForm).mLoading();
                        $(modalLoadForm).css("min-height", "200px")

                        if (fig.html) {
                            $(modalLoadForm).html(fig.html)
                            $(modalLoadForm).mLoading("destroy");
                        } else {
                            ajaxData = ajaxData
                            $.ajax({
                                url: url,
                                type: ajaxType,
                                data: ajaxData,
                                datatype: "JSON",
                                success: function (result) {
                                    if (result != "") {
                                        $(modalLoadForm).html(result)
                                        form = null;
                                        form = form ? form : $(modalLoadForm).find("form");
                                        if (formAction) {
                                            $(form).attr("action", formAction);
                                        }

                                        if (form)
                                            $.validator.unobtrusive.parse($(form)[0]);
                                        setTimeout(function () {
                                            load(modalDailog);
                                            $('select:not(.ui-pg-selbox)').selectpicker().on('hide.bs.select', function () {
                                                $(this).trigger("focusout");
                                            });
                                        }, 500)




                                        bindFormDailog(modalDailog);

                                        var btn = $(this).find("input.btnSubmit");


                                    }
                                    else {
                                        $(modal).modal("hide")
                                    }
                                },
                                error: function (xhr) {
                                    console.log(xhr.responseText);
                                },
                                complete: function () {
                                    setTimeout(function () {
                                        $(modalLoadForm).mLoading("destroy");
                                        $(modalLoadForm).css("min-height", "0px")
                                    }, 500)
                                }
                            });
                        }

                    }).one('shown.bs.modal', function () {

                        if (fig.html) {
                            load(modalDailog);
                        }
                    }).one('hidden.bs.modal', function () {
                        close()
                        $(this).remove();
                        $(currentDailog).remove();

                    }).one('shown.bs.modal', function () {


                    }).modal({
                        backdrop: 'static',
                        keyboard: false
                    }, 'show');

                    //$(modal).one('show.bs.modal', function () {
                    //    $(modalDailog).mLoading();
                    //    $(modalDailog).css("min-height", "200px")
                    //    $(modalLoadForm).load(url, function () {
                    //        if ($(modalLoadForm).html() != "") {


                    //            form = null;
                    //            form = form ? form : $(this).find("form");
                    //            if (formAction) {
                    //                $(form).attr("action", formAction);
                    //            }

                    //            if (form)
                    //                $.validator.unobtrusive.parse($(form)[0]);
                    //            load();
                    //            bindFormDailog(modalDailog);
                    //            setTimeout(function () {
                    //                $(modalDailog).mLoading("destroy");
                    //                $(modalDailog).css("min-height", "0px")
                    //            }, 500)
                    //        }
                    //        else {
                    //            $(modal).modal("hide")
                    //        }
                    //    })

                    //}).one('hidden.bs.modal', function () {
                    //    $(this).remove();
                    //    $(currentDailog).remove();
                    //}).modal({
                    //    backdrop: 'static',
                    //    keyboard: false
                    //}, 'show');

                }
                catch (e) {
                    $(modalDailog).mLoading("destroy");
                }



            }
            if (url || fig.html)
                generateModal(url)


            return {
                GenerateModal: generateModal
            }
        }
        return {
            CustomPopup: customPopup
        }
    }());
    $.fn.popupform = function (fig) {
        fig = fig || {};

        var $self = this;
        var this_ = $(this)[0];


        $self.on('off').on('click', function () {
            this_ = $(this);
            var url = $(this).attr("data-href");
            $.customPopupform.CustomPopup(fig).GenerateModal(url);
        });

        return this;
    };
}(jQuery));