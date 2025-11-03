

$(window).scroll(function () {


    var scroll = $(window).scrollTop();

    if (scroll > 200) {
        $(".group-scrll-area").not(".ws_stop").addClass("after-group-scroll-header ")
        $(".group-scrll-area").not(".ws_stop").next().css("margin-top", "240px");
    }
    else {
        $(".group-scrll-area").not(".ws_stop").removeClass("after-group-scroll-header ")
        $(".group-scrll-area").not(".ws_stop").next().css("margin-top", "");
    }
    $(".like-feedback-btn").removeClass("showemoji");
});

$(".onscrollfunction").scroll(function () {
    $(".like-feedback-btn ").removeClass("showemoji");



});

$(document).ready(function () {

    $('.tabs.swipe').tabs({
        swipeable: false,

    });
    $('.tabs.swipemytabs').tabs({
        swipeable: true,

    });
    $('.tabs').tabs();
    $(".modal").modal();
    $('select').formSelect();
    $('.tooltipped').tooltip();
    $('input.textcounter, textarea.textcounter').characterCounter();
    $('.fixed-action-btn').floatingActionButton();
    $('.dropdown-trigger').dropdown();
    $('.materialboxed').materialbox();
    $('.datepicker').datepicker(
        {
            yearRange: [1980, 2020],
            changeMonth: true,
            changeYear: true,
        }
        )
    $('.timepicker').timepicker();
    $('.carousel_fullwidth.carousel.carousel-slider').carousel({
        indicators: true,
        fullWidth: true,


    });

    $(".carousel_img_indicator").each(function () {
        //$(this).find("a").each(function () {
        //    var imgcaroadd = $(this).find("img").attr("src")

        //    $(this).closest(".carousel_img_indicator").find(".indicators>li").append('<img src="' + imgcaroadd + '" height="50" width="50">')

        //});



    });

    $(".scrollfunction").scroll(function () {
        // $('.tabs').tabs();
        var scroll = $(this).scrollTop();

        if (scroll > 200) {
            $(".group-scrll-area").addClass("after-group-scroll-header ")
            $(".group-scrll-area").next().css("margin-top", "240px");
        }
        else {
            $(".group-scrll-area").removeClass("after-group-scroll-header ")
            $(".group-scrll-area").next().css("margin-top", "");
        }

    });



    $('.mysmartdrp-trigger').dropdown(
        {
            inDuration: 300,
            outDuration: 225,
            constrainWidth: false,
            hover: false,

            belowOrigin: true,
            alignment: 'left'
        }
        );
    $(".modal-trigger").click(function () {
        columnergrid();

        $('.tabs').tabs();
        $('.tabs.swipemytabs').tabs({
            swipeable: true,

        });




    });

    $(".screenbox").each(function () {
        var lenthitems = $(this).find(".screen-items>.screen-level").length;
        $(this).append("<div class='screen_indicators'></div>")
        for (i = 0; i < lenthitems; i++) {
            $(this).find(".screen_indicators").append("<span></span>")
        }
        var trnwidth = 100 / lenthitems;
        var finwidth = trnwidth;
        $(this).find(".screen_indicators>span").css({ "width": "calc(" + trnwidth + "% - 10px)" })

        //$(this).find(".screen-items>.screenbox-active").prevAll().addClass("enable-screen")
        //$(this).find(".screen-items>.screenbox-active").nextAll().addClass("dis_enable-screen")

        var indicator_trns_temp = $(this).find(".screen-items>.screenbox-active").prevAll().length;
        var indicator_trns = indicator_trns_temp + 1;
        $(this).find(".screen_indicators>span:nth-child(" + indicator_trns + ")").addClass("indicator-active");

    });


    var devicewidth = $(window).width();




    $("[mxeql3imgbox]").each(function () {
        var gutterval = $(this).attr("gutter")
        var mxeql3_link_mr = $(this).attr("mxeql3_link_mr")
        var includeheight = $(this).find("[includeheight]").height();
        var aftergutter = devicewidth - gutterval;
        var mxeql3img = aftergutter / 3;
        var linkwidth = mxeql3img - mxeql3_link_mr * 2;
        var linkheight = includeheight + mxeql3img;


        $(this).find("img").css({ "width": linkwidth + "px", "height": mxeql3img + "px" })
        $(this).find("a").css({ "width": linkwidth + "px", "height": linkheight + "px", "margin": mxeql3_link_mr + "px" })

    });
    columnergrid();
    function columnergrid() {
        $("[mxeqlimgbox]").each(function () {
            var colval = $(this).attr("mxeqlimgbox")
            var gutterval = $(this).attr("gutter")
            var mxeql3_link_mr = $(this).attr("mxeql3_link_mr")
            var includeheight = $(this).attr("includeheight");
            var aftergutter = devicewidth - gutterval;
            var mxeql3img = aftergutter / colval;
            var linkwidth = mxeql3img - (mxeql3_link_mr * 2);

            var linkheight = parseInt(includeheight) + mxeql3img;
            $(this).children().each(function () {

                //var includeheight = $(this).find(".includeheight").innerHeight();

                if ($(this).hasClass("checkdiv")) {


                    $(this).find("div.wh_container").css({ "width": linkwidth + "px", "height": mxeql3img + "px" })
                    $(this).css({ "width": linkwidth + "px", "height": linkheight + "px", "margin": mxeql3_link_mr + "px" })

                }
                else {

                    $(this).find("img").css({ "width": linkwidth + "px", "height": mxeql3img + "px" })
                    $(this).css({ "width": linkwidth + "px", "height": linkheight + "px", "margin": mxeql3_link_mr + "px" })

                }
            })


        });
    }

    $("[background-img]").each(function () {
        var address_img = $(this).attr("background-img");
        $(this).css("background", "url(" + address_img + ")")
    })

    $("[tgclass]").each(function () {
        if ($(this).hasClass("fixtg")) {

            var toggleClass = $(this).attr("tgclass");
            $(this).addClass(toggleClass)



        }

    });



    //$(".like-feedback-btn").each(function () {
    //    showfeedback($(this));
    //})




    //function showfeedback(a) {
    //    if (a.hasClass("liked")) { a.parent().prev().css("display", "flex"); }
    //    else { a.parent().prev().css("display", "none"); }

    //}     // showfeedback

    $(document).on("click", ".like-feedback-btn", function () {
        $(this).toggleClass("Like");

        if ($(this).hasClass("useemojirection")) {
            $(this).removeClass("Like Love Haha Wow Sad Angry useemojirection");
            $(this).find("[setres]").text("Like");


        }
        $(this).removeClass("showemoji");
    })
    $(".linkboardtabs>div[id]").css("display", "none");

});

