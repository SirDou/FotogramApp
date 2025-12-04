
    var fotoid = -1;
    var yorumlarBodyId = "#yorumlarBody";

    $(function () {

        $('#yorumlarModal').on('show.bs.modal', function (e) {

            var btn = $(e.relatedTarget);
            fotoid = btn.data("foto-id");
            $(yorumlarBodyId).load("/Yorum/YorumListe/" + fotoid);

        })

    });

    function doComment(btn, e, commentid, spanid) {

        var button = $(btn);
        var mode = button.data("edit-mode");

        if (e === "edit_clicked") {

            if (!mode) {
        button.data("edit-mode", true);
    button.removeClass("btn-warning");
                button.addClass("btn-success");
                var btnSpan = button.find("span");
                btnSpan.removeClass("glyphicon-edit");
                btnSpan.addClass("glyphicon-ok");

                $(spanid).addClass("editable");
                $(spanid).attr("contenteditable", true);
                $(spanid).focus();
            }
            else {
        button.data("edit-mode", false);
    button.addClass("btn-warning");
                button.removeClass("btn-success");
                var btnSpan = button.find("span");
                btnSpan.addClass("glyphicon-edit");
                btnSpan.removeClass("glyphicon-ok");

                $(spanid).removeClass("editable");
                $(spanid).attr("contenteditable", false);

                var txt = $(spanid).text();

                $.ajax({
        method: "POST",
                    url: "/Yorum/YorumGuncelle/" + commentid,
                    data: {text: txt }
                }).done(function (data) {

                    if (data.result) {
        //yorumlar partial tekrar yüklenir
        $(yorumlarBodyId).load("/Yorum/YorumListe/" + fotoid);
    }
                    else {
        alert("Yorum güncellenemedi.");
    }

                }).fail(function () {
        alert("Sunucu ile bağlantı kurulamadı.");
    });
            }

        }
        else if (e === "delete_clicked") {
            var dialog_res = confirm("Emin misiniz?");
            if (!dialog_res) return false;

            $.ajax({
        method: "GET",
                url: "/Yorum/YorumSil/" + commentid
            }).done(function (data) {

                if (data.result) {
        //yorumlar partial tekrar yüklenir
        $(yorumlarBodyId).load("/Yorum/YorumListe/" + fotoid);
    }
                else {
        alert("Yorum silinemedi.");
    }

            }).fail(function () {
        alert("Sunucu ile bağlantı kurulamadı.");
    });
        }
        else if (e === "new_clicked") {

            var txt = $("#new_comment_text").val();

            $.ajax({
        method: "POST",
                url: "/Yorum/YorumEkle/",
                data: {"text": txt, "fotoid": fotoid }
            }).done(function (data) {

                if (data.result) {
        //yorumlar partial tekrar yüklenir
        $(yorumlarBodyId).load("/Yorum/YorumListe/" + fotoid);
    }
                else {
        alert("Yorum eklenemedi.");
    }

            }).fail(function () {
        alert("Sunucu ile bağlantı kurulamadı.");
    });

        }

    }

