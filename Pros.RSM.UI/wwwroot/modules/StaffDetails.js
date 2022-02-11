var StaffDetails = (function () {

    var getAllStaff = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllStaff").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                DesignationKey: function () {
                    return $('#DesignationKey').val();
                },
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.RowKey, Resources.StaffName, Resources.Designation, Resources.PhoneNo, Resources.IsActive, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, hidden: true, name: 'LoginActive', index: 'LoginActive', editable: true },
                { key: false, name: 'StaffName', index: 'StaffName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'DesignationName', index: 'DesignationName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'Phone1', index: 'Phone1', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'IsActive', index: 'IsActive', editable: true, formatter: formatActive, cellEdit: true, sortable: true, resizable: false },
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
            loadonce: true,
            ignoreCase: true,
            altRows: true,
            altclass: 'jqgrid-altrow',
            //loadComplete: function (data) {
            //    $("#grid a[data-modal='']").each(function () {
            //        AppCommon.EditGridPopup($(this))
            //    })

            //}
        })

        //$("#grid").jqGrid("setLabel", "VehicleTypeName", "", "thVehicleTypeName");
    }




    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        // return '<div class="divEditDelete"><a data-modal="" class="btn btn-primary btn-sm mx-1" data-href="' + $("#hdnAddEditStaffDetails").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></a>' + '<a class="btn btn-danger btn-sm mx-1" href="#"   onclick="javascript:deleteStaffDetails(' + temp + ');return false;"><i class="fa fa-trash" aria-hidden="true"></i></a></div>';
        var permissionUrl = "'" + $("#hdnAddEditStaffUserPermission").val() + "/" + rowdata.RowKey + "'";
        return '<button type="button" class="btn btn-primary btn-sm mx-1" onclick="StaffDetails.EditView(this)" data-href="' + $("#hdnAddEditStaffDetails").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteStaff(' + rowdata.RowKey + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>'
            + (rowdata.LoginActive ? '<button type="button" class="btn btn-warning btn-sm mx-1" onclick="window.location.href=' + permissionUrl + '" ><i class="fa fa-cogs pointer" aria-hidden="true"></i></button>' : "");
    }
    function formatActive(cellValue, options, rowdata, action) {
        return cellValue ? Resources.Active : Resources.Deactive;
    }
    var editPopup = function (_this) {


        var url = $(_this).attr("data-href");
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {

                setTimeout(function () {
                    StaffDetailsPopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    var editView = function (_this) {
        url = $(_this).attr("data-href");
        document.location = url;
    }
    var staffDetailWages = function () {
        $('#dvStaffDetailWages').repeater(
            {
                show: function () {
                    $(this).slideDown();
                    AppCommon.FormatInputCase();
                    $("[id*=RowKey]", this).val("0");
                    AppCommon.CustomRepeaterRemoteMethod();
                    $("[name*=SalaryTypeKey]", $("#dvStaffDetailWages")).val($("#SalaryTypeKey").val());
                },
                hide: function (remove) {
                    var self = $(this).closest('[data-repeater-item]').get(0);
                    var hidden = $(self).find('input[type=hidden][id*=RowKey]')[0];
                    if ($(hidden).val() != "" && $(hidden).val() != "0") {
                        deleteStaffDetailWage($(hidden).val(), $(this), remove);
                    }
                    else {
                        $(this).slideUp(function () {
                            $(this).remove()

                        });

                    }

                },
                repeatlist: 'StaffDetailWages',

            });
    }
    var showHideSalaryType = function () {
        var SalaryTypeKey = $("#SalaryTypeKey").val();
        if (SalaryTypeKey == DbConstants.SalaryType.Wage) {
            $("input[type=text]", $(".dvSalary")).val("");
            $(".dvWage").show();
            $(".dvSalary").hide();

        } else {
            $("input[type=text]", $(".dvWage")).val("");
            $(".dvWage").hide();
            $(".dvSalary").show();
        }
        $("[name*=SalaryTypeKey]", $("#dvStaffDetailWages")).val(SalaryTypeKey);
    }
    var showHideLoginId = function () {
        var $form = $("#frmStaffDetails");

        var validator = $form.validate({


        });
        validator.element($("#LoginActive")) && validator.element($("#LoginActive"));
        var LoginActive = $("#LoginActive").prop("checked");
        if (LoginActive) {
            $("#LoginId").closest("[data-hidden]").show();


        } else {
            $("#LoginId").closest("[data-hidden]").hide();
        }

    }
    var formStaffSubmit = function () {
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
                        var url = $("#hdnStaffDetailsList").val();
                        window.location.href = url;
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
    return {
        GetAllStaff: getAllStaff,
        //GetSelectedStaffDetailss: getSelectedStaffDetailss,
        EditPopup: editPopup,
        EditView: editView,
        StaffDetailWages: staffDetailWages,
        ShowHideSalaryType: showHideSalaryType,
        ShowHideLoginId: showHideLoginId,
        FormStaffSubmit: formStaffSubmit
    }
}());

function deleteStaff(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_StaffDetails,
        actionUrl: $("#hdnDeleteStaff").val(),
        actionValue: id,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function deleteStaffDetailWage(rowkey, _this, remove) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_OtherCharge,
        actionUrl: $("#hdnDeleteStaffDetailWage").val(),
        actionValue: rowkey,
        dataRefresh: function () {
            $(_this).slideUp(function () {
                $(_this).remove()
            });
        }
    });
}

function StaffDetailsPopupLoad() {
    AppCommon.FormatInputCase();
    //$("#ddlCountry").on("change", function () {
    //    VehicleType.GetProvinceById($(this).val());
    //});
}