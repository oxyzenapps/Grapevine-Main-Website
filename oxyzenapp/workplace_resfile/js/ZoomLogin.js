
$(document).on("click", ".ConnectSocialMedia", function () {
    var social_media_name = $(this).attr("social_media_name");
    if (social_media_name == "Zoom") {
        $.ajax({
            type: "GET",
            url: "/Zoom/Login",
            data: {},
            async: false,
            success: function (response) {
                window.location.href = response;
            }
        });
    }

});

function CreateZoomMeetingAsync(accessToken,topic,duration,password) {
    $.ajax({
        type: "GET",
        url: "/Zoom/CreateZoomMeetingAsync",
        data: { accessToken: accessToken, topic: topic, duration: duration, password: password },
        async: false,
        success: function (response) {
            var result = JSON.parse(response);
        }
    })
}