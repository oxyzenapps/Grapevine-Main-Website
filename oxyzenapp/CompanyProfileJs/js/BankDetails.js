
function GetParameterValues(param) {
    var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (var i = 0; i < url.length; i++) {
        var urlparam = url[i].split('=');
        if (urlparam[0] == param) {
            return urlparam[1].split("#")[0];
        }
    }
}

    $(document).ready(function () {
        $(".ReAccountNumber").change(function ()
        {
            var ReAccountNumber = $(".ReAccountNumber").val();
            var AccountNumber = $(".AccountNumber").val();
            if (AccountNumber == "" || AccountNumber == undefined || AccountNumber == null) {
                alert("Enter Account Number");
                return false;
            }
            else if (ReAccountNumber == "" || ReAccountNumber == undefined || ReAccountNumber == null) {
                alert("Enter ReAccount Number ");
                return false;
            }
            else if (AccountNumber != ReAccountNumber) {
                $(".ReAccountNumber").closest(".matlikeinput").addClass("error");
                $(".AccountNumber").closest(".matlikeinput").addClass("error");
            }
            else {
                $(".ReAccountNumber").closest(".matlikeinput").removeClass("error");
                $(".AccountNumber").closest(".matlikeinput").removeClass("error");

            }

        });

      $(".validateBlank").change(function () {
    var ReAccountNumber = $(".ReAccountNumber").val();
    var AccountNumber = $(".AccountNumber").val();
    var Ifsccode = $(".Ifsccode").val();
    var BankName = $(".BankName").val();
    var BranchName = $(".BranchName").val();
    var ApplicantName = $(".ApplicantName").val();
    var BankAccountTypeID =$(".BankAccountTypeID option:selected").val();
                if (AccountNumber == "" || AccountNumber == undefined || AccountNumber == null) {
        $(".finalSave").addClass("disablestylebtn");
}
                else if (ReAccountNumber == "" || ReAccountNumber == undefined || ReAccountNumber == null) {
        $(".finalSave").addClass("disablestylebtn");
}
                else if (Ifsccode==""||Ifsccode==undefined||ReAccountNumber==null) {

        $(".finalSave").addClass("disablestylebtn");

}

                else if (ApplicantName == "" || ApplicantName == undefined || ApplicantName == null) {

        $(".finalSave").addClass("disablestylebtn");

}
                else if (BankAccountTypeID == "" || BankAccountTypeID == undefined || BankAccountTypeID == null) {

        $(".finalSave").addClass("disablestylebtn");

}
                else {

        $(".finalSave").removeClass("disablestylebtn");
}

});



});

        $(document).on("keyup", ".Ifsccode", function () {
            var count = 0;
    var Ifsccode = $(".Ifsccode").val();
            if (Ifsccode == "" || Ifsccode == undefined || Ifsccode == null) {
        alert("Enter IFSC Code")
                $(".Ifsccode").addClass("error");
    return false;
}
else if ($(".Ifsccode").val().length > 11)
            {
        $(".Ifsccode").closest(".matlikeinput").addClass("error");
    $(".BankName").val(" ");
    $(".BranchName ").val(" ");
}
            else if ($(".Ifsccode").val().length == 11) {
        $.ajax({
            url: "/web/GetBankDetailsForIfsc",
            type: 'Get',
            data: { IFSC: Ifsccode },
            async: false,
            success: function (response) {
                if (response.length > 0) {
                    count = 1;
                    $(".BankName").val("");
                    $(".BranchName").val("");
                    $(".BankName").val(response[0].BankLongName);
                    $(".BankName").attr("BankID", response[0].BankID)
                    $(".BranchName").val(response[0].BRANCH);
                    $(".validateifsccode").html(response[0].IFSC);
                    $("#BranchNameshow").removeClass("hidden");
                    $("#banknameshow").removeClass("hidden");
                }
                else {
                    count = 0;
                }
            }
        });
                if (count == 0) {

        $(".Ifsccode").closest(".matlikeinput").addClass("error");
}
                else {
        $(".Ifsccode").closest(".matlikeinput").removeClass("error");

}
}
});
        $(document).on("click", ".clickforcreditterms", function () {
            if ($('#conditionchecked').prop('checked')) {
        $.ajax({
            url: "/Dashboard/UpdateCustomerSettings",
            type: 'POST',
            data: {},
            async: false,
            success: function (response) {
                window.location.href = "/Main/AddFundFromHome";
            }
        });
}
            else {
        alert("Please Checked Terms and Conditions");
}
});
        $(document).on("click", ".DefualtBanks", function () {
            var DefaultPaymentBankID = $(this).attr("BankID");

                $.ajax({
        url:"/Dashboard/UpdateCustomerPreferenceDefaultBank",
    type: 'POST',
                    data: {DefaultPaymentBankID:DefaultPaymentBankID},
    async: false,
                    success: function (response) {
 }
    });
   
    var ButtonType = "";
                if ($('#addfund').prop('checked')) {
        ButtonType = "addfund";
}
                else if ($('#refund').prop('checked')) {

        ButtonType = "refund";
}
window.location.href = "/Main/AddFundFromHome?SelectionType=BankforNetBanking&ButtonType=" + ButtonType + "";

});
     
