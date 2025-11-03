app.controller("ChatMessageController", function ($scope, $http, $timeout, $filter, $compile, ChatMessageFactory) {
    $scope.LogUserDetail = { ContactID: "", AgencyID: "", DevelperID: "", EntityFeedChannelID: "", LoginFeedChannelID: "" };
    var chat_pubnub = new grapevine_io();
    function LoginUserDetails() {
        $.ajax({
            type: "GET",
            url: "/OxyzenCRM/GetLoginUserDetail",
            data: {},
            async: false,
            success: function (response) {
                //ContactID: "APL-5"
                //EntityID: "IND-MUM-00002"
                //EntityTypeID: "2"

                $scope.LogUserDetail.ContactID = response.ContactID;
                $scope.LogUserDetail.EntityFeedChannelID = response.EntityFeedChannelID;
                $scope.LogUserDetail.LoginFeedChannelID = response.LoginFeedChannelID;
                $("#user_FeedChannelID").val($scope.LogUserDetail.LoginFeedChannelID);
                var LoginFeedChannelID = response.LoginFeedChannelID;
                var obj = {
                    "App_Name": "Grapevine", "Key_Set_Name": "Grapevine", "Publish_Key": "Pub-1",
                    "Subscribe_Key": "Sub-1", "Secret_Key": "Secret-1", "FeedChannelID": LoginFeedChannelID
                };
                chat_pubnub.connect(obj);

            }
        })
    }
    LoginUserDetails();
    chat_pubnub.addListener({
        connected: function () {
            alert("Message js");
        },
        message: function (m, status) {
            
            var isForMe = false;
            var currentTime = GetTime();
            pubnub_FeedChannelID = m.channel.split(".");
            var UserFeedChannelID = "";
            var User_FeedChannelID = $scope.LogUserDetail.LoginFeedChannelID;
            $.each(pubnub_FeedChannelID, function (i) {
                if (User_FeedChannelID == pubnub_FeedChannelID[i]) {
                    isForMe = true;
                }
            });
            var FeedChannelID2 = "";
            var following = false;
            if (m.channel.indexOf(".") == -1) {
                FeedChannelID2 = m.channel;
                following = GetFollowingGroupStatus(m.channel) > 0;
            }
            else {
                var Channel = m.channel.split(".");
                var index = Channel.findIndex(x => x == User_FeedChannelID);

                if (index == 1) {

                    FeedChannelID2 = Channel[index - 1];
                }
                else if (index != -1) {

                    FeedChannelID2 = Channel[index + 1];
                }
                following = Channel.findIndex(x => x == User_FeedChannelID) > -1;
            }
            var IsBlocked = crm_Feed_IsBlockedForMessage(User_FeedChannelID, FeedChannelID2);
            if (following && (m.publisher == User_FeedChannelID || IsBlocked == 0)) {
                if (!$("#grapevine_videocall").hasClass("open")) {
                    if (m.channel != "global-channel" && m.channel.indexOf("$webRTC") == -1 && m.channel.indexOf("LV.") == -1) {
                        //hideTypingIndicator(); // When a message has been sent, hide the typing indicator

                        if (m.message.indexOf("~") != -1) {
                            var FeedID = m.message.split("~");
                            var msg = FeedID[1];
                            var Reply = "";
                            var MessageLiked = "";
                            if (FeedID.length == 3) {
                                Reply = "Reply";
                            }


                            FeedID = FeedID[0];
                            if (msg == undefined) {
                                msg = FeedID[0];
                            }

                            msg = htmlForTextWithEmbeddedNewlines(msg);
                            var ContactID = $("#SendMessage").attr("sendToFeedChannelGroupID");

                            if (msg != undefined
                                && msg != "Forward"
                                && msg != "Video Recording"
                                && msg != "Current Location"
                                && msg != "Location"
                                  && msg != "LiveLocation"
                                && msg != "LiveLocationEnded"
                                && msg != "Contact"
                                && msg != "Document"
                                && msg != "Audio"
                                && msg != "images"
                                && msg != "Record Audio"
                                && msg != "Message Liked"
                                && !validURL(msg)) {
                                var groupFeedChannelID = "";
                                var FeedChannelID = "";
                                var group_user_detail = '';
                                var UserDetail = GetUserName(m.publisher);
                                if (m.channel.indexOf(".") != -1) {
                                    var channels = m.channel.split(".");
                                    var index = channels.findIndex(x => x == User_FeedChannelID);

                                    if (index == 1) {

                                        FeedChannelID = channels[index - 1];
                                    }
                                    else {

                                        FeedChannelID = channels[index + 1];
                                    }
                                    group_user_detail = "";

                                }
                                else {
                                    FeedChannelID = m.channel;
                                    isFollowing = GetFollowingGroupStatus(FeedChannelID);

                                    group_user_detail = ' <div class="d-flex   paddinglr5px padding2pxtb">';
                                    if (m.publisher != User_FeedChannelID) {
                                        group_user_detail = group_user_detail + '<img src="' + UserDetail.Profile_Pic + '" class="msgUserProfile">'
                                    }
                                    group_user_detail = group_user_detail + '<span class="red-text fg1">' + UserDetail.full_name.trim() + '</span>';

                                    if (m.publisher == User_FeedChannelID) {
                                        group_user_detail = group_user_detail + '<img src="' + UserDetail.Profile_Pic + '" class="msgUserProfile">';
                                    }
                                    group_user_detail = group_user_detail + ' </div>';

                                }
                                if (Reply == "Reply") {
                                    $scope.GetAllMessages(FeedChannelID, "0", "1", "", "0", "0", Reply);
                                    return;
                                }

                                var GroupDetail = GetUserName(FeedChannelID);

                                if (m.publisher == User_FeedChannelID) {


                                    if ($(".comp_msg[id='msgref_" + FeedID + "']").length > 0) {
                                        $scope.GetAllMessages(FeedChannelID, "0", "1", "", "0", "0");
                                    }
                                    else {
                                        var text_msg = msg;
                                        msg = '<div class="comp_msg" id="msgref_' + FeedID + '" feedbycontactid="' + UserDetail.FeedChannelParticipantGroupID + '">' +
                                            '<div class="mymsg right-align"><div class="sender msg emojibox" reactfrom="Messages" feedobjecttype="Text" commentid="0" feedid="' + FeedID + '" myfeeds="1" reaction="no_reaction">             ' +
                                            '       <div class="d-flex   paddinglr5px padding2pxtb" feedid="' + FeedID + '">' +
                            '<div class="mr10px">';
                                        if (GroupDetail.ParticipantTypeID != "1") {
                                            msg = msg + '<a href="#!" class="modal-trigger grey-text right-align text-darken-1 f10px text_ellipse1lines set_user_chat_to_add">You</a>';
                                        }


                                        msg = msg + '<span class="seemore_container" feedbycontact_name="' + UserDetail.full_name.trim() + '" feedbyfeedchannelid="' + User_FeedChannelID + '" feedid="' + FeedID + '">' +
                                    '<span class="seemore_text chat_mymsg" feedid="' + FeedID + '" seemore_dotpoint="12" seemore_maxheight="201.797" style="-webkit-line-clamp: 12;max-height: 201.797px;">' + text_msg + '</span>' +
                                    '<span class="bold4 blue-text f13px paddinglr5px brds5px waves-effect ml5pxminus seemore_btn " toggle-text="See Less">See More</span>' +
                                '</span>' +
                            '</div>';
                                        if (GroupDetail.ParticipantTypeID != "1") {
                                            msg = msg + '<img src="' + UserDetail.Profile_Pic + '" class="msgUserProfile">';
                                        }
                                        msg = msg + '</div>' +
    '</div><div class="right-align"><div class="d-flex just_fend">                    <div class="msg_status" feedid="' + FeedID + '">' +
                            '<span starmsg="0" class="fa fa-star d-none-im"></span>' +
                            '<span>' + currentTime + '</span>' +
                        '</div>' +
                                '<span msgstatus="delivered"></span>' +
    '</div></div></div></div>';

                                        $("#AllMessages").append(msg);
                                        scrollToElement($('#teammessages .mymsg '));

                                    }

                                    if ($(".MessageThroughNoti[ChannelName='" + m.channel + "']").length > 0) {
                                        $(".MessageThroughNoti[ChannelName='" + m.channel + "']").append("<div class='d-flex alignv padding5px10px gotofeedsgroup'FeedID='" + FeedID + "' type='Feed' ParticipantTypeID='" + UserDetail.ParticipantTypeID + "' FeedChannelBanner='" + UserDetail.Cover_Photo + "' FeedChannelID='" + UserDetail.FeedChannelID + "' feedchannellogo='" + UserDetail.Profile_Pic + "' feedchanneltitle='" + UserDetail.full_name.trim() + "' feedchannelgroupid='" + UserDetail.ContactID + "'>" +
                                        "<img src='" + UserDetail.Profile_Pic + "' alt_firstleter='" + UserDetail.full_name.trim().substring(0, 1) + "' height='40' width='40' class='circle coversize vam mr8px'>" +
                                        "<div class='fg1'>" +
                                        " <div class='bold f13px black-text'>" + UserDetail.full_name + "</div>" +
                                        "<div class='bold f12px grey-text'>" + msg + "</div>" +
                                        " </div>" +
                                        "</div>");

                                    }


                                }
                                else {
                                    $(".sender").next().find("[msgstatus]").attr("msgstatus", "seen");
                                    var text_msg = msg;
                                    msg = '<div class="comp_msg ng-scope" mday="Today" id="msgref_' + FeedID + '" feedbycontactid="' + UserDetail.FeedChannelParticipantGroupID + '">' +
                                        '<div class="mymsg left-align"><div class="receiver msg emojibox" reactfrom="Messages" feedobjecttype="Text" commentid="0" feedid="' + FeedID + '" myfeeds="0" reaction="no_reaction"> ' +
                                        '                   <div class="d-flex   paddinglr5px padding2pxtb" feedid="' + FeedID + '">';
                                    if (GroupDetail.ParticipantTypeID != "1") {
                                        msg = msg + '<img src="' + UserDetail.Profile_Pic + '" class="msgUserProfile">';
                                    }
                                    msg = msg + '<div class="mr10px">';
                                    if (GroupDetail.ParticipantTypeID != "1") {
                                        msg = msg + '<a href="#addmsg_dailog" feedchannelid="' + UserDetail.FeedChannelID + '" class="modal-trigger grey-text text-lighten-5 f10px text_ellipse1lines set_user_chat_to_add"> ' + UserDetail.full_name.trim() + '</a>';
                                    }

                                    msg = msg + '<span class="seemore_container" feedbycontact_name="' + UserDetail.full_name.trim() + '" feedbyfeedchannelid="' + UserDetail.FeedChannelID + '" feedid="' + FeedID + '">' +
                                    '<span class="seemore_text chat_mymsg" feedid="' + FeedID + '" seemore_dotpoint="12" seemore_maxheight="201.797" style="-webkit-line-clamp: 12;max-height: 201.797px;">' + text_msg + '</span>' +
                                    '<span class="bold4 blue-text f13px paddinglr5px brds5px waves-effect ml5pxminus seemore_btn " toggle-text="See Less">See More</span>' +
                                '</span>' +
                            '</div>' +
                        '</div>' +
    '</div><div class="left-align"><div class="d-flex">                    <div class="msg_status" feedid="' + FeedID + '">' +
                            '<span starmsg="0" class="fa fa-star d-none-im"></span>' +
                            '<span>' + currentTime + '</span>' +
                        '</div>' +
    '</div></div></div></div>';

                                    $("#AllMessages").append(msg);
                                    scrollToElement($('#teammessages .mymsg '));
                                    if ($(".MessageThroughNoti[ChannelName='" + m.channel + "']").length > 0) {
                                        $(".MessageThroughNoti[ChannelName='" + m.channel + "']").append("<div class='d-flex alignv padding5px10px gotofeedsgroup'FeedID='" + FeedID + "' type='Feed' ParticipantTypeID='" + GroupDetail.ParticipantTypeID + "' FeedChannelBanner='" + GroupDetail.Cover_Photo + "' FeedChannelID='" + GroupDetail.FeedChannelID + "' feedchannellogo='" + GroupDetail.Profile_Pic + "' feedchanneltitle='" + GroupDetail.full_name.trim() + "' feedchannelgroupid='" + GroupDetail.ContactID + "'>" +
                                        "<img src='" + UserDetail.Profile_Pic + "' alt_firstleter='" + UserDetail.full_name.trim().substring(0, 1) + "' height='40' width='40' class='circle coversize vam mr8px'>" +
                                        "<div class='fg1'>" +
                                        " <div class='bold f13px black-text'>" + UserDetail.full_name + "</div>" +
                                        "<div class='bold f12px grey-text'>" + msg + "</div>" +
                                        " </div>" +
                                        "</div>");
                                        window.location.href = "intent://InComingMessageNotification#Intent;scheme=http;";
                                    }
                                }
                            }
                            else {
                                $.each(pubnub_FeedChannelID, function (i) {
                                    if (User_FeedChannelID != pubnub_FeedChannelID[i]) {
                                        $scope.GetAllMessages(pubnub_FeedChannelID[i], "0", "1", "", "0", "0");

                                    }
                                });

                            }
                        }


                    }
                }
                else {

                    $.each(pubnub_FeedChannelID, function (i) {
                        if (User_FeedChannelID != pubnub_FeedChannelID[i]) {
                            VideoCallMessages(pubnub_FeedChannelID[i], "0", "1", "", "0", "");
                        }
                    });


                }

            }
        },
        signal: function (m, status) {

        },
        presence: function (e, status) {
            var result = e;
            log(result);
        }
    });
    function GetTime() {
        var result = "";
        $.ajax({
            type: "GET",
            url: "/workplace/GetTime",
            data: {},
            async: false,
            success: function (response) {
                result = response;
            }
        });
        return result;
    }
    function validURL(str) {
        var pattern = new RegExp('^(https?:\\/\\/)?' + // protocol
          '((([a-z\\d]([a-z\\d-]*[a-z\\d])*)\\.)+[a-z]{2,}|' + // domain name
          '((\\d{1,3}\\.){3}\\d{1,3}))' + // OR ip (v4) address
          '(\\:\\d+)?(\\/[-a-z\\d%_.~+]*)*' + // port and path
          '(\\?[;&a-z\\d%_.~+=-]*)?' + // query string
          '(\\#[-a-z\\d_]*)?$', 'i'); // fragment locator
        return !!pattern.test(str);
    }
    function GetUserName(FeedChannelID) {
        var result = "";

        $.ajax({
            type: "GET",
            url: "/workplace/GetUserDetailOverFeedChannelID",
            data: { FeedChannelID: FeedChannelID },
            async: false,
            success: function (response) {
                result = response;
            }
        });
        return result;
    }
    function htmlForTextWithEmbeddedNewlines(text) {
        var htmls = [];
        var lines = text.split(/\n/);

        var tmpDiv = jQuery(document.createElement('div'));
        for (var i = 0; i < lines.length; i++) {
            htmls.push(tmpDiv.text(lines[i]).html());
        }
        return htmls.join("<br>");
    }
    function crm_Feed_IsBlockedForMessage(FeedChannelID1, FeedChannelID2) {
        var result = "";
        $.ajax({
            type: "GET",
            url: "/workplace/crm_Feed_IsBlockedForMessage",
            data: { FeedChannelID1: FeedChannelID1, FeedChannelID2: FeedChannelID2 },
            async: false,
            success: function (response) {
                result = response;
            }
        });
        return result;
    }
    function GetFollowingGroupStatus(FeedChannelID) {
        var result = "";
        $.ajax({
            type: "GET",
            url: "/workplace/GetFollowingGroupStatus",
            data: { FeedChannelID: FeedChannelID },
            async: false,
            success: function (response) {
                result = response;
            }
        });
        return result;
    }
    $(document).on("click", ".gotofeedsgroup", function (e) {
        var buttonname = $(".GetAllGroups.selected").attr("buttonname");
        var type = $(this).attr("type");
        var isBlocked = $(this).attr("isBlocked");
        if (buttonname == undefined) {
            buttonname = $(this).attr("MessageType");
        }
        if (type == "Feed") {
            buttonname = "Messages";
        }
        var User_FeedChannelID = $scope.LogUserDetail.LoginFeedChannelID;
        if (buttonname == "Messages" || type == "videocallbutton") {
            $(".pageloader").removeClass("showloader");
            var FeedChannelID = $(this).attr("FeedChannelID");
            var btnType = $(this).attr("btnType");

            var FeedChannelLogo = "";
            var FeedChannelGroupID = "";

            var FeedChannelTitle = "";
            var participanttypeid = "";
            var FeedChannelBanner = "";
            ChatMessageFactory.GetUserDetailOverFeedChannelID(FeedChannelID).then(function mySuccess(response) {
                FeedChannelTitle = response.full_name;
                FeedChannelGroupID = response.FeedChannelParticipantGroupID;
                FeedChannelLogo = response.Profile_Pic;
                participanttypeid = response.ParticipantTypeID;
                FeedChannelBanner = response.Cover_Photo;
                if (btnType == "JoinGroup") {
                    var LoginContactID = $("#customer_applicant").val();

                }

                else {
                    $(".msgchatcontentbox").removeClass("d-none");
                    $("#SingleHeader").removeClass("d-none");
                    $("#SingleHeader").removeClass("hide");
                    $("#GroupHeader").addClass("d-none");
                    $("#GroupHeader").addClass("hide");
                    $(".SendContactToUser").removeClass("d-none");
                    $(".SendContactToUser").removeClass("hide");
                    $("#BroadcastHeader").addClass("d-none");
                    $("#BroadcastHeader").addClass("hide");
                    $("#PageHeader").addClass("d-none");
                    $("#PageHeader").addClass("hide");
                    $scope.GetUserInfo(FeedChannelGroupID);

                    $scope.crm_get_feed_getcommongroups(User_FeedChannelID, FeedChannelID);
                    $(".ShareChatProfile").attr("href", "intent://ShareToAnother&https://www.grapevine.work/workplace/User_Profile?FeedChannelID=" + FeedChannelID + "#Intent;scheme=https;");
                    if (isBlocked == "0") {
                        var html = $(".BlockHtmlPopUp").html();
                        html = html.replace("Unblock", "Block");
                        $(".BlockHtmlPopUp").html(html);
                        $($(".BlockChatUserForMessage")[0]).attr("block", "Block");
                        $($(".BlockChatUserForMessage")[0]).html("Block");
                        $(".BlockChatUserForMessage[block='Report_Block']").removeClass("hide");
                    }
                    else {
                        var html = $(".BlockHtmlPopUp").html();
                        html = html.replace("Block", "Unblock");
                        $(".BlockHtmlPopUp").html(html);
                        $($(".BlockChatUserForMessage")[0]).attr("block", "Unblock");
                        $($(".BlockChatUserForMessage")[0]).html("Unblock");
                        $(".BlockChatUserForMessage[block='Report_Block']").addClass("hide");
                    }
                }

                $(".MessageBoxUserProfilePic").attr("FeedChannelID", FeedChannelID);
                $(".MessageBoxUserProfilePic").attr("src", FeedChannelLogo);
                $(".MessageBoxUserProfilePic").attr("alt_firstleter", FeedChannelTitle.trim().substring(0, 1));
                $(".MessageBoxUserProfileName").attr("Name", FeedChannelTitle);
                $(".MessageBoxUserProfileName").html(FeedChannelTitle);
                $("#SendMessage").attr("sendToFeedChannelID", FeedChannelID);
                $(".StartVideoCall").attr("FeedChannelID", FeedChannelID);
                $(".StartAudioCall").attr("FeedChannelID", FeedChannelID);
                $("#SendMessage").attr("sendToFeedChannelGroupID", FeedChannelGroupID);
                $("#SendMessage").attr("participanttypeid", participanttypeid);
                $("#SendMessage").removeAttr("sendToCustomListID");
                $("#SendMessage").attr("isBlocked", isBlocked);
                MuteNotificationCnt = 0;
                

                var pubnubchannel = "";
                if (parseInt(FeedChannelID) > parseInt(User_FeedChannelID)) {
                    pubnubchannel = User_FeedChannelID + "." + FeedChannelID;
                }
                else {
                    pubnubchannel = FeedChannelID + "." + User_FeedChannelID;
                }
                if (participanttypeid == "9" || participanttypeid == "7") {
                    pubnubchannel = FeedChannelID;
                }

                ChatMessageChannel = pubnubchannel;
                pubnub_FeedChannelID = pubnubchannel;
                $("#typingstatus").addClass("d-none");
                $(".PostFloat_Participant[btnType!='plus_btn']").hide();
                chat_pubnub.subscribe({ channels: [pubnubchannel], withPresence: false });
                var href = "intent://getcontacts&FriendFeedChannelID=" + FeedChannelID + "&UserFeedChannelID=" + User_FeedChannelID + "&PubnubChannel=" + pubnub_FeedChannelID + "#Intent;scheme=https";
                //alert(href);
                $(".SendContactToUser").attr("href", href);
                if (!$(this).hasClass("user_info")) {
                    $scope.GetAllMessages(FeedChannelID, "0", "1", "", "0", "0");
                    $("#teammessages").modal({
                        onOpenEnd: function (modal, trigger) {
                            var msg_bottom = setInterval(function () {
                                if ($("#teammessages").hasClass("msgdataloaded")) {
                                    $("#teammessages").scrollTop(112000000);
                                    setTimeout(dom_pxvalue, 10)
                                    $("#teammessages").removeClass("msgdataloaded");
                                    $("#teammessages").addClass("nowMsgreadyforloadnewmsg");
                                    clearInterval(msg_bottom);
                                }
                            }, 1);
                        },
                        onCloseEnd: function (modal, trigger) {
                            setTimeout(stopSelfaudio, 10)
                        }
                    });
                    $("#teammessages").modal("open");
                }
                else {
                    if (participanttypeid == "1") {
                        $("#userchat_userinfo").modal("open");
                    }
                    
                }


                //if (isBlocked == 0) {
                //    getOnlineStatus(pubnubchannel, FeedChannelID);
                //}
            });
        }
    });
    $scope.GetAllMessages = function (FeedChannelID, SearchID, PageNo, SearchString, CustomFriendListID, FeedID, type) {
        var MediaLinksDocsObjectID = "0";
        //FeedID = 9033245;
        //type="Reply";
        ChatMessageFactory.GetAllMessages(FeedChannelID, SearchID, PageNo, SearchString, CustomFriendListID, FeedID, MediaLinksDocsObjectID).then(function mySuccess(response) {
            result = $compile(response.replace(/\*([^*]+)\*/g, "<b style='font-weight: 600;'>$1</b>"))($scope);;
            if (PageNo != "1") {
                if (response != "No Record") {
                    $("#AllMessages msgloader").remove();
                    $("#AllMessages").prepend(result);
                    //MessageFeedLocation()
                    $("#teammessages").removeClass("onscrollmsgloading bottomloader");
                    $(".w100_parent").parent().addClass("w100");
                    staymsg();
                }

            }
            else {
                if (FeedID != "0") {
                    if (type == "Reply") {
                        $("#AllMessages").prepend(result);
                        //MessageFeedLocation();

                    }
                    else {
                        $("#InfoMessage").html(result);
                        $(".w100_parent").parent().addClass("w100");
                        scrollToElement($('#teammessages .mymsg '))
                    }

                }
                else {
                    $("#AllMessages").html(result);
                    $(".w100_parent").parent().addClass("w100");
                    //MessageFeedLocation();
                    scrollToElement($('#teammessages .mymsg '))

                }
            }
            if (!$("#teammessages").hasClass("msgdataloaded")) {
                $("#teammessages").addClass("msgdataloaded");

            }


            //BindJsForHold();
            setTimeout(function () {
                seemoretext()
                dom_pxvalue();
                $('.materialboxed').materialbox();
            }, 500)
        });
    }

    $(document).on("click", "#SendMessage", function (e) {
        $("#SendMessage").addClass("disabled");

        PostFeed("SendMessage");

        e.stopImmediatePropagation();
    });
    function PostFeed(SendType, userPlace, userLocalityID, userLatitude, userLongitude) {
        var TextMessage = $("#TextMessage").val();

        var FeedID = $("#TextMessage").parent().find(".s_r_msgbox").attr("FeedID");
        var User_FeedChannelID = $scope.LogUserDetail.LoginFeedChannelID;
        var FeedChannelID = $("#SendMessage").attr("sendToFeedChannelID");
        var CustomListID = $("#SendMessage").attr("sendToCustomListID");
        var FeedChannelGroupID = $("#SendMessage").attr("sendToFeedChannelGroupID");
        var pubnubchannel = "";
        var FeedVisibilityID = "4";

        if (CustomListID != undefined) {
            FeedChannelID = "0";
            FeedChannelGroupID = "0";
            FeedVisibilityID = "8";
            pubnubchannel = CustomListID;

        }
        else {
            var i_can_msg = user_CanMessage(FeedChannelID);

            if (parseInt(FeedChannelID) > parseInt(User_FeedChannelID)) {
                pubnubchannel = User_FeedChannelID + "." + FeedChannelID;
            }
            else {
                pubnubchannel = FeedChannelID + "." + User_FeedChannelID;
            }

        }

        var FeedObjectTypeID = "1";
        var FeedObjectFilePath = "";
        var FeedByID = "1";

        var ApplicationFeedEventType_ID = "1";
        var Target_ID = "1";
        var BOTID = "0";
        var FeedByContactid = "";
        var Type = "MeesageFeed";
        var ParticipantTypeID = $("#SendMessage").attr("participanttypeid");
        if (ParticipantTypeID == undefined) {
            ParticipantTypeID = "0";
        }
        if ((ParticipantTypeID != "1" && ParticipantTypeID != "0") && CustomListID == undefined) {
            pubnubchannel = FeedChannelID;
        }
        var isBlocked = crm_Feed_IsBlockedForMessage(User_FeedChannelID, FeedChannelID);
        if (TextMessage != "") {
            if (FeedID != undefined && FeedID != null && FeedID != "") {
                var ReplyPrivate = $("#TextMessage").parent().find(".s_r_msgbox").attr("ReplyPrivate");
                var feedbyfeedchannelid = "";
                var VisibilityID = "4";
                if (ReplyPrivate != undefined) {
                    feedbyfeedchannelid = $(".chat_mymsg[FeedID='" + FeedID + "']").attr("feedbyfeedchannelid");
                    VisibilityID = "6";
                    feedbyfeedchannelid = User_FeedChannelID + "," + feedbyfeedchannelid;
                }
                if (CustomListID == undefined || CustomListID == "" || CustomListID == "0") {
                    TextMessage = TextMessage + "~Reply";

                    SendMessage(pubnubchannel, TextMessage, FeedID);


                }
                TextMessage = TextMessage.replace("~Reply", "");
                Insert_Crm_Feed_Share(FeedID, FeedChannelID, TextMessage, VisibilityID, feedbyfeedchannelid);
                $(".msgeditheader").css("display", "none");
                $(".userchatheader").css("display", "flex");
            }
            else {
                if (TextMessage.match(/^http([s]?):\/\/.*/)) {
                    FeedObjectTypeID = "15";

                }
                FeedID = get_sequence_FeedID(1);
                if (CustomListID == undefined || CustomListID == "" || CustomListID == "0") {

                    SendMessage(pubnubchannel, TextMessage, FeedID);


                }
                crm_Insert_Feed_Post(FeedChannelID, "0", TextMessage, FeedObjectTypeID, FeedByID, FeedVisibilityID, ApplicationFeedEventType_ID, Target_ID, BOTID, FeedByContactid, "", Type, "", "", "1", "Text", "0", "0", CustomListID, FeedID, "1");
            }



            if (ParticipantTypeID == "7" || ParticipantTypeID == "9" || ParticipantTypeID == "15") {
                if (TextMessage != "") {
                    SendMessageNotification(User_FeedChannelID, pubnubchannel, TextMessage, "", FeedID, "0");

                }

            }
            else {

                if (CustomListID != undefined && (isBlocked == "0" || isBlocked == undefined)) {
                    SendMessageNotification(User_FeedChannelID, FeedChannelID, TextMessage, "", FeedID, CustomListID);
                }
                else if (FeedChannelID != "0" && (isBlocked == "0" || isBlocked == undefined)) {
                    SendMessageNotification(User_FeedChannelID, FeedChannelID, TextMessage, "", FeedID, "0");
                }



            }

            $("#TextMessage").val("");
            $(".s_r_replybox").remove();
        }
        else if (SendType == "CurrentLocation" || SendType == "LiveLocation") {
            if (SendType == "LiveLocation") {
                TextMessage = $("#LiveLocationComment").val();
            }
            if (!FeedID) {
                FeedID = get_sequence_FeedID(1);
            }

            crm_Insert_Feed_Post(FeedChannelID, "0", TextMessage, FeedObjectTypeID, FeedByID, FeedVisibilityID, ApplicationFeedEventType_ID, Target_ID, BOTID, FeedByContactid, "", Type, "", "", "1", "Text", "0", "0", CustomListID, FeedID, "1");

            var Place = $("#user_address").val();
            var LocalityID = GetLocalityID(Place);
            var Latitude = $("#Latitude").val();
            var Longitude = $("#Longitude").val();
            var PlaceID = GetPlaceID(Latitude, Longitude);
            if (LocalityID == null || LocalityID == undefined || LocalityID == "") {
                LocalityID = "0";
            }
            var LiveLocationTime = "0";
            var Loc_FeedObjectTypeID = "4";
            if (SendType == "LiveLocation") {

                LiveLocationTime = $(".LiveLocationTime:checked").attr("minutes");
                Loc_FeedObjectTypeID = "108";
            }

            Insert_FeedLocation(FeedID, Place, Latitude, Longitude, LocalityID, PlaceID, "1", "", LiveLocationTime, Loc_FeedObjectTypeID);
            if (CustomListID == undefined || CustomListID == "" || CustomListID == "0") {
                var msg_type = "Location";
                if (SendType == "LiveLocation") {
                    msg_type = SendType;
                }
                SendMessage(pubnubchannel, msg_type, FeedID);

            }

            if (ParticipantTypeID == "7" || ParticipantTypeID == "9" || ParticipantTypeID == "15") {
                if (TextMessage != "") {
                    SendMessageNotification(User_FeedChannelID, pubnubchannel, TextMessage, "", FeedID, "0");


                }
                else {
                    if (isBlocked == "0" || isBlocked == undefined) {

                        SendMessageNotification(User_FeedChannelID, pubnubchannel, "Current Location", "", FeedID, "0");
                    }

                }

            }
            else {

                if (TextMessage == "") {
                    TextMessage = "Current Location";
                }

                if (CustomListID != undefined && (isBlocked == "0" || isBlocked == undefined)) {
                    SendMessageNotification(User_FeedChannelID, "0", TextMessage, "", FeedID, CustomListID);

                }
                else {
                    if (isBlocked == "0" || isBlocked == undefined) {


                        SendMessageNotification(User_FeedChannelID, FeedChannelID, TextMessage, "", FeedID, "0");
                    }
                }
            }



            $("#w_chatlocation").modal("close");
        }
        else if (SendType == "Location") {
            FeedID = get_sequence_FeedID(1);
            crm_Insert_Feed_Post(FeedChannelID, "0", TextMessage, FeedObjectTypeID, FeedByID, FeedVisibilityID, ApplicationFeedEventType_ID, Target_ID, BOTID, FeedByContactid, "", Type, "", "", "1", "Text", "0", "0", CustomListID, FeedID, "1");
            var PlaceID = GetPlaceID(userLatitude, userLongitude);
            var Loc_FeedObjectTypeID = "4";
            Insert_FeedLocation(FeedID, userPlace, userLatitude, userLongitude, userLocalityID, PlaceID, "1", "", "0", Loc_FeedObjectTypeID);
            if (CustomListID == undefined || CustomListID == "" || CustomListID == "0") {

                SendMessage(pubnubchannel, "Location", FeedID);

            }



            if (ParticipantTypeID == "7" || ParticipantTypeID == "9" || ParticipantTypeID == "15") {
                if (TextMessage != "" && (isBlocked == "0" || isBlocked == undefined)) {
                    SendMessageNotification(User_FeedChannelID, pubnubchannel, TextMessage, "", FeedID);


                }
                else {
                    if (isBlocked == "0" || isBlocked == undefined) {


                        SendMessageNotification(User_FeedChannelID, pubnubchannel, "Location", "", FeedID);
                    }


                }

            }
            else {
                if (TextMessage == "") {
                    TextMessage = "Location";
                }

                if (CustomListID != undefined && (isBlocked == "0" || isBlocked == undefined)) {
                    SendMessageNotification(User_FeedChannelID, "0", TextMessage, "", FeedID, CustomListID);

                }
                else {
                    if (isBlocked == "0" || isBlocked == undefined) {


                        SendMessageNotification(User_FeedChannelID, FeedChannelID, TextMessage, "", FeedID, "0");
                    }
                }
            }
            $("#w_chatlocation").modal("close");
        }
        $("#SendMessage").removeClass("disabled");
    }

    function user_CanMessage(RecieverFeedChannelID) {
        var result = 0;
        $.ajax({
            type: "GET",
            url: "/workplace/user_CanMessage",
            data: { RecieverFeedChannelID: RecieverFeedChannelID },
            async: false,
            success: function (response) {
                result = response;
            }
        });
        return result;
    }
    function SendLocationUpdate(pubnubchannel, url, FeedID) {
        var value = "";
        if (url.trim() != "") {
            value = url;
        }
        chat_pubnub.subscribe({ channels: [pubnubchannel], withPresence: true });
        chat_pubnub.publish({
            message: value,
            channel: pubnubchannel,
            storeinhistory: true,
            ttl: 24
        });

        //chat_pubnub.signal({
        //    channel: pubnubchannel,
        //    message: "#800." + FeedID + "~" + value + "." + pubnubchannel.replace(".", "!")
        //});
    }
    function SendMessage(pubnubchannel, url, FeedID) {
        var value = "";
        if (url.trim() != "") {
            value = url;
        }
        else {
            value = chat_input.value;
        }


        chat_pubnub.subscribe({ channels: [pubnubchannel], withPresence: true });
        chat_pubnub.publish({
            message: FeedID + "~" + value,
            channel: pubnubchannel,
            storeinhistory: true,
            ttl: 24
        });
        chat_pubnub.signal({
            channel: chat_globalChannel,
            message: "#600." + FeedID + "~" + value + "." + pubnubchannel.replace(".", "!")
        });
    }
    function get_sequence_FeedID(SequenceID) {
        var result = "";
        $.ajax({
            type: "GET",
            url: "/workplace/get_sequence_FeedID",
            async: false,
            data: { SequenceID: SequenceID },
            success: function (response) {

                result = response;
            }
        });
        return result;
    }

    $scope.crm_get_feed_getcommongroups = function (FeedChannelID1, FeedChannelID2) {
        ChatMessageFactory.crm_get_feed_getcommongroups(FeedChannelID1, FeedChannelID2).then(function mySuccess(response) {
            $scope.GroupsInCommon = response;
        });
    }
    $scope.GetUserInfo = function (ContactID) {
        ChatMessageFactory.GetUserInfo(ContactID).then(function mySuccess(response) {
            $scope.GetUserDetails = response;
        })
    }
});

