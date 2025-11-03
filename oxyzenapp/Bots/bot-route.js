app.config(['$routeProvider', function ($routeProvider) {
    $routeProvider
        .when("/addBot", {
            templateUrl: "/Bots/MyBots/AddMyBots/add-my-bots-component.html",
        }).when("/addSubscribedBot", {
            
            templateUrl: "/Bots/SubscribedBots/AddSubscribedBots/add-subscribed-bots-component.html",
        })
        .when("/botAvatar", {
        templateUrl: "/Bots/BotAvatar/bot-avatar-component.html",
        //controller: "botAvatarCtrl"
    }).when("/addBotAvatar", {
        templateUrl: "/Bots/BotAvatar/AddBotAvatar/add-bot-avatar-component.html",
        
    })
        .when("/botDailogFlow", {
            templateUrl: "/Bots/BotDailogFlow/bot-dailog-flow-component.html",
         
        })
        .when("/botSetting", {
            templateUrl: "/Bots/BotSetting/bot-setting-component.html",

        }).when("/botAAB", {
            templateUrl: "/Bots/BotSetting/BotAAB/bot-aab-component.html",

        }).when("/addBotAAB", {
            templateUrl: "/Bots/BotSetting/BotAAB/AddAAB/add-aab-component.html",

        })
        .when("/botUAB", {
            templateUrl: "/Bots/BotSetting/BotUAB/bot-uab-component.html",

        }).when("/addBotUAB", {
            templateUrl: "/Bots/BotSetting/BotUAB/AddUAB/add-uab-component.html",

        })
        .when("/botTemplate", {
            templateUrl: "/Bots/BotTemplate/bot-template-component.html",
        })
        .when("/botTmplSbsc", {
            templateUrl: "/Bots/BotTemplate/BotTemplateSubscription/bot-template-subscription-component.html",
        }).when("/addBotTmplSbsc", {
            templateUrl: "/Bots/BotTemplate/BotTemplateSubscription/AddBotTemplateSubscription/add-bot-template-subscription-component.html",
        }).otherwise({
            redirectTo: "/"
        });

    
}]);