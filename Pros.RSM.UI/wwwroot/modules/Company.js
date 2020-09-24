var Company = (function () {

    var getAllCompany = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllCompany").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {

                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.CompanyName, Resources.PhoneNo, Resources.Address, Resources.GSTINUIN, Resources.ActivationKey, Resources.IsActive,
            Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'CompanyName', index: 'CompanyName', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'PhoneNumber1', index: 'PhoneNumber1', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'Address', index: 'Address', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'GSTINNumber', index: 'GSTINNumber', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'ActivationKey', index: 'ActivationKey', editable: true, cellEdit: true, sortable: true, resizable: false },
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
            loadonce: false,
            ignoreCase: true,
            altRows: true,
            sortname: 'RowKey',
            sortorder: 'asc',
            altclass: 'jqgrid-altrow',
            //loadComplete: function (data) {
            //    $("#grid a[data-modal='']").each(function () {
            //        AppCommon.EditGridPopup($(this))
            //    })

            //}
        }).contextMenu({
            selector: ".jqgrow .context-menu",
            trigger: 'left',
            build: function ($trigger, e) {
                // this callback is executed every time the menu is to be shown
                // its results are destroyed every time the menu is hidden
                // e is the original contextmenu event
                var $tr = $(e.target).closest("tr.jqgrow"),
                    rowid = $tr.attr("id"),
                    item = $("#grid").jqGrid("getRowData", rowid);
                return {
                    callback: function (key, options) {

                        var href = "";
                        switch (key) {
                            case "E":
                                Company.EditPopup(rowid)
                                break;

                            case "D":
                                deleteCompany(rowcid);
                                break;
                            case "AC":
                                var obj = {};
                                obj.ActivationKey = item.ActivationKey;
                                obj.id = item.RowKey;
                                obj.CompanyName = item.CompanyName;
                                Company.EditActivationPopup(obj);
                                break;

                            default:
                                href = "";

                        }
                    },
                    items: {
                        E: { name: Resources.Edit, icon: "fa-edit" },
                        AC: { name: Resources.Activation, icon: "fa-key" },
                        D: { name: Resources.Delete, icon: "fa-trash" },

                    }
                }

            }
        });

    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        return '<div class="divEditDelete "><button type="button" class="btn btn-outline-primary btn-sm context-menu"><i class="fa fa-bars" />' + Resources.Action + '</button></div>'
    }
    function formatActive(cellValue, options, rowdata, action) {
        return cellValue ? Resources.Active : Resources.Deactive;
    }
    var editPopup = function (id) {
        var url = $("#hdnAddEditCompany").val() + "/" + id;
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {

                setTimeout(function () {
                    CompanyPopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    var editActivationPopup = function (obj) {

        var url = $("#hdnAddEditActivation").val() + "?" + $.param(obj);
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {

                setTimeout(function () {
                    CompanyPopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    var setExpiryDate = function () {
        var ActivationDuration = $("#ActivationDuration").val();
        ActivationDuration = parseInt(ActivationDuration) ? parseInt(ActivationDuration) : 0;
        var ExpiryDate = $("#ExpiryDate").val();
        if (ActivationDuration || ExpiryDate) {
            ExpiryDate = ExpiryDate ? moment(ExpiryDate) : new moment();
            ExpiryDate = ExpiryDate.add(ActivationDuration, 'days');
            ExpiryDate = Resources.WillExpireOn + Resources.BlankSpace + ExpiryDate.format("DD MMM YYYY");
        } else {
            ExpiryDate = Resources.NoExpiry;
        }
        $("#lblExpiry").html(ExpiryDate);


    }

    return {
        GetAllCompany: getAllCompany,
        EditPopup: editPopup,
        EditActivationPopup: editActivationPopup,
        SetExpiryDate: setExpiryDate
    }
}());

function deleteCompany(id) {
    debugger
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Company,
        actionUrl: $("#hdnDeleteCompany").val(),
        actionValue: id,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function CompanyPopupLoad() {
    AppCommon.FormatInputCase();
    split_product_key($("#ActivationKey"));
    $("#ActivationKey").on("input change", function (e) {
        split_product_key(this);


    })


}

function split_product_key(_this) {
    if (_this[0]) {
        t = $(_this).val().toUpperCase();
        if (t) {
            var key = t.replace(/([\w]{4})([\w]{4})([\w]{4})([\w]{4})/, function (match, p1, p2, p3, p4, offset, string) {
                return [p1, p2, p3, p4].join('-');
            });
            $(_this).val(key.substring(0, 19))

        }
    }
}
