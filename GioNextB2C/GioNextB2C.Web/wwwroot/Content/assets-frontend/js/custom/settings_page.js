/*Settings.cshml sayfası için kullanılacak js dosyasıdır*/

$(document).ready(function () {
    $("#settingsForm").submit(function (event) {
        if ($('#KartIleOdeme option:selected').val() == 'false' &&
            $('#HavaleIleOdeme option:selected').val() == 'false' &&
            $('#KapidaOdeme option:selected').val() == 'false') {
            toastAlert.error("Hata!", CONSTANTS.ODEME_YONTEMI_SECIMI_HATA);
            event.preventDefault();
        }
        else if ($('#HavaleIleOdeme option:selected').val() == 'true') {
            rest.get("checkAnyBank", {}, function (response) {
                if (response == false) {
                    toastAlert.error("Hata!", CONSTANTS.HAVALE_ILE_ODEME_HATA);
                    event.preventDefault();
                }
            }, function () { });
        }

        var pattern = /^((https):\/\/)/;
        var siteAddressValue = $("#SiteAddress").val();
        if (siteAddressValue.length > 0 && !pattern.test(siteAddressValue)) {
            toastAlert.error("Hata!", CONSTANTS.SITE_ADRESI_HATA);
            event.preventDefault();
        }
    });
});