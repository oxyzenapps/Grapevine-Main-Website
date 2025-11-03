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
        var mobileno = $('.ddlselectcode').val() +' '+ $('.mobile[txtForm="' + btnFormat + '"]').val();
        var emailid = $('.email[txtForm="' + btnFormat + '"]').val();
		var validate = 0;
        if (name.trim() == "") {
            $('.txtname[txtForm="' + btnFormat + '"]').addClass('reqfield');
            validate = 1;
            $('.txtname[txtForm="' + btnFormat + '"]').focus();
        }
        else {
            $('.txtname[txtForm="' + btnFormat + '"]').removeClass('reqfield');
        }

        if (mobileno.trim() == "") {
            $('.mobile[txtForm="' + btnFormat + '"]').addClass('reqfield');
            validate = 1;
            $('.mobile[txtForm="' + btnFormat + '"]').focus();
        }
        else {
            $('.mobile[txtForm="' + btnFormat + '"]').removeClass('reqfield');
        }

        if(emailid != '')
		{
			if (!validateEmail(emailid, "#email")) {
				validate = 1;
				$('.email[txtForm="' + btnFormat + '"]').addClass('reqfield');
				$('.email[txtForm="' + btnFormat + '"]').focus();
			}
			else {
				$('.email[txtForm="' + btnFormat + '"]').removeClass('reqfield');
			}
		}

        if (validate == "0") {
            InsertData(name, mobileno, emailid)

			$('.txtname').val('');
			$('.txtname').html('');
			$('.mobile').val('');
			$('.email').val('');

        }

    });
    function InsertData(name, mobileno, emailid) {
        var settings = {
            "async": true,
            "crossDomain": true,
            "url": "https://www.grapevine.work/OxyzenCRM/CreateLead?WebsiteID=9&project_id=30483&FirstName=" + name + "&LastName=&Email=" + emailid + "&country_code=+91&Mobile=" + mobileno + "&Tagtypedata=ProjectId-30483-VikrantAgro%farm&SalesChannelID=2&AssociateFeedChannelID=0&Source=Google%20Adwords &MediaID=2&EntityFeedChannelID=93997&AgencyFeedChannelID=&AgencyContactFeedChanelID=",
            "method": "GET"
        }
		
        $.ajax(settings).done(function (response) {
            console.log(response);
        });
    }
   
});