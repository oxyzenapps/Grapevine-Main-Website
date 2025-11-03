
$(document).ready(function () {
   
    $('.tabs').tabs();
    $('.materialboxed').materialbox();
    $(".modal").modal({
        onOpenStart: function (modal, trigger) {
            var overlayval = this.el.attributes["modal-overlay"]
            var overlaydismiss = this.el.attributes["backdrop-overlay"]
            if (overlayval == undefined) { }
            else {
                var overlayval_node = this.el.attributes["modal-overlay"].nodeValue
                if (overlayval_node == "false") {
                    this.$overlay.remove();
                }
            }
            if (overlaydismiss == undefined) { }
            else {
                var overlaydismiss_node = this.el.attributes["backdrop-overlay"].nodeValue
                if (overlaydismiss_node == "false") {
                    this.options.dismissible = false;
                }
            }
        },
        onOpenEnd: function (modal, trigger) {
            var overlayval = this.el.attributes["modal-overlay"]
            var overlaydismiss = this.el.attributes["backdrop-overlay"]
            if (overlayval == undefined) { }
            else {
                var overlayval_node = this.el.attributes["modal-overlay"].nodeValue
                if (overlayval_node == "false") {
                    this.$overlay.remove();
                }
            }
            if (overlaydismiss == undefined) { }
            else {
                var overlaydismiss_node = this.el.attributes["backdrop-overlay"].nodeValue
                if (overlaydismiss_node == "false") {
                    this.options.dismissible = false;
                }
            }
        }

    });
    $('.carousel.carousel-slider').carousel({
        fullWidth: true,
        autoplay: true
    });
    setInterval(function () {
        $('.carousel').carousel('next');
    }, 5000);
    $('select').formSelect();
    $('.datepicker').datepicker();
    $('.timepicker').timepicker();
    screenlavel();



});

$(document).on("click", "[withmodal]", function () {
    $($(this).attr("withmodal")).modal('open')

});
$(document).on("keyup", "[tgdisabled]", function () {

    var rds = $(this).attr("tgdisabled")
    if ($(this).val().length > 0) {

        $('[href="#' + rds + '"]').removeClass("disabled")
    }
    else {

        $('[href="#' + rds + '"]').addClass("disabled")
    }





});

$(document).on("click", ".modal-close-is", function () {
    $(this).closest(".modal").modal('close')

});
$(document).on("click", ".textclear", function () {
    $(this).prev().val("");
});
$(document).on("click", ".multiframebox  .myframe:not(:first-child)>img:not([src='']) + a", function () {

    $(this).closest(".myframe").find("img").attr("src", "");
});

$(document).on("change", "[tgdisabled]", function () {

    var rds = $(this).attr("tgdisabled")
    if ($(this).val().length > 0) {

        $('[href="#' + rds + '"]').removeClass("disabled")
    }
    else {

        $('[href="#' + rds + '"]').addClass("disabled")
    }





});
function screenlavel() {
    $(".screenbox").each(function () {
        var lenthitems = $(this).find(".screen-items>.screen-level:not(.hide)").length;
        $(this).append("<div class='screen_indicators'></div>")
        for (i = 0; i < lenthitems; i++) {
            $(this).find(".screen_indicators").append("<span></span>")
        }
        var trnwidth = 100 / lenthitems;
        var finwidth = trnwidth;
        if ($(this).hasClass("screenbox-linear")) {
            $(this).find(".screen_indicators>span").css({ "width": "calc(" + trnwidth + "%" })
        }
        else {
            $(this).find(".screen_indicators>span").css({ "width": "calc(" + trnwidth + "% - 10px)" })
        }


        //$(this).find(".screen-items>.screenbox-active").prevAll().addClass("enable-screen")
        //$(this).find(".screen-items>.screenbox-active").nextAll().addClass("dis_enable-screen")

        var indicator_trns_temp = $(this).find(".screen-items>.screenbox-active").prevAll().length;
        var indicator_trns = indicator_trns_temp + 1;
        $(this).find(".screen_indicators>span:nth-child(" + indicator_trns + ")").addClass("indicator-active");

    });

}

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


$(document).on("click", ".gonext_screen", function () {

    $(this).closest(".screenbox").find(".screen-items>.screenbox-active").next().addClass("screenbox-active")
    $(this).closest(".screenbox").find(".screen-items>.screenbox-active").prev().removeClass("screenbox-active")
    var indicator_trns_temp = $(this).closest(".screenbox").find(".screen-items>.screenbox-active").prevAll().length;
    var indicator_trns = indicator_trns_temp + 1;
    $(this).closest(".screenbox").find(".screen_indicators>span:nth-child(" + indicator_trns + ")").addClass("indicator-active");


});
$(document).on("click", ".screen_ref", function () {
    screenlavel();
});
$(document).on("change", ".screen_ref", function () {
    screenlavel();
});
$(document).on("click", ".tg_splash_screen", function () {
    $(this).closest(".screenbox").toggleClass("off_splash_screen");

});