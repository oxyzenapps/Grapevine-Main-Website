app.directive('appAddUAB', [function () {
    return {
        templateUrl: '/Bots/MyBots/AddMyBots/add-my-bots-component.html'
    };
}]);

app.controller("addMyBotCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', 'CommonService', 'BotService', function ($window, $rootScope, $scope, $http, $timeout, $location, LoginUserDetails, DataService, CompanyService, Preference, CommonService ,BotService) {
    $scope.edit = false
    $scope.receivedData = DataService.getData();
    if ($scope.receivedData && $scope.receivedData.botId) {
        $scope.details = $scope.receivedData
        $scope.edit = $scope.details.edit ?  true : false
        DataService.resetData();
    } else {
       // $location.path("/")
    }
   $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Update BOT":"Add  BOT", headerBgColorClass: $scope.edit ? 'orange':'blue' });
   $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
    $scope.loader = {
        botTypeList: false,
        pageList: false,
        pageTypeList: false,
        pageCategoryList: false,
   }

    let addFormFields = {
        BOTID: $scope.edit ?  $scope.details.botId:0,//$scope.receivedData.botid,
        BOTbyFeedChannelID: $scope.edit ? $scope.details.botbyfeedchannelid: 0,
        BOTTypeID: $scope.edit ? $scope.details.bottypeid : null,
        SystemBOT: 0,
        BOTbyEntityFeedChannelID: $scope.edit ? $scope.details.botbyentityfeedchannelid : null,
        BOTDescription: $scope.edit ? $scope.details.description : null,
        }
    

    $scope.addFormInit = function () {
        $scope.addForm = angular.copy(addFormFields);
    }
   
    $scope.save = function () {


        if ($scope.FormGroup.$valid) {

            let stsMsg =  "BOT  is saving..."
            let stsSuccessMsg =  "BOT  is saved successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          
            const data = $scope.addForm
             
            BotService.addBot(data)
                .then(function (res) {
                    donetoast(stsSuccessMsg)
                   // $scope.setDataInService()
                    $scope.GoBackActivity()
                    $rootScope.$broadcast("myBotRefreshList");
                }, (err) => {
                    warningtoast("Unexpected Issue")
                });

        } else {

            angular.forEach($scope.FormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
  

    $scope.getbotTypeList = function () {
     
        $scope.loader.botTypeList = true
         
        const data = {
 
        }
        BotService.getBotType(data)
            .then(function (res) {
                $scope.loader.botTypeList = false
                $scope.botTypeList =  res.data.dataset1

            })
            .catch(function (err) {
                $scope.loader.botTypeList = false
                console.error("Error fetching template:", err);
            });
    }
    
    $scope.getAllBusinessList = function (obj = {}) {
        $scope.loader.allBusinessList = true
        let selectID = $('#allBusinessList')
        const data = {
            EntityFeedChannelID: 0,
            PageNo: selectID.attr('pagecount') ? selectID.attr('pagecount') : 1,
            PageSize: '10',
            SearchString: $("#SelectInBoxSearchInp").length > 0 ? $("#SelectInBoxSearchInp").val() : ''
        }
        if (data.SearchString.trim(" ").length > 0) {
            SelectInWrap(selectID, { action: 'refresh' });
            $scope.allBusinessList = []
        }
        //  SelectInWrap(selectID, { action: 'refresh' });
        CommonService.getAllBusiness(data)
            .then(function (res) {
                $scope.loader.allBusinessList = false
                 
                let resData = res.data._List_EntityList
                if (data.PageNo > 1 || data.SearchString.trim(" ").length > 0) {
                    $scope.allBusinessList = $scope.allBusinessList.concat(resData)
                    SelectInWrap(selectID, { action: 'pagination', pagination: true });

                } else {
                    $scope.allBusinessList = resData
                }

                SelectInWrap(selectID, { listUpdate: true });



            })
            .catch(function (err) {
                $scope.loader.allBusinessList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.dropdownList = function () {
        $scope.getbotTypeList()
        $scope.getAllBusinessList()
      
    }
  $scope.ngOnIt = function () {
         
        $scope.addFormInit()
      $scope.dropdownList()
     }
    $scope.ngOnIt()
}])