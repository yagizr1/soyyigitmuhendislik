
var rest = {
}

rest.get = function (url, data, successCallback, errorCallback) {
    $.ajax({
        url: url,
        data: data,
        dataType: "JSON",
        async: false,
        success: function (result) {
            successCallback(result);
        },
        error: function (error) {
            errorCallback(error)
        },
        beforeSend: function () {
            $('#wait').show();
        },
        complete: function () {
            $('#wait').hide();
        }
    });
}