$(document).on("click", ".ConnectSocialMedia", function () {
    var social_media_name = $(this).attr("social_media_name");
    if (social_media_name == "Web Whats App") {
        var ByFeedChannelID = $("#user_FeedChannelID").val();
        var EntityFeedChannelID = $("#LastUsedEntityFeedChannelID").val();
        var obj = OH_Get_App_account("13", EntityFeedChannelID);
        var AccessToken = obj[0].accesstoken;
        //AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VybmFtZSI6ImFkbWluIiwiaWF0IjoxNzQ3OTM5ODUyLCJleHAiOjE4MTEwNTUwNTJ9.FEEWmBby83XynklcqO_KUq14Nq2TwRCcCmWQdf4VfTw";
        //ByFeedChannelID = "106862";
        GetUsersChannelsList("", ByFeedChannelID, AccessToken);
        $("#WebWhatsappChannel").modal("open");
        /*$("#whatsapp_contact_channel").modal("open");*/

    }

});

$(document).on("click", ".saveWhatsAppChannels", function () {
    var LoginFeedChannelID = $("#user_FeedChannelID").val();
    /*LoginFeedChannelID = "106862";*/
    var result = Insert_SocialMediaContact("Get", "", LoginFeedChannelID, 17,
        "", "", "", 1,"1");
    if (result.length > 0) {
        SocialMediaSystemID = result[0].socialmediasystemid;
    }
    $(".chkWhatsappChannel:checked").each(function () {
        var access_token = "";
        var Page_ID = $(this).attr("page_id");
        var whatsAppChannelName = $(this).attr("Page_Name");
        ode_insert_contact_social_media_pages("Insert", LoginFeedChannelID, "17", Page_ID, access_token, whatsAppChannelName, SocialMediaSystemID);
    });
    M.toast({ html: "Whatsapp Channels have been saved!" }, 1000);
})

function GetUsersChannelsList(AppListingID, ByFeedChannelID, AccessToken) {
    $.ajax({
        type: "GET",
        url: "/workplace/GetUsersChannelsList",
        data: { AppListingID: AppListingID, ByFeedChannelID: ByFeedChannelID, AccessToken: AccessToken },
        async: false,
        success: function (response) {
            var result = response.Data.Channels;
            $("#divChannels").html("");
            $.each(result, function (i) {
                $("#divChannels").append("<div class='crbox'>" +
                    "<input type='checkbox' class='chkWhatsappChannel' SocialMediaSystemID='" + AppListingID + "' Page_Name='" + result[i] + "' page_id='" + result[i] + "'>" +
                    "<div class='cr_content'>" +
                    "<span class='flexgrow1 black-text'>" + result[i] + "</span>" +
                    "</div>" +
                    "</div>");
            })
            
        }
    });
}