var Card_id = 0;
var Payment_Type = "Card";
var Card_HolderName = "";
var Card_Number = "";
var Card_ExpiredMonth = "";
var Card_ExpiredYear = "";
var REfundID=0;
             $(document).on("click", ".clickforcard", function () {
        REfundID = $(this).attr("autoid");
});
        $(document).on("click", ".clickforcard", function () {
            var ContactCardsID = $(this).attr("ContactCardsID");
    rowid = ContactCardsID;
            $.ajax({
        url: "/Dashboard/Get_Applicant_Card_Details_By_Card_ID",
    type: 'get',
                data: {ContactCardsID: ContactCardsID },
    async: false,
                success: function (response) {
        Payment_Type = "Save_Card";
    Card_HolderName = response[0].NameonCard;
    Card_Number = response[0].CardNumber;
    Card_ExpiredMonth = response[0].ExpireMonth;
    Card_ExpiredYear = response[0].ExpireYear;
}
});
});
$(document).on("click", ".clickforbanks", function () {
    var DefaultBankID = $(this).attr("rowid");

    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
    var PrevPage = GetParameterValues("PrevPage");
   $.ajax({
   url:"/web/UpdateCustomerPrefences",
   type: 'get',
   data: { CustomerID:ContactID,DefaultBankID:DefaultBankID},
   async: false,
   success: function (response)
{
       window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePopBank=yes";
}
});
});
        
$(document).on("click", ".clickforUpi", function () {
    var UPIID = $(this).attr("UPIID");

    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
    var PrevPage = GetParameterValues("PrevPage");
    $.ajax({
        url: "/web/UpdateCustomerPrefences",
        type: 'get',
        data: { CustomerID: ContactID,UPIID:UPIID},
        async: false,
        success: function (response) {
            window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePopBank=yes";
        }
    });
});
$(document).on("click", ".clickForDefaultWallet", function ()
{
    var DefaultWalletID = $(this).attr("WalletID");
    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
    var PrevPage = GetParameterValues("PrevPage");
    $.ajax({
        url: "/web/UpdateCustomerPrefences",
        type: 'get',
        data: { CustomerID: ContactID, DefaultWalletID: DefaultWalletID },
        async: false,
        success: function (response) {
            window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePopBank=yes";
        }
    });
});


