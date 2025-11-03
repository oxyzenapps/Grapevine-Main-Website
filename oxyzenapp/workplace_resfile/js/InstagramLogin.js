
$(document).on("click", ".ConnectSocialMedia", function () {
    var social_media_name = $(this).attr("social_media_name");
    if (social_media_name == "Instagram") {
        loginWithInstagram();
    }
    else if (social_media_name =="Threads") {
        loginWithThreads();
    } 

});

function loginWithInstagram() {

    $.ajax({
        type: "GET",
        url: "/Instagram/Login",
        data: {},
        async: false,
        success: function (response) {
            window.location.href = response;
        }
    });
    //window.location.href = backendBase + '/Instagram/Login';
}

function loginWithThreads() {

    $.ajax({
        type: "GET",
        url: "/Threads/Login",
        data: {},
        async: false,
        success: function (response) {
            window.location.href = response;
        }
    });
    //window.location.href = backendBase + '/Instagram/Login';
}