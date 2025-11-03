app.directive('appAddBotAvatar', [function () {
    return {
        templateurl: '/Bots/BotAvatar/AddBotAvatar/add-bot-avatar-component.html'
    };
}]);

app.controller("addBotAvatarCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', function ($window, $rootScope, $scope, $http, $timeout, $location, LoginUserDetails, DataService, CompanyService, Preference) {
    
    $scope.edit = false
    $scope.avatarIconList = []
    $scope.receivedData = DataService.getData();
    if ($scope.receivedData && $scope.receivedData.bot_id) {
        $scope.details = $scope.receivedData
         
        $scope.edit = $scope.details.edit ?  true : false
        DataService.resetData();
    } else {
        $location.path("/")
    }
   // $scope.edit = $scope.receivedData != null ? false : false
    
    $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Update Avatar":"Add Avatar", headerBgColorClass: $scope.edit ? 'orange':'blue' });
//let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;
    const loginUserCompanyDetails = CompanyService.GetCompanyDetails({ FeedChannelID: Preference.GetAndSet().LastUsedEntityFeedChannelID })[0]
   
    $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
    $scope.loader = {
        companyDesignation: false,
        
     
    }

    let addFormFields = {
        BOTID: $scope.details.bot_id,//$scope.receivedData.botid,
        BOTAvatarID: $scope.edit ? $scope.details.avatarDetails.avatarid : null,
        BOTAvatarIcon: $scope.edit ? $scope.details.avatarDetails.avatarimageurl ? $scope.details.avatarDetails.avatarimageurl :'':'',
        BOTAvatarIconCDN: $scope.edit ? $scope.details.avatarDetails.avatarimageurlCdn ? $scope.details.avatarDetails.avatarimageurlCdn : '/workplace_resfile/images/icons/addimage.png' : '/workplace_resfile/images/icons/addimage.png' ,
       // AvatarFeedChannelID:null,
        //Popular: 0,
        BOTAvatarName: $scope.edit ? $scope.details.avatarDetails.avatarname:'',
        //AvatarDateTime:''
         
    }
    

    $scope.addFormInit = function () {
        $scope.avatarForm = angular.copy(addFormFields);
    }
   
    $scope.save = function () {


        if ($scope.avatarFormGroup.$valid) {

            let stsMsg =  "BOT Avatar is saving..."
            let stsSuccessMsg =  "BOT Avatar  is successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          
            const data = $scope.avatarForm
            $timeout(() => {
            if ($("#avatarIConUploader").val().length > 0) {
                let avatarIconUrl = ServerFolderpath(serveruploadfile($("#avatarIConUploader"), "BOT/Avatar", "self")[0].img);
                data["BOTAvatarIcon"] = avatarIconUrl
            }
           
            $http.post("/bot/addAvatar", data).then((res) => {
               try {

                   /* let sts = res.data[0].dataset1[0].column2
                    if (sts < 0) {
                        warningtoast("Record already Exist")
                    } else {*/
                        donetoast(stsSuccessMsg)
                   // }
                   $scope.close()
              
                } catch {
                   warningtoast("Unexpected Issue")
                }
             }, (err) => {
                
                warningtoast("Unexpected Issue")
            });
            }, 1000)
            } else {

            angular.forEach($scope.avatarFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
    $scope.close = function () {
        if ($scope.edit) {
             delete $scope.details.avatarDetails
             delete $scope.details.edit
        }

        $scope.setDataInService()
        $scope.GoBackActivity()
    }

    $scope.getAvatarIcon = function () {
        const data = {
            BOTID: $scope.details.bot_id,
        }
        $http.post("/bot/getAvatarIcon", data).then((res) => {
             
            $scope.avatarIconList = res.data.dataset1
            
        }, (err) => {
           
            warningtoast("Unexpected Issue")
        });
    }
    $scope.setAvatarIcon = function (item) {
        $scope.avatarForm["BOTAvatarIcon"] = item.avatarimageurl
        $scope.avatarForm["BOTAvatarIconCDN"] = item.avatarimageurlCdn
    }
  $scope.ngOnIt = function () {
         
        $scope.addFormInit()
      $scope.getAvatarIcon()
     }
    $scope.ngOnIt()
}])