var ContactCardsID = 0;
$(document).on("click", ".UpdateCustomerCard", function ()
{
        ContactCardsID = $(this).attr("ContactCardsID");
});
var CVVlen = 0;
var Card_Networks = 0;
var Card_Type = 0;
var CardNumerMax = 0;
var CardNumberMin = 0;
        $(document).on("keyup", ".CardValidation", function () {
            var cardnumber = $("#CustomerCardNumber").val();
    if (cardnumber.length==6)
            {
        $.ajax({
            url: "https://gold.novabills.com/Dashboard/ValidateCustomerCard",
            type: 'GET',
            data: { SixDigitCard:cardnumber },
            async: false,
            success: function (response) {
                if (response.ResultStatus == "S") {
                    CVVlen = response.cvvL;
                    Card_Networks = response.paymentMode;
                    Card_Type = response.channelCode;
                    CardNumerMax = response.cnMax
                    CardNumberMin = response.cnMin
                    CardNumerMax = parseInt(CardNumerMax);
                    CardNumberMin = parseInt(CardNumberMin);
                    if (response.CardNumerMax > 0 || CardNumberMin > 0) {
                        if (CVVlen > 0) {
                            $(".cardnumberinput ").removeClass("validate");
                            $(".validmsg ").html(" ");
                            $(".validmsg ").hide();


                            if (Card_Type =="VISA") {
                                $("#visacard").removeClass("hidden");
                                $("#mastercard").addClass("hidden");
                                $("#rupaycard").addClass("hidden");


                            }
                            else if (Card_Type == "RUPAY") {
                                $("#rupaycard").removeClass("hidden");
                                $("#visacard").addClass("hidden");
                                $("#mastercard").addClass("hidden");

                            } else if (Card_Type == "MASTER") {
                                $("#mastercard").removeClass("hidden");
                                $("#visacard").addClass("hidden");
                                $("#rupaycard").addClass("hidden");

                            }

                        }

                        else {
                            $("#CustomerCardNumber").val("");
                            $(".cardnumberinput ").addClass("validate");
                            $(".validmsg ").html("Enter Valid Card Number");
                            $(".validmsg ").show();


                        }



                    }
                }
                else {

                    $("#CustomerCardNumber").val("");
                    $(".cardnumberinput ").addClass("validate");
                    $(".validmsg ").html("Enter Valid Card Number");
                    $(".validmsg ").show();

                }
            }
        })


    }
    if (cardnumber==""||cardnumber==undefined||cardnumber==null)
            {
        $("#mastercard").removeClass("hidden");
    $("#visacard").removeClass("hidden");
    $("#rupaycard").removeClass("hidden");

}

});
        $(document).ready(function () {
        $(".CardValidation").change(function () {
            var cardnumber = $("#CustomerCardNumber").val().length;

            if (cardnumber == "" || cardnumber == undefined || cardnumber == null) {
                $(".cardnumberinput ").addClass("validate");
                $("#CustomerCardNumber").val("");

            }
            else if (cardnumber <= CardNumerMax && cardnumber < CardNumberMin) {
                $("#CustomerCardNumber").val("");
                $(".cardnumberinput ").addClass("validate");
            }
            else {
                $(".cardnumberinput ").removeClass("validate");
            }
        });
        });



        $(document).on("click", ".Save_Card", function () {
    var card_type = "1";
    var cardnumber = $("#CustomerCardNumber").val();
    var nickname = $("#CardHolderName").val();
    var select_year = $("#CardSelectedYear option:selected").val();
    var card_month = $("#CardSelectedMonth option:selected").val();
    var customerissuingBank = "0";
    var customerissuingBankCode = "0";
    var customerpaymentMode = "0";
    var customerchannelName = "0";
    var customerchannelCode = "0";
    var customercnMin = "0";
    var customercnMax = "0";
    var customercvvR = "0";
    var customercvvL = "0";
    var customerexpR = "0";
    var customerisActive = "0";
    var customerisIndian = "0";
    var customerauthModes = "0";
if (nickname == "" || nickname == undefined || nickname == null) {
        alert("Please Enter Your Name");
    return false;
}
else if (cardnumber == "" || cardnumber == undefined || cardnumber == null || cardnumber.length != 16) {
        alert("Please Enter Valid  Card Number");
    $("#CustomerCardNumber").val("");
    return false;
}
else if (select_year == "" || select_year == undefined || select_year == null || select_year == 0) {
        alert("Please Enter Expiry Year ");
    return false;
}
else if (card_month == "" || card_month == undefined || card_month == null || card_month == 0) {
        alert("Please Enter Expiry Month ");
    return false;
}
var CustomerID = GetParameterValues("ContactID");
var WebsiteID = GetParameterValues("WebsiteID");
 var PrevPage = GetParameterValues("PrevPage");
            var CompanyID = ProfileCompanyID;

       $.ajax({
           url: "https://gold.novabills.com/Dashboard/ValidateCustomerCard",
        type: 'GET',
       data: {SixDigitCard: cardnumber },
        async: false,
    success: function (response)
    {
        customerissuingBank = response.issuingBank;
        customerissuingBankCode = response.issuingBankCode;
        customerpaymentMode = response.paymentMode;
        customerchannelName = response.channelName;
        customerchannelCode = response.channelCode;
        customercnMin = response.cnMin;
        customercnMax = response.cnMax;
        customercvvR = response.cvvR;
        customercvvL = response.cvvL;
        customerexpR = "";
        customerisActive = response.isActive;
        customerisIndian = response.isIndian;
        customerauthModes = "otp";
    }
    });
    $.ajax({
        url: "/web/Save_Company_Cards",
    type: 'POST',
        data: {
            CompanyID: CompanyID,
            CustomerID:CustomerID,
            customerissuingBank : customerissuingBank,
            customerissuingBankCode: customerissuingBankCode ,
            customerpaymentMode : customerpaymentMode,
            customerchannelName : customerchannelName,
            customerchannelCode: customerchannelCode ,
            customercnMin: customercnMin ,
            customercnMax : customercnMax,
            customercvvR : customercvvR ,
            customercvvL: customercvvL ,
            customerexpR: customerexpR ,
            customerisActive: customerisActive ,
            customerisIndian: customerisIndian ,
            customerauthModes: customerauthModes,
            cardnumber: cardnumber,
            nickname: nickname,
            select_year: select_year,
            card_month: card_month,
            card_type: card_type
        },
    async: false,
                success: function (response)
    {
                    alert("Card Add Successfully");
                    //loadPartialPage();
                    //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID+"&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=paymentaccounts";   
    }
});
});