//..................gallery chat send 
$(document).on("click", ".clickInputfocus", function () {

    $(this).closest("[chat_gallery_msg]").children().not(".galleryinputsendmsgbtn, .galleryinputbox").addClass("hide")
    $(this).closest("[chat_gallery_msg]").find(".galleryinputbox").css("display", "flex");
    $(this).closest("[chat_gallery_msg]").find(".mygallerymsginput").focus();
    $(this).closest("[chat_gallery_msg]").append('<div   class="custombackdrop"></span>');
});
$(document).on("click", "[chat_gallery_msg] .custombackdrop", function () {
    var storemsh = $(this).closest("[chat_gallery_msg]").find(".mygallerymsginput").html();
    $("[chat_gallery_msg]  .clickInputfocus").html("")

    $("[chat_gallery_msg]  .clickInputfocus").html(storemsh)
    $(this).closest("[chat_gallery_msg]").children().not(".galleryinputsendmsgbtn, .galleryinputbox").removeClass("hide")
    $(this).closest("[chat_gallery_msg]").find(".galleryinputbox").css("display", "");
    $(this).remove();

})
$(document).on("click", ".showon_galleryimgscreen>img", function () {
    $(".galleryimgscreen").attr("src", $(this).attr("src"));

})

//..................gallery chat end 
$(document).on("click", ".gonext_screen", function () {
    $(this).closest(".screenbox").find(".screen-items>.screenbox-active").next().addClass("screenbox-active")
    $(this).closest(".screenbox").find(".screen-items>.screenbox-active").prev().removeClass("screenbox-active")
    //$(this).closest(".screenbox").find(".screen-items>.screenbox-active").prevAll().addClass("enable-screen")
    //$(this).closest(".screenbox").find(".screen-items>.screenbox-active").nextAll().addClass("dis_enable-screen")

    var indicator_trns_temp = $(this).closest(".screenbox").find(".screen-items>.screenbox-active").prevAll().length;
    var indicator_trns = indicator_trns_temp + 1;
    $(this).closest(".screenbox").find(".screen_indicators>span:nth-child(" + indicator_trns + ")").addClass("indicator-active");

});

