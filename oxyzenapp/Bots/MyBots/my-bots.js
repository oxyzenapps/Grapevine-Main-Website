app.directive('appMyBots', [function () {
    return {
        restrict: 'E',
        templateUrl: '/Bots/MyBots/my-bots-component.html'
    };
}]);

app.controller("myBotsCtrl", ['$rootScope', '$scope', 'DataService', 'BotService', function ($rootScope, $scope,DataService, BotService) {

    $scope.loader = {
        list: false
    }
    $scope.setDataInService = function (botItem) {
        botItem["bot_id"] = botItem.botId
        DataService.setData(botItem);
    }
    $scope.getMainListing = function () {
        $scope.loader.list= true;
        const data = {
            BOTID: 0,
           }
        BotService.getBot(data)
            .then(function (res) {
                $scope.loader.list = false;
                $scope.list = res.data.dataset1

            })
            .catch(function (err) {
                $scope.loader.list = false
                console.error("Error fetching template:", err);
            });
        


    }
    $scope.$on("myBotRefreshList", function () {
        $scope.getMainListing();
    });
    $scope.edit = function (item) {
        debugger
        DataService.setData({...item,edit:true });
    }
    $scope.delete = function (item) {
       confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {
             if (res) {
                 $scope.deleteAction(item)
                 }
             })
    }
    $scope.deleteAction = function (item) {
        statustoast("Deleting...")
        const data = {
            BOTID: item.botId,
           
            }
        BotService.deleteBot(data)
            .then(function (res) {
                donetoast("Record delete successful")
                $scope.getMainListing()

            })
            .catch(function (err) {
                $scope.loader.list = false
                warningtoast("Unexpected Issue 93e")
                console.error("Error fetching template:", err);
            });
       


    }
    
    $scope.ngOnIt = function () {
        $scope.getMainListing()
    }



    $scope.ngOnIt()
}])