var ContactCardsID = "";
$(document).on("click", ".editcards", function ()
{
   
ContactCardsID = $(this).attr("ContactCardsID");
$.ajax({
    url:"/web/Get_Company_Card_Details_By_Card_ID",
    type:'Get',
    data:{ContactCardsID:ContactCardsID},
    async: false,
    success: function (response)
    {
        $("#CardHolderNameUPDATE").val(response[0].NameonCard);
        $("#CustomerCardNumberUPDATE").val(response[0].CardNumber);   
        $("#CardSelectedMonthUPDATE").find("option[value='" + response[0].ExpireMonth + "']").attr("selected", "selected");
        $("#CardSelectedYearUPDATE").find("option[value='" + response[0].ExpireYear + "']").attr("selected", "selected");
    }



})
$("#UPdateCard").modal("open");
});
var ProfileCompanyID = 0;
$(document).on("click", ".PaymentSectionCompanyID", function () {
     ProfileCompanyID = $(this).attr("companyid");
});


$(document).on("click", ".mysavedcards", function () {
  
    var ContactCardsID = 0;
    $.ajax({
        url: "/web/Get_Company_Card_Details",
        type: 'Get',
        data: { CompanyID: ProfileCompanyID, ContactCardsID: ContactCardsID},
        async: false,
        success: function (response)
        {
            $("#mysavedcards").html("");
            $("#mysavedcards").html(response);
        }
    })
});

$(document).on("click", ".mybanklist", function () {
   
    var ContactBankID = 0;
    $.ajax({
        url: "/web/Get_Company_Bank",
        type: 'Get',
        data: { CompanyID: ProfileCompanyID, ContactBankID: ContactBankID },
        async: false,
        success: function (response) {

            $("#mybanklist").html(response);
        }
    })
});


$(document).on("click", ".mywalletlist", function () {
   
    var WalletID = 0;
    $.ajax({
        url: "/web/GetCompanyWalletAC",
        type: 'Get',
        data: { CompanyID: ProfileCompanyID, WalletID: WalletID },
        async: false,
        success: function (response) {

            $("#mywalletlist").html(response);
        }
    })
});

$(document).on("click", ".myupilist", function () {
    var UPIID = 0;
    $.ajax({
        url: "/web/GETCompanyUPIaddresses",
        type: 'Get',
        data: { CompanyID: ProfileCompanyID},
        async: false,
        success: function (response) {

            $("#myupilist").html(response);
        }
    })
});

