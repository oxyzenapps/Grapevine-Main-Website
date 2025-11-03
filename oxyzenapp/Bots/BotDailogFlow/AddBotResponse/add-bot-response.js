app.directive('appAddBotResponse', [function () {
    return {
        restrict: 'E',
        scope: {
            details: '=',          
            close: '&'          
        },
        templateUrl:'/Bots/BotDailogFlow/AddBotResponse/add-bot-response-component.html'
    };
}]);

app.controller("addBotResponseCtrl", [
    '$window',
    '$rootScope',
    '$scope',
    '$http',
    '$timeout',
    '$location',
    'LoginUserDetails',
    'DataService',
    'CompanyService',
    'Preference',
    'BotService',
    function ($window, $rootScope, $scope, $http, $timeout, $location, LoginUserDetails, DataService, CompanyService, Preference, BotService) {
     
    $scope.edit = false
 
    
    if (!$scope.details && !$scope.details.bot_id) {
            return
    }
    
    
    $scope.loader = {
        templateList: false,
        conditionList: false,
     }

        let addFormFields = {
            BOTID: $scope.details.bot_id,//$scope.receivedData.botid,
            DialogID: 0,
            BOTTemplateID: null,
            ApplyCondition:0,
            Condition: '',
            ConditionValue: '',
            NextBOTID: null,
            NextBOTTemplateID: null
    }
    

    $scope.addFormInit = function () {
        $scope.addForm = angular.copy(addFormFields);
    }
   
    $scope.save = function () {

        if ($scope.botResponseForm.$valid) {
             
           let stsMsg =  "Response is saving..."
         let stsSuccessMsg =  "Response  is successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
         const data = $scope.addForm
         BotService.insertDailogResponse(data)
             .then(function (res) {  
                   donetoast(stsSuccessMsg)
                   $scope.closePanel({reload:true})
               }, (err) => {
                 warningtoast("Unexpected Issue")
            });
            
            } else {

            angular.forEach($scope.botResponseForm.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
        $scope.closePanel = function (e = {}) {
            $("#AddBotsFlowResponse").modal("close")
            $scope.close({ data: e })
    }

        $scope.getTemplateList = function () {
            $scope.loader.templateList = true
        const data = {
            BOTID: $scope.details.bot_id,
            BOTTemplateID:0
        }
        BotService.getBotTemplate(data)
            .then(function (res) {
                $scope.loader.templateList = false
                $scope.botTemplateList = res.data.dataset1
                
            })
            .catch(function (err) {
                $scope.loader.templateList = false
                console.error("Error fetching template:", err);
            });
        }
        $scope.getnextTemplateList = function (botID) {
            
            $scope.loader.nextTemplateList = true
            const data = {
                BOTID: botID,
                BOTTemplateID: 0
            }
            BotService.getBotTemplate(data)
                .then(function (res) {
                    $scope.loader.nextTemplateList = false
                    $scope.nextBotTemplateList = res.data.dataset1

                })
                .catch(function (err) {
                    $scope.loader.nextTemplateList = false
                    console.error("Error fetching template:", err);
                });
        }
        $scope.getConditionList = function () {
            $scope.loader.conditionList = true
            const data = {
                BOTID: $scope.details.bot_id,
              
            }
            BotService.getBotCondition(data)
                .then(function (res) {
                    $scope.loader.conditionList = false
                    $scope.botConditionList = res.data.dataset1

                })
                .catch(function (err) {
                    $scope.loader.conditionList = false
                    console.error("Error fetching template:", err);
                });
        }
        $scope.getBotList = function () {
            $scope.loader.botList = true
            const data = {
                BOTID: 0 //$scope.details.bot_id,

            }
            BotService.getBot(data)
                .then(function (res) {
                    $scope.loader.botList = false
                    $scope.botList = res.data.dataset1

                })
                .catch(function (err) {
                    $scope.loader.botList = false
                    console.error("Error fetching template:", err);
                })
        }
        $scope.dropdownList = function () {
            $scope.getTemplateList()
            $scope.getConditionList()
            $scope.getBotList()
        }
    $scope.setAvatarIcon = function (item) {
        $scope.avatarForm["BOTAvatarIcon"] = item.avatarimageurl
        $scope.avatarForm["BOTAvatarIconCDN"] = item.avatarimageurlCdn
    }
  $scope.ngOnIt = function () {
      $scope.addFormInit()
      $scope.dropdownList()
     }
    $scope.ngOnIt()
}])