$(document).on("click", ".search_on_icon_click", function () {

    if ($(this).parent().hasClass("search_on_icon")) {
        $(this).closest(".search_on_icon").toggleClass("right0")
    }
    else {
        $(this).next().toggleClass("right0")
    }

});
$(document).on("click", ".goback_screen", function () {

    $(this).closest(".screenbox").find(".screen-items>.screenbox-active").prev().addClass("screenbox-active")
    $(this).closest(".screenbox").find(".screen-items>.screenbox-active").next().removeClass("screenbox-active")
    //$(this).closest(".screenbox").find(".screen-items>.screenbox-active").prevAll().addClass("enable-screen")
    //$(this).closest(".screenbox").find(".screen-items>.screenbox-active").nextAll().addClass("dis_enable-screen")

    var indicator_trns_temp = $(this).closest(".screenbox").find(".screen-items>.screenbox-active").prevAll().length;
    var indicator_trns = indicator_trns_temp + 1;
    $(this).closest(".screenbox").find(".screen_indicators>span").removeClass("indicator-active");
    $(this).closest(".screenbox").find(".screen_indicators>span:nth-child(-n + " + indicator_trns + ")").addClass("indicator-active");

});
$(document).on("click", ".tg_splash_screen", function () {
    $(this).closest(".screenbox").toggleClass("off_splash_screen");

});
$(document).on("click", ".linkboardtabs>.linkboard >a", function () {
    if ($(this).hasClass("selected")) {

        //$(".linkboardtabs>.linkboard >a").removeClass("selected")
        //$(".linkboardtabs>div[id]").css("display", "none");

    }
    else {
        var linlboardhref = $(this).attr("href").replace("#!", "");
        $(".linkboardtabs>.linkboard >a").removeClass("selected")
        $(this).addClass("selected");

        $(this).closest(".linkboardtabs").find("div[id]").each(function () {
            if ($(this).attr("id") == linlboardhref) {
                $(".linkboardtabs>div[id]").css({ "display": "none", "overflow-y": "", "height": "" });
                $(this).css({ "display": "block", "overflow-y": "scroll", "height": "calc(100vh - 219px)" });
                $("body").addClass("overflow-hidden");
            }


        });
    }
    if ($(this).closest(".linkboardtabs").hasClass("with_another")) {

        $(".show_not_with_another").hide()
        $("a[href='#home']").removeClass("active");
    }


    $("a[href='#teammessageslist']").css({ "display": "block" });
    offlinkboardmsgbtnclick();

});
function offlinkboardmsgbtnclick() {
    $(".broadcast_on_linkboardmsgbtn").hide();
    $(".search_on_linkboardmsgbtn").show();
    $(".broadcast_on_linkboardmsgbtn .searchbtn").find(".fa").removeClass("crosssign")
}

$(document).on("click", ".linkboardmsgbtn", function () {
    $(".broadcast_on_linkboardmsgbtn").show();
    $(".search_on_linkboardmsgbtn").hide();
});
$(document).on("click", ".broadcast_on_linkboardmsgbtn   .searchbtn ", function () {
    $(".search_on_linkboardmsgbtn").slideToggle();
    $(this).find(".fa").toggleClass("crosssign")
});
$(document).on("click", ".close_search_on_linkboardmsgbtn", function () {
    $(".search_on_linkboardmsgbtn").slideUp();
});
$(document).on("click", "a[href='#home'], .hometabs a ", function () {

    $(this).addClass("active");
    $(".show_not_with_another").show()
    $(".with_another a").removeClass("selected")
    $(".with_another.linkboardtabs>div[id]").css({ "display": "none", "overflow-y": "", "height": "" });
    $("body").removeClass("overflow-hidden");
    $("a[href='#teammessageslist']").hide();

});
$(document).on("click", "[mat_modal-close]", function () {
    var valmd = $(this).attr("mat_modal-close");

    $(this).closest(".modal").modal("close");
    $("#" + valmd).modal("close");

})
$(document).on("click", ".modal-close-is", function () {
    $(this).closest(".modal").modal("close");
})

$(document).on("click", "[href='#teammessages'] ", function () {
    var scdivhehight = $(".scrolllast").height();
    var chinpval = $(".msgchatcontentbox ").height();
    var scrolltopval = $(".scrolllast").scrollTop();
    var sendscroll = scdivhehight + chinpval + scrolltopval
    $(".scrolllast").scrollTop(sendscroll);
});

