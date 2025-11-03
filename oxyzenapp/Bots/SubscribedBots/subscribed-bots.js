app.directive('appSubscribedBots', [function () {
    return {
        restrict: 'E',
        templateUrl: '/Bots/SubscribedBots/subscribed-bots-component.html'
    };
}]);

app.controller("subscribedBotsCtrl", ['$rootScope', '$scope', 'DataService', 'BotService', function ($rootScope, $scope,DataService, BotService) {

    $scope.loader = {
        list: false
    }
    $scope.setDataInService = function (botItem) {
        
       // botItem["botId"] = botItem.botid
        DataService.setData(botItem);
    }
    $scope.getMainListing = function () {
        $scope.loader.list= true;
        const data = {
            BOTID: 0,
            SubscribedByFeedChannelID: 0,
           }
        BotService.getSubscribedBOT(data)
            .then(function (res) {
                $scope.loader.list = false;
                $scope.list = res.data.dataset1

            })
            .catch(function (err) {
                $scope.loader.list = false
                console.error("Error fetching template:", err);
            });
        


    }
    $scope.$on("subscribeBotRefreshList", function () {
        $scope.getMainListing();
    });
    $scope.edit = function (item) {
        $scope.setDataInService({ ...item, edit: true })
       
    }
    $scope.delete = function (item) {
        confirmtoast("Do you want to Unsubscribe this BOT", { icon: '', truebtn: { class:'red',text: 'Unsubscribe' } }).then(res => {
             if (res) {
                 $scope.deleteAction(item)
                 }
             })
    }
    $scope.deleteAction = function (item) {
        statustoast("Unsubscribing...")
        const data = {
            BOTID: item.botid,
            SubscribedByFeedChannelID:0,// item.botd,
            BOTTemplateID: 0, //item.botd,
            PageFeedChannelID: 0, // item.botd,
           
            }
        BotService.deleteSubscribedBOT(data)
            .then(function (res) {
                donetoast("BOT Unsubscribed  successful")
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

