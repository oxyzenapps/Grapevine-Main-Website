$(document).ready(function () {
    //var hidname = $(".spannamelog").text();
    //var hidemail = $("#txthiddenemail").val();
    //var hidmobile = $("#txthiddenmobile").val();
    //var hidappid = $("#txthiddenapplicantid").val();
    //var hidisgoogle = $("#txtisgoogle").val();
    //var hiddenemailver = $("#txthiddenemailver").val();
    //var hiddenmobilever = $("#txthiddenmobilever").val();
    //if (hiddenemailver != "") {
    //    hiddenemailver = hiddenemailver.toUpperCase();

    //}
    //if (hiddenmobilever != "") {
    //    hiddenmobilever = hiddenmobilever.toUpperCase();
    //}
    //var pagename = window.location.pathname;
    //var projectname = $(".project-title").text();
    //var msg = "";
    //var p = pagename.split("/");
    //var ProjectID;
    //var Tagtypedata;
    //var upperpagename = p[1];
    //var upperpagename1 = p[2];
    //if (upperpagename != "" && upperpagename != null) {
    //    upperpagename = upperpagename.toUpperCase();
    //}
    //if (upperpagename1 != "" && upperpagename1 != null) {
    //    upperpagename1 = upperpagename1.toUpperCase();
    //}
    //var Interaction_TypeID;
    //var Placement;
    //Interaction_TypeID = GetParameterValues('InteractionID');
    //Placement = GetParameterValues('Placement');
    //var origin = window.location.origin;
    //var url = origin + pagename;
    //if (upperpagename == "SINGLEPROPERTY") {
    //    ProjectID = p[2];
    //    Tagtypedata = "ProjectID-" + ProjectID + "-" + projectname;
    //    sendapiviewed({ 'WebsiteID': '3', 'Interaction_TypeID': '4', 'PageName': 'Single Property', 'Placement': 'PageLoad', 'Tagtypedata': Tagtypedata, 'Interaction_Message': 'Page Viewed', 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'ContactID': hidappid, 'project_id': ProjectID })
    //    if (hidisgoogle == "1") {

    //        sendapiviewed({ 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': Interaction_TypeID, 'URL': url, 'PageName': 'Single Property', 'Placement': Placement, 'Interaction_Message': 'Google Adword Click', 'Tagtypedata': Tagtypedata, 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'project_id': ProjectID })
    //    }
    //}
    ////if (upperpagename1 == "SINGLEPROPERTY") {
    ////    ProjectID = GetParameterValues('Project_ID');
    ////    Tagtypedata = "ProjectID-" + ProjectID + "-" + projectname;
    ////    sendapiviewed({ 'WebsiteID': '3', 'Interaction_TypeID': '4', 'PageName': 'Single Property', 'Placement': 'PageLoad', 'Tagtypedata': Tagtypedata, 'Interaction_Message': 'Page Viewed', 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'ContactID': hidappid, 'project_id': ProjectID })
    ////    if (hidisgoogle == "1") {

    ////       // sendapiviewed({ 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': Interaction_TypeID, 'URL': url, 'PageName': 'Single Property', 'Placement': Placement, 'Interaction_Message': 'Google Adword Click', 'Tagtypedata': Tagtypedata, 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'project_id': ProjectID })
    ////    }
    ////}
    //if (pagename == "/" || pagename == "") {
    //    pagename = "Index";
    //}

    //function GetParameterValues(param) {
    //    var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    //    for (var i = 0; i < url.length; i++) {
    //        var urlparam = url[i].split('=');
    //        if (urlparam[0] == param) {
    //            return urlparam[1].split("#")[0];
    //        }
    //    }
    //}

    //// -----------------pricesheet------------



    //$(".price-model").click(function () {
    //    if (hidappid != "" && hidappid != null) {
    //        if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
    //            var ProjectID = $(this).attr('project_id');
    //            var proconfigid = $(this).attr('project_config_id');
    //            var proconfigvalue = "";
    //            $(".doc.z-active").find(".salarea").each(function () {
    //                if ($(this).hasClass('z-active')) {
    //                    proconfigvalue = $(this).children().text();
    //                }
    //            });
    //            var url = "/Interactions/Pricesheet?ProjectID=" + ProjectID + "&Project_Config_Id=" + proconfigid + "&SalesPrice=0";

    //            $.get(url, function (data) {
    //                $("#model-body").empty();
    //                $("#model-body").append(data);
    //                $("#pricesheet").addClass("show");
    //                $("#pricesheet").show();
    //                var intersalesunit = $("#saleareaunit").text();
    //                var intersalecurrency = $("#salepricecurrency").text();
    //                //if (intersalecurrency == "")
    //                //{
    //                //    intersalecurrency = "`";
    //                //}
    //                var salesprice = intersalecurrency + $(".txtpricetab").val() + intersalesunit;
    //                var amountcurr = $(".amountcurr").text();
    //                //if (amountcurr == "") {
    //                //    amountcurr = "`";
    //                //}
    //                var AIV = $("#lblaiv").text();
    //                var BV = $(".lblamount").eq(0).html();
    //                var AV = $(".lblsubtotal").eq(0).html();
    //                var MC = $(".lblsubtotal").eq(1).html();
    //                var GT = $(".lblsubtotal").eq(2).html();
    //                var interactionamt = ";BV-" + amountcurr + BV + ";AV-" + amountcurr + AV + ";MC-" + amountcurr + MC + ";GT-" + amountcurr + GT + ";AIV-" + amountcurr + AIV;
    //                Tagtypedata = "ProjectID-" + ProjectID + "-" + projectname + "," + "Project_Config_Id-" + proconfigid + "-" + proconfigvalue + "," + "SalesRate-" + salesprice + "-Saleable Rate";
    //                var interactionmsg = interactionamt;
    //                sendapiviewed({ 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': '10', 'PageName': 'Single Property', 'Form_ButtonID': '11', 'Placement': 'Pop Up', 'Interaction_Message': interactionmsg, 'Tagtypedata': Tagtypedata, 'project_id': ProjectID })
    //            });
    //            $("#verificationmessagepopup").hide();
    //        }
    //        else {
    //            verification();
    //        }
    //    }


    //});

    //$("#pricesheet").delegate(".txtpricetab", "blur", function () {
    //    if (hidappid != "" && hidappid != null) {
    //        var ProjectID = $(".pricepaymentsheetdetail").attr('project_id');
    //        var proconfigid = $(".pricepaymentsheetdetail").attr('project_config_id');
    //        var salesprice = $(this).val();
    //        var proconfigvalue = "";
    //        $(".doc.z-active").find(".salarea").each(function () {
    //            if ($(this).hasClass('z-active')) {
    //                proconfigvalue = $(this).children().text();
    //            }
    //        });
    //        var intersalesunit = $("#saleareaunit").text();
    //        var intersalecurrency = $("#salepricecurrency").text();
    //        //if (intersalecurrency == "") {
    //        //    intersalecurrency = "`";
    //        //}

    //        var interacsales = intersalecurrency + salesprice + intersalesunit;

    //        Tagtypedata = "ProjectID-" + ProjectID + "-" + projectname + "," + "Project_Config_Id-" + proconfigid + "-" + proconfigvalue + "," + "SalesRate-" + interacsales + "-Saleable Rate";
    //        var url = "/Interactions/Pricesheet?ProjectID=" + ProjectID + "&Project_Config_Id=" + proconfigid + "&SalesPrice=" + salesprice;
    //        $.get(url, function (data) {
    //            $("#model-body").empty();
    //            $("#model-body").append(data);
    //            $("#pricesheet").addClass("show");
    //            $("#pricesheet").show();
    //            var amountcurr = $(".amountcurr").text();
    //            var AIV = $("#lblaiv").text();
    //            var BV = $(".lblamount").eq(0).html();
    //            var AV = $(".lblsubtotal").eq(0).html();
    //            var MC = $(".lblsubtotal").eq(1).html();
    //            var GT = $(".lblsubtotal").eq(2).html();
    //            //if (amountcurr == "")
    //            //{
    //            //    amountcurr = "`";
    //            //}
    //            var interactionamt = "BV-" + amountcurr + BV + ";AV-" + amountcurr + AV + ";MC-" + amountcurr + MC + ";GT-" + amountcurr + GT + ";AIV-" + amountcurr + AIV;


    //            var interactionmsg = interactionamt;

    //            sendapiviewed({ 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': '10', 'PageName': 'Single Property', 'Form_ButtonID': '11', 'Placement': 'Pop Up', 'Interaction_Message': interactionmsg, 'Tagtypedata': Tagtypedata, 'project_id': ProjectID })
    //        });
    //    }



    //});














    ////----------------------
    //$(".reviewsection").delegate(".config-tag_cross", "click", function () {
    //    $(this).parent().detach();
    //    msg = "";
    //    $(".bhk_namesite").each(function () {
    //        msg += $(this).html() + ",";
    //    });
    //    msg = msg.substring(0, msg.length - 1);
    //});

    //$(".bhk_namesite").each(function () {
    //    msg += $(this).html() + ",";
    //});

    //msg = msg.substring(0, msg.length - 1);
    //$(".btnasksbmt").click(function () {


    //    var i = 0;
    //    removest();
    //    var name = $(".txtaskname").val();
    //    var mobile = $(".txtaskmblno").val();
    //    var email = $(".txtaskemail").val();
    //    var msg = $('.txtmsg').val();
    //    $('.mandask').each(function () {
    //        if ($.trim($(this).val()) == '') {
    //            isValid = false;
    //            $(this).css({ "border": "1px solid red" });
    //            i = 1;
    //            $(this).focus();
    //        }
    //        else {
    //            $(this).css({ "border": "" });
    //        }
    //    });

    //    if (mobile != "") {
    //        if (!validateEmail(email)) {
    //            i = 1;
    //        }
    //        //else if (!mobilevalid(mobile)) {
    //        //    i = 1;
    //        //}
    //    }

    //    if (i == 0) {
    //        if (hidappid == "" || hidappid == null) {
    //            sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '6', 'Placement': 'Right', 'Interaction_Message': msg, 'CallerPhoneNumber': mobile, 'Name': name, 'Email': email })
    //        }
    //        else if (hidappid != "" && hidappid != null) {
    //            if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
    //                sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '6', 'Placement': 'Right', 'Interaction_Message': msg, 'CallerPhoneNumber': mobile, 'Name': name, 'Email': email, 'ContactID': hidappid })

    //            }
    //            else {
    //                verification();
    //            }
    //        }
    //    }



    //});

    //$(".btncbsbmt").click(function () {

    //    var i = 0;
    //    removest();
    //    var namecb = $(".txtcbname").val();
    //    var mobilecb = $(".txtcbmblno").val();
    //    var emailcb = $(".txtcbemail").val();
    //    $('.mandcb').each(function () {
    //        if ($.trim($(this).val()) == '') {
    //            isValid = false;
    //            $(this).css({ "border": "1px solid red" });
    //            i = 1;
    //            $(this).focus();
    //        }
    //        else {
    //            $(this).css({ "border": "" });
    //        }
    //    });

    //    if (mobilecb != "") {
    //        if (!validateEmail1(emailcb)) {
    //            i = 1;
    //        }

    //    }

    //    if (i == 0) {

    //        if (hidappid == "" || hidappid == null) {
    //            sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '5', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '1', 'Placement': 'Top', 'CallerPhoneNumber': mobilecb, 'Name': namecb, 'Email': emailcb, 'Interaction_Message': 'Call' })

    //        }

    //        else if (hidappid != "" && hidappid != null) {
    //            if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
    //                sendapi({ 'WebsiteID': '3', 'ContactID': hidappid, 'Interaction_TypeID': '5', 'PageName': pagename.replace("/Web/", ""), 'Form_ButtonID': '1', 'Placement': 'Top', 'CallerPhoneNumber': mobilecb, 'Name': namecb, 'Email': emailcb, 'Interaction_Message': 'Call' })

    //            }
    //            else {
    //                verification();
    //            }
    //        }
    //        $("#flip1").click();
    //    }

    //});


    $(".reviewsection").delegate(".btnsingleprobcallback", "click", function () {
        var i = 0;
        //$(".btnsingleprobcallback").click(function () {
        var txtname = $(".txtname").val();
        var txtphone = $(".txtphone").val();
        var txtcountry_code = $(".txtcountry-code").val();
        var txtemail = $(".txtemail").val();
        var reviewtype = 'Site Visit';
        var propid = 1;
        if (txtname == "" || txtphone == "" || txtcountry_code == "" || txtemail == "") {
            i = 1;
            alert("Please Enter all fields.");
        }
        var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
        if (!emailReg.test(txtemail)) {
            $(".txtemail").css({ "border": "1px solid red" });
            $(".txtemail").focus();
            i = 1;
        } else {
            $(".txtemail").css({ "border": "" });
        }
        
        if (i == 0) {

            if (hidappid == "" || hidappid == null) {
                sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': 'SingleProperty', 'Form_ButtonID': '1', 'Placement': 'Right', 'CallerPhoneNumber': txtcountry_code + txtphone, 'Name': txtname, 'Email': txtemail, 'Interaction_Message': msg, 'Tagtypedata': Tagtypedata, 'project_id': ProjectID })
            }

            //else if (hidappid != "" && hidappid != null) {
            //    if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
            //        sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': 'SingleProperty', 'Form_ButtonID': '1', 'Placement': 'Right', 'CallerPhoneNumber': txtcountry_code + txtphone, 'Name': txtname, 'Email': txtemail, 'Interaction_Message': msg, 'Tagtypedata': Tagtypedata, 'ContactID': hidappid, 'project_id': ProjectID })

            //    }
            //    else {
            //        verification();
            //    }
            //}
        }


    });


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

            //else if (hidappid != "" && hidappid != null) {
            //    if (hiddenemailver == "Y" && hiddenmobilever == "Y") {
            //        sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '10', 'PageName': 'SingleProperty', 'Form_ButtonID': '2', 'Placement': 'Right', 'CallerPhoneNumber': txtcountry_code + txtphone, 'Name': txtname, 'Email': txtemail, 'Interaction_Message': msg, 'Tagtypedata': Tagtypedata, 'ContactID': hidappid, 'project_id': ProjectID })
            //    }
            //    else {
            //        verification();
            //    }
            //}
        }

    });

    //$(".shortlistproject").click(function () {

    //    sendapi({ 'WebsiteID': '3', 'Interaction_TypeID': '9', 'PageName': 'SingleProperty', 'Placement': 'Top', 'Tagtypedata': Tagtypedata, 'CallerPhoneNumber': hidmobile, 'Name': hidname, 'Email': hidemail, 'ContactID': hidappid, 'project_id': ProjectID })
    //});

    ///print in pdf----
    //var doc = new jsPDF();
    //var specialElementHandlers = {
    //    '#editor': function (element, renderer) {
    //        return true;
    //    }
    //};
    //var pdfexport=0;
    //$("#pricesheet").delegate(".pdf_download", "click", function () {
    //    //$('.downloadpricesheet').show();
    //    doc.fromHTML($('.downloadpricesheet').html(), 15, 15, {
    //        'width': 170,
    //        'elementHandlers': specialElementHandlers
    //    });
    //    doc.save('sample-file.pdf');

    //});

    //var click1 = "return xepOnline.Formatter.Format('downloadpricesheet', {render:'download',filename:'PriceSheet'})";
    //jQuery('#pricesheet').append('<button onclick="' + click1 + '">PDFclick</button>');

    //var doc = new jsPDF();
    //var specialElementHandlers = {
    //    '#editor': function (element, renderer) {
    //        return true;
    //    }
    //};
    //var pdfexport = 0;
    //$("#pricesheet").delegate(".pdf_download", "click", function () {
    //    var click1 = "return xepOnline.Formatter.Format('downloadpricesheet', {render:'download',filename:'PriceSheet'})";
    //    jQuery('#pricesheet').append('<button class="sd" onclick="' + click1 + '">PDFclick</button>');
    //    $(".sd").eq(0).click();
    //});

    //$("#pricesheet").delegate(".fa-envelope-open-o", "click", function () {
    //    var htmlis = $(".downloadpricesheet").html();
    //    $("#emailpricesheet").show();
    //    //$.ajax({
    //    //    type: "POST",
    //    //    url: "/Web/SendPDFEmail",
    //    //    data: { 'htmlis': htmlis },
    //    //    success: function (response) {
    //    //        alert("Pricesheet is send to your email.");
    //    //    },
    //    //    error: function (response) {
    //    //    }
    //    //});
    //});

    //$(".btnsendpc").click(function () {
    //    var htmlis = $(".downloadpricesheet").html();
    //    var emailpc = $(".txtemailpc").val();
    //    var msgpc = $(".txtmsgpc").val();
    //    if (emailpc == "") {
    //        alert("Please Enter Email ID.");
    //        return false;
    //    } else {
    //        $.ajax({
    //            type: "POST",
    //            url: "/Web/SendPDFEmail",
    //            data: { 'htmlis': htmlis, 'emailpc': emailpc, 'msgpc': msgpc },
    //            success: function (response) {
    //                alert("Pricesheet is sent to your email.");
    //                $('#emailpricesheet').hide();
    //                $('#overlay').hide();
    //                $(".overlayis").hide();
    //            },
    //            error: function (response) {
    //                alert("Something went wrong.");
    //            }
    //        });
    //    }
    //});

    //$(".close_imgemlpc").click(function () {
    //    $('#emailpricesheet').hide();
    //    $('#overlay').hide();
    //    $(".overlayis").hide();

    //});

    //------------------


    //function validateEmail($email) {
    //    var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
    //    if (!emailReg.test($email)) {
    //        $(".txtaskemail").css({ "border": "1px solid red" });
    //        $(".txtaskemail").focus();
    //    } else {
    //        $(".txtaskemail").css({ "border": "" });
    //    }
    //    return emailReg.test($email);
    //}

    //function mobilevalid($mobileval) {
    //    var filter = /^[0-9][0-9]{9}$/;
    //    if (!filter.test($mobileval)) {
    //        $(".txtaskmblno").css({ "border": "1px solid red" });
    //        $(".txtaskmblno").focus();
    //    } else {
    //        $(".txtaskmblno").css({ "border": "" });
    //    }
    //    return filter.test($mobileval);
    //}

    //function validateEmail1($email) {
    //    var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
    //    if (!emailReg.test($email)) {
    //        $(".txtcbemail").css({ "border": "1px solid red" });
    //        $(".txtcbemail").focus();
    //    } else {
    //        $(".txtcbemail").css({ "border": "" });
    //    }
    //    return emailReg.test($email);
    //}

    //function mobilevalid1($mobileval) {
    //    var filter = /^[0-9][0-9]{9}$/;
    //    if (!filter.test($mobileval)) {
    //        $(".txtcbmblno").css({ "border": "1px solid red" });
    //        $(".txtcbmblno").focus();
    //    } else {
    //        $(".txtcbmblno").css({ "border": "" });
    //    }
    //    return filter.test($mobileval);
    //}

    function removest() {
        $('input').each(function () {
            var s = $(this).val();
            s = s.replace("'", "`");
            $(this).val(s);
        });
    }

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
    }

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


}