$(document).on("click", ".selfgenrate[imgpop2place]", function () {
    var storeimh = $(this).attr("imgpop2place");
    $("[imgpop2placebtn='" + storeimh + "']").attr("imgpop2place_holdvalue", storeimh)
    $("[imgpop2placebtn='" + storeimh + "']").addClass("imgholdattr")
    $("[imgpop2placebtn='" + storeimh + "']").attr("imgpop2placebtn", "1")
    $(this).attr("imgpop2place", "1");


});

$(document).on("click", "[imgpop2placebtn]", function () {
    var storeid = $(this).attr("imgpop2placebtn");
    if ($("[imgpop2place='" + storeid + "']").hasClass("modal-trigger")) {
        $("[imgpop2place='" + storeid + "']").addClass("imgaspop2");
        $("[imgpop2place='" + storeid + "']").removeClass("modal-trigger");
        $("[imgpop2place='" + storeid + "']").addClass("havemodal")
    }

    else {
        $("[imgpop2place='" + storeid + "']").addClass("imgaspop2");
    }
    if ($("[imgpop2placebtn]").hasClass("imgholdattr")) {
        var holdvalueimg = $(this).attr("imgpop2place_holdvalue");
        $("[imgpop2place='1']").attr("imgpop2place_self", holdvalueimg);
        $("[imgpop2place_self]").removeAttr("imgpop2place")

    }


});
$(document).on("click", ".imgaspop2", function () {

    if ($(this).hasClass("havemodal")) {
        $(this).addClass("modal-trigger");
        $(this).removeClass("havemodal");
        $(this).removeClass("imgaspop2")
    }

    else {
        $(this).removeClass("imgaspop2");
    }
    if ($(this).hasClass("selfgenrate")) {
        var sd = $(this).attr("imgpop2place_self");
        $("[imgpop2place_self]").attr("imgpop2place", sd)
        $(this).removeAttr("[imgpop2place_self]");
    }


});

$(document).on("click", ".scrolllastbtn", function () {
    var ins = $(".scrolllastinput").val();
    var temp = Math.random();
    $(".chatmessage ").append('<div temid="' + temp + '" class="sender  msg" msgtime="11:27 pm" msgstatus="seen">' +


                +'</div>')
    $('[temid="' + temp + '"]').text(ins);


    var scdivhehight = $(".scrolllast").height();
    var chinpval = $(".msgchatcontentbox ").height();
    var scrolltopval = $(".scrolllast").scrollTop();
    var sendscroll = scdivhehight + chinpval + scrolltopval
    $(".scrolllast").scrollTop(sendscroll);
    //$(".scrolllastinput").val("");
    $(".scrolllastinput").css("height", "");
    $(".scrolllastinput").focus();
    $(".enablechangeme ").removeClass("switchchangeme")

})

$(document).on("keyup", ".scrolllastinput", function () {

    var scdivhehight = $(".scrolllast").height();
    var chinpval = $(".msgchatcontentbox ").height();
    var scrolltopval = $(".scrolllast").scrollTop();
    var sendscroll = scdivhehight + chinpval + scrolltopval
    $(".scrolllast").scrollTop(sendscroll);
});
$(document).on("touchstart", ".chatmessage .msg", function () {
    if ($(this).hasClass("msgselected")) {
        $(this).removeClass("msgtouch");
        $(this).find(".msgtouchshadow").remove();
    }
    else {
        $(this).addClass("msgtouch");
        $(this).append("<div class='msgtouchshadow'></div>")
    }
    if ($(this).find(".videoplayer").hasClass("myvideo")) {
        var videoaddress = $(this).find("video").attr("src");
        $("#videoplayer_play").modal('open')
        $("#videoplayer_play").addClass('open')
        $("#videoplayer_play").find("video").attr("src", videoaddress);

    }

});

$(document).on("touchend", ".chatmessage .msg", function () {
    $(this).removeClass("msgtouch");
    $(this).find(".msgtouchshadow").remove();

});

