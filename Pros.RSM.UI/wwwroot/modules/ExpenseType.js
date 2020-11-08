var ExpenseType = (function () {

    var getAllExpenseType = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllExpenseType").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.ExpenseTypeName, Resources.IsActive, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'ExpenseTypeName', index: 'ExpenseTypeName', editable: true, cellEdit: true, sortable: true, resizable: false },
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
            altclass: 'jqgrid-altrow'
        })

        //$("#grid").jqGrid("setLabel", "ExpenseTypeName", "", "thExpenseTypeName");
    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        return (rowdata.CompanyKey ? ('<button type="button" class="btn btn-primary btn-sm mx-1" onclick="ExpenseType.EditPopup(this)" data-href="' + $("#hdnAddEditExpenseType").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteExpenseType(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>') : "");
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
                    ExpenseTypePopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    var addGSTMasterPopup = function () {
        var url = $("#hdnAddEditGSTMaster").val();
        $.customPopupform.CustomPopup({
            modalsize: "modal-md",
            load: function () {

                setTimeout(function () {
                    GSTMasterPopupLoad()
                }, 500);
            },
            rebind: function (result) {
                ExpenseType.FillGSTMasters($("#frmExpenseType"));
            }
        }, url);
    }
    var fillGSTMasters = function () {
        var ddl = $("select[id*=GSTMasterKey]", $("#frmExpenseType"));
        var obj = {};
        AppCommon.BindDropDownbyId(obj, $("#hdnFillGSTMasters").val(), ddl, Resources.GST);
    }
    return {
        GetAllExpenseType: getAllExpenseType,
        EditPopup: editPopup,
        AddGSTMasterPopup: addGSTMasterPopup,
        FillGSTMasters: fillGSTMasters

    }
}());

function deleteExpenseType(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_ExpenseType,
        actionUrl: $("#hdnDeleteExpenseType").val(),
        actionValue: rowkey,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function ExpenseTypePopupLoad() {
    AppCommon.FormatInputCase();
    $("select", $("#frmExpenseType")).selectpicker("destroy");
    AppCommon.FormatSelect2($("#frmExpenseType"));
    $("select", $("#frmExpenseType")).selectpicker("refresh");
    //$("#ddlCountry").on("change", function () {
    //    ExpenseType.GetProvinceById($(this).val());
    //});
}
function GSTMasterPopupLoad() {
    var form = $("#frmGSTMaster")
    AppCommon.FormatInputCase();
    $("#CGSTPer,#SGSTPer", form).each(function () {
        AppCommon.RoundTo($(this).val(), GlobalResources.RoundToDecimalPoint)
    });
}