$(document).on("click", ".mynonbankinglist", function () {
    var UPIID = 0;
    $.ajax({
        url: "/web/GETCompanyNonBankingAccounts",
        type: 'Get',
        data: { CompanyID: ProfileCompanyID, UPIID: UPIID },
        async: false,
        success: function (response) {

            $("#mynonbankinglist").html(response);
        }
    })
});
$(document).on("click", ".SaveCustomerCard", function ()
{
   var card_type="1";
    var nickname = $(".cardselected .NameOfCardHolder").val();
    var cardnumber = $(".cardselected .CardNumber").val();
    var select_year = $(".cardselected .ExpiryYear option:selected").val();
    var card_month = $(".cardselected .ExpiryMonth option:selected").val();
    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
    var PrevPage = GetParameterValues("PrevPage");
    if (nickname == "" || nickname == undefined || nickname == null) {
        alert("Please Enter Your Name");
    return false;
}
        else if (cardnumber == "" || cardnumber == undefined || cardnumber == null || cardnumber.length != 16) {
        alert("Please Enter Valid  Card Number");
    $("#CustomerCardNumber").val("");
    return false;
}
            else if (select_year == "" || select_year == undefined || select_year == null || select_year == 0) {
        alert("Please Enter Expiry Year ");
    return false;
}
    else if (card_month == "" || card_month == undefined || card_month == null || card_month == 0)

    {
        alert("Please Enter Expiry Month ");
    return false;
}
    $.ajax({
        url: "/web/Update_Company_Card",
    type: 'POST',
    data: {ContactCardsID: ContactCardsID, cardnumber: cardnumber, nickname: nickname, select_year: select_year, card_month: card_month, card_type: card_type },
    async: false,
                success: function (response) {
                alert("Card Updated");
                //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=paymentaccounts";   
}
});
});
$(".validatefield").change(function ()
{
        ValidateAllInputCardFields();
});
$(document).on("change", ".validatefield", function ()
  {
        ValidateAllInputCardFields();
});
function ValidateAllInputCardFields()
{
            var cardnumber = $("#CustomerCardNumber").val();
    var nickname = $("#CardHolderName").val();
    var select_year = $("#CardSelectedYear option:selected").val();
    var card_month = $("#CardSelectedMonth option:selected").val();
            if (nickname == "" || nickname == undefined || nickname == null) {
        $(".Save_Card").addClass("hidden");
    return false;

}
else if (cardnumber == "" || cardnumber == undefined || cardnumber == null || cardnumber.length != 16)
            {
        $(".Save_Card").addClass("hidden");
    return false;
}
            else if (select_year == "" || select_year == undefined || select_year == null || select_year == 0) {
        $(".Save_Card").addClass("hidden");
    return false;
}
            else if (card_month == "" || card_month == undefined || card_month == null || card_month == 0) {
        $(".Save_Card").addClass("hidden");
    return false;
}
else

   {

        $(".Save_Card").removeClass("hidden");
}

}
$(document).on("click", ".SaveforCustomerPreference", function () {
    var ContactCardsID = $(this).attr("contactcardsid");

    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
    var PrevPage = GetParameterValues("PrevPage");
 $.ajax({
 url: "/web/UpdateCustomerPrefences",
 type: 'get',
 data: { CustomerID:ContactID,DefaultCardID:ContactCardsID },
 async: false,
 success: function (response)
{
     //window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePopBank=yes";
}
});
});


$(document).on("click", ".Delete_CompanyCard", function () {
            var r = confirm("Do you want to delete the card? ");
            if (r == true) {

            } else {
                return false;
            }
            var ContactCardsID = $(this).attr("ContactCardsID");
            var month = "";
            var year = "";
            $.ajax({
                url: "/web/Delete_CompanyCard",
                type: 'Post',
                data: { ContactCardsID: ContactCardsID },
                async: false,
                success: function (response) {
                    alert("Card Deleted");
                    //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID +"&PopType=paymentaccounts";   
                }
            });
            });

$(document).on("click", ".DeleteWallitAccount", function () {
    var r = confirm("Do you want to delete this Wallet? ");
    if (r == true) {

    } else {
        return false;
    }
    var WalletID = $(this).attr("walletid");
    $.ajax({
        url: "/web/DeleteCompanyWalletAccount",
        type: 'Post',
        data: { WalletID: WalletID },
        async: false,
        success: function (response) {
            alert("Card Deleted");
            //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID + "&PopType=paymentaccounts";
        }
    });
});











    $(document).on("click", ".Deletebank", function () {
            var r = confirm("Do you want to remove this bank account?");
            if (r == true) {


            } else {
                return false;
            }

            var rowid = $(this).attr("rowid");
            var month = "";
            var year = "";
            $.ajax({
                url: "/web/Delete_CompanyBanks",
                type: 'get',
                data: { rowid: rowid },
                async: false,
                success: function (response) {

                    //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID +"&PopType=paymentaccounts";   

                  
                }

            });

            

        });