$(function () {
    $(".chatmessage .msg").bind("taphold", tapholdHandler);

    function tapholdHandler(event) {
        $(this).removeClass("msgtouch");
        $(this).find(".msgtouchshadow").remove();

        $(this).addClass("msgselected")
        if ($(this).find(".msgselectshadow").length < 1) {
            $(this).append("<div class='msgselectshadow'></div>")
        }

        var lengthselectedmsg = $(this).parent().find(".msgselected").length;
        if (lengthselectedmsg > 0) {
            $(".userchatheader").css("display", "none");
            $(".msgeditheader").css("display", "flex");
            $(".msgselectcount").text(lengthselectedmsg)
        }
        else if (lengthselectedmsg < 1) {


            $(".userchatheader").css("display", "flex");
            $(".msgeditheader").css("display", "none");
        }

        if (lengthselectedmsg > 1) {
            $(".msgdotoptionbtn ,.msgreplybtn").hide()
            $(".msgcopybtn").show();
        }
        else if (lengthselectedmsg < 2) {
            $(".msgdotoptionbtn ,.msgreplybtn").show()
            $(".msgcopybtn").hide();
        }

    }
});
$(document).on("touchstart", ".chatmessage .msgselected.msg", function () {


});
$(document).on("click", ".chatmessage .msg", function () {
    $(this).removeClass("msgselected");
    $(this).find(".msgselectshadow").remove();
    var lengthselectedmsg = $(this).parent().find(".msgselected").length;
    $(".msgselectcount").text(lengthselectedmsg)

    if (lengthselectedmsg > 0) {
        $(".userchatheader").css("display", "none");
        $(".msgeditheader").css("display", "flex");

    }
    else if (lengthselectedmsg < 1) {


        $(".userchatheader").css("display", "flex");
        $(".msgeditheader").css("display", "none");
    }
    if (lengthselectedmsg > 1) {
        $(".msgdotoptionbtn ,.msgreplybtn").hide()
        $(".msgcopybtn").show();
    }
    else if (lengthselectedmsg < 2) {
        $(".msgdotoptionbtn ,.msgreplybtn").show()
        $(".msgcopybtn").hide();
    }

});
$(document).on("click", ".unselectmsgbtn", function () {


    $(".chatmessage .msg").removeClass("msgselected");
    $(".chatmessage .msg").find(".msgselectshadow").remove();
    $(".userchatheader").css("display", "flex");
    $(".msgeditheader").css("display", "none");
    if (lengthselectedmsg > 1) {
        $(".msgdotoptionbtn ,.msgreplybtn").hide()
        $(".msgcopybtn").show();
    }
    else if (lengthselectedmsg < 2) {
        $(".msgdotoptionbtn ,.msgreplybtn").show()
        $(".msgcopybtn").hide();
    }

});

$(document).on("click", "focusbtn", function () {

    var foucsid = $(this).attr("focusid");
    $("[" + foucsid + "]").focus();


});

$(document).on("touchstart", ".emoji_rection_container>span", function () {

    $(this).addClass("active");
});

$(function () {
    $(".like-feedback-btn").bind("taphold", tapholdHandler);

    function tapholdHandler(event) {
        $(this).addClass("showemoji")
        $(".fixbackdrop").show();
    }


});
$(document).on("click", "[target]", function () {
    if ($(this).attr("target") == "gravine_browser") {
        $('.gravine_browser').show();
        $(".gravine_browser .load_address").text($(this).attr("href"))
        $("body").css("overflow", "hidden")
    }

});
$(document).on("click", ".closebrowser", function () {
    $(this).closest(".gravine_browser").hide();
    $("body").css("overflow", "")
});

$(document).on("click", ".fixbackdrop", function () {
    $(this).hide();
});
$(document).on("swiperight", ".chatmessage .comp_msg", function (event) {
    var listitem = $(this),

    dir = event.type === "swipeleft" ? "left" : "right",

    transition = $.support.cssTransform3d ? dir : false;
    //confirmAndDelete(listitem, transition);
    if ($(".inputaction>.s_r_replybox").length < 1) {

        $(".inputaction").prepend('<div class="s_r_replybox" removeme>' +
                  '<div class="s_r_boxinfo">' +
                   '<div class="s_r_name">You</div>' +
                   '<div class="s_r_msgbox">chekcing</div>' +
                      '</div>' +
                   '<div class="docfile_box_pre"><a href="#!" class="s_r_replybox-close" remove><i class="material-icons">close</i></a></div>' +
               '</div>')

    }
    $(".inputaction .s_r_msgbox").html("")
    var x = $(this).find(".msg > .chat_mymsg").text();
    var FeedID = $(this).find(".msg .chat_mymsg").attr("FeedID");
    var docfiles = $(this).find(".docfilemsg").html();
    $(".inputaction .s_r_msgbox").text(x);
    $(".inputaction .s_r_msgbox").attr("FeedID", FeedID);
    $(".docfile_box_pre").html(docfiles);
    $(".docfile_box_pre").append('<a href="#!" class="s_r_replybox-close" remove><i class="material-icons">close</i></a>');
    //$(this).scroll(function () {
    //    var k = $(this).scrollLeft();


    //    if (k == 0) {


    //    }
    //});

    $(this).addClass("slidepositon_msg");
    if ($(this).find(".right_slide_action_icon").length < 1) {
        $(this).prepend("<div class='right_slide_action_icon'><i class='material-icons  mlr8px-im vas'>reply</i></div>")

    }


});





