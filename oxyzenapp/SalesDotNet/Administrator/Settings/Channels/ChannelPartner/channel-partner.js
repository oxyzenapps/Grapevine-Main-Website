app.directive('appChannelChannelPartner', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/ChannelPartner/channel-partner-component.html'
    };
}]);

app.controller("channelPartnerCtrl", ['$window', '$rootScope', '$scope', '$http', '$compile', 'DataService', function ($window, $rootScope, $scope, $http, $compile, DataService) {
    $scope.title = "Channel Partner"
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
    $scope.getChannelPartnerList = function () {
        $scope.loader.channelList = true;
        const data = {
            SCMSChannelID: $scope.receivedData.scmschannelid,
            ChannelPathID: $scope.receivedData.channelpathid,
            CPEntityFeedChannelID: '',
            CPEntityAddressID: '',
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid
        }
         
        $http.post("/channel/getChannelPartner", data).then((res) => {
            $scope.loader.channelList = false;
            $scope.channelPartnerList = res.data[0].dataset1

        }, (err) => {
            $scope.loader.channelList = false
            warningtoast("Unexpected Issue 14745")
        });


    }
    $scope.editChannel = function (data) {
         
        DataService.setData(data)
    }
    $scope.deleteChannelPartner = function (item) {

        confirmtoast("Do you want to remove  this record").then(res => {

            if (res) {
                $scope.deleteChannelParnterAction(item)

            }

        })


    }
    $scope.deleteChannelParnterAction = function (item) {
         
        const data = {
            SCMSChannelID: item.scmschannelid,
            ChannelPathID: item.channelpathid,
            CPEntityFeedChannelID: item.cpentityfeedchannelid,
            CPEntityAddressID: item.cpentityaddressid,
            EntityFeedChannelID: item.entityfeedchannelid
        }

        $http.post("/channel/delChannelPartner", data).then((res) => {
            donetoast("Record removed successful")
            $scope.getChannelPartnerList()
          
        }, (err) => {
             
            warningtoast("Unexpected Issue 46546 " + err)
        });


    }
    // Geo Level
    $scope.addGeoLevel = function (data) {
        
        DataService.setData(data)
    }


    $scope.getGeoLevelElement = function (item) {
        let itemObj = "{geolevelid:"+ item.geolevelid + ",scmschannelid:" + item.scmschannelid + ",entityfeedchannelid:" + item.entityfeedchannelid +",scmschannelname:'"+item.scmschannelname+"'}"
            let element = '<div class="nested-container"><div class="d-flex">' +
            '<div class="">' +
            '<div class="grey" style="width: 1.5px;height: calc(100% - 0px);margin-left: 25px;position: relative;"></div>' +
            '</div>' +
            '<div class="fg1">' +
            '<div class="d-flex alignv relative">' +
            '<a class="absolute-im topleft0px wh100  waves-effect" ng-click="getGeoLevel('+itemObj+',$event)"></a>' +
            '<div class="grey" style="width: 10px;height: 1.5px;"></div>' +
                '<a  href="#addGeoLevels"class="material-icons  f20px box30px blue lighten-5 mw30px waves-effect circle blue-text point-flex" ng-click="addGeoLevel('+itemObj+')" title="Add geo level under  a">add</a>' +
            '<a class="material-icons   ml5px lighten-5   f20px box30px mw30px waves-effect circle orange-text point-flex" title="Add geo level under  a">add_moderator</a>' +
            '<div class="ml10px">' + item.geolevelname + '</div>' +
            '</div> </div>' +
            '</div></div>'
        return element

    }
    $scope.getchannelPathElement = function (item) {
        let itemObj = "{channelpathid:" + item.channelpathid + ",scmschannelid:" + item.scmschannelid + ",entityfeedchannelid:" + item.entityfeedchannelid + ",scmschannelname:'" + item.scmschannelname + "'}"
        let element = '<div class="nested-container"><div class="d-flex">' +
            '<div class="">' +
            '<div class="grey" style="width: 1.5px;height: calc(100% - 0px);margin-left: 25px;position: relative;"></div>' +
            '</div>' +
            '<div class="fg1">' +
            '<div class="d-flex alignv relative">' +
            '<a class="absolute-im topleft0px wh100  waves-effect" ng-click="getChannelPathBelow(' + itemObj + ',$event)"></a>' +
            '<div class="grey" style="width: 10px;height: 1.5px;"></div>' +
            '<a  href="#addGeoLevels"class="material-icons  f20px box30px blue lighten-5 mw30px waves-effect circle blue-text point-flex" ng-click="addGeoLevel(' + itemObj + ')" title="Add geo level under  a">add</a>' +
            '<a class="ml5px lighten-5  paddinglr5px  brds10px  f13px    waves-effect   green-text point-flex   border1pxinherit" title="Add geo level under  f12px">' +
        '<i class="material-icons f20px mr5px" > add</i>' +
        '<div>CP</div>' +
            '</a >' +
            '<a class="material-icons   ml5px lighten-5   f20px box30px mw30px waves-effect circle orange-text point-flex" title="Add geo level under  a">group_add</a>'+
            '<div class="ml10px">' + item.channelpathname + '</div>' +
            '</div> </div>' +
            '</div></div>'
        return element

    }
    $scope.getGeoLevel = function (item, event) {
        //$scope.loader.geoLevel = true;
         
        const data = {
            GeoLevelID: item.geolevelid ? item.geolevelid : 0,
            SCMSChannelID: item.scmschannelid,
            EntityFeedChannelID: item.entityfeedchannelid
        }
        $http.post("/channel/getGeoLevelBelow", data).then((res) => {
//$scope.loader.geoLevel = false;
            let data = res.data[0].dataset1
           
            if (event) {
                //item["children"].push(data[0]);
              //  let ht = "<div ng-repeat='groupItem in geolevelListing'><div ng-repeat='groupItem1 in groupItem.children'>dddd</div> </div>"
              //  var compiledHtml = $compile(ht)($scope);

              //  angular.element(event.target).parent().after(compiledHtml);
                if (data.length > 0)
                {
                    angular.forEach(data, function (value, key) {
                        
                        var compiledHtml = $compile($scope.getGeoLevelElement(value))($scope);
                       
                        angular.element(event.target).parent().after(compiledHtml);
                       
                      
                       
                    })
                   
                }
               
                   
                 
            } else {
                $scope.geolevelListing = data
                $scope.geolevelListing[0]["children"] = []

            }
           //item["geoLevelsList"] = $scope.geolevelListing
        }, (err) => {
        //    $scope.loader.geoLevel = false
            warningtoast("Unexpected Issue 14745")
        });


    }

    $scope.getChannelPathBelow = function (item, event) {
        //$scope.loader.geoLevel = true;

        const data = {
            ChannelPathID: item.channelpathid ? item.channelpathid : 0,
            SCMSChannelID: item.scmschannelid,
            EntityFeedChannelID: item.entityfeedchannelid
        }
        $http.post("/channel/getChannelPathBelow", data).then((res) => {
            //$scope.loader.geoLevel = false;
            let data = res.data[0].dataset1
            debugger
            if (event) {
                //item["children"].push(data[0]);
                //  let ht = "<div ng-repeat='groupItem in geolevelListing'><div ng-repeat='groupItem1 in groupItem.children'>dddd</div> </div>"
                //  var compiledHtml = $compile(ht)($scope);

                //  angular.element(event.target).parent().after(compiledHtml);
                if (data.length > 0) {
                    angular.forEach(data, function (value, key) {

                        var compiledHtml = $compile($scope.getchannelPathElement(value))($scope);

                        angular.element(event.target).parent().after(compiledHtml);



                    })

                }



            } else {

                $scope.channelPathListing = data
                $scope.channelPathListing[0]["children"] = []

            }
            //item["geoLevelsList"] = $scope.geolevelListing
        }, (err) => {
            //    $scope.loader.geoLevel = false
            warningtoast("Unexpected Issue 14745")
        });


    }


    $scope.loadLevel = function (node) {
        debugger
        if (!node.loaded) {
            // Simulating an API call to fetch children
            setTimeout(() => {
                node.children = [
                    { name: "Child of " + node.name, children: [], loaded: false },
                    { name: "Another Child of " + node.name, children: [], loaded: false }
                ];
                node.loaded = true;
                $scope.$apply(); // Apply scope changes
            }, 500);
        } else {
            node.children = []; // Collapse children on second click
            node.loaded = false;
        }
    };

  

    $scope.toggleDrp = function (item,key) {
        
        if (item[key] == true) {
            item[key] = false;
        } else {
            item[key] = true;
        }

        
    }

    $scope.ngOnIt= function (){
        $scope.getChannelPartnerList()
    }



    $scope.ngOnIt()
}])