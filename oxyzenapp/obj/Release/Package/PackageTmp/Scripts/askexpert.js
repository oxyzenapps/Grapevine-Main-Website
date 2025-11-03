$(document).ready(function () {
    var path = window.location.pathname;
    var page = path.split("/").pop();
    page = page.toUpperCase();
    console.log(page);


    var hidname = $(".spannamelog").text();
    var hidemail = $("#txthiddenemail").val();
    var hidmobile = $("#txthiddenmobile").val();
    var hidappid = $("#txthiddenapplicantid").val();
    var hidisgoogle = $("#txtisgoogle").val();
    var hiddenemailver = $("#txthiddenemailver").val();
    var hiddenmobilever = $("#txthiddenmobilever").val();
    if (hiddenemailver != "") {
        hiddenemailver = hiddenemailver.toUpperCase();

    }
    if (hiddenmobilever != "") {
        hiddenmobilever = hiddenmobilever.toUpperCase();
    }
    var pagename = window.location.pathname;
    var projectname = $(".project-title").text();
    var msg = "";
    var p = pagename.split("/");
    var ProjectID;
    var Tagtypedata;
    var Tagtype;
    var upperpagename = p[1];
    var upperpagename1 = p[2];
    if (upperpagename != "" && upperpagename != null) {
        upperpagename = upperpagename.toUpperCase();
    }
    if (upperpagename1 != "" && upperpagename1 != null) {
        upperpagename1 = upperpagename1.toUpperCase();
    }
    var Interaction_TypeID;
    var Placement;
    Interaction_TypeID = GetParameterValues('InteractionID');
    Placement = GetParameterValues('Placement');
    var origin = window.location.origin;
    var url = origin + pagename;
    if (upperpagename == "SINGLEPROPERTY") {
        ProjectID = p[2];
        Tagtype = Tagtypedata = "ProjectID-" + ProjectID + "-" + projectname;
        sendapiviewed({ 'WebsiteID': '3', 'Interaction_TypeID': '4', 'PageName': 'Single Property', 'Placement': 'PageLoad', 'Tagtypedata': Tagtypedata, 'Interaction_Message': 'Page Viewed', 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'ContactID': hidappid, 'project_id': ProjectID })
        if (hidisgoogle == "1") {

            sendapiviewed({ 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': Interaction_TypeID, 'URL': url, 'PageName': 'Single Property', 'Placement': Placement, 'Interaction_Message': 'Google Adword Click', 'Tagtypedata': Tagtypedata, 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'project_id': ProjectID })
        }
    }
    //if (upperpagename1 == "SINGLEPROPERTY") {
    //    ProjectID = GetParameterValues('Project_ID');
    //    Tagtypedata = "ProjectID-" + ProjectID + "-" + projectname;
    //    sendapiviewed({ 'WebsiteID': '3', 'Interaction_TypeID': '4', 'PageName': 'Single Property', 'Placement': 'PageLoad', 'Tagtypedata': Tagtypedata, 'Interaction_Message': 'Page Viewed', 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'ContactID': hidappid, 'project_id': ProjectID })
    //    if (hidisgoogle == "1") {

    //       // sendapiviewed({ 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': Interaction_TypeID, 'URL': url, 'PageName': 'Single Property', 'Placement': Placement, 'Interaction_Message': 'Google Adword Click', 'Tagtypedata': Tagtypedata, 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'project_id': ProjectID })
    //    }
    //}
    if (pagename == "/" || pagename == "") {
        pagename = "Index";
    }

    function GetParameterValues(param) {
        var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
        for (var i = 0; i < url.length; i++) {
            var urlparam = url[i].split('=');
            if (urlparam[0] == param) {
                return urlparam[1].split("#")[0];
            }
        }
    }


    //----------------------
    $(".reviewsection").delegate(".config-tag_cross", "click", function () {
        $(this).parent().detach();
        msg = "";
        $(".bhk_namesite").each(function () {
            msg += $(this).html() + ",";
        });
        msg = msg.substring(0, msg.length - 1);
    });//

    $(".bhk_namesite").each(function () {
        msg += $(this).html() + ",";
    });//

    msg = msg.substring(0, msg.length - 1);
    $(".btnasksbmt").click(function () {


        var i = 0;
        removest();
        var name = $(".txtaskname").val();
        var mobile = $(".txtaskmblno").val();
        var email = $(".txtaskemail").val();
        var msg = $('.txtmsg').val();
        $('.mandask').each(function () {
            if ($.trim($(this).val()) == '') {
                isValid = false;
                $(this).css({ "border": "1px solid red" });
                i = 1;
                $(this).focus();
            }
            else {
                $(this).css({ "border": "" });
            }
        });

        if (mobile != "") {
            if (!validateEmail(email)) {
                i = 1;
            }
            //else if (!mobilevalid(mobile)) {
            //    i = 1;
            //}
        }

        if (i == 0) {
            if (hidappid == "" || hidappid == null) {
                sendapi({ 'project_id': ProjectID, 'Tagtypedata': Tagtype, 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '6', 'Placement': 'Center', 'Interaction_Message': msg, 'CallerPhoneNumber': mobile, 'Name': name, 'Email': email })
                $(".iframeloaded").removeClass("active");
            }
            else if (hidappid != "" && hidappid != null) {
                if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
                    sendapi({ 'project_id': ProjectID, 'Tagtypedata': Tagtype, 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '6', 'Placement': 'Center', 'Interaction_Message': msg, 'CallerPhoneNumber': mobile, 'Name': name, 'Email': email})

                    $(".iframeloaded").removeClass("active");
                }
                else {
                    verification();
                }
            }
        }



    });

    $(".btncbsbmt").click(function () {

        var i = 0;
        removest();
        var namecb = $(".txtcbname").val();
        var mobilecb = $(".txtcbmblno").val();
        var emailcb = $(".txtcbemail").val();
        $('.mandcb').each(function () {
            if ($.trim($(this).val()) == '') {
                isValid = false;
                $(this).css({ "border": "1px solid red" });
                i = 1;
                $(this).focus();
            }
            else {
                $(this).css({ "border": "" });
            }
        });

        if (mobilecb != "") {
            if (!validateEmail1(emailcb)) {
                i = 1;
            }

        }

        if (i == 0) {

            if (hidappid == "" || hidappid == null) {
                sendapi({ 'project_id': ProjectID, 'Tagtypedata': Tagtype, 'WebsiteID': '3', 'Interaction_TypeID': '5', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '1', 'Placement': 'Top', 'CallerPhoneNumber': mobilecb, 'Name': namecb, 'Email': emailcb, 'Interaction_Message': 'Call' })

            }

            else if (hidappid != "" && hidappid != null) {
                if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
                    sendapi({ 'project_id': ProjectID, 'Tagtypedata': Tagtype, 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': '5', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '1', 'Placement': 'Top', 'CallerPhoneNumber': mobilecb, 'Name': namecb, 'Email': emailcb, 'Interaction_Message': 'Call' })

                }
                else {
                    verification();
                }
            }
            $("#flip1").click();
        }

    });


    $(".reviewsection").delegate(".btnsingleprobcallback", "click", function () {

        //$(".btnsingleprobcallback").click(function () {
        var txtname = $(".txtname").val();
        var txtphone = $(".txtphone").val();
        var txtcountry_code = $(".txtcountry-code").val();
        var txtemail = $(".txtemail").val();
        var reviewtype = 'Site Visit';
        var propid = 1;
        if (txtname == "" || txtphone == "" || txtcountry_code == "" || txtemail == "") {
            alert("Please Enter all fields.");
        } else {

            if (hidappid == "" || hidappid == null) {
                sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': 'SingleProperty', 'Form_ButtonID': '1', 'Placement': 'Right', 'CallerPhoneNumber': txtcountry_code + txtphone, 'Name': txtname, 'Email': txtemail, 'Interaction_Message': msg, 'Tagtypedata': Tagtypedata, 'project_id': ProjectID })
            }

            else if (hidappid != "" && hidappid != null) {
                if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
                    sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': 'SingleProperty', 'Form_ButtonID': '1', 'Placement': 'Right', 'CallerPhoneNumber': txtcountry_code + txtphone, 'Name': txtname, 'Email': txtemail, 'Interaction_Message': msg, 'Tagtypedata': Tagtypedata, 'ContactID': hidappid, 'project_id': ProjectID })

                }
                else {
                    verification();
                }
            }
        }


    });//


    $(".reviewsection").delegate(".btnsitevisit", "click", function () {
        //$(".btnsitevisit").click(function () {

        var txtname = $(".txtname").val();
        var txtphone = $(".txtphone").val();
        var txtcountry_code = $(".txtcountry-code").val();
        var txtemail = $(".txtemail").val();
        var reviewtype = 'Site Visit';
        var propid = 1;
        if (txtname == "" || txtphone == "" || txtcountry_code == "" || txtemail == "") {
            alert("Please Enter all fields.");
        } else {

            if (hidappid == "" || hidappid == null) {
                sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': 'SingleProperty', 'Form_ButtonID': '2', 'Placement': 'Right', 'CallerPhoneNumber': txtcountry_code + txtphone, 'Name': txtname, 'Email': txtemail, 'Interaction_Message': msg, 'Tagtypedata': Tagtypedata, 'project_id': ProjectID })
            }

            else if (hidappid != "" && hidappid != null) {
                if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
                    sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': 'SingleProperty', 'Form_ButtonID': '2', 'Placement': 'Right', 'CallerPhoneNumber': txtcountry_code + txtphone, 'Name': txtname, 'Email': txtemail, 'Interaction_Message': msg, 'Tagtypedata': Tagtypedata, 'ContactID': hidappid, 'project_id': ProjectID })
                }
                else {
                    verification();
                }
            }
        }

    });//


    function validateEmail($email) {
        var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
        if (!emailReg.test($email)) {
            $(".txtaskemail").css({ "border": "1px solid red" });
            $(".txtaskemail").focus();
        } else {
            $(".txtaskemail").css({ "border": "" });
        }
        return emailReg.test($email);
    }//

    function mobilevalid($mobileval) {
        var filter = /^[0-9][0-9]{9}$/;
        if (!filter.test($mobileval)) {
            $(".txtaskmblno").css({ "border": "1px solid red" });
            $(".txtaskmblno").focus();
        } else {
            $(".txtaskmblno").css({ "border": "" });
        }
        return filter.test($mobileval);
    }//

    function validateEmail1($email) {
        var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
        if (!emailReg.test($email)) {
            $(".txtcbemail").css({ "border": "1px solid red" });
            $(".txtcbemail").focus();
        } else {
            $(".txtcbemail").css({ "border": "" });
        }
        return emailReg.test($email);
    }//

    function mobilevalid1($mobileval) {
        var filter = /^[0-9][0-9]{9}$/;
        if (!filter.test($mobileval)) {
            $(".txtcbmblno").css({ "border": "1px solid red" });
            $(".txtcbmblno").focus();
        } else {
            $(".txtcbmblno").css({ "border": "" });
        }
        return filter.test($mobileval);
    }//

    function removest() {
        $('input').each(function () {
            var s = $(this).val();
            s = s.replace("'", "`");
            $(this).val(s);
        });
    }//

    function sendapi(record) {
        $.ajax({
            type: "POST",
            url: "/Interactions/Index",
            data: record,
            success: function (response) {

                alert("Thanks! Our Sales Advisor will get back you shortly.");

            },
            error: function (response) {
            }
        });
    }//

    function sendapiviewed(record) {
        $.ajax({
            type: "POST",
            url: "/Interactions/Index",
            data: record,
            success: function (response) {

            },
            error: function (response) {
            }
        });
    }
});

function verification() {
    $("#verificationmessagepopup").show();
    $("#verifyaccount").click(function () {
        $(".verfdiv").show();
        $("#verificationmessagepopup").hide();
    });
    $("#verifycancel").click(function () {
        $("#verificationmessagepopup").hide();
    });    
}//


