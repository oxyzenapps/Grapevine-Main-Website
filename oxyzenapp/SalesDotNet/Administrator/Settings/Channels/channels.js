app.directive('appChannels', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/channels-component.html'
    };
}]);

app.controller("channelsCtrl", ['$window', '$rootScope', '$scope', '$http', '$compile', 'DataService', function ($window, $rootScope, $scope, $http, $compile, DataService) {
    $scope.title = "Channel"
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.title, headerBgColorClass: 'blue' });

    let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;

    $scope.loader = {
        channelList:false
    }
    $scope.getChannelList = function () {
        $scope.loader.channelList = true;
        const data = {
             SCMSChannelID: "0",
            EntityFeedChannelID: entityFeedChannelID
        }
         
        $http.post("/channel/getChannel", data).then((res) => {
            $scope.loader.channelList = false;
            $scope.channelList = res.data.dataset1
        }, (err) => {
            $scope.loader.channelList = false
            warningtoast("Unexpected Issue 14745")
        });


    }
    $scope.editChannel = function (data) {
         
        DataService.setData(data)
    }
    $scope.deleteChannel = function (item) {

        confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {

            if (res) {
                $scope.deleteChannelAction(item)

            }

        })


    }
    $scope.deleteChannelAction = function (item) {
         
        const data = {
            SCMSChannelID: item.scmschannelid,
            EntityFeedChannelID: item.entityfeedchannelid
        }

        $http.post("/channel/delChannel", data).then((res) => {
            donetoast("Record delete successful")
            $scope.getChannelList()
          
        }, (err) => {
            $scope.loader.channelList = false
            warningtoast("Unexpected Issue 46546")
        });


    }
    // Geo Level
    $scope.addGeoLevel = function (data) {
        
        DataService.setData(data)
    }
    $scope.editGeoLevel = function (data) {
         
        DataService.setData({ edit: true, ...data })
    }


    $scope.getGeoLevelElement = function (item) {
         
        let dNone = $scope.dsk ? "d-none":""
        let itemObj = "{geolevelname:'" + item.geolevelname +"',reportingtogeolevelid:"+item.reportingtogeolevelid+",geolevelid:"+ item.geolevelid + ",scmschannelid:" + item.scmschannelid + ",entityfeedchannelid:" + item.entityfeedchannelid +",scmschannelname:'"+item.scmschannelname+"'}"
        let element = '<div class="nested-container"><div class="d-flex">' +
            '<div class="">' +
            '<div class="grey" style="width: 1.5px;height: calc(100% - 0px);margin-left: 25px;position: relative;"></div>' +
            '</div>' +
            '<div class="fg1 ItemsBlock">' +
            '<div class="d-flex alignv relative">' +
            '<a class="absolute-im topleft0px wh100  waves-effect" ng-click="getGeoLevel(' + itemObj + ',$event)"></a>' +
            '<div class="grey" style="width: 10px;height: 1.5px;"></div>' +
            '<a  href="#addGeoLevels"class="material-icons  f20px box30px blue lighten-5 mw30px waves-effect circle blue-text point-flex" ng-click="addGeoLevel(' + itemObj + ')" title="Add geo level">add</a>' +
            '<a href="#geoLevelRoles" ng-click="addGeoLevel(' + itemObj + ')" class="material-icons   ml5px lighten-5   f20px box30px mw30px waves-effect circle orange-text point-flex" title="Add geo level role">add_moderator</a>' +
            '<div class="ml10px">' + item.geolevelname + '</div>' +
            '<div class="ml5px hovershow-im ' + dNone+'">' +
            '<div class="d-flex alignv">' +
            '<a href="#addGeoLevels" ng-click="editGeoLevel(' + itemObj + ')" class="btn-flat f15px material-icons   box20px mw20px waves-effect circle blue-text point-flex padding5px-im" title="Edit Geo Level">edit</a>' +
            '<button class="btn-flat f15px material-icons   box20px mw20px waves-effect circle red-text point-flex padding5px-im" ng-click="deleteGeoLevel(' + itemObj + ',$event)" title="Delete Geo Level">delete</button>' +
             '</div>'+
             '</div>'+
            '</div> </div>' +
            '</div></div>'
        return element

    }
    $scope.getchannelPathElement = function (item) {
         
        let dNone = $scope.dsk ? "d-none" : ""
        let itemObj = "{channelpathid:" + item.channelpathid + ",channelpathname:'" + item.channelpathname + "',reportingtochannelpathid:" + item.reportingtochannelpathid + ",scmschannelid:" + item.scmschannelid + ",entityfeedchannelid:" + item.entityfeedchannelid + ",scmschannelname:'" + item.scmschannelname + "',islastlevel:'" + item.islastlevel + "'}"
        let addChannelPathButton = item.islastlevel ? '<div class="material-icons  f20px box30px grey lighten-2 mw30px waves-effect circle grey-text point-flex">start</div>' : '<a href="#addChannelPath" class="material-icons  f20px box30px blue lighten-5 mw30px waves-effect circle blue-text point-flex" ng-click="addGeoLevel(' + itemObj + ')" title="Add Channel Path">add</a>'
        let eventer = item.islastlevel ? '':'<a class="absolute-im topleft0px wh100  waves-effect" ng-click="getChannelPathBelow(' + itemObj + ',$event)"></a>' 
        let element = '<div class="nested-container"><div class="d-flex">' +
            '<div class="">' +
            '<div class="grey" style="width: 1.5px;height: calc(100% - 0px);margin-left: 25px;position: relative;"></div>' +
            '</div>' +
            '<div class="fg1  ItemsBlock">' +
            '<div class="d-flex alignv relative">' +
             eventer+
            '<div class="grey" style="width: 10px;height: 1.5px;"></div>' +
             addChannelPathButton+
            '<a class="ml5px lighten-5  paddinglr5px  brds10px  f13px    waves-effect   green-text point-flex   border1pxinherit" title="Add geo level under  f12px">' +
        '<i class="material-icons f20px mr5px" > add</i>' +
        '<div>CP</div>' +
            '</a >' +
            '<a href="#channelPartner" ng-click="addGeoLevel(' + itemObj +')"  class="material-icons   ml5px lighten-5   f20px box30px mw30px waves-effect circle orange-text point-flex" title="Add Channel Executive">group_add</a>'+
            '<div class="ml10px">' + item.channelpathname + '</div>' +
            '<div class="ml5px hovershow-im ' + dNone + '">' +
            '<div class="d-flex alignv">' +
            '<a href="#addChannelPath" ng-click="editGeoLevel(' + itemObj + ')" class="btn-flat f15px material-icons   box20px mw20px waves-effect circle blue-text point-flex padding5px-im" title="Edit">edit</a>' +
            '<button class="btn-flat f15px material-icons   box20px mw20px waves-effect circle red-text point-flex padding5px-im" ng-click="deleteChannelPath(' + itemObj + ', $event)" title="Delete">delete</button>' +
            '</div>' +
            '</div>' +
            '</div> </div>' +
            '</div></div>'
        return element

    }
    $scope.noData = function () {

        return '<div class="grey lighten-3">'+
                '<div class="red-text center-align ng-scope">No Data</div>'+
                '</div>'
    }
    $scope.getGeoLevel = function (item, event) {
        //$scope.loader.geoLevel = true;

        var target = event ? angular.element(event.currentTarget) : null;

        if (target && target.hasClass('active')) {
            target.removeClass('active');
            $(target).closest(".ItemsBlock").find(".nested-container").remove()
        } else {
            if (target) { target.addClass('active'); }
            const data = {
                GeoLevelID: item.geolevelid ? item.geolevelid : 0,
                SCMSChannelID: item.scmschannelid,
                EntityFeedChannelID: item.entityfeedchannelid
            }
            $http.post("/channel/getGeoLevelBelow", data).then((res) => {
                //$scope.loader.geoLevel = false;
                let data = res.data.dataset1

                if (event) {
                    //item["children"].push(data[0]);
                    //  let ht = "<div ng-repeat='groupItem in geolevelListing'><div ng-repeat='groupItem1 in groupItem.children'>dddd</div> </div>"
                    //  var compiledHtml = $compile(ht)($scope);

                    //  angular.element(event.target).parent().after(compiledHtml);
                    var parentElem = angular.element(event.target).parent()[0]; // get raw DOM element

                    while (parentElem.nextSibling) {
                        parentElem.parentNode.removeChild(parentElem.nextSibling);
                    }
                    if (data.length > 0) {


                        angular.forEach(data, function (value, key) {
                            let compiledHtml = $compile($scope.getGeoLevelElement(value))($scope);
                            angular.element(parentElem).after(compiledHtml);
                            parentElem = angular.element(parentElem).next()[0]; // move to next DOM element
                        });
                    } else {
                        let compiledHtml = $compile($scope.noData())($scope);
                        angular.element(parentElem).after(compiledHtml);
                        parentElem = angular.element(parentElem).next()[0];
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

    }

    $scope.getChannelPathBelow = function (item, event = null) {
        //$scope.loader.geoLevel = true;

        var target =  event ?  angular.element(event.currentTarget) : null;

        if (target && target.hasClass('active')) {
            target.removeClass('active');
            $(target).closest(".ItemsBlock").find(".nested-container").remove()
        } else {
            if (target) { target.addClass('active'); }
     
        const data = {
            ChannelPathID: item.channelpathid ? item.channelpathid : 0,
            SCMSChannelID: item.scmschannelid,
            EntityFeedChannelID: item.entityfeedchannelid
        }
        $http.post("/channel/getChannelPathBelow", data).then((res) => {
            //$scope.loader.geoLevel = false;
            let data = res.data[0].dataset1
             
            if (event) {
                //item["children"].push(data[0]);
                //  let ht = "<div ng-repeat='groupItem in geolevelListing'><div ng-repeat='groupItem1 in groupItem.children'>dddd</div> </div>"
                //  var compiledHtml = $compile(ht)($scope);

                //  angular.element(event.target).parent().after(compiledHtml);
                var parentElem = angular.element(event.target).parent()[0]; // get raw DOM element

                while (parentElem.nextSibling) {
                    parentElem.parentNode.removeChild(parentElem.nextSibling);
                }
                if (data.length > 0) {
                   angular.forEach(data, function (value, key) {
                        var compiledHtml = $compile($scope.getchannelPathElement(value))($scope);
                        angular.element(parentElem).after(compiledHtml);
                        parentElem = angular.element(parentElem).next()[0]; // move to next DOM element
                    });
                } else {
                    let compiledHtml = $compile($scope.noData())($scope);
                    angular.element(parentElem).after(compiledHtml);
                    parentElem = angular.element(parentElem).next()[0];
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

    }
    $scope.deleteChannelPath = function (item,$event) {

        confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {

            if (res) {
                $scope.deleteChannelPathAction(item,$event)

            }

        })


    }
    $scope.deleteChannelPathAction = function (item,$event) {

        const data = {
            ChannelPathID: item.channelpathid,
            SCMSChannelID: item.scmschannelid,
            EntityFeedChannelID: item.entityfeedchannelid
        }

        $http.post("/channel/deleteChannelPath", data).then((res) => {
            donetoast("Record delete successful")
           // $scope.getChannelList()
            let target = $event.target;
            while (target && !target.classList.contains('ItemsBlock')) {
                target = target.parentElement;
            }
            if (target) {
                target.remove();
            }

        }, (err) => {
            $scope.loader.channelList = false
            warningtoast("Unexpected Issue 85525")
        });


    }
    $scope.deleteGeoLevel = function (item, $event) {

        confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {

            if (res) {
                $scope.deleteGeoLevelAction(item, $event)

            }

        })


    }
    $scope.deleteGeoLevelAction = function (item, $event) {

        const data = {
            GeoLevelID: item.geolevelid,
            SCMSChannelID: item.scmschannelid,
            EntityFeedChannelID: item.entityfeedchannelid
        }

        $http.post("/channel/deleteGeoLevel", data).then((res) => {
            donetoast("Record delete successful")
            let target = $event.target;
             while (target && !target.classList.contains('ItemsBlock')) {
                target = target.parentElement;
            }
           if (target) {
                target.remove();
            }
            //$scope.getChannelList()

        }, (err) => {
            $scope.loader.channelList = false
            warningtoast("Unexpected Issue 46546")
        });


    }

    $scope.loadLevel = function (node) {
        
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
        $scope.getChannelList()
    }



    $scope.ngOnIt()
}])