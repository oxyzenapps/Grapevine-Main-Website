$(document).ready(function () {


	   function isValidEmailAddress(emailAddress) {
        var pattern = /^([a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+(\.[a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+)*|"((([ \t]*\r\n)?[ \t]+)?([\x01-\x08\x0b\x0c\x0e-\x1f\x7f\x21\x23-\x5b\x5d-\x7e\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|\\[\x01-\x09\x0b\x0c\x0d-\x7f\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))*(([ \t]*\r\n)?[ \t]+)?")@(([a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.)+([a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.?$/i;
        return pattern.test(emailAddress);
    }  


    function validateEmail($email, controlid) {
        var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
        if (!emailReg.test($email)) {

            $('.' + controlid).focus();


        }
        return emailReg.test($email);
    }

	$(".closepopup").click(function(){
		$(".popup_name_tri").addClass("hide");

	});

    $(document).on("click", ".btnsubmit", function () {
        var btnFormat = $(this).attr("btnForm");
        var name = $('.txtname[txtForm="' + btnFormat + '"]').val();
        var mobileno = $('.ddlselectcode').val() +' '+ $('.mobile[txtForm="' + btnFormat + '"]').val();
        var emailid = $('.email[txtForm="' + btnFormat + '"]').val();
		var validate = 0;

	//if(emailid == ''){
	//	validate = 1;
	//	$('.errormsg[txtForm="' + btnFormat + '"]').html("Enter Email ID");
	//	
	//}
		
		//if($('.mobile[txtForm="' + btnFormat + '"]').val() == ""){
		//	$(".phonesmsg").html("Enter Mobile No.");
		//}

		if(btnFormat=="1")
		{
		if ($('#checkbox1').is(':checked')) {
			validate = 0;
			$(".para1").css({"color" : "Black"});
		}
		else
		{
			validate = 1;
			$(".para1").css({"color" : "Red"});
		}
		}

		if(btnFormat=="2")
		{
		if ($('#checkbox2').is(':checked')) {
			validate = 0;
			$(".para2").css({"color" : "Black"});
		}
		else
		{
			validate = 1;
			$(".para2").css({"color" : "Red"});
		}
		}

		if(emailid == ''){
            $('.email[txtForm="' + btnFormat + '"]').addClass('reqfield');
            validate = 1;
            $('.email[txtForm="' + btnFormat + '"]').focus();
			$('.errormsg[txtForm="' + btnFormat + '"]').html("Enter Email ID");
        }
        else {
            $('.email[txtForm="' + btnFormat + '"]').removeClass('reqfield');
	     	$('.errormsg[txtForm="' + btnFormat + '"]').html("");
        }



        if (name.trim() == "") {
            $('.txtname[txtForm="' + btnFormat + '"]').addClass('reqfield');
            validate = 1;
            $('.txtname[txtForm="' + btnFormat + '"]').focus();
			$('.namemsg[txtForm="' + btnFormat + '"]').html("Enter Name");
        }
        else {
            $('.txtname[txtForm="' + btnFormat + '"]').removeClass('reqfield');
	     	$('.namemsg[txtForm="' + btnFormat + '"]').html("");
        }

        if (mobileno.trim() == "") {
            $('.mobile[txtForm="' + btnFormat + '"]').addClass('reqfield');
            validate = 1;
            $('.mobile[txtForm="' + btnFormat + '"]').focus();
			$('.phonesmsg').html("Please Fill the Phone no.");
        }
        else {
            $('.mobile[txtForm="' + btnFormat + '"]').removeClass('reqfield');
        }

        if(emailid != '')
		{
			//if (!validateEmail(emailid, ".email")) {
			if (!isValidEmailAddress(emailid)) {
				validate = 1;
				$('.email[txtForm="' + btnFormat + '"]').addClass('reqfield');
				$('.email[txtForm="' + btnFormat + '"]').focus();
				$('.errormsg[txtForm="' + btnFormat + '"]').html("Email is not valid");
			}
			else {
				$('.email[txtForm="' + btnFormat + '"]').removeClass('reqfield');
				$('.errormsg[txtForm="' + btnFormat + '"]').html("");
			}
		}

        if (validate == "0") {
            InsertData(name, mobileno, emailid,btnFormat)

			$('.txtname').val('');
			$('.txtname').html('');
			$('.mobile').val('');
			$('.email').val('');
			$("#checkbox1").prop("checked",false);
			$("#checkbox2").prop("checked",false);
        }

    });
    function InsertData(name, mobileno, emailid,btnFormat) {
        var settings = {
            "async": true,
            "crossDomain": true,
            "url": "https://www.grapevine.work/OxyzenCRM/CreateLead?WebsiteID=9&project_id=30035&FirstName=" + name + "&LastName=&Email=" + emailid + "&country_code=+91&Mobile=" + mobileno + "&Tagtypedata=ProjectId-30035-jambrung%20Valley&SalesChannelID=2&AssociateFeedChannelID=0&Source=Google%20Adwords &MediaID=2&EntityFeedChannelID=93997&AgencyFeedChannelID=&AgencyContactFeedChanelID=",
            "method": "GET",
			 beforeSend: function () {
                $('.btnsubmit[btnForm="' + btnFormat + '"]').prop("disabled", true);
                $('.btnsubmit[btnForm="' + btnFormat + '"]').html('<i class="fa fa-spinner fa-spin"></i> please wait...');
				$('.btnsubmit[btnForm="' + btnFormat + '"]').html('<i class="fa fa-spinner fa-spin"></i> please wait...');
            },
            complete: function () {
                $('.btnsubmit[btnForm="' + btnFormat + '"]').prop("disabled", false);
                $('.btnsubmit[btnForm="' + btnFormat + '"]').html('Submit');
                $('.btnsubmit[btnForm="' + btnFormat + '"]').prop("disabled", false);
            },
        }
		
        $.ajax(settings).done(function (response) {
			$(".popup_name_tri").removeClass("hide");
            console.log(response);
        });
    }
   
});