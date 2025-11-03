app.directive('appaddchannel', [function () {
    return {
        templateurl: '/salesdotnet/administrator/settings/channels/addchannel/add-channel-component.html'
    };
}]);

app.controller("addChannelCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'LoginUserDetails', 'DataService', function ($window, $rootScope, $scope, $http, $timeout, LoginUserDetails, DataService) {
    
  
    $scope.receivedData = DataService.getData();
    DataService.resetData();
    $scope.edit = $scope.receivedData != null ? true : false
    $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Edit Channel":"Add Channel", headerBgColorClass: $scope.edit ? 'orange':'blue' });
    let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;

    $scope.dependencyFields = true
    $scope.workSpaceDependencyField = true
    $scope.loader = {
     targetStakeHolderType: false,
     application: false,
     applicationSalesChannel: false,
   
     space:false,
     workspace:false,
     saving:false,
     channelDetails:false
    }

    let channelFormFields= {
        SCMSChannelID: '',
        SCMSChannelName:"",
        TargetStakeHolderTypeID: "",
        ApplicationID: "",
        ApplicationSalesChannelID: "",
        WorkSpaceID: "",
        SpaceID: "",
        EntityFeedChannelID: entityFeedChannelID
    }
    

    $scope.addGeoLevelFormInit = function () {
        
        $scope.channelForm = angular.copy(channelFormFields);
    }
   
    $scope.saveGeoLevel = function () {
        
        if ($scope.channelFormGroup.$valid) {
            let stsMsg =  "Channel is saving..."
            let stsSuccessMsg =  "Channel saved successfully"
            if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel is updating..."
                stsSuccessMsg = "Channel update successfully"
            }
            statustoast(stsMsg)
            $scope.loader.saving = true;
            const data = $scope.channelForm
            $http.post("/channel/addUpdateChannel", data).then((res) => {
                $scope.loader.saving = false;
                // 
                //let msg = res.data[0][0].column1
                let channelSts = res.data[0].dataset2[0].returnvalue
                if (channelSts == -1) {
                    warningtoast("This channel name already exists. Please enter a different name.")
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

            angular.forEach($scope.channelFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
    $scope.getChannelDetails = function () {
        $scope.loader.channelDetails = true;
        const data = {
            SCMSChannelID: $scope.receivedData.scmschannelid,
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid,
        }
        $http.post("/channel/getChannel", data).then((res) => {
            $scope.loader.channelDetails = false;
            $scope.channelDetails = res.data.dataset1[0]
            $scope.setFormValue()
        }, (err) => {
            $scope.loader.channelDetails = false
            warningtoast("Unexpected Issue 14745")
        });


    }

    $scope.setFormValue = function () {
        $scope.channelForm.SCMSChannelID = parseInt($scope.channelDetails.scmschannelid)
        $scope.channelForm.SCMSChannelName = $scope.channelDetails.scmschannelname
        $scope.channelForm.TargetStakeHolderTypeID =$scope.channelDetails.stakeholdertypeid
        $scope.channelForm.ApplicationID = $scope.channelDetails.applicationid
        $scope.channelForm.ApplicationSalesChannelID = $scope.channelDetails.applicationsaleschannelid
        $scope.channelForm.WorkSpaceID = $scope.channelDetails.workspaceid
        $scope.channelForm.SpaceID = $scope.channelDetails.spaceid
        $scope.channelForm.EntityFeedChannelID = $scope.channelDetails.entityfeedchannelid
        $scope.dropdownList();
    }

    $scope.getTargetStakeHolderType = function () {
        $scope.loader.targetStakeHolderType = true;
        const sendData = {}
        $http.post("/channel/getStakeHolderType", sendData).then((res) => {
           // $scope.loader.targetStakeHolderType = false;
            $scope.targetStakeHolderTypeList = res.data[0].dataset1
          
            $timeout(function () {
                selectInBoxSet($("#TargetStakeHolderTypeID"))
                $scope.loader.targetStakeHolderType = false;
            }, 100)
          }, (err) => {
            $scope.loader.targetStakeHolderType = false
            warningtoast("Unexpected Issue 2522125")
        });

    }
    $scope.getApplication = function () {
        $scope.loader.application = true;
        const sendData = {
            ActionType: 'get',
            //EntityFeedChannelID: ''
        }
        $http.post("/workplace/crm_insert_feed_application", sendData).then((res) => {
            //$scope.loader.application = false;
            $scope.applicationList = JSON.parse(res.data.ActionResult.result[0])
            $timeout(function () {
                selectInBoxSet($("#ApplicationID"))
                $scope.loader.application = false;
                if ($scope.edit) {
                    $scope.getApplicationSalesChannel()
                    $scope.getWorkSpace()
                }
            }, 100)
        }, (err) => {
            $scope.loader.application = false
            warningtoast("Unexpected Issue 2522125")
        });

    }
    $scope.applcationChange = function () {
            $scope.dependencyFields = false
            $timeout(function () {
                $scope.dependencyFields = true
                $scope.channelForm.ApplicationSalesChannelID = "";
                $scope.channelForm.WorkSpaceID = "";
                $scope.channelForm.SpaceID = "";
            }, 100)
       $scope.getApplicationSalesChannel()
        $scope.getWorkSpace()
    }

    $scope.getApplicationSalesChannel = function () {
        $scope.loader.applicationSalesChannel = true;
        const sendData = {
            ActionType: 'Get application Sales Channel',
            ApplicationID: $scope.channelForm.ApplicationID
        }
        $http.post("/workplace/crm_insert_feed_application", sendData).then((res) => {
           // $scope.loader.applicationSalesChannel = false;
            $scope.applicationSalesChannelList = JSON.parse(res.data.ActionResult.result[0])
            $timeout(function () {
                selectInBoxSet($("#ApplicationSalesChannelID"))
                $scope.loader.applicationSalesChannel = false;
            }, 100)
        }, (err) => {
            $scope.loader.applicationSalesChannel = false
            warningtoast("Unexpected Issue 25255")
        });

    }

    $scope.getWorkSpace = function () {
        $scope.loader.workspace = true;
        const sendData = {
            ActionType: "get workspace",
            FeedChannelID: 0,
            ApplicationID: $scope.channelForm.ApplicationID
        }
        $http.post("/web/crm_insert_feed_workspace", sendData).then((res) => {
           // $scope.loader.workspace = false;
            
            $scope.workSpaceList = res.data.workspace
            $timeout(function () {
                selectInBoxSet($("#WorkSpaceID"))
                $scope.loader.workspace = false;
                if ($scope.edit) {
                    $scope.getSpace();
                }
            }, 100)
        }, (err) => {
            $scope.loader.workspace = false
            warningtoast("Unexpected Issue 14745")
        });

    }
    $scope.workspaceChange = function () {
        
            $scope.workSpaceDependencyField = false;
        $timeout(function () {
            $scope.workSpaceDependencyField = true
            $scope.channelForm.SpaceID = "";
            $scope.getSpace()
        }, 100)

    }
    $scope.getSpace = function () {
    
        $scope.loader.space = true;
        const sendData = {
            ActionType: "get space",
            FeedChannelID: 0,
            ApplicationID: $scope.channelForm.ApplicationID,
            WorkspaceID: $scope.channelForm.WorkSpaceID,
        }
        $http.post("/web/crm_insert_feed_workspace", sendData).then((res) => {
           // $scope.loader.space = false;
            
            $scope.spaceList = res.data.space
            $timeout(function () {
                selectInBoxSet($("#SpaceID"))
                $scope.loader.space = false;
            }, 100)
           
        }, (err) => {
            $scope.loader.space = false
            warningtoast("Unexpected Issue 14745")
        });

    }

    $scope.dropdownList = function(){
        $scope.getTargetStakeHolderType();
        $scope.getApplication();
    }

    $scope.ngOnIt = function () {
        
        $scope.addGeoLevelFormInit()
        if ($scope.edit) {
            $scope.getChannelDetails()

        } else {
            $scope.dropdownList()
        }
      
      
       
    }
    $scope.ngOnIt()
}])