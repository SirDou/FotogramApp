//$(function () {
//    $("#divHesapSil").on("click", ".btnHesapSil", function () {
//        if (confirm("Hesabınız Silinsin mi? (Hesap Silme İşleminin Geri Dönüşü Yoktur)")) {
//            var id = $(this).data("id");
//            $.ajax({
//                type: "GET",
//                url: "/Kullanici/HesabiSil/" + id,
//                success: function () {
//                    setTimeout(function () {
//                        window.location = "http://localhost:49883/Home/Index";
//                    }, 250);

//                }
//            });
//        }
//    });
//});

$(function () {
    $("#divHesapSil").on("click", ".btnHesapSil", function () {
        var btn = $(this);
        bootbox.confirm("Hesabınız Silinsin mi? (Hesap Silme İşleminin Geri Dönüşü Yoktur)", function (result) {
            if (result) {
                var id = btn.data("id");
                $.ajax({
                    type: "GET",
                    url: "/Kullanici/HesabiSil/" + id,
                    success: function () {
                        setTimeout(function () {
                            window.location = "http://localhost:49883/Home/Index";
                        }, 250);

                    }
                });
            }
        })
    });
});