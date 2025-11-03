

app.config(['$routeProvider', function ($routeProvider) {
    $routeProvider.when("/addNewBots", {
        templateUrl: "/Bots/addNewBots.html",
        controller: "addNewBotsCtrl"
    }).when("/BotsSettings", {
        templateUrl: "/Bots/BotsSettings.html",
        controller: "BotsSettingsCtrl"
    }).when("/addUAB", {
        templateUrl: "/Bots/AddUAB.html",
        controller: "AddUABCtrl"
    }).when("/addAAB", {
        templateUrl: "/Bots/AddAAB.html",
        controller: "AddAABCtrl"
    }).when("/botsAvatar", {
        templateUrl: "/Bots/botsAvatar.html",
        controller: "botsAvatarCtrl"
    }).when("/addBotsAvatar", {
        templateUrl: "/Bots/addBotsAvatar.html",
        controller: "addBotsAvatarCtrl"
    }).when("/addBotsTemplate", {
        templateUrl: "/Bots/addBotsTemplate.html",
        controller: "addBotsTemplateCtrl"
    }).when("/botsTemplate", {
        templateUrl: "/Bots/botsTemplate.html",
        controller: "botsTemplateCtrl"
    }).when("/botDailogFlow2", {
        templateUrl: "/Bots/botDailogFlow.html",
        controller: "botDailogFlowCtrl"
    }).otherwise({
        redirectTo: "/"
    });
}]);
app.service('grpvBots', ['$rootScope', 'reqaction', '$location', function ($rootScope, reqaction, $location) {
    this.add = function (obj = {}) {
        // required parm {BOTDescription: }
        if (obj.BOTDescription.trim().length > 0) {
            let msg = "creating"
            if (obj.BOTID > 0) {
                msg = "updating"
            }
            statustoast("Your BOTs is "+msg+"...")
            let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Insert', ActionId: 'Bots' })
            req.then((res) => {
                let msg = "Create Successfully"
                if (obj.BOTID > 0) {
                    msg ="Update Successfully"
                }
                $location.path('/');
                $rootScope.GoBackActivity()
                donetoast(msg);
                this.get();
            }, () => { warningtoast("Unexpected Error 525252") })
        }
      
    },
    this.Delete = function (obj = {}) {
        // required parm {BOTDescription: }
        if (obj.BOTID > 0) {
            let  ServiceThis = this
            confirmtoast("Do you want delete   </b>  ?", { icon: '<i class="material-icons red-text">delete</i>', truebtn: { class: 'red', text: 'Delete' }, falsebtn: { text: 'Decline' } }).then(function (value) {
                if (value == true) {
                    statustoast("Deleting...")
                    let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Delete', ActionId: 'Bots' })
                    req.then((res) => {
                        donetoast("Delete Successfully");
                        ServiceThis.get();
                    }, () => { warningtoast("Unexpected Error 2342332") })
                }
            }
            )
        }

    },
    this.get = function (obj = {}) {
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Get', ActionId: 'Bots' })
        if (obj.async == false) {
             return  req
        }
        req.then((res) => {
            if (obj.BOTID > 0) {
                res = res.table[0]
                $rootScope.BotsFormObj = {

                    BOTDescription : res.description,
                    BOTID : res.bot_id,
                    bottypeid : res.bottypeid,
                    
                    }

            } else  {
                $rootScope.getBotsList = res.table
            }
         
        }, () => { warningtoast("Unexpected Error 2323234") })
    }
    this.GetBotType = (obj = {}) => {
        req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', ActionId: 'BotsTemplate', Action: 'Get BOT Types' })
        req.then((res) => {
            $rootScope.BotTypeList = res.table
        }, (err) => { warningtoast("Unexpected Error 581245712"); console.log(err) });
    }
}]);
app.service('BotsTemplateService', ['$rootScope', 'reqaction', '$location', function ($rootScope, reqaction, $location) {
    this.Add = (obj = {}) => {
        debugger
        let toastmsg = (obj.bottemplateid > 0) ? 'Updating...' :'Creating...'
        statustoast(toastmsg)
        obj.interactivetemplate = (obj.interactivetemplate==true) ? 1:0
        obj.staticcontent = (obj.staticcontent==true) ? 1:0
        obj.botstarttemplate = (obj.botstarttemplate==true) ? 1:0
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Insert Bot Template', ActionId: 'BotsTemplate' })
        req.then((res) => {
            $location.path('/botsTemplate');
             
            let toastmsg = (obj.bottemplateid > 0) ? 'Updated Successfully' : 'Created Successfully'
            donetoast(toastmsg)
            
         
        }, (err) => { warningtoast("Unexpected Error 582856" + err) });
      },
   this.Get = (obj = {}) => {
        $rootScope.BotsTemplateList = {}
        $rootScope.BotsTemplateList.Loading = true
            let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Get Bot Template', ActionId: 'BotsTemplate' })
        req.then((res) => {
            if (obj.bottemplateid > 0) {
                $rootScope.BotsTemplateFormObj = res.table[0]
                $rootScope.BotsTemplateFormObj.msgReplybtn = $rootScope.BotsTemplateFormObj.buttonstring.split("~");

            }
            else {
                $rootScope.BotsTemplateList.Data = res.table
                $rootScope.BotsTemplateList.Loading = false
                   }
           

        }, (err) => { warningtoast("Unexpected Error 582856" + err) });
     },
        this.Delete = (obj = {}) => {
        confirmtoast("Do you want to delete <mark class='bold_ex'>"+obj.templatedescription+"</mark> template?", { dailogType:'delete' }).then((value) => {
            if (value) {
                delete obj.interactivetemplate;
                statustoast("<mark class='bold_ex'> " + obj.templatedescription+"</mark> template deleting...")
            let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Delete Bot Template', ActionId: 'BotsTemplate' })
                req.then((res) => {
                    donetoast("<mark class='bold_ex'> " + obj.templatedescription + "</mark> template delete successfully...");
                    delete obj.bottemplateid;
                    this.Get(obj);
            }, (err) => { warningtoast("Unexpected Error 582856" + err) });
            }
        })
        },
        this.GetMsgTemplate = (obj = {}) => {
         // required { BOTID: ,EntityFeedChannelID:}
            let req = reqaction.httpsreq({ ...obj, url: '/OxyzenCRM/crm_Insert_Update_ListCampaignMessages', ActionType: 'Get', stringify: false })
            req.then((res) => {
                $rootScope.GetMsgTemplateList = res.table
            }, (err) => { warningtoast("Unexpected Error 323454" + err) });

        },
        this.GetBotVarType = (obj={})=> {
        req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', ActionId: 'BotsTemplate', Action: 'Get BOT Variable Types' })
        req.then((res) => {
            $rootScope.BotVarTypeList = res.table
        }, (err) => { warningtoast("Unexpected Error 544637"); console.log(err) });
    }
}])
app.service('BotDailogSercvice', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.Add = (obj = {}) => {
        statustoast("Adding New Dailog...")
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Insert BOT Dialog flow', ActionId: 'BotDailog' })
        req.then((res) => {
            donetoast("Added Succesfully");
            $rootScope.BotFlowObj = {}
            if ($("#AddBotsFlowResponse").hasClass("open")) {
                $("#AddBotsFlowResponse").modal("close")
            }
            this.Get(obj)
        }, (err) => { warningtoast("Unexpected Error 285104740" + err) });
    },
        this.Get = (obj = {}) => {
            $rootScope.BotDailogList = {}
            $rootScope.BotDailogList.Loading = true
            let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Get BOT Dialog flow', ActionId: 'BotDailog' })
        req.then((res) => {
            debugger
                $rootScope.BotDailogList.Data = res.table
                
                $rootScope.BotDailogList.Loading = false
            }, (err) => { warningtoast("Unexpected Error 26928525" + err) });
        },
        this.Delete = (obj = {}) => {
            confirmtoast("Do you want to delete ?", { dailogType: 'delete' }).then((val) => {
                if (val) {
                    statustoast("Deleting...")
                    let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Delete BOT Dialog flow', ActionId: 'BotDailog' })
                    req.then((res) => {
                        donetoast("Deleted Successfully");
                        this.Get({ BOTID: obj.BOTID });
                    }, (err) => { warningtoast("Unexpected Error 582856" + err) });
                }
            })
        }
         
        
 
}]);
app.service('UABService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.Add = (obj = {}) => {
        statustoast("Adding...")
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Add UAB', ActionId: 'UAB' })
        req.then((res) => {
            donetoast("Added Succesfully")
        }, (err) => { warningtoast("Unexpected Error 023263202028" + err) });
    },
        this.Get = (obj = {}) => {
            $rootScope.UABList = {}
        $rootScope.UABList.Loading = true
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Get UAB', ActionId: 'UAB' })
            req.then((res) => {
                $rootScope.UABList.Data = res.table;
                $rootScope.UABList.Loading = false
            }, (err) => { warningtoast("Unexpected Error 28552582052780" + err) });
        },
        this.Delete = (obj = {}) => {
            statustoast("Deleting...")
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Delete UAB', ActionId: 'UAB' })
            req.then((res) => {
                donetoast("Deleted Successfully");
            }, (err) => { warningtoast("Unexpected Error 20632168" + err) });
        }

}]);
app.service('AABService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.Add = (obj = {}) => {
        statustoast("Adding...")
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Add AAB', ActionId: 'AAB' })
        req.then((res) => {
            donetoast("Added Succesfully")
        }, (err) => { warningtoast("Unexpected Error 21654654" + err) });
    },
        this.Get = (obj = {}) => {
            $rootScope.AABList = {}
        $rootScope.AABList.Loading = true
        //{ApplicationID ,BOTID }} required
            let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Get AAB', ActionId: 'AAB' })
            req.then((res) => {
                $rootScope.AABList.Data = res.table;
                $rootScope.AABList.Loading = false
            }, (err) => { warningtoast("Unexpected Error 28552582052780" + err) });
        },
        this.Delete = (obj = {}) => {
        confirmtoast("Do you want to delete ?", { dailogType: 'delete' }).then((value) => {
            if (value) {
                 statustoast("Deleting...")
                let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action: 'Delete AAB', ActionId: 'AAB' })
                req.then((res) => {
                    donetoast("Deleted Successfully");
                    this.Get(obj)
                }, (err) => { warningtoast("Unexpected Error 2532456432820" + err) });
            }
              })
           
        }

}]);
app.service('CrmFeedApplicationService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    
        this.Get = (obj = {}) => {
            $rootScope.CrmFeedApplicationList = {}
            $rootScope.CrmFeedApplicationList.Loading = true
            let req = reqaction.httpsreq({ ...obj, url: '/workplace/crm_insert_feed_application', ActionType: 'Get', stringify: false })
            req.then((res) => {
                $rootScope.CrmFeedApplicationList.Data = res;
                
                $rootScope.CrmFeedApplicationList.Loading = false
            }, (err) => { warningtoast("Unexpected Error 9690785" + err) });
    },
    this.GetApplicationEvents = (obj = {}) => {
            $rootScope.GetApplicationEventsList = {}
            $rootScope.GetApplicationEventsList.Loading = true
           //reuired -  { ApplicationID: }
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/crm_insert_feed_application', ActionType: 'get application events', stringify: false })
        req.then((res) => {
            $rootScope.GetApplicationEventsList.Data = res;
            $rootScope.CrmFeedApplicationList.Loading = false;
        }, (err) => { warningtoast("Unexpected Error 528278074" + err) });
    }

    
}])
app.service('CrmGetFeedPageCategoryService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {

    this.Get = (obj = {}) => {
        $rootScope.CrmGetFeedPageCategoryList = {}
        $rootScope.CrmGetFeedPageCategoryList.Loading = true
        //reuired FeedChannelPageTypeID 
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction',ActionId:'CrmGetFeedPageCategory'})
        req.then((res) => {
            $rootScope.CrmGetFeedPageCategoryList.Data = res.table;
            $rootScope.CrmGetFeedPageCategoryList.Data.unshift({ feedchannelpagecategory: 'None', feedchannelpagecategoryid: null })
            $rootScope.CrmGetFeedPageCategoryList.Loading = false
        }, (err) => { warningtoast("Unexpected Error 28085085" + err) });
    }


}])
app.service('FeedChannelPageTypeService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {

    this.Get = (obj = {}) => {
        $rootScope.FeedChannelPageTypeList = {}
        $rootScope.FeedChannelPageTypeList.Loading = true
        //reuired FeedChannelPageTypeID 
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', ActionId: 'FeedChannelPageType' })
        req.then((res) => {
            $rootScope.FeedChannelPageTypeList.Data = res.table;
            $rootScope.FeedChannelPageTypeList.Data.unshift({ feedchannelpagetype: 'None', feedchannelpagetypeid: null })
            $rootScope.FeedChannelPageTypeList.Loading = false
        }, (err) => { warningtoast("Unexpected Error 5286565747" + err) });
    }
 
}])
app.service('BOTConditionsService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {

    this.Get = (obj = {}) => {
        $rootScope.BOTConditionsList = {}
        $rootScope.BOTConditionsList.Loading = true
        //reuired FeedChannelPageTypeID 
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/BotsAction', Action:'Get BOT Conditions',ActionId: 'BOTConditions' })
        req.then((res) => {
            $rootScope.BOTConditionsList.Data = res.table;
            $rootScope.BOTConditionsList.Loading = false
        }, (err) => { warningtoast("Unexpected Error 284268710" + err) });
    }

}])
app.directive("botConditionDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Choose BOT" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.botconditionid}}" ng-repeat="x in BOTConditionsList.Data" >{{x.condition}}</option >' +
                '</select>')
        }
    }

})
app.directive("selectBotDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Choose BOT" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.bot_id}}" ng-repeat="x in getBotsList" >{{x.description}}</option >' +
                '</select>')
        }
    }

})
app.directive("selectBotTemplateDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select  title="Choose BOT Template" id="SelectBotTemplates_' +attr.inpid.replace("#",'') +'" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.bottemplateid}}" ng-repeat="x in BotsTemplateList.Data " >{{x.templatedescription}}</option >' +
                '</select>')
        }
    }

})
app.directive("applicationEventTypeDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Application Event" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.applicationfeedeventtypeid}}" ng-repeat="x in GetApplicationEventsList.Data" >{{x.applicationfeedsourcetypes}}- {{x.actiononsource}}</option >' +
                '</select>')
        }
    }

})
app.directive("feedChannelPageTypeDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Page type" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.feedchannelpagetypeid}}" ng-repeat="x in FeedChannelPageTypeList.Data" >{{x.feedchannelpagetype}}</option >' +
                '</select>')
        }
    }

})
app.directive("crmGetFeedPageCategoryDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Page category" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.feedchannelpagecategoryid}}" ng-repeat="x in CrmGetFeedPageCategoryList.Data" >{{x.feedchannelpagecategory}}</option >' +
                '</select>')
        }
    }

})
app.directive("crmFeedApplicationDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Application List" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.applicationid}}" ng-repeat="x in CrmFeedApplicationList.Data" >{{x.applicationdescription}}</option >' +
                '</select>')
        }
    }

})
app.directive("botVarTypeListDirective", () => {
    let event = "'change'";
     
    return {
    compile: function (element, attr) {
            let inpid = "'" + attr.inpid+"'"
            element.html('<select class= "browser-default d-none" onchange = "$('+inpid + ')[0].value = $(this).val();$('+inpid+')[0].dispatchEvent(new Event('+event+'))" > '+
            '<option value="{{x.botvariabletypeid}}" ng-repeat="x in BotVarTypeList" >{{x.botvariabletypename}}</option >' +
            '</select>')
    }
    }
     
})
app.directive("botTypeListDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.bottypeid}}" ng-repeat="x in BotTypeList" >{{x.bottype}}</option >' +
                '</select>')
        }
    }

})