app.factory('ChatMessageFactory', function ($http, $timeout, $q) {
    return {
        GetUserDetailOverFeedChannelID: function (FeedChannelID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'FeedChannelID': FeedChannelID });
            $http({ method: 'POST', url: '/workplace/GetUserDetailOverFeedChannelID', data: dataValue, async: false }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        crm_get_feed_getcommongroups: function (FeedChannelID1, FeedChannelID2) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'FeedChannelID1': FeedChannelID1, 'FeedChannelID2': FeedChannelID2 });
            $http({ method: 'POST', url: '/workplace/crm_get_feed_getcommongroups', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        GetChatBackground: function (FeedChannelID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'FeedChannelID': FeedChannelID });
            $http({ method: 'POST', url: '/workplace/crm_get_Feed_Wallpaper', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        GetAllFeedLabels: function (LabelGroupID, FeedChannelID, FeedTypeiD, LoginFeedChannelID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'LabelGroupID': LabelGroupID, 'FeedChannelID': FeedChannelID, 'FeedTypeiD': FeedTypeiD, 'LoginFeedChannelID': LoginFeedChannelID });
            $http({ method: 'POST', url: '/workplace/GetAllFeedLabels', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        MuteNotification: function (LoginFeedChanneLID, HomePageButtonID, FeedChannelID, FeedChannelNotificationScopeID, Minutes) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({
                'LoginFeedChanneLID': LoginFeedChanneLID, 'HomePageButtonID': HomePageButtonID,
                'FeedChannelID': FeedChannelID, 'FeedChannelNotificationScopeID': FeedChannelNotificationScopeID, 'Minutes': Minutes
            });
            $http({ method: 'POST', url: '/workplace/crm_Update_feed_Notificaiton_settings', data: dataValue, async: false }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        GetGroupMembersAdmin: function (FeedChannelID, PageNo, PageSize) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'FeedChannelID': FeedChannelID, 'PageNo': PageNo, 'PageSize': PageSize });
            $http({ method: 'POST', url: '/workplace/GetGroupMembersAdmin', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        GetUserInfo: function (ContactID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'ContactID': ContactID });
            $http({ method: 'POST', url: '/workplace/GetUserInfo', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        SearchAllFriendsPartial: function (SearchString, Requested, FeedChannelParticipantTypeID, PageID, PageSize, FeedChannelID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({
                'SearchString': SearchString, 'Requested': Requested, 'FeedChannelParticipantTypeID': FeedChannelParticipantTypeID,
                'PageID': PageID, 'PageSize': PageSize, 'FeedChannelID': FeedChannelID
            });
            $http({ method: 'POST', url: '/workplace/SearchAllFriendsPartial', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        GetAllMessages: function (FeedChannelID, SearchID, PageNo, SearchString, CustomFriendListID, FeedID, MediaLinksDocsObjectID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({
                'FeedChannelID': FeedChannelID, 'SearchID': SearchID, 'PageNo': PageNo,
                'SearchString': SearchString, 'CustomFriendListID': CustomFriendListID, 'FeedID': FeedID, 'MediaLinksDocsObjectID': MediaLinksDocsObjectID
            });
            $http({ method: 'POST', url: '/workplace/GetAllMessages', data: dataValue, async: false }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        GetAllFeedContacts: function (FeedID, ContactNo, ActionType) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'FeedID': FeedID, 'ContactNo': ContactNo, 'ActionType': ActionType });
            $http({ method: 'POST', url: '/workplace/GetAllFeedContacts', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        crm_insert_feed_disappearing_messages: function (FeedChannelID, ActionType, ByFeedChannelID, ExpiryDays) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({
                'FeedChannelID': FeedChannelID,
                'ActionType': ActionType,
                'ByFeedChannelID': ByFeedChannelID, 'ExpiryDays': ExpiryDays
            });
            $http({ method: 'POST', url: '/workplace/crm_insert_feed_disappearing_messages', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        crm_insert_feed_message_custom_notifications: function (ByFeedChannelID, ForFeedChannelID, Notification_Tone
                    , Notification_Vibrate, Notification_Light, Notification_Call_RingTone, Notification_Call_Vibrate
                    , High_Priority_Notification, ActionType, Use_Custom_Notification) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({
                'ByFeedChannelID': ByFeedChannelID,
                'ForFeedChannelID': ForFeedChannelID,
                'Notification_Tone': Notification_Tone, 'Notification_Vibrate': Notification_Vibrate,
                'Notification_Light': Notification_Light,
                'Notification_Call_RingTone': Notification_Call_RingTone,
                'Notification_Call_Vibrate': Notification_Call_Vibrate,
                'High_Priority_Notification': High_Priority_Notification,
                'ActionType': ActionType,
                'Use_Custom_Notification': Use_Custom_Notification
            });
            $http({ method: 'POST', url: '/workplace/crm_insert_feed_message_custom_notifications', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
    }
})