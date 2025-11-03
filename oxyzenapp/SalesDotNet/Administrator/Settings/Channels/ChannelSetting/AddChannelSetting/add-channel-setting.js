app.directive('appaddChannelPartner', [function () {
    return {
        templateurl: '/salesdotnet/administrator/settings/channels/ChannelSetting/addChannelSetting/add-channel-setting-component.html'
    };
}]);
var cpEntityFeedChannelPagination;
app.controller("addChannelSettingCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'LoginUserDetails', 'DataService', function ($window, $rootScope, $scope, $http, $timeout, LoginUserDetails, DataService) {
    
  
    $scope.receivedData = DataService.getData();
    
    //DataService.resetData();
    $scope.edit = $scope.receivedData != null ? false : false
    $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Edit Channel Setting":"Add Channel Setting", headerBgColorClass: $scope.edit ? 'orange':'blue' });
    let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;

    $scope.dependencyFields = true
    $scope.workSpaceDependencyField = true
    $scope.loader = {
        channelPartner: false,
        channelPartnerOffice: false,
        saving:false
     
    }

    let channelSettingFormFields= {
        SCMSChannelID: $scope.receivedData.scmschannelid,
        CreditStructure: $scope.receivedData.channelpathid,
        SalesCreditStructureName: $scope.receivedData.channelpathid,
        ApplicableFrom:'',
        EntityFeedChannelID: $scope.receivedData.entityfeedchannelid
    }
    

    $scope.addChannelSettingFormInit = function () {
        
        $scope.channelSettingForm = angular.copy(channelSettingFormFields);
    }
   
    $scope.saveChannelPartner = function () {
        
        if ($scope.channelSettingFormGroup.$valid) {

            let stsMsg =  "Channel setting  is saving..."
            let stsSuccessMsg =  "Channel setting saved successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          //  $scope.channelPartnerForm["CPEntityFeedChannelID"] = 
            const data = $scope.channelSettingForm
            $http.post("/channel/insertChannelSetting", data).then((res) => {
               
                  donetoast(stsSuccessMsg)
                  $scope.GoBackActivity()
                 
                //donetoast("Geo Level " + ($scope.edit ? 'update' : 'save') + " Succesfully")

            }, (err) => {
                $scope.loader.saving = false
                warningtoast("Unexpected Issue 95558")
            });
        } else {

            angular.forEach($scope.channelSettingFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
    
    cpSelectWrapAction = (search) => {
        debugger
        let obj = { PageID: $(".CPEntityFeedChannelID_Select").attr('pagecount'), SearchString: '' }
        if (search) {
            obj.PageID = 1
            obj.search = true
            obj.SearchString = $('#SelectInBoxSearchInp').val().trim()
           /* if (!(obj.SearchString.length > 0)) {
                return 
            }*/
            SelectInWrap($(".CPEntityFeedChannelID_Select"), { action: 'refresh' });
        }
         
         $scope.getChannelPartner(obj)
    }

    $scope.getChannelPartner = function (obj = { PageID: '1', SearchString: '' }) {
        debugger
       
        $scope.loader.channelPartner = true;
        const sendData = {
            LoginFeedChannelID: LoginUserDetails.LoginFeedChannelID,
            PageTypeID:'3',
            PageCategoryID:'99',
            FeedChannelID:'0',
            PageID: obj.PageID,
            PageSize:'20',
            MyPagesOnly:'0',
            EmployeeOnly:'0',
            SearchString: obj.SearchString,
            LocalityIDs :'',
            PropertySubTypeIDs :'',
            OperatingRegionIDs:''

        }
        $http.post("/workplace/crm_get_feed_search_pages", sendData).then((res) => {
            
            $scope.loader.channelPartner = false;
          
            
          
            if (sendData.PageID > 1) {
                $scope.channelPartnersList = $scope.channelPartnersList.concat(res.data._ListingAgencyDev)
                $timeout(() => {
                    SelectInWrap($(".CPEntityFeedChannelID_Select"), { action: 'pagination', pagination: true });
                    SelectInWrap($(".CPEntityFeedChannelID_Select"));
                  }, 100)
               
               // SelectInWrap($(".CPEntityFeedChannelID_Select"), { action: 'refresh' });
            } else {
                $scope.channelPartnersList = res.data._ListingAgencyDev
                if (obj.search) {
                    SelectInWrap($(".CPEntityFeedChannelID_Select"));
                }

            }
           
                
           
           
            
           console.log($scope.channelPartnersList)
           /* $timeout(function () {
                selectInBoxSet($("#TargetStakeHolderTypeID"))
                $scope.loader.targetStakeHolderType = false;
            }, 100)*/
          }, (err) => {
            $scope.loader.channelPartner = false
            warningtoast("Unexpected Issue 5526980")
        });

    }
    $scope.channelPartnerChange = function () {
        $scope.getChannelPartnerOffice()
    }

    $scope.getChannelPartnerOffice = function () {
        $scope.loader.channelPartnerOffice = true;
        const sendData = {
            FeedChannelID: $scope.channelPartnerForm.CPEntityFeedChannelID

        }
        $http.post("/workplace/crm_feed_Get_FeedChannel_Addresses", sendData).then((res) => {
            debugger
            $scope.loader.channelPartnerOffice = false;
            $scope.channelPartnersOfficeList = JSON.parse(res.data.ActionResult.result[0]).table
            console.log($scope.channelPartnersOfficeList)
            /* $timeout(function () {
                 selectInBoxSet($("#TargetStakeHolderTypeID"))
                 $scope.loader.targetStakeHolderType = false;
             }, 100)*/
        }, (err) => {
            $scope.loader.channelPartnerOffice = false
            warningtoast("Unexpected Issue 5526980")
        });

    }
  
    $scope.dropdownList = function(){
      
        $scope.getChannelPartner();
       
    }

    $scope.ngOnIt = function () {
        
       $scope.addChannelSettingFormInit()
        if ($scope.edit) {
           // $scope.getChannelDetails()

        } else {
           // $scope.dropdownList()
        }
        $scope.dropdownList()
     }
    $scope.ngOnIt()
}])