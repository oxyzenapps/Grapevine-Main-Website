app.directive('appChannelExecutive', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/ChannelExecutive/channel-executive-component.html'
    };
}]);

app.controller("channelExecutivesCtrl", ['$window', '$rootScope', '$scope', '$http', '$compile', 'DataService', function ($window, $rootScope, $scope, $http, $compile, DataService) {
    $scope.title = "Executive"
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.title, headerBgColorClass: 'blue' });
    $scope.receivedData = DataService.getData();
     
   // DataService.resetData();
   // let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;

    $scope.loader = {
        channelList:false
    }
    $scope.assignExe = function () {
        DataService.setData($scope.receivedData)
    }
    $scope.getChannelExecutiveList = function () {
        debugger
        $scope.loader.channelExecutiveList = true;
        const data = {
            SCMSChannelID: parseInt($scope.receivedData.scmschannelid),
            ChannelPathID: parseInt($scope.receivedData.channelpathid),
            ExecutiveFeedChannelID: '',
            EntityFeedChannelID: parseInt($scope.receivedData.entityfeedchannelid)
        }
         
        $http.post("/channel/getChannelExecutive", data).then((res) => {
            $scope.loader.channelExecutiveList = false;
            $scope.channelExecutiveList = res.data.dataset1

        }, (err) => {
            $scope.loader.channelExecutiveList = false
            warningtoast("Unexpected Issue 0582")
        });


    }
    $scope.editChannel = function (data) {
         
        DataService.setData(data)
    }
    $scope.deleteChannelExecutive = function (item) {

        confirmtoast("Do you want to delete  this record", { dailogType:'delete'}).then(res => {

            if (res) {
                $scope.deleteChannelExecutiveAction(item)

            }

        })


    }
    $scope.deleteChannelExecutiveAction = function (item) {
         
        const data = {
            SCMSChannelID: item.scmschannelid,
            ChannelPathID: item.channelpathid,
            DesignationID: item.designationid,
            SalesTeamID: item.salesteamid,
            RoleID: item.roleid,
            ExecutiveFeedChannelID: item.executivefeedchannelid,
            EntityFeedChannelID: item.entityfeedchannelid
        }

        
        $http.post("/channel/deleteChannelExecutive", data).then((res) => {
            donetoast("Record removed successful")
            $scope.getChannelExecutiveList()
          
        }, (err) => {
             
            warningtoast("Unexpected Issue 46546 " + err)
        });


    }
    

 
  

    $scope.ngOnIt= function (){
        $scope.getChannelExecutiveList()
    }



    $scope.ngOnIt()
}])