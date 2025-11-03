app.directive('appAddTemplateSub', [function () {
    return {
        templateUrl: '/Bots/BotTemplate/BotTemplateSubscription/AddBotTemplateSubscription/add-bot-template-subscription-component.html'
    };
}]);

app.controller("addTemplateSubsCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', 'BotService','CommonService', function ($window, $rootScope, $scope, $http, $timeout, $location, LoginUserDetails, DataService, CompanyService, Preference, BotService, CommonService) {
    $scope.edit = false
    $scope.receivedData = DataService.getData();
    if ($scope.receivedData && $scope.receivedData.bot_id) {
        $scope.details = $scope.receivedData
         
        $scope.edit = $scope.details.edit ?  true : false
        DataService.resetData();
    } else {
        $location.path("/")
    }
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.edit ? "Update Template Subscription":"Add Template Subscription", headerBgColorClass: $scope.edit ? 'orange':'blue' });
   $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
    $scope.loader = {
        botTemplateList: false,
        applicationEventTypeList: false,
    }
    

    let addFormFields = {
        BOTID: $scope.details.bot_id,//$scope.receivedData.botid,
        SubscribedByFeedChannelID:  LoginUserDetails.feedchannelid,
        BOTTemplateID: null,
        PageFeedChannelID: null,
        MessageTemplateID:null,
       
        }
    

    $scope.addFormInit = function () {
        $scope.addForm = angular.copy(addFormFields);
    }
   
    $scope.save = function () {


        if ($scope.FormGroup.$valid) {

            let stsMsg =  "Template Subscritpion  is saving..."
            let stsSuccessMsg =  "Template Subscritpion  is saved successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          
            const data = $scope.addForm
             
            BotService.AddTemplateSubscription(data)
                .then(function (res) {
                    donetoast(stsSuccessMsg)
                    $scope.setDataInService()
                    $scope.GoBackActivity()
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
  

    $scope.getBotTemplate = function () {
     
        $scope.loader.botTemplateList = true
         
        const data = {
            BOTTemplateID: 0,
            BOTID: $scope.details.bot_id,

        }
        BotService.getBotTemplate(data)
            .then(function (res) {
                $scope.loader.botTemplateList = false
                $scope.botTemplateList = res.data.dataset1

            })
            .catch(function (err) {
                $scope.loader.botTemplateList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.getPageList = function (obj = {}) {
        $scope.loader.pageList = true
        let selectID = $('#page')
        const data = {
            ParticipantTypeID: 15,
            PageNo: selectID.attr('pagecount') ? selectID.attr('pagecount') : 1,
            PageSize: '10',
            SearchString: $("#SelectInBoxSearchInp").length > 0 ? $("#SelectInBoxSearchInp").val() : ''
        }
        if (data.SearchString.trim(" ").length > 0) {
            SelectInWrap(selectID, { action: 'refresh' });
            $scope.pageList = []
        }
        //  SelectInWrap(selectID, { action: 'refresh' });
        CommonService.searchGrapvine(data)
            .then(function (res) {
                $scope.loader.pageList = false
                let resData = JSON.parse(res.data.ActionResult.result[0]).table
                if (data.PageNo > 1 || data.SearchString.trim(" ").length > 0) {
                    $scope.pageList = $scope.pageList.concat(resData)
                    SelectInWrap(selectID, { action: 'pagination', pagination: true });

                } else {
                    $scope.pageList = resData
                }

                SelectInWrap(selectID, { listUpdate: true });



            })
            .catch(function (err) {
                $scope.loader.pageList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.dropdownList = function () {
       
        $scope.getBotTemplate()
        $scope.getPageList()
    }
  $scope.ngOnIt = function () {
         
        $scope.addFormInit()
      $scope.dropdownList()
     }
    $scope.ngOnIt()
}])