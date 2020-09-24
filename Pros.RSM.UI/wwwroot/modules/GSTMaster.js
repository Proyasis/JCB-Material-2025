var GSTMaster = (function () {

    var getAllGSTMaster = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllGSTMaster").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.HSNSACCode, Resources.Description, Resources.CGST, Resources.SGST, Resources.IGST, Resources.IsActive, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, name: 'HSNSACCode', index: 'HSNSACCode', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'Description', index: 'Description', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'CGSTPer', index: 'CGSTPer', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'SGSTPer', index: 'SGSTPer', editable: true, cellEdit: true, sortable: true, resizable: false },
                { key: false, name: 'IGSTPer', index: 'IGSTPer', editable: true, cellEdit: true, sortable: true, resizable: false },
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

    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        return (rowdata.CompanyKey ? ('<button type="button" class="btn btn-primary btn-sm mx-1" onclick="GSTMaster.EditPopup(this)" data-href="' + $("#hdnAddEditGSTMaster").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteGSTMaster(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>') : "");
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
                    GSTMasterPopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    var calculateGST = function () {
        var form = $("#frmGSTMaster")
        var IGSTPer = $("#IGSTPer", form).val();
        IGSTPer = parseFloat(IGSTPer) ? parseFloat(IGSTPer) : 0;
        var GST = IGSTPer / 2;
        $("#CGSTPer,#SGSTPer", form).val(AppCommon.RoundTo(GST, GlobalResources.RoundToDecimalPoint));
    }
    return {
        GetAllGSTMaster: getAllGSTMaster,
        EditPopup: editPopup,
        CalculateGST: calculateGST
    }
}());

function deleteGSTMaster(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_GSTMaster,
        actionUrl: $("#hdnDeleteGSTMaster").val(),
        actionValue: rowkey,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function GSTMasterPopupLoad() {
    var form = $("#frmGSTMaster")
    AppCommon.FormatInputCase();
    $("#CGSTPer,#SGSTPer", form).each(function () {
        AppCommon.RoundTo($(this).val(), GlobalResources.RoundToDecimalPoint)
    });
}