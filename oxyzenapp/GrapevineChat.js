var Is_pageLoaded = false;
function pageLoaded() {
    Is_pageLoaded = true;
}
var app = angular.module("main", ['angular.filter']).config([
    '$compileProvider',
    function ($compileProvider) {
        $compileProvider.aHrefSanitizationWhitelist(/^\s*(https?|ftp|mailto|chrome-extension|intent):/);

    }
]);

app.filter("trust", ['$sce', function ($sce) {
    return function (htmlCode) {
        return $sce.trustAsHtml(htmlCode);
    }
}]);
app.filter('unsafe', function ($sce) {
    return function (val) {
        return $sce.trustAsHtml(val);
    };
});

app.directive('compileHtml', function ($compile) {
    return {
        restrict: 'AE',
        link: function (scope, element, attr) {
            attr.$observe('ngBindHtml', function () {
                if (attr.ngBindHtml) {
                    $compile(element[0].children)(scope);
                }
            })
        }
    };
});
 
app.controller("GrapevineChat", function ($scope, $http, $timeout, $filter, $compile) {
    var pubnub = new grapevine_io();
    $scope.LogUserDetail = { ContactID: "", AgencyID: "", DevelperID: "", EntityFeedChannelID: "", LoginFeedChannelID: "" };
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
                pubnub.connect(obj);
            }
        })
    }
    pubnub.addListener({
        connected: function () {
            alert("Chat js");
        },
        message: function (m, status) {
            alert("Chat Message Listeners js");
        }
    });
    $(document).on("click", ".imgClick", function () {
        var pubnubchannel = "25.26";
        pubnub.subscribe({ channels: [pubnubchannel], withPresence: true });
        pubnub.publish({
            message: "test",
            channel: pubnubchannel,
            storeinhistory: true,
            ttl: 24
        })
    })
    function LoadChat_Message_Partial() {
        $.ajax({
            type: "GET",
            url: "/OxyzenCRM/GetMessagePartial",
            async: false,
            success: function (response) {
                var result = $compile(response)($scope);
                $("#Chat_Message_Partial").html(result);
            }
        })
    }
    function AllChannelsPartial() {
        $.ajax({
            type: "GET",
            url: "/workplace/AllChannelsPartial",
            async: false,
            success: function (response) {
                var result = $compile(response)($scope);
                $("#AllChannels").html(result);
            }
        });
    }

    setTimeout(function run() {
        if (Is_pageLoaded) {
            //alert('page is fully loaded');
            LoginUserDetails();
            AllChannelsPartial();
            LoadChat_Message_Partial();
            //GroupTabPopUps();
        }
        else {
            setTimeout(run, 100);
        }
    }, 100);

  

    $(document).on("click", ".GetAllGroups", function (e) {
        var ParticipantTypeID = $(this).attr("ParticipantTypeID");
        var ButtonName = $(this).attr("ButtonName");
        var feedtypeid = $(this).attr("feedtypeid");
        var objecttypeid = $(this).attr("objecttypeid");
        if (!$(this).hasClass("active")) {
            $(".GetAllGroups").removeClass("active");
            $(this).addClass("active");
            $(".pageloader").addClass("showloader");

            $("#AllChannels_Popup").attr("ParticipantTypeID", ParticipantTypeID);
            $("#AllChannels_Popup").attr("feedtypeid", feedtypeid);
            $("#AllChannels_Popup").attr("objecttypeid", objecttypeid);
            $("#AllChannels_Popup").attr("ButtonName", ButtonName);


            RefreshFeedChannels("1", "20");
        }

    });

    function RefreshFeedChannels(PageID, PageSize, type) {

        var ParticipantTypeID = $("#AllChannels_Popup").attr("ParticipantTypeID");
        var FeedTypeID = $("#AllChannels_Popup").attr("feedtypeid");
        var ObjectTypeID = $("#AllChannels_Popup").attr("objecttypeid");
        var ButtonName = $("#AllChannels_Popup").attr("ButtonName");

        if (ButtonName == "Messages" && type != "keyup") {
            $(".broadcast_on_linkboardmsgbtn").removeClass("d-none");
            $(".broadcast_on_linkboardmsgbtn").show();
            $(".search_on_linkboardmsgbtn").hide();
        }
        else {
            $(".broadcast_on_linkboardmsgbtn").addClass("d-none");
            $(".search_on_linkboardmsgbtn").show();
        }
        if (PageID == "" || PageID == undefined || PageID == null) {
            PageID = "1";
        }
        if (PageSize == "" || PageSize == undefined || PageSize == null) {
            PageSize = "20";
        }
        GetHomePageGroups(ParticipantTypeID, FeedTypeID, ObjectTypeID, ButtonName, "0", PageID, PageSize);
    }
    function GetHomePageGroups(ParticipantTypeID, FeedTypeID, ObjectTypeID, ButtonName, LabelID, PageID, PageSize) {
        var ContactID = $scope.LogUserDetail.ContactID;
        var EntityTypeID = "";
        var EntityID = "";
        var SortBy = $("#SortItems").find(".sortby:checked").attr("SortType");

        var ParticipantType = ButtonName;

        var StarredFeed = "";
        var FeedLabelID = "";
        var SearchString = "";
        ParticipantType = "Your " + ButtonName;
        if (ButtonName == "Starred Messages") {
            StarredFeed = "1";
            FeedLabelID = "0";
        }
        else if (ButtonName == "Labelled Messages") {
            StarredFeed = "0";
            FeedLabelID = LabelID;
        }
        else if (ButtonName == "Messages" || ButtonName == "Groups" || ButtonName == "Work Teams" || ButtonName == "Pages") {
            SearchString = $(".SearchChatFeedChannels").val();
        }
        else {
            StarredFeed = "0";
            FeedLabelID = "0";
        }
        if (PageID == "" || PageID == undefined || PageID == null) {
            PageID = "1";
        }
        if (PageSize == "" || PageSize == undefined || PageSize == null) {
            PageSize = "20";
        }

        if ($('#activities').is(':visible')) {
            SearchString = $('#activities').find("#filterchannel").val();
        }



        GetAllGroupsAndPages(ContactID, EntityTypeID, EntityID, ParticipantTypeID, SortBy, "", SearchString, FeedTypeID, ObjectTypeID, ButtonName, StarredFeed, FeedLabelID, PageID, PageSize);

        $(".ParticipantTypes").html(ParticipantType);
        $(".GetSortItems[grouplist='GroupPopUp']").attr("ParticipantTypeID", ParticipantTypeID);
        $(".PostFloat_Participant").removeClass("d-none");

    }
    function GetAllGroupsAndPages(ContactID, EntityTypeID, EntityID, ParticipantTypeID, SortBy, GroupList, SearchString, FeedTypeID, ObjectTypeID, ButtonName, StarredFeed, FeedLabelID, PageID, PageSize) {
        if (ParticipantTypeID == "16") {
            ParticipantTypeID = "0";
        }
        if (PageID == undefined || PageID == "") {
            PageID = "1";
        }

        if (PageSize == undefined || PageSize == "") {
            PageSize = "20";
        }

        $http.get("/workplace/GetAllPrefrencesGroupList?ContactID=" + ContactID + "&EntityTypeID=" + EntityTypeID + "&EntityID=" + EntityID + "&ParticipantTypeID=" + ParticipantTypeID + "&SortBy=" + SortBy + "&SearchString=" + SearchString + "&FeedTypeID=" + FeedTypeID + "&ObjectTypeID=" + ObjectTypeID + "&StarredFeed=" + StarredFeed + "&FeedLabelID=" + FeedLabelID + "&PageID=" + PageID + "&PageSize=" + PageSize).then(function mySuccess(response) {
            refreshsuggested = 0;
            var LabelledFrom = $(".StarredMessageChannel").attr("LabelledFrom");
            if (LabelledFrom == "Preferences" || LabelledFrom == undefined) {
                if (PageID == "1") {
                    $scope.GetAllGroupsAndPages = response.data;
                }
                else {
                    slidercount = 0;
                    refreshsuggested = 0;
                    $("body").removeClass("bottomloader");
                    $scope.GetAllGroupsAndPages._Feed_Channel_List = $scope.GetAllGroupsAndPages._Feed_Channel_List.concat(response.data._Feed_Channel_List);
                }

            }
            else if (LabelledFrom == "ChatInbox") {
                if (PageID == "1") {
                    $scope.AllLabelledChats = response.data;
                }
                else {
                    refreshsuggested = 0;
                    $("body").removeClass("bottomloader");
                    $scope.AllLabelledChats._Feed_Channel_List = $scope.AllLabelledChats._Feed_Channel_List.concat(response.data._Feed_Channel_List);
                }

            }



            $(".pageloader").removeClass("showloader");
            if (GroupList == "Grouptab") {
            }
            else {
                $("#GroupAndPages").attr("ParticpantTypeID", ParticipantTypeID);

            }
            $("a[feedchannellogo='{{x.FeedChannelLogo}}']").addClass("hide");
            setTimeout(function () {
                if (ButtonName == "Messages" || ButtonName == "Starred Messages" || ButtonName == "Labelled Messages") {
                    $(".gotofeedsgroup").attr("MessageType", ButtonName)
                    $(".AudioCallTouserChat").removeClass("hide");
                    $(".VideoCallTouserChat").removeClass("hide");
                    $(".ParticipantMessage").removeClass("hide");
                    $(".RefreshAllgroups").children().removeClass("fa-spin");
                    if (ButtonName == "Starred Messages") {
                        $(".gotofeedsgroup").attr("href", "#starredchatmsg_grapevinechat");
                        $(".gotofeedsgroup").addClass("GetChannelsStarredMessages");
                        $(".gotofeedsgroup").addClass("modal-trigger");
                        $(".GetChannelsStarredMessages").removeClass("gotofeedsgroup");
                        $(".GetChannelsStarredMessages").attr("MsgsOf", "Starred");
                    }
                    if (ButtonName == "Labelled Messages") {
                        $(".gotofeedsgroup").addClass("GetChannelsStarredMessages");

                        $(".GetChannelsStarredMessages").removeClass("gotofeedsgroup");
                        $(".GetChannelsStarredMessages").attr("MsgsOf", "Labelled");
                        $(".GetChannelsStarredMessages").attr("FeedLabelID", FeedLabelID);
                    }
                    //ShowOnlineUser();
                }
                else {
                    $(".ParticipantMessage").addClass("hide");
                    $(".AudioCallTouserChat").addClass("hide");
                    $(".VideoCallTouserChat").addClass("hide");
                }
            }, 1000)

        });
    }

});