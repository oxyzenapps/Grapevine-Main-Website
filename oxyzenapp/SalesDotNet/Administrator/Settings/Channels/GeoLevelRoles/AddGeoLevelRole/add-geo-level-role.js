app.directive('appaddGeoLevelRole', [function () {
    return {
        templateurl: '/salesdotnet/administrator/settings/channels/GeoLevelRoles/AddGeoLevelRole/add-geo-level-role-component.html'
    };
}]);

app.controller("addGeoLevelRoleCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', function ($window, $rootScope, $scope, $http, $timeout, LoginUserDetails, DataService, CompanyService, Preference) {
    
  
    $scope.receivedData = DataService.getData();
    
    //DataService.resetData();
    $scope.edit = $scope.receivedData != null ? false : false
    $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Edit Channel":"Add Geo Level Role", headerBgColorClass: $scope.edit ? 'orange':'blue' });
//let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;
    const loginUserCompanyDetails = CompanyService.GetCompanyDetails({ FeedChannelID: Preference.GetAndSet().LastUsedEntityFeedChannelID })[0]
    
    $scope.dependencyFields = true
    $scope.workSpaceDependencyField = true
    $scope.loader = {
        companyDesignation: false,
        
     
    }

    let geoLevelFormFields= {
        SCMSChannelID: $scope.receivedData.scmschannelid,
        GeoLevelID: $scope.receivedData.geolevelid,
        DesignationID:'',
        RoleID:'',
        MultipleResources:0,
        EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
    }
    

    $scope.addGeoLevelRoleFormInit = function () {
        $scope.geoLevelRoleForm = angular.copy(geoLevelFormFields);
    }
   
    $scope.saveGeoLevelRole = function () {
        
        if ($scope.addGeoLevelFormGroup.$valid) {

            let stsMsg =  "Geo level role  is saving..."
            let stsSuccessMsg =  "Geo level role is successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          
            const data = $scope.geoLevelRoleForm
            $http.post("/channel/insertChannelRole", data).then((res) => {

                try {

                    let sts = res.data[0].dataset1[0].column2
                    if (sts < 0) {
                        warningtoast("Record already Exist")
                    } else {
                        donetoast(stsSuccessMsg)
                    }

                    $scope.GoBackActivity()
                } catch {
                    warningtoast("Response status not found from backend")
                }
             }, (err) => {
                
                warningtoast("Unexpected Issue")
            });
        } else {

            angular.forEach($scope.addGeoLevelFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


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
      
        $scope.getCompanyDesignation();
        $scope.getCompanyRole()
       
    }

    $scope.ngOnIt = function () {
         
        $scope.addGeoLevelRoleFormInit()
        $scope.dropdownList()
     }
    $scope.ngOnIt()
}])