$(document).on("click", "#addbankinformation", function ()
        {
            var data = "";
            $.ajax({
        url: "/web/Get_All_Banks",
    type: 'get',
                data: {},
    async: false,
    success: function (response)
                {
        $("#bank_name_for_account").html("");
                    $.each(response, function (i) {
        data = data + '<option value="' + response[i].BankLongName + '" BankID="' + response[i].BankID + '">' + response[i].BankLongName + '</option>';

});
$("#bank_name_for_account").html(data);

}


});

$("#addbankinformation_add_new_bank").modal("show");

});

var ContactBankID = "";
var type = 'insert';
$(document).on("click", ".editbank", function () {
    var CustomerID = GetParameterValues("ContactID");
        ContactBankID = $(this).attr("rowid");
             var AccountNumber = "";
             var ReAccountNumber = "";
             var Ifsccode = "";
             var BankAccountTypeID = "";
            var BranchName = "";
            var BankName = "";
            var ApplicantName = "";
            $.ajax({
                url: "/web/Get_Company_Banks_Details",
            type: 'POST',
                data: { CompanyID: ProfileCompanyID,ContactBankID: ContactBankID },
            async: false,
            success: function (response)
            {
                ApplicantName = response[0].Customername;
                BankName = response[0].BankLongName;
                AccountNumber = response[0].Account_No;
                ReAccountNumber = response[0].Account_No;
                Ifsccode = response[0].Ifsc_code;
                BankAccountTypeID = response[0].account_type;
                BranchName = response[0].Branch;
                $(".BankName").attr("bankid",response[0].Bank_id);
            }
         });
            $('.BranchName').val(BranchName);
            type = "update";
            $('.ApplicantName').val(ApplicantName); 
            $('.BankName').val(BankName); 
            $('.AccountNumber').val(AccountNumber);
            $('.ReAccountNumber').val(ReAccountNumber);
            $('.Ifsccode').val(Ifsccode);
            $('.finalSave').removeClass("disablestylebtn");
            $(".BankAccountTypeID").find("option[value='"+BankAccountTypeID+"']").attr("selected", "selected");
            $("#bankdetail_pay").modal("open");
});
        $(document).on("click", ".finalSave", function () {
            var BankID = $(".BankName").attr("bankid");
    var bank_Ifsc_code = $(".Ifsccode").val();
    var BranchName = $(".BranchName").val();
    var Account_Type = $(".BankAccountTypeID option:selected").val();
    var Account_Number = $(".ReAccountNumber").val();
    var ApplicantName = $(".ApplicantName").val();
    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
            var PrevPage = GetParameterValues("PrevPage");
            var CompanyID = ProfileCompanyID;
            if (ApplicantName == "" || ApplicantName == undefined || ApplicantName == null) {
        alert("enter Recipient name");
    return false;

}
            else if (BankID == "" || BankID == undefined || BankID == null) {
        alert("some thing wrong");
    return false;
}
            else if (bank_Ifsc_code == "" || bank_Ifsc_code == undefined || bank_Ifsc_code == null) {
        alert("enter IFSC Code");
    return false;
}
            else if (BranchName == "" || BranchName == undefined || BranchName == null) {
        alert("enter Branch name");
    return false;
}
            else if (Account_Type == "" || Account_Type == undefined || Account_Type == null) {
        alert("Please Select Account Type");
    return false;
}
            else if (Account_Number == "" || Account_Number == undefined || Account_Number == null) {
        alert("enter Account Number");
    return false;
}
            else {
        $.ajax({
            url: "/web/Save_Company_Bank",
            type: 'POST',
            data: { CompanyID: CompanyID, ContactID:ContactID,bank_name: BranchName, bank_Ifsc_code: bank_Ifsc_code, Account_Type: Account_Type, Account_Number: Account_Number, BankID: BankID, rowid: ContactBankID, type: type },
            async: false,
            success: function (response) {

                alert("bank Add");
                //loadPartialPage();
                //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=paymentaccounts";   

            }
        });

                
                  
                 }
             
             });

        $(document).on("change", "#bank_name_for_account", function () {
            var data = "";
    var BankId = $("#bank_name_for_account :selected").attr("BankID");
    var type = "AllBanks";
            $.ajax({
        url: "/Main/Get_All_Banks_IFSC_Code",
    type: 'POST',
                data: {BankId: parseInt(BankId), type: type },
    async: false,
                success: function (response) {
        $("#bank_Ifsc_code").html("");
                    $.each(response, function (i) {
        data = data + '<option value="' + response[i].IFSC + '" IFSC="' + response[i].IFSC + '">' + response[i].IFSC + '</option>';
    $("#Branch_Code").val(response[0].BRANCH);
});
$("#bank_Ifsc_code").html(data);
}
});
});


       
        function SetPaymentVariable(PaymentAmount, PaymentBy) {
            var PaymentType = "PaymentAgainstOrder";
            $.ajax({
        url: "/Main/PaymentAmountAndInstrumentData",
    type: 'GET',
                data: {PaymentAmount: PaymentAmount, PaymentBy: PaymentBy, PaymentType: PaymentType },
    async: false,
                success: function (response) {

    }
    });
}
           $(document).on("keyup", "#cvv_Number", function ()
        {
            if ($("#cvv_Number").val().length > 4)
            {
        $("#cvv_Number").val("");
         }
});
var WalletID = 0;