app.controller("botMainCtrl", ['$rootScope', '$scope', 'grpvBots', 'CompanyService', 'DataService', function ($rootScope, $scope, grpvBots, CompanyService, DataService) {
    grpvBots.get()
    $scope.dataServiceDataSet = function (data) {

        DataService.setData(data)
    }

    $scope.DelBOTs = (obj = {})=>{
        grpvBots.Delete(obj)
    }
    $rootScope.CompanySearch = (obj) => {
        CompanyService.ExeCompanySearch(obj);
      }

}]);
app.controller("addNewBotsCtrl", ['$rootScope', '$scope', '$location', 'grpvBots', 'CompanyService', function ($rootScope, $scope, $location, grpvBots, CompanyService) {
     
    $scope.BotId = $location.hash();

    let ActivityObj = {}
    ActivityObj.title =   ($scope.BotId > 0) ? 'Update BOTs' : 'Create BOTs';
    ActivityObj.headerBgColorClass = ($scope.BotId > 0) ? 'orange' : 'blue';
    grpvBots.GetBotType()
    CompanyService.GetExeCompany();
   
    $rootScope.Activityfn({ ...ActivityObj, ActivityAction: "open", });
    $rootScope.BotsFormObj = {
         BOTDescription: null,
         BOTID:null,
                            }
     $scope.CreateBots = (obj = {}) => {
        grpvBots.add(obj)
    }
    if ($scope.BotId > 0) {
        grpvBots.get({ BOTID: $scope.BotId})
    }

}]);
app.controller("BotsSettingsCtrl", ['$rootScope', '$scope', '$location', 'grpvBots', 'UABService', 'AABService', function ($rootScope, $scope, $location, grpvBots, UABService, AABService) {
    $scope.BotId = $location.hash();
    $scope.BotInfo = {};
    $scope.BotInfo.Loading = true;
    $scope.BotInfo.data = grpvBots.get({ BOTID: $scope.BotId, async: false }).table[0];
    $scope.BotInfo.Loading = false;
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.BotInfo.data.description + " - Settings" });

    UABService.Get({ BOTID: $scope.BotId });
    AABService.Get({ botid: $scope.BotId});

    $scope.DelAAB = (obj = {}) => {
        
        AABService.Delete(obj)
    }
}]);
app.controller("AddUABCtrl", ['$rootScope', '$scope', '$location', 'grpvBots', 'UABService', 'GrapevineSearchService', 'CrmFeedApplicationService', 'CrmGetFeedPageCategoryService', 'FeedChannelPageTypeService', 'CompanyService', function ($rootScope, $scope, $location, grpvBots, UABService, GrapevineSearchService, CrmFeedApplicationService, CrmGetFeedPageCategoryService, FeedChannelPageTypeService, CompanyService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "New UAB" });
    $scope.BotId = $location.hash();
    $scope.BotInfo = {};
    $scope.BotInfo.Loading = true;
    $scope.BotInfo.data = grpvBots.get({ BOTID: $scope.BotId, async: false }).table[0];
    $scope.BotInfo.Loading = false;
    CrmFeedApplicationService.Get({ EntityFeedChannelID: $scope.BotInfo.data.botbyentityfeedchannelid });
    FeedChannelPageTypeService.Get()
    CompanyService.GetExeCompany();
    $scope.pageCategory = (obj = {}) => {
        //FeedChannelPageTypeID required
        CrmGetFeedPageCategoryService.Get(obj)

}
  
    $scope.GrpvSearch = (obj = {}) => {
        if (obj.type == "page") {
            obj.ParticipantTypeID = 15;
        }
         GrapevineSearchService.SearchByString(obj)
    }

      $scope.UABFormObj = { 
    BOTID: $scope.BotId
      }
    $scope.addUAB = (obj = {}) => {
        UABService.Add(obj)
       }
  

    
   

}]);
app.controller("AddAABCtrl", ['$rootScope', '$scope', '$location', 'grpvBots', 'AABService', 'CrmFeedApplicationService', 'CrmGetFeedPageCategoryService', 'FeedChannelPageTypeService', function ($rootScope, $scope, $location, grpvBots, AABService, CrmFeedApplicationService, CrmGetFeedPageCategoryService, FeedChannelPageTypeService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "New AAB" });
    $scope.BotId = $location.hash();
    $scope.BotInfo = {};
    $scope.BotInfo.Loading = true;
    $scope.BotInfo.data = grpvBots.get({ BOTID: $scope.BotId, async: false }).table[0];
    $scope.BotInfo.Loading = false;
    CrmFeedApplicationService.Get({ EntityFeedChannelID: $scope.BotInfo.data.botbyentityfeedchannelid });
    $scope.AABGetApplicationEvents = (obj = {}) => {
        CrmFeedApplicationService.GetApplicationEvents(obj)
     }
   
    $scope.AABFormObj = {
        botid: $scope.BotId
    }
    $scope.addAAB = (obj = {}) => {
        AABService.Add(obj)
      
    }
    
 
}]);
app.controller("botsAvatarCtrl", ['$rootScope','$scope', 'grpvBots', function ($rootScope,$scope, grpvBots) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "My First Avatars", bodyBgColorClass: 'grey lighten-4' });

}]);

