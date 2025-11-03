$(document).ready(function () {
    
    var con = new Connection();
    function LoginUserDetails() {
        $.ajax({
            type: "GET",
            url: "/OxyzenCRM/GetLoginUserDetail",
            data: {},
            async: false,
            success: function (response) {

                var LoginFeedChannelID = response.LoginFeedChannelID;
                var obj = {
                    "App_Name": "Grapevine", "Key_Set_Name": "Grapevine", "Publish_Key": "Pub-1",
                    "Subscribe_Key": "Sub-1", "Secret_Key": "Secret-1", "FeedChannelID": LoginFeedChannelID
                };
                con.connect(obj);
                
            }
        });
    }

    
    LoginUserDetails();
    con.addListner({
            message: function (m,status) {
                var msg = m.message;
                log(msg+", sender "+m.publisher);
            },
            signal: function (m, status) {

            },
            presence: function (e, status) {
                var result = e;
                log(result);
            }
        });
    function log(s) {
        $("#logOutput").after("<p>" + s + "</p>");

    }

    $(document).on("click", ".btnSubscribe", function () {
        var text = $("#inputMessage").val();
        var btnType = $(this).attr("btnType");
        if (btnType == "Subscribe") {
            con.subscribe({
                channels: [text],
                WithPresence:true
            });
        }
        else {
            con.unsubscribe({
                channels: [text]
            });
        }

    });

    $(document).on("click", ".btnHereNow", function () {
        var text = $("#inputMessage").val();
        var channels = [text];

        con.herenow(channels).then((response) => {
            if (response) {
                alert("yes");
            }
        }).then((status) => {

        })
    });
    $(document).on("click", ".setState", function () {
        var text = $("#inputMessage").val();
        var channels = [text];
        con.setState({
            channels: channels,
            state: {
                state: "busy",
                mood: "Busy",
                online: true,
            }
        }).then((response) => {
            if (response) {
                alert("yes");
            }
        })
    });
    $(document).on("click", ".GetState", function () {
        var text = $("#inputMessage").val();
        var channels = [text];
        con.getState({
            channels: channels,
            
        }).then((response) => {
            if (response) {
                alert("yes");
            }
        })
    })


    $(document).on("click", "#sendMsgButton", function () {
        var msg = $("#txtMsg").val();
        var Channel = $("#inputMessage").val();
        var obj = { "channels": [Channel], "message": msg };
        //con.signal(obj);
        con.publish(obj);
    });
    
    
})