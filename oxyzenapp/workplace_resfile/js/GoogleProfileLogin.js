$(document).on("click", ".ConnectSocialMedia", function () {
    var social_media_name = $(this).attr("social_media_name");
    if (social_media_name == "Google Profile") {
        $.ajax({
            type: "GET",
            url: "/Grapevine/GoogleLogin",
            async: false,
            data: { LoginType :"Google Profile"},
            success: function (response) {
                window.location.href = response;
            }
        });
    }
   

});