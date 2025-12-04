
$(function () {

    $('#begeniModal').on('show.bs.modal', function (e) {

        var btn = $(e.relatedTarget);
        var fotoid = btn.data("foto-id");
        $("#modal_body3").load("/Begeni/BegeniListe/" + fotoid);
    })

});



    $(function () {

        var fotoids = [];
        $("div[data-foto-id]").each(function (i, e) {
        fotoids.push($(e).data("foto-id"));
    });

        $.ajax({
        method: "POST",
            url: "/Begeni/BegenileriGetir/",
            data: {ids: fotoids }
        }).done(function (data) {

            if (data.result != null && data.result.length > 0) {
                for (var i = 0; i < data.result.length; i++) {
                    var id = data.result[i];
                    var likedfoto = $("div[data-foto-id=" + id + "]");
                    var btn = likedfoto.find("button[data-liked]");
                    var span = btn.find("span.like-star");

                    btn.data("liked", true);
                    span.removeClass("glyphicon-heart-empty");
                    span.addClass("glyphicon-heart");
                }
            }

        }).fail(function () {

    });

        $("button[data-liked]").click(function () {
            var btn = $(this);
            var liked = btn.data("liked");
            var fotoid = btn.data("foto-id");
            var spanStar = btn.find("span.like-star");

            $.ajax({
        method: "POST",
                url: "/Begeni/BegenmeyiAyarla/",
                data: {"fotoid": fotoid, "liked": !liked }
            }).done(function (data) {

                if (data.hasError) {
        alert(data.errorMessage);
    }
                else {
        liked = !liked;
    btn.data("liked", liked);

                    spanStar.removeClass("glyphicon-heart-empty");
                    spanStar.removeClass("glyphicon-heart");

                    if (liked) {
        spanStar.addClass("glyphicon-heart");
    }
                    else {
        spanStar.addClass("glyphicon-heart-empty");
    }


                }

                }).fail(function () {
        alert("Sunucu ile bağlantı kurulamadı.");
    })
        });

    });