$(document).on("touchend", ".slidepositon_msg", function () {

    $(this).animate({ scrollLeft: '+=50' }, 200);
    $(this).find(".right_slide_action_icon").remove();
    $(this).removeClass("slidepositon_msg")

});



$(document).on("touchend", ".emoji_rection_container>span", function () {


    //var res = $(this).attr("res");
    //$(".like-feedback-btn").removeClass("Like Love Haha Wow Sad Angry useemojirection");
    //switch (res) {
    //    case "Like":
    //        $(this).closest(".like-feedback-btn").addClass("Like useemojirection")
    //        $(this).closest(".like-feedback-btn").find("[setres]").text(res);
    //        break;
    //    case "Love":
    //        $(this).closest(".like-feedback-btn").addClass("Love useemojirection")
    //        $(this).closest(".like-feedback-btn").find("[setres]").text(res);
    //        break;
    //    case "Haha":
    //        $(this).closest(".like-feedback-btn").addClass("Haha useemojirection");
    //        $(this).closest(".like-feedback-btn").find("[setres]").text(res);
    //        break;
    //    case "Wow":
    //        $(this).closest(".like-feedback-btn").addClass("Wow useemojirection")
    //        $(this).closest(".like-feedback-btn").find("[setres]").text(res);
    //        break;
    //    case "Sad":

    //        $(this).closest(".like-feedback-btn").addClass("Sad useemojirection")
    //        $(this).closest(".like-feedback-btn").find("[setres]").text(res);
    //        break;
    //    case "Angry":
    //        $(this).closest(".like-feedback-btn").addClass("Angry useemojirection")
    //        $(this).closest(".like-feedback-btn").find("[setres]").text(res);
    //        break;

    //}

    var res_imgaddress = $(this).find("img").attr("src");
    $(this).closest(".post_feedback").find(".feedback_responseimg").attr("src", res_imgaddress);
    //$(this).closest(".like-feedback-btn").toggleClass("feedback-response_show");
    $(this).removeClass("active");
    $(this).closest(".like-feedback-btn").removeClass("showemoji");
});

$(".like-feedback-btn").click(function () {

    $(this).toggleClass("liked")
    //showfeedback($(this));

});

//.........ready

$(document).on("click", ".selectwith_img_link.multiple>a", function () {
    if ($(this).hasClass("select_img_link")) {
        $(this).removeClass("select_img_link");
    }
    else {
        $(this).addClass("select_img_link");
    }


});
$(document).on("click", "[tgclass]", function () {

    var toggleClass = $(this).attr("tgclass");
    if ($(this).parent().closest("[tgparent]").hasClass('onlyonetg')) {
        $(this).closest(".onlyonetg").find("[tgclass]").removeClass(toggleClass);
        $(this).addClass(toggleClass);
    }
    else if ($(this).attr("uploadimgcount")) {

        $(this).closest(".onlyonetg").find("[tgclass]").removeClass(toggleClass);
    }

    else {
        $(this).toggleClass(toggleClass);
    }

});

$(document).on("click", "[tgclass_linksingle]>a", function () {

    var toggleClass = $(this).parent().attr("tgclass_linksingle");

    $("[tgclass_linksingle]>a").removeClass(toggleClass)
    $(this).addClass(toggleClass);


});
$(document).on("click", ".tg_on_off", function () {

    $(this).closest("[tg_on_off]").toggleClass("onoff_switch")
});
$(document).on("click", "[remove]", function () {
    $(this).closest("[removeme]").remove();


});
$(document).on("click", "[removeself]", function () {
    $(this).remove();


});
$(document).on("click", ".imgwithremovebtn .postdoc .removemeimg", function () {
    $(this).parent().remove();
    $(".comment_inputbox").removeClass("active");


});
$(document).on("click", ".c_msgfile .postdoc .removemeimg", function () {
    $(this).parent().remove();



});


