var Designation = (function () {

    var getAllDesignation = function () {
        $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
        $("#grid").jqGrid({
            url: $("#hdnGetAllDesignation").val(),
            datatype: 'json',
            mtype: 'Get',
            postData: {
                searchText: function () {
                    return $('#txtsearch').val();
                }
            },
            colNames: [Resources.RowKey, Resources.Company, Resources.DesignationName, Resources.IsActive, Resources.Action],
            colModel: [
                { key: true, hidden: true, name: 'RowKey', index: 'RowKey', editable: true },
                { key: false, hidden: true, name: 'CompanyKey', index: 'CompanyKey', editable: true },
                { key: false, name: 'DesignationName', index: 'DesignationName', editable: true, cellEdit: true, sortable: true, resizable: false },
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

        //$("#grid").jqGrid("setLabel", "DesignationName", "", "thDesignationName");
    }
    function editLink(cellValue, options, rowdata, action) {
        var temp = "'" + rowdata.RowKey + "'";
        var permissionUrl = "'" + $("#hdnAddEditDesignationPermission").val() + "/" + rowdata.RowKey + "'";
        return (rowdata.CompanyKey ? ('<button type="button" class="btn btn-primary btn-sm mx-1" onclick="Designation.EditPopup(this)" data-href="' + $("#hdnAddEditDesignation").val() + '/' + rowdata.RowKey + '"><i class="fa fa-pencil" aria-hidden="true"></i></button>'
            + '<button type="button" class="btn btn-danger btn-sm mx-1" onclick="javascript:deleteDesignation(' + temp + ');return false;" ><i class="fa fa-trash pointer" aria-hidden="true"></i></button>') : "")
            + '<button type="button" class="btn btn-warning btn-sm mx-1" onclick="window.location.href=' + permissionUrl + '" ><i class="fa fa-cogs pointer" aria-hidden="true"></i></button>';
      
           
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
                    DesignationPopupLoad()
                }, 500);
            },
            rebind: function (result) {
                $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid');
            }
        }, url);
    }
    return {
        GetAllDesignation: getAllDesignation,
        EditPopup: editPopup
    }
}());

function deleteDesignation(rowkey) {
    var result = RSM.Confirm({
        title: Resources.Confirmation,
        content: Resources.Delete_Confirm_Designation,
        actionUrl: $("#hdnDeleteDesignation").val(),
        actionValue: rowkey,
        dataRefresh: function () { $("#grid").jqGrid('setGridParam', { datatype: 'json' }).trigger('reloadGrid'); }
    });
}

function DesignationPopupLoad() {
    AppCommon.FormatInputCase();
    //$("#ddlCountry").on("change", function () {
    //    Designation.GetProvinceById($(this).val());
    //});
}