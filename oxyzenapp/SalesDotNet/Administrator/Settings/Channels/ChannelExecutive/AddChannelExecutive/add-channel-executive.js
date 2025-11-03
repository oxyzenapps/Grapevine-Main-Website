app.directive('appaddChannelExecutive', [function () {
    return {
        templateurl: '/salesdotnet/administrator/settings/channels/ChannelExecutive/addChannelExecutive/add-channel-executive-component.html'
    };
}]);

app.controller("addChannelExecutiveCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', function ($window, $rootScope, $scope, $http, $timeout, LoginUserDetails, DataService, CompanyService, Preference) {
    
  
    $scope.receivedData = DataService.getData();
    $scope.selectedCompanyFeedChannelID = Preference.GetAndSet().LastUsedEntityFeedChannelID
    //DataService.resetData();
    $scope.edit = $scope.receivedData != null ? false : false
    $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Edit Channel":"Add Executive", headerBgColorClass: $scope.edit ? 'orange':'blue' });
    let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;
    const loginUserCompanyDetails = CompanyService.GetCompanyDetails({ FeedChannelID: Preference.GetAndSet().LastUsedEntityFeedChannelID })[0]
    $scope.dependencyFields = true
    $scope.workSpaceDependencyField = true
    $scope.loader = {
        salesTeamList: false,
        channelPartnerOffice: false,
        saving:false
     
    }

    let channelExecutiveFormFields= {
        SCMSChannelID: $scope.receivedData.scmschannelid,
        ChannelPathID: $scope.receivedData.channelpathid,
        DesignationID:'',
        RoleID:'',
        SalesTeamID:'',
        ReportingToExecutiveFeedChannelID:'',
        ExecutiveFeedChannelID:'',
        EntityFeedChannelID: $scope.receivedData.entityfeedchannelid,
        AssignmentDate:''
    }
   $scope.addChannelExecutiveFormInit = function () {
        
       $scope.channelExecutiveForm = angular.copy(channelExecutiveFormFields);
    }
   
    $scope.saveChannelPartner = function () {
        
        if ($scope.channelExecutiveFormGroup.$valid) {

            let stsMsg =  "Channel Executive  is saving..."
            let stsSuccessMsg =  "Channel Executive saved successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          //  $scope.channelPartnerForm["CPEntityFeedChannelID"] = 
            const data = $scope.channelExecutiveForm
            $http.post("/channel/insertChannelExecutive", data).then((res) => {
             donetoast(stsSuccessMsg)
             $scope.GoBackActivity()
                 
                //donetoast("Geo Level " + ($scope.edit ? 'update' : 'save') + " Succesfully")

            }, (err) => {
                $scope.loader.saving = false
                warningtoast("Unexpected Issue 95558")
            });
        } else {

            angular.forEach($scope.channelExecutiveFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
    
     

    $scope.getSalesTeam = function () {

        $scope.loader.salesTeamList = true;
        const sendData = {
           
            WorkteamID: 0,
            CompanyFeedChannelID: parseInt($scope.selectedCompanyFeedChannelID),
            ExecutiveFeedChannelID: 0, //parseInt(LoginUserDetails.LoginFeedChannelID),
            WorkteamConfigID:0,
            YearMonth:new Date(),
            CompanyPayrollTeamID:0,
             

        }
         
        $http.post("/attendance/getExecutiveWorkteam", sendData).then((res) => {
            
            $scope.loader.salesTeamList = false;
            $scope.salesTeamList = res.data.dataset1
             
           /* $timeout(function () {
                selectInBoxSet($("#TargetStakeHolderTypeID"))
                $scope.loader.targetStakeHolderType = false;
            }, 100)*/
          }, (err) => {
            $scope.loader.salesTeamList = false
            warningtoast("Unexpected Issue 5526980")
        });

    }
    $scope.channelPartnerChange = function () {
        $scope.getChannelPartnerOffice()
    }

    $scope.getCompanyExecutive = function () {
        $scope.loader.channelPartnerOffice = true;
        const sendData = {
            CompanyFeedChannelID: $scope.selectedCompanyFeedChannelID

        }
        $http.post("/workplace/getCompanyEmployees", sendData).then((res) => {
            debugger
            $scope.loader.channelPartnerOffice = false;
            $scope.channelPartnersOfficeList = JSON.parse(res.data.ActionResult.result[0]).table
            console.log($scope.channelPartnersOfficeList)
            /* $timeout(function () {
                 selectInBoxSet($("#TargetStakeHolderTypeID"))
                 $scope.loader.targetStakeHolderType = false;
             }, 100)*/
        }, (err) => {
            $scope.loader.channelPartnerOffice = false
            warningtoast("Unexpected Issue 5526980")
        });

    }
    $scope.getCompanyDesignation = function () {
        $scope.loader.companyDesignation = true;
        const sendData = {
            CompanyID: loginUserCompanyDetails.company_id,
            CompanyFeedChannelID: "0"

        }
        $http.post("/web/CompanyDesignation", sendData).then((res) => {

            $scope.loader.companyDesignation = false;

            $scope.companyDesignationList = res.data

            /* $timeout(function () {
                 selectInBoxSet($("#TargetStakeHolderTypeID"))
                 //$scope.loader.targetStakeHolderType = false;
             }, 100)*/
        }, (err) => {
            $scope.loader.companyDesignation = false
            warningtoast("Unexpected Issue 234234343")
        });

    }
    $scope.getCompanyRole = function () {
        $scope.loader.companyRole = true;
        const sendData = {
            CompanyID: loginUserCompanyDetails.company_id,
        }
        $http.post("/web/getCompanyRoles", sendData).then((res) => {

            $scope.loader.companyRole = false;

            $scope.companyRoleList = JSON.parse(res.data.ActionResult.result[0]).table
            console.log($scope.companyRoleList)
            /* $timeout(function () {
                 selectInBoxSet($("#TargetStakeHolderTypeID"))
                 //$scope.loader.targetStakeHolderType = false;
             }, 100)*/
        }, (err) => {
            $scope.loader.companyRole = false
            warningtoast("Unexpected Issue 5344457")
        });

    }

  
    $scope.dropdownList = function(){
      
        $scope.getSalesTeam();
        $scope.getCompanyDesignation();
        $scope.getCompanyRole()
        $scope.getCompanyExecutive()
    }

    $scope.ngOnIt = function () {
       
        $scope.addChannelExecutiveFormInit()
        if ($scope.edit) {
           // $scope.getChannelDetails()

        } else {
           // $scope.dropdownList()
        }
        $scope.dropdownList()
     }
    $scope.ngOnIt()
}])