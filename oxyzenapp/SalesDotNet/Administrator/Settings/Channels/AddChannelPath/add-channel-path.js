app.directive('appAddChannelPath', [function () {
    return {
        templateUrl: '/salesdotnet/administrator/settings/channels/AddChannel/add-channel-path-component.html'
    };
}]);

app.controller("addChannelPathCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'LoginUserDetails', 'DataService', function ($window, $rootScope, $scope, $http, $timeout, LoginUserDetails, DataService) {
    
  
    $scope.receivedData = DataService.getData();
    DataService.resetData();
    
    $scope.edit = $scope.receivedData.edit ? true : false
    $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Edit Channel Path":"Add Channel Path", headerBgColorClass: $scope.edit ? 'orange':'blue' });
    //let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;

    $scope.dependencyFields = true
    $scope.workSpaceDependencyField = true
    $scope.loader = {}
     
    let channelPathFormFields= {
        SCMSChannelID: parseInt($scope.receivedData.scmschannelid),
        ChannelPathID: $scope.edit ? $scope.receivedData.channelpathid : '',
        ChannelPathName: $scope.edit ? $scope.receivedData.channelpathname :'',//channelpathname : '',
        SCMSChannelName: $scope.receivedData.scmschannelname,
        ReportingToChannelPathID: $scope.edit ? $scope.receivedData.reportingtochannelpathid : $scope.receivedData.channelpathid,  //reportingtochannelpathid,
        EntityFeedChannelID: $scope.receivedData.entityfeedchannelid,
        IsLastLevel: $scope.edit ? $scope.receivedData.islastlevel =="true" ?  1:0 : 0
    }
    

    $scope.addChannelPathFormInit = function () {
        
        $scope.channelPathForm = angular.copy(channelPathFormFields);
    }
   
    $scope.saveChannelPath = function () {
        
        if ($scope.channelPathFormGroup.$valid) {
            let stsMsg =  "Channel Path is saving..."
            let stsSuccessMsg =  "Channel Path saved successfully"
            if ($scope.channelPathForm.SCMSChannelID > 0) {
                stsMsg = "Channel Path is updating..."
                stsSuccessMsg = "Channel Path update successfully"
            }
            statustoast(stsMsg)
          
            const data = $scope.channelPathForm
            $http.post("/channel/addChannelPath", data).then((res) => {
               
                // 
                //let msg = res.data[0][0].column1
                let channelSts = res.data[0].dataset2[0].returnvalue
                if (channelSts < 0) {
                    warningtoast("This channel path name already exists. Please enter a different name.")
                } else {
                      
                    donetoast(stsSuccessMsg)
                    this.GoBackActivity()
                }
                //donetoast("Geo Level " + ($scope.edit ? 'update' : 'save') + " Succesfully")

            }, (err) => {
                $scope.loader.saving = false
                warningtoast("Unexpected Issue 95558")
            });
        } else {

            angular.forEach($scope.channelPathFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
     

    $scope.setFormValue = function () {
      /*  $scope.channelPathForm.SCMSChannelID = parseInt($scope.receivedData.scmschannelid)
        $scope.channelPathForm.SCMSChannelName = 
        $scope.channelPathForm.EntityFeedChannelID = $scope.receivedData.entityfeedchannelid4
      */
         
    }

   

    $scope.ngOnIt = function () {
        
        $scope.addChannelPathFormInit()
        $scope.setFormValue()
        if ($scope.edit) {
           

        } else {
           
        }
        $timeout(() => { M.updateTextFields(); }, 100)
      
       
    }
    $scope.ngOnIt()
}])