$(document).on("click", ".sendmsgbtn", function () {

    var file = $(".beforesendfile").html()

    $(".c_msgfile").append(file)
    $(".beforesendfile .postdoc").remove()
    $(this).closest(".comment_inputbox").removeClass("active")



});



$(document).on("click", ".likecounttg", function () {
    $(this).toggleClass("sblinkshowhide");


});

$(document).on("click", "[tiktoktab]", function () {


    var tiktoktab = $(this).attr("tiktoktab");
    $("[tiktokid]").each(function () {
        var tiktokid = $(this).attr("tiktokid");
        if (tiktokid == tiktoktab) {
            $("[tiktokid]").hide();
            $(this).slideDown();
        }
    });
});
$(document).on("click", ".comment_input,.comment_inputbox .fileuploadbtn", function () {
    $("[tiktokid]").hide();

});



$(document).on("touchstart", "[zm]", function () {
    var toggleClass = $(this).attr("zm");
    $(this).closest("." + toggleClass).css("transition", "all .3s linear")
    $(this).closest("." + toggleClass).addClass("zoom");

});
$(document).on("touchend", "[zm]", function () {
    var toggleClass = $(this).attr("zm");
    $(this).closest("." + toggleClass).css("transition", "")
    $(this).closest("." + toggleClass).removeClass("zoom");

});
$(document).on("touchstart", "[zms]", function () {

    $(this).css("transition", "all .3s linear")
    $(this).addClass("zoom");

});
$(document).on("touchend", "[zms]", function () {

    $(this).css("transition", "")
    $(this).removeClass("zoom");

});
$(document).on("keyup", ".enable-valid", function () {
    if ($(this).val().length > 0) {
        $(".enable-valid-me").addClass("enable-valid-enable");
    }
    else {
        $(".enable-valid-me").removeClass("enable-valid-enable");
    }


});


$(document).on("keyup", ".enablechange", function () {
    if ($(this).val().length > 0) {
        $(".enablechangeme").addClass("switchchangeme");
    }
    else {
        $(".enablechangeme").removeClass("switchchangeme");
    }


});


$(document).on("change", ".fileuploadbtn input[type='file']", function () {
    var path = [];
    var name = [];
    var insertimg = $(this).attr("uploadimgid")
    for (var i = 0; i < $(this).get(0).files.length; ++i) {
        name.push($(this).get(0).files[i].name);
        path.push(URL.createObjectURL(event.target.files[i]));

        var extension = name[i].substr((name[i].lastIndexOf('.') + 1));
        switch (extension) {
            case 'jpg':
            case 'png':
            case 'gif':
            case 'GIF':

                $("[insert-img='" + insertimg + "']").append("<a class='postdoc'><img src='" + path[i] + "'></a>");
                break;
            case 'wmv':
            case 'WMV':
            case 'mkv':
            case 'MKV':
            case 'WEBM':
            case 'webm':
            case 'FLV':
            case 'flv':
            case 'avi':
            case 'AVI':
            case 'mp4':
            case 'MP4':
                $("[insert-img='" + insertimg + "']").append("<span class='postdoc'>" +
                                                              '<video width="100%"  controls>' +
                                                             '<source src="' + path[i] + '">'
                                                             + '</video></span>');
                break;


        }


    }

    $(".imgwithremovebtn .postdoc").append("<span class='removemeimg'><i class='fa fa-times'></i></span>");
    $(".imgaspopseries .postdoc").attr("tgclass", "imgaspop");


    $(".beforesendfile").next().addClass("active")

    $("[insert-img='" + insertimg + "']").closest(".fileupload-switch").addClass("hasfile");

    var lengthimg = $("[insert-img='" + insertimg + "']>.postdoc").length;

    $(".enable-valid-me").addClass("enable-valid-enable");


});




/*.............copypaste*/


/*$(document).on("click","[copydataid]",function(){
    var copyid = $(this).attr("copydataid");
    $("'+copyid+'").find()
    
    
});*/
//......selectable..for grouplistitem.
$(document).on("click", ".selectable>.grouplistitem", function () {

    if ($(this).hasClass("selected")) {
        $(this).removeClass("selected");
    }
    else {
        $(this).addClass("selected");
    }



});
$(document).on("click", ".edit_mode_toggle", function () {
    $(this).closest(".mybankcard ").toggleClass("card_edit_state");
    $(this).closest(".mybankcard ").toggleClass("card_saved_state");

});
$(document).on("click", ".mybankcard:not(.notselected)", function () {
    $(".mybankcard").removeClass("cardselected");
    $(this).addClass("cardselected");


});
$(document).on("click", ".datepicker", function () {
    $("body").addClass("mycalenderscroll");
})