app.controller("addBotsTemplateCtrl", ['$rootScope', '$scope', '$location', '$compile', 'BotsTemplateService', 'grpvBots', function ($rootScope, $scope, $location, $compile, BotsTemplateService, grpvBots) {
  
    $scope.botid = $location.hash();
    $scope.bottemplateid = $location.search().templateid;
    let activityModalObj = {}
    if ($scope.bottemplateid > 0) {
        activityModalObj.title = "Update BOT Template";
        activityModalObj.headerBgColorClass = "orange";
        BotsTemplateService.Get({ botid: $scope.botid,bottemplateid:$scope.bottemplateid})

    } else {
        activityModalObj.title = "Create BOT Template";
        $scope.BotsTemplateFormObj = {
            messagetemplateid: null,
            templatedescription: null,
            botid: $scope.botid,
            interactivetemplate: false,
            getreponseobjectsproc: null,
            getreponseobjectsurl: null,
            botvariabletypeid: null,
            botvariablename: null,
            bottemplateid: null,
            msgReplybtn:[]
        }
    }
    
    $rootScope.Activityfn({ ActivityAction: "open", ...activityModalObj });
    $scope.BotInfoData = grpvBots.get({ BOTID: $scope.botid, async: false }).table[0];
    $scope.CreateNewMsgTemp = (obj) => {

      //  url = "/Grapevine/CreateTemplate.html?type=Project/Message&ListCampaignID=&ProjectID=&MessageTemplateID=&Mode=Insert/Edit&BOT_ID=&EntityFeedChannelID="
       
        url = "/Grapevine/CreateTemplate.html?type=Message&Mode=Insert&BOT_ID=" + $scope.botid + "&EntityFeedChannelID=" + $scope.BotInfoData.botbyentityfeedchannelid + "&FormName=" + $scope.BotsTemplateFormObj.templatedescription ;
        $rootScope.IframePreview({ OuterIframeModel: true,header: false, src: url }).then((val) => {

           

        })
    }

    BotsTemplateService.GetMsgTemplate({ BOTID: $scope.botid, EntityFeedChannelID: $scope.BotInfoData.botbyentityfeedchannelid});
    BotsTemplateService.GetBotVarType();

   
    $scope.SubmitBotsTemplate = (obj = {}) => {
        obj.buttonstring = null;
        for (var i = 0; i < obj.msgReplybtn.length; i++) {
            obj.buttonstring = (obj.buttonstring == null) ? obj.msgReplybtn[i] : obj.buttonstring + '~' + obj.msgReplybtn[i]
           }
 
          BotsTemplateService.Add(obj)
    }


}]);
app.controller("botsTemplateCtrl", ['$rootScope', '$scope', '$location','BotsTemplateService', function ($rootScope, $scope,$location, BotsTemplateService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "BOT Template" });
    $scope.botid = $location.hash();
    BotsTemplateService.Get({ botid: $scope.botid })

    $scope.delBotTemp = (obj = {}) => {
        BotsTemplateService.Delete(obj)

    }

}]);
app.controller("botDailogFlowCtrls", ['$rootScope', '$scope', 'BotDailogSercvice', '$location', 'grpvBots', 'BotsTemplateService', '$timeout', 'BOTConditionsService', function ($rootScope, $scope, BotDailogSercvice, $location, grpvBots, BotsTemplateService, $timeout, BOTConditionsService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "BOTs Dailog Flow" });
    $scope.BotId = $location.hash();
    $scope.DailogFlowBOTinfo = grpvBots.get({ BOTID: $scope.BotId, async: false }).table[0];
    grpvBots.get()
    BotDailogSercvice.Get({ BOTID: $scope.BotId })
    BOTConditionsService.Get()
    $scope.DailogFlowBotTemplate = (obj) => {
        //{botid: $scope.BotId }
        BotsTemplateService.Get(obj);
        $timeout(() => { SelectInWrap($("#SelectBotTemplates_"+obj.inpid)) }, 500)
        
    }
    $rootScope.BotFlowObj = {
        BOTID : $scope.BotId
    }

    $scope.AddBOTsFlow = (obj = {}) => {
         
        obj.ApplyCondition = (obj.ApplyCondition==true)?1:0
        BotDailogSercvice.Add(obj)
    }
     
    $scope.DelBotsFlow = (obj = {}) => {
        BotDailogSercvice.Delete(obj)
    }

      

}]);