$(document).on("click", ".editwallitAccount", function () {
    WalletID = $(this).attr("WalletID");
    var CompanyID = ProfileCompanyID;
    var ContactID = GetParameterValues("ContactID");
    var WalletNetWorkID = 0;
    var WalletACNumber = 0;
    var WalletMobileNumber = 0;
    var status = 0;
    $.ajax({
        url: "/web/GetCompanyWallitACcount",
        type: 'GET',
        data: { WalletID: WalletID, CompanyID: CompanyID },
        async: false,
        success: function (response) {
            WalletNetWorkID = response[0].WalletNetworkID;
            WalletACNumber = response[0].WalletAccountNo;
            WalletMobileNumber = response[0].LinkedMobileNo;
            status = response[0].Status;;
        }
    });
    $("#" + WalletNetWorkID + "type").prop('checked', 'checked');
    $("#WalletACNumber").val(WalletACNumber);
    $("#WalletMobileNumber").val(WalletMobileNumber);
    $("#WalletNetWorkID").find("option[value='" + status + "']").attr("selected", "selected");
    $("#addwallet").modal("open");
});
$(document).on("click", ".AddWallet", function () {
    if (WalletID == "" || WalletID == null || WalletID == undefined) {
        WalletID = 0;
    }
    var CompanyID = ProfileCompanyID;
    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
    var PrevPage = GetParameterValues("PrevPage");
    var WalletNetWorkID = $('.networktype:checked').val();
    var WalletACNumber = $("#WalletMobileNumber").val();
    var WalletMobileNumber = $("#WalletMobileNumber").val();
    if (WalletNetWorkID == "" || WalletNetWorkID == undefined || WalletNetWorkID == null) {
        alert("please select wallet type");
        return false;
    }
    if (WalletMobileNumber == "" || WalletMobileNumber == undefined || WalletMobileNumber == null) {
        alert("Please Enter Wallet Mobile Number ");
        return false;
    }
    var status = $("#status option:selected").val();
    $.ajax({
        url: "/web/InsertCompanyWalletAC",
        type: 'GET',
        data: { CompanyID: CompanyID, CustomerID:ContactID, WalletID: WalletID, WalletNetworkID: WalletNetWorkID, WalletAccountNo: WalletACNumber, LinkedMobileNo: WalletMobileNumber, Status: status, Primary: 0, type: 'update' },
        async: false,
        success: function () {
            //loadPartialPage();
            //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=paymentaccounts";   
           
        }
    });   
});




