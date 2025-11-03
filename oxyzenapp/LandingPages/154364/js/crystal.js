$(document).ready(function () {

    function validateEmail($email, controlid) {
        var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
        if (!emailReg.test($email)) {

            $('.' + controlid).focus();


        }
        return emailReg.test($email);
    }
    $(document).on("click", ".btnsubmit", function () {
        var btnFormat = $(this).attr("btnForm");
        var name = $('.txtname[txtForm="' + btnFormat + '"]').val();
        var mobileno = $('.mobile[txtForm="' + btnFormat + '"]').val();
        var emailid = $('.email[txtForm="' + btnFormat + '"]').val();
        if (name.trim() == "") {
            $('.txtname[txtForm="' + btnFormat + '"]').addClass('reqfield');
            validate = 1;
            $('.txtname[txtForm="' + btnFormat + '"]').focus();
        }
        else {
            $('.txtname[txtForm="' + btnFormat + '"]').removeClass('reqfield');
        }

        if (mobileno.trim() == "" || mobileno.length != 10) {
            $('.mobile[txtForm="' + btnFormat + '"]').addClass('reqfield');
            validate = 1;
            $('.mobile[txtForm="' + btnFormat + '"]').focus();
        }
        else {
            $('.mobile[txtForm="' + btnFormat + '"]').removeClass('reqfield');
        }

        if (!validateEmail(emailid, "#email")) {
            validate = 1;
            $('.email[txtForm="' + btnFormat + '"]').addClass('reqfield');
            $('.email[txtForm="' + btnFormat + '"]').focus();
        }
        else {
            $('.email[txtForm="' + btnFormat + '"]').removeClass('reqfield');
        }

        if (validate == "0") {
            InsertData(name, mobileno, emailid)
        }

    });
    function InsertData(name, mobileno, emailid) {
        var settings = {
            "async": true,
            "crossDomain": true,
            //"url": "https://www.grapevine.work/OxyzenCRM/CreateLead?WebsiteID=9&project_id=730&FirstName=" + name
            //        + "&LastName=&Email=" + emailid + "&country_code=%2091&Mobile=" + mobileno
            //        + "&Tagtypedata=ProjectId-730-Krishna%20Valley&SalesChannelID=2&AssociateFeedChannelID=0&Source=Google%20Adwords%20&MediaID=2&EntityFeedChannelID=94096&AgencyFeedChannelID=&AgencyContactFeedChanelID=",
            "url": "https://www.grapevine.work/OxyzenCRM/CreateLead?WebsiteID=9&project_id=28604&FirstName=" + name + "&LastName=&Email=" + emailid + "&country_code=+91&Mobile=" + mobileno + "&Tagtypedata=ProjectId-28604-Crystal%20Homes&SalesChannelID=2&AssociateFeedChannelID=0&Source=Google%20Adwords &MediaID=2&EntityFeedChannelID=93997&AgencyFeedChannelID=&AgencyContactFeedChanelID=",
            "method": "GET"
        }
        $.ajax(settings).done(function (response) {
            console.log(response);
        });
    }
   
});