$(document).on("click", "#btnAddWhatsApp", function () {
    var whatsAppContactNo = $("#whatsAppContactNo").val();
    var whatsAppChannelName = $("#whatsAppChannelName").val();
    var whatsAppChannelDescription = $("#whatsAppChannelDescription").val();
    var EntityFeedChannelID = $("#LastUsedEntityFeedChannelID").val();
    if (!whatsAppContactNo) {
        alert("Please enter WhatsApp Contact No.");
        return false;
    }
    if (!whatsAppChannelName) {
        alert("Please enter WhatsApp Channel Name.");
        return false;
    }
    if (!whatsAppChannelDescription) {
        alert("Please enter WhatsApp Channel Description.");
        return false;
    }
    var FeedChannelID = crm_feed_get_feedchannel_from_phone(whatsAppContactNo);
    var LoginFeedChannelID = $("#user_FeedChannelID").val();
    var Social_Media_Id = 17;
    var Contact_Social_Media_ID = whatsAppContactNo;
    var Contact_Social_Media_Name = whatsAppChannelName;
    var SocialMediaSystemID = "";
    var IsConnect = 1;
    
    var result = Insert_SocialMediaContact("Get", "", FeedChannelID, Social_Media_Id,
        Contact_Social_Media_ID, Contact_Social_Media_Name, SocialMediaSystemID, IsConnect,"1");

    if (result.length > 0 && result[0].isconnect) {
        //Insert_SocialMediaContact("Insert", "", LoginFeedChannelID, Social_Media_Id,
        //    Contact_Social_Media_ID, Contact_Social_Media_Name, SocialMediaSystemID, IsConnect);
        var CRMActivityChannelID = "CHN-37";
        var obj = OH_Get_App_account("13", EntityFeedChannelID);
        var Token = obj[0].accesstoken;
        //Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VybmFtZSI6ImFkbWluIiwiaWF0IjoxNzQ3OTM5ODUyLCJleHAiOjE4MTEwNTUwNTJ9.FEEWmBby83XynklcqO_KUq14Nq2TwRCcCmWQdf4VfTw";
        //LoginFeedChannelID = "106862";
        CreateChannel(LoginFeedChannelID, Token, CRMActivityChannelID, whatsAppChannelName, whatsAppChannelDescription, "");
        
        ode_insert_contact_social_media_pages("Insert", LoginFeedChannelID, "17", whatsAppChannelName, "", whatsAppChannelName, result[0].socialmediasystemid);
        $("#whatsAppContactNo").val("");
        $("#whatsAppChannelName").val("");
        M.toast({ html: "Channel has been connected successfully." }, 1000);
        $("#whatsapp_contact_channel").modal("close");
        $("#ManageSocialMediaConnectAccount_page").modal("close");
        $("#WebWhatsappChannel").modal("close");

        var scope = angular.element(document.getElementById('feedrefresh')).scope();
        scope.$apply(function () {
            
            scope.SaveSocialMedia('Get');
        });
    }

});

function OH_Get_App_account(AppAccountID, EntityFeedChannelID) {
    var result = "";
    $.ajax({
        type: "GET",
        url: "/workplace/OH_Get_App_account",
        data: { AppAccountID: AppAccountID, EntityFeedChannelID: EntityFeedChannelID },
        async: false,
        success: function (response) {
            result = $.parseJSON(response);
        }
    });
    return result;
}

function crm_feed_get_feedchannel_from_phone(mobile_no) {
    var result = "";
    $.ajax({
        type: "GET",
        url: "/workplace/crm_feed_get_feedchannel_from_phone",
        data: { MobileNo: mobile_no },
        async: false,
        success: function (response) {
            result = response;
        }
    });
    return result;
}

function CreateChannel(ByFeedChannelID, Token, CRMActivityChannelID, ChannelName, Description, ChannelLogo) {
    $.ajax({
        type: "GET",
        url: "/workplace/CreateChannel",
        data: {
            ByFeedChannelID: ByFeedChannelID, Token: Token, CRMActivityChannelID: CRMActivityChannelID,
            ChannelName: ChannelName, Description: Description, ChannelLogo: ChannelLogo
        },
        async: false,
        success: function (response) {

        }
    })
}
function ode_insert_get_application_user_keys(ApplicationID, FeedChannelID, AuthKey, Token, Status, EntityFeedChannelID, IsValid) {
    var result = "";
    $.ajax({
        type: "GET",
        url: "/workplace/ode_insert_get_application_user_keys",
        data: { ApplicationID: ApplicationID, FeedChannelID: FeedChannelID, AuthKey: AuthKey, Token: Token, Status: Status, EntityFeedChannelID: EntityFeedChannelID, IsValid: IsValid },
        async: false,
        success: function (response) {
            result = $.parseJSON(response.ActionResult.result);
            if (result.length > 0) {
                var isValid = result[0].isvalid;
                $(".GetWhatsAppQRCode").text("Scan QR Code");
                if (isValid == 0) {
                    $(".GetWhatsAppQRCode").text("Re-Scan QR Code");
                }
            }
        }

    });
    return result;
}