var UPIID = 0;
var flag = "INSERT";
var AutoID = 0;
   $(document).on("click", ".EditUPDid", function () {
   AutoID = $(this).attr("UPIID");
    var UPIVirtualAddress = 0;
    var Status = 0;
    $.ajax({
    url: "/Dashboard/GETBHIMUPIAccounts",
    type: 'GET',
    data: {UPIID:AutoID },
    async: false,
    success: function (response)
{
    UPIID = response[0].UPIID;
    UPIVirtualAddress = response[0].UPIVirtualAddress;
    Status = response[0].Status;
    AutoID = response[0].AutoID;
}
});
$("#UPIIDNumber").val(UPIID);
$("#UPIVirtualAddress").val(UPIVirtualAddress);
$("#status").find("option[value='" + Status + "']").attr("selected", "selected");
flag = 'UPDATE';

UPIVirtualAddress
$("#bhimupiadd").modal("show");
});

        $(document).on("click", ".DelUPIID", function () {
            var upiid = $(this).attr("upiid");
            var ContactID = GetParameterValues("ContactID");
            var WebsiteID = GetParameterValues("WebsiteID");
            var PrevPage = GetParameterValues("PrevPage");
       $.ajax({
        url: "/web/DeleteCompanyUPIAccount",
        type: 'GET',
           data: { upiid: upiid},
         async: false,
         success: function ()
         {
             alert("UPI Delete");
             //loadPartialPage();
             //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID +"&PrevPage=" + PrevPage + "&PopType=paymentaccounts";   

    }
    });
});
   
   

       
        function urlParam(name)
        {
            var results = new RegExp('[\?&]' + name + '=([^&#]*)').exec(window.location.href);
            if (results == null)

            {
                return null;
            }
            else

        {
                return decodeURI(results[1]) || "";
        }
  }
var upiid = 0;
        $(document).on("click", ".editUPIID", function ()
        {
            var CompanyID = ProfileCompanyID;
            var ContactID = GetParameterValues("ContactID");
            upiid = $(this).attr("upiid");
            $.ajax({
                url: "/web/GETBHIMUPICompanyAccounts",
                type: 'GET',
                data: { CompanyID: CompanyID, upiid: upiid },
                async: false,
                success: function (response)
                {
                    //UPIID = response[0].UPIID;
                    $("#UpiVirtualAddress").val(response[0].UPIVirtualAddress);
                }
            });
            $("#addUPI").modal("open");
        });

$(document).on("click", ".AddUPI", function () {
    var UPIID= upiid;
    var CompanyID = ProfileCompanyID;
    var ContactID = GetParameterValues("ContactID");
    var WebsiteID = GetParameterValues("WebsiteID");
    var PrevPage = GetParameterValues("PrevPage");
    var UPIVirtualAddress = $("#UpiVirtualAddress").val();
    if (UPIVirtualAddress.indexOf("@") != -1) {
        if (UpiVirtualAddress == undefined || UpiVirtualAddress == "" || UpiVirtualAddress == null) {
            alert("Please Enter Upi Virtual Address  ");
            return false;
        }
        if (UPIID == undefined || UPIID == "" || UPIID == null) {
            UPIID = 0;
        }
            var status = '1';
            var AutoID = "";
             var flag = "INSERT";
                $.ajax({
                    url: "/web/CompanyUPIaddresses",
                    type: 'GET',
                    data: { CompanyID: CompanyID, ContactID: ContactID, AutoID: AutoID, UPIID: UPIID, UPIVirtualAddress: UPIVirtualAddress, Status: status, flag: flag },
                    async: false,
                    success: function () {
                        //loadPartialPage();
                        //window.location.href = "/web/ProfileCompany?CompanyID=" + ProfileCompanyID +"&PopType=paymentaccounts";   

                    }
                });     
            }
            else {
                alert("Please enter Valid UPI Virtual Address");
                return false;
            }
        });

$(document).ready(function () {
    var PopType = GetParameterValues("PopType");
    if (PopType == "mysavedcards") {

        $("#mysavedcards").modal("open");
    }
    else if (PopType == "mybanklist") {
        $("#mybanklist").modal("open");
    }
    else if (PopType == "mywalletlist") {
        $("#mywalletlist").modal("open");

    }
    else if (PopType == "myupilist") {
        $("#myupilist").modal("open");
    }
    else if (PopType == "mynonbankinglist") {
        $("#mynonbankinglist").modal("open");

    }
    else if (PopType == "paymentaccounts") {
        $("#paymentaccounts").modal("open");

    }
    
});


