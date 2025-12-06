//Ankush Pal create this js 




$(document).ready(function () {
    GetContentDetailsList();
});
function GetContentDetailsList() {
    debugger
    //var ProjectId = $("#ProjectId option:selected").val();
    $('#accordion').empty();
    $.ajax({
        url: "../ContentDetail/GetContentDetail",
        dataType: "json",
        method: 'GET',
        success: function (data) {
            debugger
            var row = "";
            var rowcount = 1;
            $.each(data.lst, function (key, value) {
                debugger
                row += '<input type="hidden" id="manualpathDownload' + rowcount + '" value="' + value.manualPath + '"/>';
                row += '<input type="hidden" id="downloadSoftwer' + rowcount + '" value="' + value.contentURL + '"/>';
                row += ' <input type="hidden" id="hdnid' + rowcount + '" value="' + value.id + '"/>';
                row += '<div class="card">';
                row += '<div class="card-header" id="headingOne">';
                row += '<div class="row align-items-center">';
                row += '<div class="col-10">';
                row += '<div class="d-flex flex-row align-items-center">';
                row += '<div class="softLogo"><img src="/images/lq-logo.png" alt="" /></div>';
                row += '<div class="softName">' + value.contentName + '</div>';
                row += '<div class="softVersion">' + value.version + '</div>';
                row += '<div class="pdfLogo"></div>';
                row += '</div>';
                row += '<p class="softDtl">' + value.limitedContentDescription + ' <span class="text-info colps-btn" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne"> <u>More Details</u> <i class="fa fa-caret-down text-dark ml-1"></i></span>';
                row += '</p>';
                row += '</div>';
                row += '<div class="col-2 text-right">';
                row += '<button title="Downlaod Software Manual" id="ManualPath' + rowcount + '" class="btn btn-sm btn-dflt mr-2" onclick="SaveManualpath(this);"><i class="fa fa-file-pdf-o text-danger"></i></button>';
                row += '<button title="Downlaod Software" id="downloadSoftwer' + rowcount + '" class="btn btn-sm btn-dflt" onclick="DownloadSFT(this);"><i class="fa fa-file-zip-o mr-1"></i></button>';
                row += '</div>';
                row += '<div class="col-12 text-right">';
                row += '</div>';
                row += '</div>';
                row += '</div>';
                row += '<div id="collapseOne" class="collapse" aria-labelledby="headingOne" data-parent="#accordion">';
                row += '<div class="card-body">' + value.contentDescription + '</div>';
                row += '</div>';
                row += '</div>';
                rowcount += 1;
                //href="' + value.manualPath + '"
            });
            $('#accordion').append(row);
        },
        error: function (err) {
            alert(err);
        },

    })
}

function SaveManualpath(control) {
    debugger
    var ContentId = $(control).attr('Id').slice(-1);

    var CId = $("#hdnid" + ContentId).val();
    var Downloadmanulpath = $("#manualpathDownload" + ContentId).val();
    var formdata = new FormData();
    formdata.append('CId', CId);
    formdata.append('manualpath', "Mannual");
    $.ajax({
        type: "POST",
        url: "../ContentDetail/SaveContentDetails",
        data: formdata,
        processData: false,
        contentType: false,
        context: document.body,
        success: function (data) {
            debugger
            //window.location.href = Downloadmanulpath;
            window.open(Downloadmanulpath, '_blank');
            //alert("Download File and Data Save");

        }
    });

}

function DownloadSFT(control) {
    debugger
    var ContentId = $(control).attr('Id').slice(-1);
    var CId = $("#hdnid" + ContentId).val();

    var downloadcontentpath = $("#downloadSoftwer" + ContentId).val();
    var formdata = new FormData();
    formdata.append('CId', CId);
    formdata.append('manualpath', "Content");
    $.ajax({
        type: "POST",
        url: "../ContentDetail/SaveContentDetails",
        data: formdata,
        processData: false,
        contentType: false,
        context: document.body,
        success: function (data) {
            debugger
            window.location.href = downloadcontentpath;
            //alert("Download File and Data Save");

        }
    });
}