$(document).on("click", ".datepicker-done ", function () {
    $("body").removeClass("mycalenderscroll");
})
//filter fnction
function filter_list_content() {
    $("#myInput").on("keyup", function () {
        var value = $(this).val().toLowerCase();
        $("#myTable tr").filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });
}

//...................viewportplugin/.....
// Plugin isInViewport
!function (e, n) { "object" == typeof exports && "undefined" != typeof module ? n(require("jquery"), require("window")) : "function" == typeof define && define.amd ? define("isInViewport", ["jquery", "window"], n) : n(e.$, e.window) }(this, function (e, n) {
    "use strict"; function t(n) { var t = this; if (1 === arguments.length && "function" == typeof n && (n = [n]), !(n instanceof Array)) throw new SyntaxError("isInViewport: Argument(s) passed to .do/.run should be a function or an array of functions"); return n.forEach(function (n) { "function" != typeof n ? (console.warn("isInViewport: Argument(s) passed to .do/.run should be a function or an array of functions"), console.warn("isInViewport: Ignoring non-function values in array and moving on")) : [].slice.call(t).forEach(function (t) { return n.call(e(t)) }) }), this } function o(n) { var t = e("<div></div>").css({ width: "100%" }); n.append(t); var o = n.width() - t.width(); return t.remove(), o } function r(t, i) { var a = t.getBoundingClientRect(), u = a.top, c = a.bottom, f = a.left, l = a.right, d = e.extend({ tolerance: 0, viewport: n }, i), s = !1, p = d.viewport.jquery ? d.viewport : e(d.viewport); p.length || (console.warn("isInViewport: The viewport selector you have provided matches no element on page."), console.warn("isInViewport: Defaulting to viewport as window"), p = e(n)); var w = p.height(), h = p.width(), v = p[0].toString(); if (p[0] !== n && "[object Window]" !== v && "[object DOMWindow]" !== v) { var g = p[0].getBoundingClientRect(); u -= g.top, c -= g.top, f -= g.left, l -= g.left, r.scrollBarWidth = r.scrollBarWidth || o(p), h -= r.scrollBarWidth } return d.tolerance = ~~Math.round(parseFloat(d.tolerance)), d.tolerance < 0 && (d.tolerance = w + d.tolerance), l <= 0 || f >= h ? s : s = d.tolerance ? u <= d.tolerance && c >= d.tolerance : c > 0 && u <= w } function i(n) { if (n) { var t = n.split(","); return 1 === t.length && isNaN(t[0]) && (t[1] = t[0], t[0] = void 0), { tolerance: t[0] ? t[0].trim() : void 0, viewport: t[1] ? e(t[1].trim()) : void 0 } } return {} } e = "default" in e ? e.default : e, n = "default" in n ? n.default : n,/**
 * @author  Mudit Ameta
 * @license https://github.com/zeusdeux/isInViewport/blob/master/license.md MIT
 */
    e.extend(e.expr[":"], { "in-viewport": e.expr.createPseudo ? e.expr.createPseudo(function (e) { return function (n) { return r(n, i(e)) } }) : function (e, n, t) { return r(e, i(t[3])) } }), e.fn.isInViewport = function (e) { return this.filter(function (n, t) { return r(t, e) }) }, e.fn.run = t
});
//# isInViewport

// Play Video
$(function () {
    var $video = $('video');
    var $window = $(window);

    $window.scroll(function () {

        $video.each(function () {
            if ($(this).is(":in-viewport")) {

                $(this)[0].play();
            } else {
                $(this)[0].pause();
            }
        });




    });
});

$(document).on("click", ".poll_call_click", function () {
    $(".timeline_design").hide();
    $(".input-funtion-box .polldesign").show();

    $(".input-funtion-box .polldesign .ques_inp").focus();
    $("#Post_Feed").attr("Poll", "Poll");
});
$(document).on("click", "[design_call]", function () {
    var designadd = $(this).attr("design_call")
    $(".timeline_design").hide();
    $("." + designadd).show();

})






