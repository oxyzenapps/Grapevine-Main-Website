var app = angular.module("EditProfile", []);

app.controller("EditUserProfile", function ($scope, $http, $timeout) {
    function search_Friends() {
        $http.get("/web/RelationshipwithContactID?WebsiteID=" + GetParameterValues("WebsiteID") + "&ContactID=" + GetParameterValues("ContactID")).then(function mySuccess(response) {
            $scope.search_Friends = response.data;

        });
    }

    search_Friends();

    $(document).on("click", ".selectuser", function () {
        var ContactID = $(this).attr("ContactID");
        var full_name = $(this).attr("full_name");
        $(".selectuserul").hide();
        $("#NameofPerson").val(full_name);
        $("#NameofPerson").attr("ContactID", ContactID);
    });
    $(document).on("keyup", "#NameofPerson", function () {
        if ($(this).val().trim() != "") {
            $(".selectuserul").show();
        }

    })

    $(document).on("click", ".selectuserFamily", function () {
        var ContactID = $(this).attr("ContactID");
        var full_name = $(this).attr("full_name");
        $(".selectuserulFamily").hide();
        $("#NameoftheFamilyMember").val(full_name);
        $("#NameoftheFamilyMember").attr("ContactID", ContactID);
    });
    $(document).on("keyup", "#NameoftheFamilyMember", function () {
        if ($(this).val().trim() != "") {
            $(".selectuserulFamily").show();
        }

    });

    $(document).on("click", ".selectuserFamily", function () {
        var ContactID = $(this).attr("ContactID");
        var full_name = $(this).attr("full_name");
        $(".selectuserulFamily").hide();
        $("#CustomListMember").val(full_name);
        $("#CustomListMember").attr("ContactID", ContactID);
    });
    $(document).on("keyup", "#CustomListMember", function () {
        if ($(this).val().trim() != "") {
            $(".selectuserulFamily").show();
        }

    });


    var PrivacyID = "";
    $(document).on("click", ".Visibilty", function () {
        PrivacyID = $(this).attr("PrivacyID");
        if (PrivacyID == 3) {
            $(".VisiblityName").html("Public");
            $(".UpdateVisiblityName").html("Public");

        }
        else if (PrivacyID == 4) {
            $(".VisiblityName").html("Friends");
            $(".UpdateVisiblityName").html("Friends");

        }
        else if (PrivacyID == 7) {
            $(".VisiblityName").html("Only me");
            $(".UpdateVisiblityName").html("Only me");
        }

    });


    $(document).on("click", "#SaveRelationShipStatus", function () {
        var NameofPerson = $("#NameofPerson").val();
        var RelationshipwithContactID = $(".selectuser[full_name='" + NameofPerson + "']").attr("ContactID");
        if (RelationshipwithContactID == undefined) {
            RelationshipwithContactID = "";
        }
        //var RelationshipwithContactID = $(".RelationshipwithContactID").val();
        var RelationshipStatusID = $(".RelationShipStatusID").val();
        // var VisibilityID = $("#VisibilityID").val();
        var VisibilityID = PrivacyID;
        //  var visibilityid = PrivacyID;

        if (VisibilityID == null || VisibilityID == "" || VisibilityID == undefined) {
            VisibilityID = 7;
        }
        var AnniversaryDate = $("#AnniversaryDate").val();
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        if (RelationshipStatusID == "" || RelationshipStatusID == undefined || RelationshipStatusID == null) {
            alert("Select Relationship Status");
            return false;
        }
        else {

            $.ajax({
                url: "/web/Save_ContactRelationships",
                type: 'POST',
                data: { ContactID: ContactID, NameofPerson: NameofPerson, RelationshipwithContactID: RelationshipwithContactID, RelationshipStatusID: RelationshipStatusID, VisibilityID: VisibilityID, AnniversaryDate: AnniversaryDate },
                async: false,
                success: function (response) {
                    $("#NameofPerson").val("");
                    $("#AnniversaryDate").val("");
                    $("#RelationshipStatusID").val("");
                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID
                }
            });
        }
    });

    $(document).on("click", ".EditImages", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var ImageID=0;
        $.ajax({
            url: "/web/GetContactFEaturedImages",
            type: 'POST',
            data: { ContactID:ContactID,ImageID:ImageID},
            async: false,
            success: function (response) 
            {
                $.each(response, function (i) {
                    $("#images"+i).attr("src", response[i].ImagePath);  
                    $("#images"+i).attr("ImageID", response[i].ImageID);  
                    $("#images"+i).attr("ContactID", response[i].ContactID);  
                });      
            }
        });
        $("#featured").modal("open");

    });
    $(document).on("change", ".FileUploador", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var id=$(this).attr("id");  
        var imgid=$(this).attr("imgid");
        var ImageID=$("#"+imgid).attr("ImageID");
        var ImagePath=$("#"+imgid).attr("src");
        

        if(ImageID==null||ImageID==undefined||ImageID=="")
        {
            ImageID=0
        }
        var fileUpload = $("#"+id).get(0);
        var files = fileUpload.files;
        var data = new FormData();
        data.append("ImageID", ImageID);
   
        var FeaturedImages = document.getElementById(id).files[0];
        data.append("FeaturedImages", FeaturedImages);
        if(imgid==""||imgid==null||imgid==undefined)
        {
            return false;
        }else
        {
            $("#"+imgid).fadeIn("fast").attr('src', URL.createObjectURL(event.target.files[0]));
        }
        data.append("FeaturedImages", FeaturedImages);
        data.append("ContactID", ContactID);
        if(ContactID==""||ContactID==null||ContactID==undefined)
        {
        }
        else
        {
            $.ajax({
                cache: false,
                type: "POST",
                url: '/web/AddFeaturedImages',
                data: data,
                processData: false,
                contentType: false,
                complete: function (data) 
                {

                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                traditional: true
            }) 
            $.ajax({
                url: "https://www.oxyzenhomes.com/Portfolio/Delete",
                type: 'GET',
                data: { url:ImagePath},
                async: false,
                success: function (response) 
                {
                    
                }
            });
            
         
        }       
    });
    $(document).on("change", "#FeaturedImages", function () {
        var input = document.getElementById('FeaturedImages');
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var ImageID = 0;
        var TotalImageCount=0;
        var FinalRemaining=0;
        var fileUpload = $("#FeaturedImages").get(0);
        var files = fileUpload.files;
        var data = new FormData();
        data.append("ImageID", ImageID);
        data.append("ContactID", ContactID);
      
        $.ajax({
            url: "/web/GetContactImageCount",
            type: 'POST',
            data: { ContactID:ContactID},
            async: false,
            success: function (response) 
            {
                TotalImageCount=response;
            }
        });
        FinalRemaining=9-TotalImageCount;
        if (input.files.length > FinalRemaining){
        
        }else{
        
            FinalRemaining=input.files.length;
        }
        if (input.files.length > FinalRemaining) 
        {
            alert("Sorry Only"+FinalRemaining+"Images is Uploaded");
            for (var i = 0; i < FinalRemaining; i++) 
            {
                TotalImageCount=parseInt(TotalImageCount)+i;
                $("#images" + TotalImageCount).fadeIn("fast").attr('src', URL.createObjectURL(event.target.files[i]));
            }
          
            for (var i = 0; i < FinalRemaining; i++)
            {
                var FeaturedImages = document.getElementById("FeaturedImages").files[i];
                data.append("FeaturedImages", FeaturedImages);
                $.ajax({
                    cache: false,
                    type: "POST",
                    url: '/web/AddFeaturedImages',
                    data: data,
                    processData: false,
                    contentType: false,
                    complete: function (data) {

                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    traditional: true
                })
            }

        } else {
            
            for (var i = 0; i < FinalRemaining; i++) 
            {
                TotalImageCount=parseInt(TotalImageCount)+i;
                $("#images"+TotalImageCount).fadeIn("fast").attr('src', URL.createObjectURL(event.target.files[i]));
            }
           
            for (var i = 0; i < FinalRemaining; i++)
            {
                var FeaturedImages = document.getElementById("FeaturedImages").files[i];
                data.append("FeaturedImages", FeaturedImages);
                $.ajax({
                    cache: false,
                    type: "POST",
                    url: '/web/AddFeaturedImages',
                    data: data,
                    processData: false,
                    contentType: false,
                    complete: function (data) {

                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    traditional: true
                })
               
            }             
        }
    });
    $(document).on("click", ".finalySaveAllImage", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
    });

        $(document).on("click", ".SaveAllContact", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        $(".GetAllLanguages").each(function ()
        {
            var languageid = $(this).attr("languageid");
            var AddSpeak = $("#"+languageid+"-AddSpeak").prop("checked");
            var AddRead = $("#"+languageid+"-AddRead").prop("checked")
            var Addwrite = $("#"+languageid+"-Addwrite").prop("checked")
           
            $.ajax({
                type: "GET",
                url: "/web/SaveContactLanguages",
                data: { ContactID: ContactID, Languageid: languageid, Speak: AddSpeak, Read: AddRead, write: Addwrite},
                async: false,
                success: function (response) {
                   // window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";

                }
            })
        });
        window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
    });

    //----------------------------------------


    function search_Company() {
        $http.get("/web/GetCompanyName").then(function mySuccess(response) {
            $scope.search_Company = response.data;

        });
    }
    search_Company();
    $(document).on("click", ".selectuser", function () {
        var Company_ID = $(this).attr("Company_ID");
        var CompanyName = $(this).attr("CompanyName");
        $(".selectuserul").hide();
        $("#CompanyName").val(CompanyName);
        $("#CompanyName").attr("Company_ID", Company_ID);
    });

    search_College();
    function search_College() {
        $http.get("/web/GetContactCollege").then(function mySuccess(response) {
            $scope.search_College = response.data;

        });
    }
   
    $(document).on("click", ".SelectCollegeUser", function () {
        var EducationInstituteID = $(this).attr("EducationInstituteID");
        var EducationInstitute = $(this).attr("EducationInstitute");
        var CityID = $(this).attr("CityID");
        var City = $(this).attr("City");
        $(".SelectCollege").hide();
        $("#CollegeName").val(EducationInstitute);
        $("#CollegeName").attr("EducationInstituteID", EducationInstituteID);
        $("#GraduatedCity").val(City);
        $("#GraduatedCity").attr("attrid", CityID);

        $("#AddPrimarySchools").val(EducationInstitute);
        $("#AddPrimarySchools").attr("EducationInstituteID", EducationInstituteID);

        $("#primarySchoolCity").val(City);
        $("#primarySchoolCity").attr("attrid", CityID);

        
    });
    $(document).on("keyup", "#AddPrimarySchools", function () {
        if ($(this).val().trim() != "") {
            $(".SelectCollege").show();
        }

    })

    $(document).on("keyup", "#CollegeName", function () {
        if ($(this).val().trim() != "") {
            $(".SelectCollege").show();
        }

    })

    $(document).on("keyup", "#CompanyName", function () {
        if ($(this).val().trim() != "") {
            $(".selectuserul").show();
        }

    })
    var AutoID = "";
    var  ContactID = "";
    var   RecordID ="";
    var  CompanyIDs = "";
    var  DateofJoining = "";
    var  DateofLastIncrement ="";
    var  WorkEmailID = "";
    var   WorkMobilenumber ="";
    var   CityIds = "";
    var   VisibilityID ="";
    var   DescribeWork ="";
    var  CompanyName ="";
    var city = "";

    $(document).on("click", ".EditWordDetails", function () {
         ContactID = $(this).attr("ContactID");
         AutoID = $(this).attr("autoid");
        $.ajax({
            type: "GET",
            url: "/web/GetWorkDetails",
            data: { ContactID: ContactID,AutoID:AutoID},
            async: false,
            success: function (response) {
                $("#CompanyName").val(response[0].CompanyName);
                $("#CurrentDesignation").val(response[0].CurrentDesignation);
                $("#WorkplceCity").val(response[0].city);
                $("#WorkEmailID").val(response[0].WorkEmailID);
                $("#WorkMobilenumber").val(response[0].WorkMobilenumber);
                $("#DescribeWork").val(response[0].DescribeWork);
            //    $("#DateofJoining").val(response[0].DateofJoining);

             //   AutoID =response[0].AutoID; 
             //   ContactID = response[0].ContactID;
             //    RecordID = response[0].RecordID;
                CompanyIDs = response[0].CompanyID;
            //    DateofJoining = response[0].DateofJoining;
                DateofLastIncrement = response[0].DateofLastIncrement;
                WorkEmailID = response[0].WorkEmailID;
                WorkMobilenumber = response[0].WorkMobilenumber;
                CityIds = response[0].CityId;
                VisibilityID = response[0].VisibilityID;
                DescribeWork = response[0].DescribeWork;
                CompanyName = response[0].CompanyName;
                city = response[0].city;
               
            }
        })

 
        $("#addworkplace").modal("open");
    });


    $(document).on("click", ".GetCurrentAddress", function () {
      
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        $.ajax({
            type: "GET",
            url: "/web/GetCurrentLoation",
            data: { ContactID: ContactID, WebsiteID: WebsiteID},
            async: false,
            success: function (response) {
                $("#AddressLine1").val(response[0].Address);
                $("#PinCode").val(response[0].Pincode);
                $("#AddCity").val(response[0].district_name);
                $("#AddCity").attr("attrid", response[0].CityID);
                $("#locality_name").val(response[0].locality_name);
                $("#locality_name").attr("locality_id", response[0].LocalityID);
                
            }
        })
    });

    $(document).on("click", "#SaveWorkData", function () {
        var CompanyName = $("#CompanyName").val();
        var Company_ID = $(".selectuser[CompanyName='" + CompanyName + "']").attr("Company_ID");
        if (Company_ID == undefined || Company_ID == null || Company_ID == "") {
            Company_ID = CompanyIDs;
        }
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");

        var DateofJoining = $("#DateofJoining").val();
        var CurrentDesignation = $("#CurrentDesignation").val();
        var WorkEmailID = $("#WorkEmailID").val();
        var WorkMobilenumber = $("#WorkMobilenumber").val();
        var VisibilityID = PrivacyID;

        var CurrentlyWorkhere = "";
        var LeavingYearandMonth = $("#DateofJoining").val();
        if ($('#CheckWorkingyes').prop('checked')) {
            CurrentlyWorkhere = 1
        }
        else {
            CurrentlyWorkhere = 0;
        }

        if (VisibilityID == null || VisibilityID == "" || VisibilityID == undefined) {
            VisibilityID = 7;
        }

        var DescribeWork = $("#DescribeWork").val();
        var To = $("#To").val();
        var CityId = $("#WorkplceCity").attr("AttrID");
        if (CityId == "" || CityId == undefined || CityId == null) {
            CityId = CityIds;
        }

        $.ajax({
            type: "GET",
            url: "/web/WorkDetails",
            data: { AutoID: AutoID, ContactID: ContactID, Company_ID: Company_ID, DateofJoining: DateofJoining, CurrentDesignation: CurrentDesignation, WorkEmailID: WorkEmailID, WorkMobilenumber: WorkMobilenumber, CityId: CityId, VisibilityID: VisibilityID, DescribeWork: DescribeWork, To: To, CompanyName: CompanyName, CurrentlyWorkhere: CurrentlyWorkhere, LeavingYearandMonth: LeavingYearandMonth },
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";

            }
        })
    });
    $(document).on("click", ".DeleteWork", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var AutoID = $(this).attr("autoid");
        $.ajax({
            type: "GET",
            url: "/web/DeleleWork",
            data: { AutoID: AutoID},
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";

            }
        })
    });




    //-------------------------------------------
    $(document).on("click", "#saveBio", function () {
        var ContactID = GetParameterValues("ContactID");
        var AddBiodata = $("#AddBiodata").val();
        $.ajax({
            type: "GET",
            url: "/web/saveBio",
            data: { AddBiodata: AddBiodata, ContactID: ContactID },
            async: false,
            success: function (response) {
                alert("Save BioData Successfully");
                $("#editbio").hide();
                window.location.reload();
            }
        })
    });
    //ContactID=APL-82901 harshit sir




    $(document).on("change", "#UpdateUserProfile", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        if (WebsiteID == null || WebsiteID == undefined || WebsiteID == "null") {
            WebsiteID = "3";
        }
        UpadteProfile(ContactID, WebsiteID, "0");
    });
    //ContactID = APL - 82901 harshit sir
    // ContactID = APL-89663 sonu rajput
    function UpadteProfile(ContactID, WebsiteID, type) {
        {
            var type1 = 0;
            var type2 = 0;
            var fileUpload = $("#UpdateUserProfile").get(0);
            var files = fileUpload.files;

            $("#UpdateUserProfile").attr("src", URL.createObjectURL(files[0]));
            var fileData = new FormData();
            for (var i = 0; i < files.length; i++) {
                fileData.append(files[i].name, files[i]);
            }

            $.ajax({
                url: "/web/UpdateProfileImage?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&type=" + type,
                type: "POST",
                contentType: false, // Not to set any content header  
                processData: false, // Not to process data  
                data: fileData,
                success: function (result) {

                    if (type == "0") {
                        UpadteProfile(ContactID, WebsiteID, "1");
                    }
                    else {
                        window.location.reload();
                    }

                },
                error: function (err) {
                    // alert(err.statusText);
                }
            });
        }
    }


    $(document).on("change", "#UpdateCoverImage", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        if (WebsiteID == null || WebsiteID == undefined || WebsiteID == "null") {
            WebsiteID = "3";
        }
        UpdateCoverImage(ContactID, WebsiteID, "0");
    });
    //ContactID = APL - 82901 harshit sir
    // ContactID = APL-89663 sonu rajput
    function UpdateCoverImage(ContactID, WebsiteID, type) {
        {
            var type1 = 0;
            var type2 = 0;
            var fileUpload = $("#UpdateCoverImage").get(0);
            var files = fileUpload.files;

            $("#UpdateCoverImage").attr("src", URL.createObjectURL(files[0]));
            var fileData = new FormData();
            for (var i = 0; i < files.length; i++) {
                fileData.append(files[i].name, files[i]);
            }

            $.ajax({
                url: "/web/UpdateCoverImage?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&type=" + type,
                type: "POST",
                contentType: false, // Not to set any content header  
                processData: false, // Not to process data  
                data: fileData,
                success: function (result) {

                    if (type == "0") {
                        UpdateCoverImage(ContactID, WebsiteID, "1");
                    }
                    else {
                        window.location.reload();
                    }

                },
                error: function (err) {
                    // alert(err.statusText);
                }
            });
        }
    }




    $(document).on("click", "#saveFeaturedImages", function () {
        var ContactID = GetParameterValues("ContactID");
        UpdateFeaturedImages(ContactID);
    });




    function UpdateFeaturedImages(ContactID) {
        {
            var fileUpload = $("#FeaturedImages").get(0);
            var files = fileUpload.files;
            var fileData = new FormData();
            for (var i = 0; i < files.length; i++) {
                fileData.append(files[i].name, files[i]);
            }
            $.ajax({
                url: "/web/UpdateFeaturedImages?ContactID=" + ContactID,
                type: "POST",
                contentType: false, // Not to set any content header  
                processData: false, // Not to process data  
                data: fileData,
                success: function (response) {
                    $("#ProfilePic").src("src", response);
                    //alert(result);
                },
                error: function (err) {
                    // alert(err.statusText);
                }
            });

        }
    }




    
        GetContactAddressType();
    
    function GetContactAddressType() {
        $.ajax({
            type: "Get",
            url: "/web/GetContactAddressType",
            data: {},
            success: function (response) {
                $("#ContactAddressTypeId").html(" ");
                $("#UpdateContactAddressTypeId").html(" ");
                $.each(response, function (i) {
                    $("#ContactAddressTypeId").append("<option distid='" + response[i].ContactAddressTypeID + "' value='" + response[i].ContactAddressTypeID + "'>" + response[i].ContactAddressType + "</option>");
                    $("#UpdateContactAddressTypeId").append("<option distid='" + response[i].ContactAddressTypeID + "' value='" + response[i].ContactAddressTypeID + "'>" + response[i].ContactAddressType + "</option>");
                })
            }
        });
    }







    $(document).on("click", "#SaveDigitalAddress", function () {
        var ContactID = GetParameterValues("ContactID");
        var ContactAddressTypeID = $("#ContactAddressTypeID Option:Selected").val();
        var AddressNickName = $("#AddressNickName").val();
        var RWA_CHS_ID = $("#RWA_CHS_ID").val();
        var AddressLine1 = $("#AddressLine1").val();
        var AddressLine2 = $("#AddressLine2").val();
        var PinCode = $("#PinCode").val();
        var Locality = $("#Locality").val();
        var Locality = $(".selectuser[locality_name='" + locality_name + "']").attr("locality_id");
        var Landmark1 = $("#Landmark1").val();
        var Landmark2 = $("#Landmark2").val();
        var City = $("#City").attr("AttrID");


        $.ajax({
            type: "GET",
            url: "/web/SaveDigitalAddress",
            data: {
                ContactID: ContactID,
                ContactAddressTypeID: ContactAddressTypeID,
                AddressNickName: AddressNickName,
                RWA_CHS_ID: RWA_CHS_ID,
                AddressLine1: AddressLine1,
                AddressLine2: AddressLine2,
                PinCode: PinCode,
                Locality: Locality,
                City: City,
                Landmark1: Landmark1,
                Landmark2: Landmark2
            },
            async: false,
            success: function (response) {
                //alert("Save High School details Successfully");
                window.location.reload();

            }
        })
    });



    function GetDetails() {
        var ContactID = GetParameterValues("ContactID");
        $.ajax({
            type: "GET",
            url: "/web/GetUSerEducationdetails",
            data: { ContactID: ContactID },
            success: function (response) {
                $("#UserEducation").html(response);
            }
        });
    }

    

    $(document).on("click", "#SaveCurrentCity", function () {
        var ContactID = GetParameterValues("ContactID");
        var CurrentCity = $("#CurrentCity").attr("AttrID");

        $.ajax({
            type: "GET",
            url: "/web/SaveCurrentCity",
            data: { ContactID: ContactID, CurrentCity: CurrentCity },
            async: false,
            success: function (response) {
                //alert("Save CurrentCity Successfully");
                window.location.reload();

            }
        })
    });
    $(document).on("click", "#SaveHometownCity", function () {
        var ContactID = GetParameterValues("ContactID");
        var HometownCity = $("#HometownCity").attr("AttrID");

        $.ajax({
            type: "GET",
            url: "/web/SaveHometownCity",
            data: { ContactID: ContactID, HometownCity: HometownCity },
            async: false,
            success: function (response) {

                window.location.reload();

            }
        })
    });

    
    $(document).on("click", ".RemoveHobbies", function () {
      //  var ContactID = GetParameterValues("ContactID");        
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");

        var HobbyID = $(this).attr("HobbyID");
        var ContactID = $(this).attr("ContactID");
        $.ajax({
            type: "GET",
            url: "/web/RemoveCustomerHobbies",
            data: { HobbyID: HobbyID, ContactID: ContactID },
            async: false,
            success: function (response) {
                //alert("Save  Successfully");
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage;

            }
        })


    });

    $(document).on("click", "#SaveHobbiesbtn", function () {
        var ContactID = GetParameterValues("ContactID");
      //  var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var HobbyID = "";
        $(".Hobbies:checked").each(function () {
            if (HobbyID == "") {
                HobbyID = $(this).attr("HobbyID");
            }
            else {
                HobbyID = HobbyID + "," + $(this).attr("HobbyID");
            }

        });


        $.ajax({
            type: "GET",
            url: "/web/InsertUpdateHobbies",
            data: { HobbyID: HobbyID, ContactID: ContactID },
            async: false,
            success: function (response) {
                //alert("Save  Successfully");
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage;

            }
        })
    })

    $(document).on("change", ".Hobbies", function () {
        var set = new Array();
        var hobbyid = $(this).attr("hobbyid");
        var hobbyimg = $(this).attr("hobbyimg");
        var hobbyname = $(this).attr("hobbyname");

        $("#Savehobbies").html(" ");
        if ($(".Hobbies:checked").length > 0) {
            $("#SaveHobbiesbtn").removeClass("disabled");
        }
        else {
            $("#SaveHobbiesbtn").addClass("disabled");
        }
        $(".Hobbies:checked").each(function () {
            var hobbyid = $(this).attr("hobbyid");
            var hobbyimg = $(this).attr("hobbyimg");
            var hobbyname = $(this).attr("hobbyname");
        $("#Savehobbies").append('<div class="chip blue"><img src=' + hobbyimg + ' class="vam mr8px"><label class="c_white">' + hobbyname + '</label> <i class="close material-icons UnselectHobbies" HobbyID=' + hobbyid + '>close</i></div>');
        });
    });
    $(document).on("click", ".UnselectHobbies", function () {
        var HobbyID = $(this).attr("HobbyID");
        $('#hobbies-'+HobbyID).prop('checked', false);
    });

    $(document).ready(function () {
        Government_ID();
    });
    function Government_ID() {
        $.ajax({
            type: "Get",
            url: "/web/GetGovernment_ID",
            data: {},
            success: function (response) {
                $("#Government_ID").html(" ");
                $("#UpdateGovernment_ID").html(" ");
                $.each(response, function (i) {
                    $("#Government_ID").append("<option distid='" + response[i].Government_ID + "' value='" + response[i].Government_ID + "'>" + response[i].Government_ID_Description + "</option>");
                    $("#UpdateGovernment_ID").append("<option distid='" + response[i].Government_ID + "' value='" + response[i].Government_ID + "'>" + response[i].Government_ID_Description + "</option>");
                })
            }
        });
    }

    $(document).on("click", ".EditGovermentId", function () {

        var ContactID = GetParameterValues("ContactID");
        var Government_ID = $(this).attr("government_id");

        $.ajax({
            type: "Get",
            url: "/web/GetCustomerDocumentID",
            data: { ContactID: ContactID, Government_ID: Government_ID },
            success: function (response) {
                $("#updatedescription").val(response[0].description);
                $("#UpdateID_Issue_Date").val(response[0].ID_Issue_Date);
                $("#UpdateID_Validity_Date").val(response[0].ID_Validity_Date);
                $("#UpdateID_Number").val(response[0].ID_Number);
                $("#UpdateGovernment_ID").find("option[value='" + response[0].Government_ID + "']").attr("selected", "selected");


            }
        });
        $("#Updategovermentid").modal("open");

    });

    $(document).on("click", "#SaveGovermentDocument", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var ID_Number = $("#ID_Number").val();
        var ID_Validity_Date = $("#ID_Validity_Date").val();
        var ID_Issue_Date = $("#ID_Issue_Date").val();
        var description = $("#description").val();
        var Government_ID = $("#Government_ID option:selected").val();
        var file_bill = document.getElementById("DocumentFrentside").files[0];


        if (Government_ID == 2 && $("#ID_Number").val().length == 12) {
            if ($("#ID_Number").val().length == 12) {

            }
            else {
                alert("Please Enter Valid Number");
                return false;

            }


        }
        if (ID_Number == "" || ID_Number == null || ID_Number == undefined) {
            alert("Please Enter Document Nuumber");
            return false;
        }

        else if (Government_ID == "" || Government_ID == null || Government_ID == undefined) {
            alert("Please Select Document Type");
            return false;

        }

        else if (description == "" || description == null || description == undefined) {
            alert("Please Enter Document description");
            return false;


        }
        else if (file_bill == "" || file_bill == null || file_bill == undefined) {
            alert("Please Select Document Document Image");
            return false;


        }
        else {

            var data = new FormData();
            data.append("ID_Number", ID_Number);
            data.append("ID_Validity_Date", ID_Validity_Date);
            data.append("ID_Issue_Date", ID_Issue_Date);
            data.append("Government_ID", Government_ID);
            data.append("file_bill", file_bill);
            data.append("ContactID", ContactID);
            $.ajax({
                cache: false,
                type: "POST",
                url: '/Web/UploadPanCard',
                data: data,
                processData: false,
                contentType: false,
                complete: function (data) {

                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=EditProfilePopGoverment";
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                traditional: true
            })
        }
    });


    $(document).on("click", "#UpdateGovernment_ID", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var ID_Number = $("#UpdateID_Number").val();
        var ID_Validity_Date = $("#UpdateID_Validity_Date").val();
        var ID_Issue_Date = $("#UpdateID_Issue_Date").val();
        var description = $("#updatedescription").val();
        var Government_ID = $("#UpdateGovernment_ID option:selected").val();
        var file_bill = document.getElementById("updateDocumentFrentside").files[0];
        if (file_bill == "" || file_bill == null || file_bill == undefined) {

            $.ajax({
                url: "/web/SavePic_docurl",
                type: 'Get',
                data: {
                    ContactID: ContactID,
                    Government_ID: Government_ID,
                    DocuemtnTypeID: Government_ID,
                    description: description,
                    url: '',
                    IdNumber: ID_Number,
                    DucumentFromdate: ID_Issue_Date,
                    docuemtnToDate: ID_Validity_Date
                },
                async: false,
                success: function (response) {

                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePopGoverment=yes";
                }
            });

        }
        else {

            var data = new FormData();
            data.append("ID_Number", ID_Number);
            data.append("ID_Validity_Date", ID_Validity_Date);
            data.append("ID_Issue_Date", ID_Issue_Date);
            data.append("Government_ID", Government_ID);
            data.append("file_bill", file_bill);
            data.append("ContactID", ContactID);
            $.ajax({
                cache: false,
                type: "POST",
                url: '/Web/UploadPanCard',
                data: data,
                processData: false,
                contentType: false,
                complete: function (data) {

                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePopGoverment=yes";
                },
                error: function (xhr, ajaxOptions, thrownError) {
                },
                traditional: true
            })
        }
    });
    $(document).on("click", ".DeleteGovermentId", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var Government_ID = $(this).attr("government_id");
        $.ajax({
            url: "/web/DeleteGovermentID",
            type: 'Get',
            data: {
                ContactID: ContactID,
                Government_ID: Government_ID,
            },
            async: false,
            success: function (response) {

                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePopGoverment=yes";
            }
        });

    });


    $(document).on("keyup", "#locality_name", function () {
        if ($(this).val().trim() != "") {
            $(".selectuserul").show();
        }
    })
    $(document).on("keyup", "#Updatelocality_name", function () {
        if ($(this).val().trim() != "") {
            $(".selectuserul").show();
        }
    })
    
    $(document).ready(function () {
        // $("#AddCity").change(function () {
        $(document).on("change", "#UpdateAddCity", function () {
            var district_id = $("#UpdateAddCity").attr("attrid");
            $.ajax({
                url: "/web/Get_Locality",
                type: 'get',
                data: { locality_id: district_id },
                async: false,
                success: function (response) {

                    function search_locality() {
                        $http.get("/web/Get_Locality?locality_id=" + district_id).then(function mySuccess(response) {
                            $scope.search_locality = response.data;
                        });
                    }
                    search_locality();
                    $(document).on("click", ".selectuser", function () {
                        var locality_id = $(this).attr("locality_id");
                        var locality_name = $(this).attr("locality_name");
                        $(".selectuserul").hide();
                        $("#Updatelocality_name").val(locality_name);
                        $("#Updatelocality_name").attr("locality_id", locality_id);
                    });



                }
            });
        })
        $(document).on("change", "#AddCity", function () {
            var district_id = $("#AddCity").attr("attrid");
            $.ajax({
                url: "/web/Get_Locality",
                type: 'get',
                data: { locality_id: district_id },
                async: false,
                success: function (response) {

                    function search_locality() {
                        $http.get("/web/Get_Locality?locality_id=" + district_id).then(function mySuccess(response) {
                            $scope.search_locality = response.data;
                        });
                    }
                    search_locality();
                    $(document).on("click", ".selectuser", function () {
                        var locality_id = $(this).attr("locality_id");
                        var locality_name = $(this).attr("locality_name");
                        $(".selectuserul").hide();
                        $("#locality_name").val(locality_name);
                        $("#locality_name").attr("locality_id", locality_id);
                    });



                }
            });
        })
        var ContactID = GetParameterValues("ContactID");
        $.ajax({
            url: "/web/GetEucationalDetails",
            type: 'GETs',
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                $.each(response, function (i) {
                    $("#Education" + response[i].EducationID).addClass("hide");
                });


            }
        });


    });
    function saveaddress() {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var ContactAddressId = $('.ContactId:checked').attr("ContactAddressId");
        if ($(".ContactId:checked").length == 0) {
            ContactAddressId = 0;
        }
        var ContactAddressTypeID = $("#ContactAddressTypeId :selected").val();
        var type = "insert";
        var AddressNickName = $("#AddressNickName").val();
        var RWA_CHS_ID = $("#RWA_CHS_ID").val();
        var AddressLine1 = $("#AddressLine1").val();
        var AddressLine2 = $("#AddressLine2").val();
        var StreetName = $("#PinCode").val();
        var CityIDs = $('#AddCity').attr('attrid');
        var locality1 = $("#Getlocality:selected").val();
        var Landmark1 = $("#Landmark1").val();
        var Landmark2 = $("#Landmark2 ").val();
        var ProjectId = "";
        if (ContactAddressTypeID == "" || ContactAddressTypeID == null || ContactAddressTypeID == undefined) {
            alert("please Select Contact Address type");
            return false;
        }
        if (RWA_CHS_ID == "" || RWA_CHS_ID == null || RWA_CHS_ID == undefined) {
            alert("please Enter RWA_CHS_ID");
            return false;
        }
        if (AddressLine1 == "" || AddressLine1 == null || AddressLine1 == undefined) {
            alert("please Enter AddressLine1");
            return false;
        }
        if (AddressLine2 == "" || AddressLine2 == null || AddressLine2 == undefined) {
            alert("please Enter AddressLine2");
            return false;
        }
        if (StreetName == "" || StreetName == null || StreetName == undefined) {
            alert("please Enter PinCode");
            return false;
        }
        if (CityIDs == "" || CityIDs == null || CityIDs == undefined) {
            alert("please Enter City Name");
            return false;
        }
        //if (locality1 == "" || locality1 == null || locality1 == undefined) {
        //    allert("please Enter locality");
        //    return false;
        //}
        if (Landmark2 == "" || Landmark2 == null || Landmark2 == undefined) {
            alert("please Enter Landmark2");
            return false;
        }

        $.ajax({
            url: "/web/Save_Update_Applicant",
            type: 'get',
            data: { ContactID: ContactID, ContactAddressId: ContactAddressId, type: type, ContactAddressTypeID: ContactAddressTypeID, AddressNickName: AddressNickName, RWA_CHS_ID: RWA_CHS_ID, AddressLine1: AddressLine1, AddressLine2: AddressLine2, ProjectId: ProjectId, StreetName: StreetName, Locality: locality1, Landmark1: Landmark1, Landmark2: Landmark2, CityIDs: CityIDs },
            async: false,
            success: function (response) {
                alert("Addres Save");
                //   event.stopPropagation();
                $("#newaddress").modal("hide");
                $("#nickname").val("");
                $("#RWA_CHS_Project").val("");
                $("#address1").val("");
                $("#address2").val("");
                $("#streetname").val("");
                $("#locality").val("");
                $("#Landmark1").val("");
                $("#Landmark2 ").val("");

            }
        });



    }

    $(document).ready(function () {
        $(".saveaddressedit").click(function () {
            var ContactAddressId = Applicant_Address_ID;
            var ContactID = GetParameterValues("ContactID");
            var WebsiteID = GetParameterValues("WebsiteID");
            var PrevPage = GetParameterValues("PrevPage");

            var ContactAddressTypeID = $("#UpdateContactAddressTypeId :selected").val();
            var type = "Update";
            var AddressNickName = $("#UpdateAddressNickName").val();
            var RWA_CHS_ID = $("#UpdateRWA_CHS_ID").val();
            var AddressLine1 = $("#UpdateAddressLine1").val();
            var AddressLine2 = $("#UpdateAddressLine2").val();
            var StreetName = $("#UpdatePinCode").val();
            var CityIDs = $('#UpdateAddCity').attr('attrid');
            var locality1 = $("#UpdateGetlocality:selected").val();
            var Landmark1 = $("#UpdateLandmark1").val();
            var Landmark2 = $("#UpdateLandmark2 ").val();
            var ProjectId = "";
            $.ajax({

                url: "/web/Save_Update_Applicant",
                type: 'get',
                data: { ContactAddressId: ContactAddressId, type: type, ContactAddressTypeID: ContactAddressTypeID, AddressNickName: AddressNickName, RWA_CHS_ID: RWA_CHS_ID, AddressLine1: AddressLine1, AddressLine2: AddressLine2, ProjectId: ProjectId, StreetName: StreetName, Locality: locality1, Landmark1: Landmark1, Landmark2: Landmark2, CityIDs: CityIDs },
                async: false,
                success: function (response) {
                    alert("Addres Save");


                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&EditProfilePop=yes";
                }
            });



        });
    });
    $(document).on("click", ".EditAddresses", function () {
        var ContactID = GetParameterValues("ContactID");
        var ContactAddressId = $(this).attr("ContactAddressId");
        var addtype = "";
        var district_id = 0;
        var locality = "";
        var AddressNickName = "";
        var AddressLine1 = "";
        var AddressLine2 = "";
        var RWA_CHS_ID = "";
        var Landmark1 = "";
        var Landmark2 = "";
        $("#detailaddressUpdate").modal("open");
        $.ajax({
            url: "/web/Get_Applicant_Address_By_ContactAddressID",
            type: 'get',
            data: { ContactID: ContactID, ContactAddressId: ContactAddressId },
            async: false,
            success: function (response) {
                $('.ContactId:checked').attr("types", "update");
                $("#UpdateAddressNickName").val(response[0].AddressNickName);
                $("#UpdateAddressLine1").val(response[0].AddressLine1);
                $("#UpdateAddressLine2").val(response[0].AddressLine2);
                $("#UpdateRWA_CHS_ID").val(response[0].RWA_CHS_ID);
                $("#UpdateLandmark1").val(response[0].Landmark1);
                $("#UpdateLandmark2").val(response[0].Landmark2);
                $("#UpdatePinCode").val(response[0].StreetName);

                var City = response[0].City;
                Applicant_Address_ID = ContactAddressId;
                locality = response[0].Locality;
                district_id = response[0].CityID;
                $("#UpdateAddCity").val(City);
                $("#UpdateAddCity").attr("AttrID", district_id);            
                $("#UpdateContactAddressTypeId").find("option[value='" + response[0].ContactAddressTypeID + "']").attr("selected", "selected");

                

            }
        });

        type = "update";
      


    });




    //04 jan 2020-------------------------------------------------------------------

    $(document).on("click", ".Updatecurentcity", function () {
        var ContactID = GetParameterValues("ContactID");

        $.ajax({
            url: "/web/GetCurrentCityID",
            type: 'get',
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                $("#UpdateCurrentCity").val(response[0].CurrentCity);
            }
        });
        $("#Updatecurentcity").modal("open");
    });

    $(document).on("click", ".DelAddress", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var contactaddressid = $(this).attr("contactaddressid");
        $.ajax({
            url: "/web/DeleteContactAddress",
            type: 'get',
            data: { contactaddressid: contactaddressid },
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
            }
        });
       
    });

    

    $(document).on("click", "#updateCurrentCity", function () {
        var ContactID = GetParameterValues("ContactID");
        var CurrentCity = $("#UpdateCurrentCity").attr("AttrID");

        if (CurrentCity == "") {
            window.location.reload();
        }
        else {
            $.ajax({
                type: "GET",
                url: "/web/SaveCurrentCity",
                data: { ContactID: ContactID, CurrentCity: CurrentCity },
                async: false,
                success: function (response) {
                    //alert("Save CurrentCity Successfully");
                    window.location.reload();

                }
            })
        }


    });

    $(document).on("click", ".UpdateHometownCity", function () {
        var ContactID = GetParameterValues("ContactID");

        $.ajax({
            url: "/web/GetHomeTownCity",
            type: 'get',
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                $("#UpdateHometownCity").val(response[0].HometownCity);
            }
        });
        $("#Updatehometown").modal("open");
    });

    $(document).on("click", "#UpdateHometownCityID", function () {
        var ContactID = GetParameterValues("ContactID");
        var HometownCity = $("#UpdateHometownCity").attr("AttrID");

        if (HometownCity == "") {
            window.location.reload();
        }
        else {
            $.ajax({
                type: "GET",
                url: "/web/SaveHometownCity",
                data: { ContactID: ContactID, HometownCity: HometownCity },
                async: false,
                success: function (response) {
                    //alert("Save CurrentCity Successfully");
                    window.location.reload();

                }
            })
        }


    });
    $(document).on("click", ".editbioData", function () {
        var ContactID = GetParameterValues("ContactID");

        $.ajax({
            url: "/web/GetDescribeyourself",
            type: 'get',
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                $("#AddBiodata").val(response[0].AddBiodata);
            }
        });
        $("#editbios").modal("open");
    });

    function GetParameterValues(param) {
        var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
        for (var i = 0; i < url.length; i++) {
            var urlparam = url[i].split('=');
            if (urlparam[0] == param) {
                return urlparam[1].split("#")[0];
            }
        }
    }
    //--------------------8 jan---------------------------------------

    //GetRelationshipStatus();
    //function GetRelationshipStatus() {
    //    $.ajax({
    //        type: "Get",
    //        url: "/web/GetRelationshipStatus",
    //        data: {},
    //        success: function (response) {
    //            $(".RelationShipStatusID").html(" ");
    //            $.each(response, function (i) {
    //                $(".RelationShipStatusID").append("<option RelationShipStatusID='" + response[i].RelationshipstatusID + "' value='" + response[i].RelationshipstatusID + "'>" + response[i].RelationshipStatus + "</option>");
    //            })
    //        }
    //    });
    //} 
    //$(document).on("change", "#RelationShipStatus", function () {
    //    if ($(this).val() == 2 || $(this).val() == 4 || $(this).val() == 6) {
    //        $("#NameofPerson").show();
    //    }

    //    if ($(this).val() == 1 || $(this).val() == 3 || $(this).val() == 5 || $(this).val() == 7 || $(this).val() == 8 || $(this).val() == 9 || $(this).val() == 10 || $(this).val() == 11 || $(this).val() == 12) {
    //        $("#NameofPerson").hide();
    //    }
    //});


    $(document).on("click", ".Editname", function () {
        var ContactID = GetParameterValues("ContactID");
        var Email = "";
        var Name = "";
        var mobile_no = "";
        $.ajax({
            url: "/web/GetUpdateUserEmail",
            type: 'get',
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                $("#Email").val(response[0].Email);
                $("#Name").val(response[0].Names);
                $("#mobile_no").val(response[0].mobile_no);

            }
        });
        $("#Addname").modal("open");
    });


    $(document).on("click", "#Savename", function () {
        var Name = $("#Name").val();
        var Email = $("#Email").val();
        var Gender = $("#Gender option:selected").val();
        var salutation = $("#salutation option:selected").val();
        var mobile_no = $("#mobile_no").val();
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        if (Name == "" || Name == undefined || Name == null) {
            alert("enter Person name");
            return false;
        }

        else if (Email == "" || Email == undefined || Email == null) {
            alert("enter Email ");
            return false;
        }
        else if (mobile_no == "" || mobile_no == undefined || mobile_no == null) {
            alert("enter Email ");
            return false;
        }
        else {

            $.ajax({
                url: "/web/UpdateUserEmail",
                type: 'POST',
                data: { ContactID: ContactID, Name: Name, Email: Email, Gender: Gender, salutation: salutation, mobile_no: mobile_no },
                async: false,
                success: function (response) {
                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage;
                   // window.location.reload();
                }
            });
        }
    });

 //   GetEducationQualifications();
    function GetEducationQualifications() {
        //$.ajax({
        //    type: "Get",
        //    url: "/web/GetEducationQualifications",
        //    data: {},
        //    success: function (response) {
        //        $(".EducationQualification").html("");
        //        $.each(response, function (i) {
        //            $(".EducationQualification").append("<option EducationQualificationID='" + response[i].EducationQualificationID + "' value='" + response[i].EducationQualificationID + "'>" + response[i].EducationQualification + "</option>");
        //        })
        //        $("#primaryEducationQualificationID").val("1");
        //        $("#highEducationQualificationID").val("2");
        //        $("#CollegeEducationQualificationID").val("3");
        //        $("#OtherEducationQualificationID").val("4");
        //    }
        //});
    }
    GetEducationDiscipline();
    function GetEducationDiscipline() {
        $.ajax({
            type: "Get",
            url: "/web/GetEducationDiscipline",
            data: {},
            success: function (response) {
                $(".EducationDiscipline").html(" ");
                $.each(response, function (i) {
                    $(".EducationDiscipline").append("<option EducationDisciplineID='" + response[i].EducationDisciplineID + "' value='" + response[i].EducationDisciplineID + "'>" + response[i].EducationDiscipline + "</option>");
                })
                //$("#primaryEducationDisciplineID").val("1");
                //$("#highEducationDisciplineID").val("1");
                //$("#CollegeEducationDisciplineID").val("1");
                //$("#OtherEducationDisciplineID").val("1");
            }
        });
    }



    $(document).on("change", "#primaryEducationDisciplineID", function () {
        if ($(this).val() == 11) {
            $("#primaryOtherDiscipline_describe").show();
        }
        if ($(this).val() == 1 || $(this).val() == 3 || $(this).val() == 4 || $(this).val() == 5 || $(this).val() == 6 || $(this).val() == 7 || $(this).val() == 8 || $(this).val() == 9 || $(this).val() == 10) {
            $("#primaryOtherDiscipline_describe").hide();
        }
    });
    $(document).on("change", "#highEducationDisciplineID", function () {
        if ($(this).val() == 11) {
            $("#highotherdiscipline_describe").show();
        }
        if ($(this).val() == 1 || $(this).val() == 3 || $(this).val() == 4 || $(this).val() == 5 || $(this).val() == 6 || $(this).val() == 7 || $(this).val() == 8 || $(this).val() == 9 || $(this).val() == 10) {
            $("#highotherdiscipline_describe").hide();
        }
    });
    $(document).on("change", "#CollegeEducationDisciplineID", function () {
        if ($(this).val() == 11) {
            $("#CollegeOtherDiscipline_describe").show();
        }
        if ($(this).val() == 1 || $(this).val() == 3 || $(this).val() == 4 || $(this).val() == 5 || $(this).val() == 6 || $(this).val() == 7 || $(this).val() == 8 || $(this).val() == 9 || $(this).val() == 10) {
            $("#CollegeOtherDiscipline_describe").hide();
        }
    });

    $(document).on("click", "#SavePrimarySchoolDetails", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");

        var educationqualificationid = $("#primaryEducationQualificationID  option:selected").val();
        var educationdisciplineid = $("#primaryEducationDisciplineID  option:selected").val();
        var otherdiscipline_describe = $("#primaryOtherDiscipline_describe").val();
        var educationinstitute = $("#AddPrimarySchools").val();
        var completionyearmonth = $("#primarycompletionyearmonth").val();
        var visibilityid = $("#primaryvisibilityid").val();
        var cityid = $("#primarySchoolCity").attr("attrid");
        if (educationinstitute == "" || educationinstitute == undefined || educationinstitute == null) {
            alert("please Primary  school name");
            return false;
        }
        if (cityid == "" || cityid == undefined || cityid == null) {
            alert("please  select city  ");
            return false;
        }

        if (educationqualificationid == "" || educationqualificationid == undefined || educationqualificationid == null) {
            alert("please select education qualification   ");
            return false;
        }
        $.ajax({
            type: "get",
            url: "/web/SaveHighSchool",

            data: { AutoID: CustomerEducationID, ContactID: ContactID, educationqualificationid: educationqualificationid, educationdisciplineid: educationdisciplineid, otherdiscipline_describe: otherdiscipline_describe, educationinstitute: educationinstitute, completionyearmonth: completionyearmonth, cityid: cityid, visibilityid: visibilityid },
            async: false,
            success: function (response) {
                //alert("save high school details successfully");
              //  window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
            }
        })

        var CollegeMarksheet = document.getElementById("PrimaryMarksheet").files[0];
        var CollegeCertificate = document.getElementById("PrimaryCertificate").files[0];
        var data = new FormData();

        data.append("ContactID", ContactID);
        data.append("educationqualificationid", educationqualificationid);
        data.append("educationdisciplineid", educationdisciplineid);
        data.append("otherdiscipline_describe", otherdiscipline_describe);
        data.append("educationinstitute", educationinstitute);
        data.append("completionyearmonth", completionyearmonth);
        data.append("visibilityid", visibilityid);
        data.append("cityid", cityid);
        //   data.append("educationqualificationid", educationqualificationid);
        data.append("CollegeMarksheet", CollegeMarksheet);
        data.append("CollegeCertificate", CollegeCertificate);
        $.ajax({
            cache: false,
            type: "POST",
            url: '/web/Upload_Old_Items',
            data: data,
            processData: false,
            contentType: false,
            complete: function (data) {
            },
            error: function (xhr, ajaxOptions, thrownError) {
            },
            traditional: true
        })
        window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
    });
    $(document).on("click", "#SaveHighSchoolDetails", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");


        var educationqualificationid = $("#highEducationQualificationID  option:selected").val();
        var educationdisciplineid = $("#highEducationDisciplineID  option:selected").val();
        var otherdiscipline_describe = $("#highotherdiscipline_describe").val();
        var educationinstitute = $("#HighSchoolName").val();
        var completionyearmonth = $("#heighcompletionyearmonth").val();
        var visibilityid = PrivacyID;

        if (visibilityid == null || visibilityid == "" || visibilityid == undefined)
        {
            visibilityid = 7;
        }
        var cityid = $("#HighSchoolCity").attr("attrid");
        if (educationinstitute == "" || educationinstitute == undefined || educationinstitute == null) {
            alert("please enter high school name");
            return false;
        }
        if (cityid == "" || cityid == undefined || cityid == null) {
            alert("please  select city  ");
            return false;
        }

        if (educationqualificationid == "" || educationqualificationid == undefined || educationqualificationid == null) {
            alert("please select education qualification   ");
            return false;
        }
        $.ajax({
            type: "get",
            url: "/web/SaveHighSchool",
            data: { ContactID: ContactID, educationqualificationid: educationqualificationid, educationdisciplineid: educationdisciplineid, otherdiscipline_describe: otherdiscipline_describe, educationinstitute: educationinstitute, completionyearmonth: completionyearmonth, cityid: cityid, visibilityid: visibilityid },
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
            }
        })
    });
    $(document).on("click", "#SaveCollegeSchoolDetails", function () {
        var ContactID = GetParameterValues("ContactID");
        
        var educationqualificationid = $("#CollegeEducationQualificationID  option:selected").val();
        var educationdisciplineid = $("#CollegeEducationDisciplineID  option:selected").val();
        var otherdiscipline_describe = $("#CollegeOtherDiscipline_describe").val();
        var educationinstitute = $("#CollegeName").val();
        var completionyearmonth = $("#Collegecompletionyearmonth").val();
        var StartYearMonth = $("#CollegeStartedYearmonth").val();

        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var visibilityid =PrivacyID;
        if (visibilityid == null || visibilityid == "" || visibilityid == undefined)
        {
            visibilityid = 7;
        }
        var cityid = $("#GraduatedCity").attr("attrid");
        if (educationinstitute == "" || educationinstitute == undefined || educationinstitute == null) {
            alert("please Enter College name");
            return false;
        }
        if (cityid == "" || cityid == undefined || cityid == null) {
            alert("please  select city  ");
            return false;
        }

        if (educationqualificationid == "" || educationqualificationid == undefined || educationqualificationid == null) {
            alert("please select education qualification   ");
            return false;
        }
        var CollegeMarksheet = document.getElementById("CollegeMarksheet").files[0];
        var CollegeCertificate = document.getElementById("CollegeCertificate").files[0];
        var data = new FormData();

    
        $.ajax({
            type: "get",
            url: "/web/SaveHighSchool",

            data: { AutoID: CustomerEducationID, ContactID: ContactID, educationqualificationid: educationqualificationid, educationdisciplineid: educationdisciplineid, otherdiscipline_describe: otherdiscipline_describe, educationinstitute: educationinstitute, completionyearmonth: completionyearmonth, cityid: cityid, visibilityid: visibilityid, StartYearMonth: StartYearMonth },
            async: false,
            success: function (response) {
              
            }
        })
        data.append("ContactID", ContactID);
        data.append("educationqualificationid", educationqualificationid);
        data.append("educationdisciplineid", educationdisciplineid);
        data.append("otherdiscipline_describe", otherdiscipline_describe);
        data.append("educationinstitute", educationinstitute);
        data.append("completionyearmonth", completionyearmonth);
        data.append("visibilityid", visibilityid);
        data.append("cityid", cityid);
     //   data.append("educationqualificationid", educationqualificationid);
        data.append("CollegeMarksheet", CollegeMarksheet);
        data.append("CollegeCertificate", CollegeCertificate);
        $.ajax({
            cache: false,
            type: "POST",
            url: '/web/Upload_Old_Items',
            data: data,
            processData: false,
            contentType: false,
            complete: function (data) {
            },
            error: function (xhr, ajaxOptions, thrownError) {
            },
            traditional: true
        })
        window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
    });
    $(document).on("click", "#SaveOtherDetails", function () {
        var ContactID = GetParameterValues("ContactID");
        var educationqualificationid = $("#OtherEducationQualificationID  option:selected").val();
        var educationdisciplineid = $("#OtherEducationDisciplineID  option:selected").val();
        var otherdiscipline_describe = $("#OtherOtherDiscipline_describe").val();
        var educationinstitute = $("#OtherName").val();
        var completionyearmonth = $("#Othercompletionyearmonth").val();
        var visibilityid = PrivacyID;
       
        if (visibilityid == null || visibilityid == "" || visibilityid == undefined) {
            visibilityid = 7;
        }

        var cityid = $("#OtherCity").attr("attrid");
        if (educationinstitute == "" || educationinstitute == undefined || educationinstitute == null) {
            alert("please Enter College name");
            return false;
        }
        if (cityid == "" || cityid == undefined || cityid == null) {
            alert("please  select city  ");
            return false;
        }

        if (educationqualificationid == "" || educationqualificationid == undefined || educationqualificationid == null) {
            alert("please select education qualification   ");
            return false;
        }
        $.ajax({
            type: "get",
            url: "/web/SaveHighSchool",

            data: { ContactID: ContactID, educationqualificationid: educationqualificationid, educationdisciplineid: educationdisciplineid, otherdiscipline_describe: otherdiscipline_describe, educationinstitute: educationinstitute, completionyearmonth: completionyearmonth, cityid: cityid, visibilityid: visibilityid },
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
            }
        })
    });
    $(document).on("click", ".DeleteEducation", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");

        var AutoID = $(this).attr("autoid");
       
        if (AutoID == undefined || AutoID == null || AutoID == "")
        { }
        else {
            $.ajax({
                type: "GET",
                url: "/web/DeleteContactEducation",

                data: { AutoID:AutoID},
                async: false,
                success: function (response) {
                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
                }
            })

        }
    
    });

    $(document).on("click", "#SaveInstituteCustom", function () {
        var AddInstituteName = $("#AddInstituteName").val();
        var CustomCollegeCityID = $("#CustomCollegeCity").attr("attrid");
        var CustomCollegeCityName = $("#CustomCollegeCity").val();
        var CollegeID = 0;
        $.ajax({
            type: "GET",
            url: "/web/SaveInstituteCustom",
            data: { AddInstituteName:AddInstituteName,CustomCollegeCityID:CustomCollegeCityID },
            async: false,
            success: function (response)
            {
                CollegeID = response;
            }
        })
        $("#CollegeName").val(AddInstituteName);
        $("#CollegeName").attr("EducationInstituteID", CollegeID);
        $("#GraduatedCity").val(CustomCollegeCityName);
        $("#GraduatedCity").attr("attrid", CustomCollegeCityID);

        $("#AddPrimarySchools").val(AddInstituteName);
        $("#AddPrimarySchools").attr("EducationInstituteID", CollegeID);
        $("#primarySchoolCity").val(CustomCollegeCityName);
        $("#primarySchoolCity").attr("attrid", CustomCollegeCityID);
    });

    $(document).on("change", "#CheckedGraduate", function () {
        
        if ($("#CheckedGraduate").prop('checked') == true)
        {
            $("#CollegeCompletionDiv").removeClass("d-none");
            
        } else

        {
            $("#CollegeCompletionDiv").addClass("d-none");
        }

    });

    
    //$(document).on("click", ".OpenPrimaryPop", function () {
    //    var ContactID = GetParameterValues("ContactID");
    //    var AutoID = $(this).attr("autoid");
   
    //    $.ajax({
    //        url: "/web/GetHighSchoolDetails",
    //        type: 'get',
    //        data: { ContactID: ContactID, AutoID: AutoID},
    //        async: false,
    //        success: function (response) {
    //            //$("#primarycompletionyearmonth").val(response[0].CompletionYearMonth);
    //            $("#primaryvisibilityid").val(response[0].VisibilityID);
    //            $("#primarySchoolName").val(response[0].EducationInstituteID);
    //            $("#primaryOtherDiscipline_describe").val(response[0].OtherDiscipline_describe);
    //            //$("#primarySchoolName").val(response[0].EducationInstitute);
    //            $("#primaryEducationQualificationID").val(response[0].EducationQualificationID);
    //            $("#EducationDisciplineID").val(response[0].EducationDisciplineID);
    //            $("#primarySchoolCity").val(response[0].CityID);

    //        }
    //    });
    //    $("#UpdateprimarySchoolName").modal("open");
    //});


    //---------------11 jan 2020---------------

    GetFamilyRelation();
    function GetFamilyRelation() {
        $.ajax({
            type: "Get",
            url: "/web/GetFamilyReltions",
            data: {},
            success: function (response) {
                $(".FamilyMemberStatusId").html(" ");
              //  $("#RelationShipStatus").html(" ");
                $.each(response, function (i) {
                    $(".FamilyMemberStatusId").append("<option RelationshipID='" + response[i].RelationshipID + "' value='" + response[i].RelationshipDescription + "'>" + response[i].RelationshipDescription + "</option>");
                    //$("#RelationShipStatus").append("<option RelationShipStatusID='" + response[i].RelationshipstatusID + "' value='" + response[i].RelationshipstatusID + "'>" + response[i].RelationshipStatus + "</option>");
                })
            }
        });
    }
    GetRelationshipStatus();
    function GetRelationshipStatus() {
        $.ajax({
            type: "Get",
            url: "/web/GetRelationshipStatus",
            data: {},
            success: function (response) {
                $(".RelationShipStatusID").html(" ");
                $("#RelationShipStatus").html(" ");
                $.each(response, function (i) {
                    $(".RelationShipStatusID").append("<option RelationShipStatusID='" + response[i].RelationshipstatusID + "' value='" + response[i].RelationshipstatusID + "'>" + response[i].RelationshipStatus + "</option>");
                    //$("#RelationShipStatus").append("<option RelationShipStatusID='" + response[i].RelationshipstatusID + "' value='" + response[i].RelationshipstatusID + "'>" + response[i].RelationshipStatus + "</option>");
                })
            }
        });
    }


    $("#AnniversaryDate").hide();
    $(document).on("change", "#RelationShipStatus", function () {
        if ($(this).val() == 4 || $(this).val() == 6) {
            $("#NameofPerson").show();
            $("#AnniversaryDate").show();
            $("#AnniversaryDate").attr("placeholder", "Since");
        }
        if ($(this).val() == 2) {
            $("#NameofPerson").show();
            $("#AnniversaryDate").show();
            $("#AnniversaryDate").attr("placeholder", "AnniversaryDate");
        }
        if ($(this).val() == 1 || $(this).val() == 3 || $(this).val() == 5 || $(this).val() == 7 || $(this).val() == 8 || $(this).val() == 9 || $(this).val() == 10 || $(this).val() == 11 || $(this).val() == 12) {
            $("#NameofPerson").hide();
            $("#AnniversaryDate").hide();
            $("#NameofPerson").val("");
            $("#AnniversaryDate").val("");
        }
    });

    $(document).on("click", ".Deletecurentcity", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        $.ajax({
            type: "GET",
            url: "/web/Deletecurentcity",
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
            }
        })
    });

    $(document).on("click", ".DeleteHometownCity", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        $.ajax({
            type: "GET",
            url: "/web/DeleteHometownCity",
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";

            }
        })
    });
    var CustomerEducationID = 0;
  

    $(document).on("click", ".OpenPrimaryPop", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");

        CustomerEducationID = $(this).attr("AutoID");
        $("#SetschoolLevel").html("");
        $("#SetschoolLevel").html("Update School");
        $("#primaryEducationQualificationID").html(" ");
        $("#primaryEducationQualificationID").html('<option educationqualificationid="1" value="1">Middle School, (8th Class)</option>'
        + '<option educationqualificationid="2" value="2">High School, SSC (10th Class)</option>'
        + '<option educationqualificationid="3" value="3">Intermediate, HSC (12th Class)</option>'
        + '<option educationqualificationid="4" value="4">Graduate (Bachelor’s Degree)</option>'
        + '<option educationqualificationid="5" value="5">Post Graduate (Master’s Degree)</option>'
        + '<option educationqualificationid="6" value="6">Doctor of Philosophy (PHD)</option>'
        + '<option educationqualificationid="7" value="7">Diploma (Diploma Course)</option>'
        + '<option educationqualificationid="8" value="8">Other</option>');
        $.ajax({
            type: "GET",
            url: "/web/GetEucationalDetails",
            data: { ContactID: ContactID, AutoID: CustomerEducationID },
            async: false,
            success: function (response) {
                $("#AddPrimarySchools").val(response[0].EducationInstitute);
                $("#AddPrimarySchools").attr("educationinstituteid",response[0].EducationInstituteID)              
                $("#primaryEducationQualificationID").find("option[value='" + response[0].EducationQualificationID + "']").attr("selected", "selected");
                $("#primaryEducationDisciplineID").find("option[value='" + response[0].EducationDisciplineID + "']").attr("selected", "selected");
                $("#primaryOtherDiscipline_describe").val(response[0].OtherDiscipline_describe);
                $("#primarycompletionyearmonth").val(response[0].CompletionYearMonth);
                $("#primarySchoolCity").val(response[0].district_name);
                $("#primarySchoolCity").attr("attrid", response[0].district_id);
            }
        })

        $("#addprimarySchoolName").modal("open");


    });

    $(document).on("click", ".OpenCollegePop", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");

        CustomerEducationID = $(this).attr("AutoID");
        $("#SetschoolLevel").html("");
        $("#SetschoolLevel").html("Update School");
        $("#CollegeEducationQualificationID").html(" ");
        $("#CollegeEducationQualificationID").html('<option educationqualificationid="1" value="1">Middle School, (8th Class)</option>'
        + '<option educationqualificationid="2" value="2">High School, SSC (10th Class)</option>'
        + '<option educationqualificationid="3" value="3">Intermediate, HSC (12th Class)</option>'
        + '<option educationqualificationid="4" value="4">Graduate (Bachelor’s Degree)</option>'
        + '<option educationqualificationid="5" value="5">Post Graduate (Master’s Degree)</option>'
        + '<option educationqualificationid="6" value="6">Doctor of Philosophy (PHD)</option>'
        + '<option educationqualificationid="7" value="7">Diploma (Diploma Course)</option>'
        + '<option educationqualificationid="8" value="8">Other</option>');
        $.ajax({
            type: "GET",
            url: "/web/GetEucationalDetails",
            data: { ContactID: ContactID, AutoID: CustomerEducationID },
            async: false,
            success: function (response) {
                $("#CollegeName").val(response[0].EducationInstitute);
                $("#CollegeName").attr("educationinstituteid", response[0].EducationInstituteID)
                $("#CollegeEducationQualificationID").find("option[value='" + response[0].EducationQualificationID + "']").attr("selected", "selected");
                $("#CollegeEducationDisciplineID").find("option[value='" + response[0].EducationDisciplineID + "']").attr("selected", "selected");
                $("#CollegeOtherDiscipline_describe").val(response[0].OtherDiscipline_describe);
                $("#CollegeStartedYearmonth").val(response[0].StartYearMonth);
               // $("#CollegeOtherDiscipline_describe").val(response[0].OtherDiscipline_describe);
                

                if (response[0].CompletionYearMonth == null || response[0].CompletionYearMonth == undefined || response[0].CompletionYearMonth == "") { }

                else {
                    $("#Collegecompletionyearmonth").val(response[0].CompletionYearMonth);
                    $("#CollegeCompletionDiv").removeClass("d-none");
                    $("#CheckedGraduate").prop("checked", "checked");
                }
              
                $("#GraduatedCity").val(response[0].district_name);
                $("#GraduatedCity").attr("attrid", response[0].district_id);

            }
        })

        $("#addcollege").modal("open");
        $("#primaryEducationQualificationID").html(" ");


    });


    $(document).on("click", ".ShowEducationPop", function () {
        var type = $(this).attr("type");



        if (type == "primaryschool")
        {

            $("#CollegeName").val("");
            $("#CollegeOtherDiscipline_describe").val("");
            //$("#AddPrimarySchools").val("");
            //$("#primarySchoolCity").val("");
            $("#CollegeStartedYearmonth").val("");
            $("#Collegecompletionyearmonth").val("");

            //$("#addprimarySchoolName").modal("open");
            $("#addcollege").modal("open");
            $("#CollegeEducationQualificationID").html(" ");
            $("#CollegeEducationQualificationID").html('<option educationqualificationid="1" value="1">Middle School, (8th Class)</option>');
            $("#setcollegelevel").html("");
            $("#setcollegelevel").html("Add Primary  School");

        }
        else if (type == "highschool") {
            $("#CollegeName").val("");
            $("#CollegeOtherDiscipline_describe").val("");
            $("#CollegeStartedYearmonth").val("");
            $("#Collegecompletionyearmonth").val("");

            $("#addcollege").modal("open");
            $("#CollegeEducationQualificationID").html(" ");
            $("#CollegeEducationQualificationID").html('<option educationqualificationid="2" value="2">High School, SSC (10th Class)</option>');
            $("#setcollegelevel").html("");
            $("#setcollegelevel").html("Add High  School");
        }
        else if (type == "Addcollege")
        {
            $("#CollegeName").val("");
            $("#CollegeOtherDiscipline_describe").val("");
            $("#CollegeStartedYearmonth").val("");
            $("#Collegecompletionyearmonth").val("");
            $("#addcollege").modal("open");
            $("#CollegeEducationQualificationID").html(" ");
            $("#CollegeEducationQualificationID").html('<option educationqualificationid="3" value="3">Intermediate, HSC (12th Class)</option>'
+ '<option educationqualificationid="4" value="4" selected>Graduate (Bachelor’s Degree)</option>');

            $("#setcollegelevel").html("");
            $("#setcollegelevel").html("Add College  School");
        }
        else if (type == "Other")
        {
            $("#CollegeName").val("");
            $("#CollegeOtherDiscipline_describe").val("");
            $("#CollegeStartedYearmonth").val("");
            $("#Collegecompletionyearmonth").val("");
            $("#addcollege").modal("open");
            $("#CollegeEducationQualificationID").html(" ");
            $("#CollegeEducationQualificationID").html('<option educationqualificationid="5" value="5">Post Graduate (Master’s Degree)</option>'
+'<option educationqualificationid="6" value="6">Doctor of Philosophy (PHD)</option>'
+'<option educationqualificationid="7" value="7">Diploma (Diploma Course)</option>'
+ '<option educationqualificationid="8" value="8" selected>Other</option>');

            $("#setcollegelevel").html("");
            $("#setcollegelevel").html("Add Other");
        }    
    });

    $(document).on("click", ".DeleteRelationship", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        $.ajax({
            type: "GET",
            url: "/web/DeleteRelationship",
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID;

            }
        })
    });

    var RelationshipwithContactIDs = "";
    var RelationShipStatusIDs = "";
    var NameofPerson = "";
    var AnniversaryDate = "";
    var RelationshipStatusID = "";

    $(document).on("click", ".EditRelationship", function () {
        var ContactID = GetParameterValues("ContactID");

        $.ajax({
            type: "GET",
            url: "/web/GetContactRelationships",
            data: { ContactID: ContactID },
            async: false,
            success: function (response) {
                $(".RelationShipStatusID").find("option[value='" + response[0].ContactRelationshipStatusID + "']").attr("selected", "selected");
                $("#NameofPerson").val(response[0].NameofPerson);
                $("#AnniversaryDate").val(response[0].AnniversaryDate);
                $("#VisibilityID").val(response[0].VisibilityID);
                RelationshipwithContactIDs = response[0].RelationshipwithContactID;
                RelationShipStatusIDs = response[0].ContactRelationshipStatusID;
                if (RelationShipStatusIDs == 4 || RelationShipStatusIDs == 6 || RelationShipStatusIDs == 2) {
                    $("#NameofPerson").show();
                    $("#AnniversaryDate").show();
                }
            }
        })
        $("#relationship").modal("open");
    });

    $(document).on("click", ".SaveSocialMediaAccount", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var Social_Media_Id = $("#SocialMediaId").val();
        var Contact_Social_Media_ID = $("#SocialAccoutName").val();

        if (ContactID == null || ContactID == "" || ContactID == undefined) {

            return false;
        }
        if (Social_Media_Id == null || Social_Media_Id == "" || Social_Media_Id == undefined) {

            alert("Please Select Social Media")
            return false;
        }
        if (Contact_Social_Media_ID == null || Contact_Social_Media_ID == "" || Contact_Social_Media_ID == undefined) {

            alert("Please Enter Social Media Account")
            return false;

        }
        else {


            $.ajax({
                type: "GET",
                url: "/web/SaveSocialMedialLinks",
                data: { Contact_ID: ContactID, Social_Media_Id: Social_Media_Id, Contact_Social_Media_ID: Contact_Social_Media_ID },
                async: false,
                success: function (response) {
                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";

                }
            })
        }
    });
    $(document).on("click", "#CheckWorkingno", function () {

        $("#DatejoiningDiv").removeClass("d-none");

    });
    $(document).on("click", "#CheckWorkingyes", function () {

        $("#DatejoiningDiv").addClass("d-none");

    });
    $(document).on("change", ".UpdateSocialMedialAccount", function () {
        var ContactID = $(this).attr("contact_id");
        var Social_Media_Id = $(this).attr("social_media_id");
        var Contact_Social_Media_ID = $(this).val();
        var rowid = $(this).attr("rowid");
        if (ContactID == null || ContactID == "" || ContactID == undefined) {

            return false;
        }
        if (Social_Media_Id == null || Social_Media_Id == "" || Social_Media_Id == undefined) {

            alert("Please Select Social Media")
            return false;
        }
        if (Contact_Social_Media_ID == null || Contact_Social_Media_ID == "" || Contact_Social_Media_ID == undefined) {

            alert("Please Enter Social Media Account")
            return false;

        }
        else {


            $.ajax({
                type: "GET",
                url: "/web/SaveSocialMedialLinks",
                data: { Contact_ID: ContactID, Social_Media_Id: Social_Media_Id, Contact_Social_Media_ID: Contact_Social_Media_ID, rowid: rowid },
                async: false,
                success: function (response) {

                }
            })
        }
    });



    $(document).on("click", ".DeleteSocialLinks", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var rowid = $(this).attr("rowid");
        if (rowid == null || rowid == "" || rowid == undefined) {

            return false;
        }

        else {


            $.ajax({
                type: "GET",
                url: "/web/DeleteSocialMediaLink",
                data: { rowid: rowid },
                async: false,
                success: function (response) {
                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";
                }
            })
        }
    });

    GetSocialMedia();
    function GetSocialMedia() {
        $.ajax({
            type: "Get",
            url: "/web/GetSocialMedia",
            data: {},
            success: function (response) {
                $(".SocialMediaList").html(" ");
                $.each(response, function (i) {
                    $(".SocialMediaList").append("<option SocialMediaId='" + response[i].SocialMediaId + "' value='" + response[i].SocialMediaId + "'>" + response[i].SocialMediaName + "</option>");
                })
            }
        });
    }
    var FamilyRowID = 0;

    $(document).on("click", ".EditFriendList", function () {
        var rowid = $(this).attr("rowid");
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        $.ajax({
            type: "GET",
            url: "/web/GetContactFamily",
            data: { ContactID: ContactID, rowid: rowid },
            async: false,
            success: function (response) {
                $("#NameoftheFamilyMember").val(response[0].FamilyMemberName);
                $("#NameoftheFamilyMember").attr("contactid", response[0].Related_Applicant_ID)
                $("#FamilyMemberStatusId").find("option[value='" + response[0].Relationship+ "']").attr("selected", "selected");             
            }
        })
        $("#AddFamilyMembers").modal("open");
    });

    $(document).on("click", ".EditCustomList", function () {
        var friendid = $(this).attr("rowid");
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        $.ajax({
            type: "GET",
            url: "/web/GetCustomList",
            data: { ContactID: ContactID, FriendID: friendid },
            async: false,
            success: function (response) {
                $("#CustomListMember").val(response[0].name);
                $("#CustomListMember").attr("contactid", response[0].FriendID)
                $("#CustomListName").find("option[value='" + response[0].CustomListName + "']").attr("selected", "selected");
            }
        })
        $("#AddCustomList").modal("open");
    });

    $(document).on("click", ".SaveContactFamilyMembers", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");

        var FamilyMemberId = $("#NameoftheFamilyMember").attr("contactid");
        var FamilyMemberStatusId = $("#FamilyMemberStatusId").val();

        if (ContactID == null || ContactID == "" || ContactID == undefined) {

            return false;
        }
        if (FamilyMemberId == null || FamilyMemberId == "" || FamilyMemberId == undefined) {

            alert("Please Select Family Member")
            return false;
        }
        if (FamilyMemberStatusId == null || FamilyMemberStatusId == "" || FamilyMemberStatusId == undefined) {

            alert("Please Select Relation ");
            return false;

        }
        else {


            $.ajax({
                type: "GET",
                url: "/web/SaveUpdateFamilyMembers",
                data: { rowid: FamilyRowID, Applicant_ID: ContactID, Related_Applicant_ID: FamilyMemberId, Relationship:FamilyMemberStatusId },
                async: false,
                success: function (response) {
                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";

                }
            })
        }
    });

    $(document).on("click", ".SaveCustomList", function () {
        var ContactID = GetParameterValues("ContactID");
        var WebsiteID = GetParameterValues("WebsiteID");
        var PrevPage = GetParameterValues("PrevPage");
        var CustomListMember = $("#CustomListMember").attr("contactid");
        var CustomListName = $('#CustomListName option:selected').val();

       
        var CustomListImagepath = "";

        if (ContactID == null || ContactID == "" || ContactID == undefined) {

            return false;
        }
        if (CustomListMember == null || CustomListMember == "" || CustomListMember == undefined) {

            alert("Please Member")
            return false;
        }
        if (CustomListName == null || CustomListName == "" || CustomListName == undefined) {

            alert("Pleas Custom List Name ");
            return false;

        }
        else {


            $.ajax({
                type: "GET",
                url: "/web/SaveCustomListMembers",
                data: { FeedContactID: ContactID, CustomListName: CustomListName, CustomListImagepath: CustomListImagepath, FriendID: CustomListMember },
                async: false,
                success: function (response) {
                    window.location.href = "/web/Edit_User_Profile?ContactID=" + ContactID + "&WebsiteID=" + WebsiteID + "&PrevPage=" + PrevPage + "&PopType=editpersonal";

                }
            })
        }
    });

    
    //------------------------------------------------
})