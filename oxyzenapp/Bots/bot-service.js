
app.service('BotService', [
    '$rootScope', 'reqaction', '$location', '$http',
    function ($rootScope, reqaction, $location, $http) {
        this.addBot = function (sendInfo = {}) {
            return $http.post("/bot/AddBot", sendInfo)
                .then(function (res) {
                    return res;
                })
                .catch(function (err) {
                    warningtoast("Unexpected Issue 123123");
                    throw err;
                });
        },
        this.getBot = function (sendInfo = {}) {
            return $http.post("/bot/getBot", sendInfo)
                .then(function (res) {
                    return res;
                })
                .catch(function (err) {
                    warningtoast("Unexpected Issue 123123");
                    throw err;
                });
            },
            this.deleteBot = function (sendInfo = {}) {
                return $http.post("/bot/deleteBot", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.getBotType = function (sendInfo = {}) {
            return $http.post("/bot/getBotType", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;

                    });
            },
            this.addSubscribedBot = function (sendInfo = {}) {
                return $http.post("/bot/insertSubscribedBOT", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.getSubscribedBOT = function (sendInfo = {}) {
                return $http.post("/bot/getSubscribedBOT", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.deleteSubscribedBOT = function (sendInfo = {}) {
                return $http.post("/bot/deleteSubscribedBOT", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.getBotAvatar = function (sendInfo = {}) {
            return $http.post("/bot/getAvatar", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;

                    });
            },
        this.getBotTemplate = function (sendInfo = {}) {
            return $http.post("/bot/getBotTemplate", sendInfo)
                .then(function (res) {
                    return res;
                })
                .catch(function (err) {
                    warningtoast("Unexpected Issue 123123");
                    throw err; 
                });
            },


            this.insertDailogResponse = function (sendInfo = {}) {
            return $http.post("/bot/insertBotDailogFlow", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.deleteDailogResponse = function (sendInfo = {}) {
                return $http.post("/bot/deleteBotDailogFlow", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
   this.getBotCondition= function (sendInfo = {}) {
            return $http.post("/bot/getBotCondition", sendInfo)
                .then(function (res) {
                    return res;
                })
                .catch(function (err) {
                    warningtoast("Unexpected Issue 123123");
                    throw err; 
                });
            },
            this.AddAAB = function (sendInfo = {}) {
                return $http.post("/bot/insertAAB", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            }, this.GetAAB = function (sendInfo = {}) {
                return $http.post("/bot/getAAB", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.DeleteAAB = function (sendInfo = {}) {
                return $http.post("/bot/deleteAAB", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.AddUAB = function (sendInfo = {}) {
                return $http.post("/bot/insertUAB", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },

            this.GetUAB = function (sendInfo = {}) {
                return $http.post("/bot/getUAB", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.DeleteUAB = function (sendInfo = {}) {
                return $http.post("/bot/deleteUAB", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },
            this.AddTemplateSubscription = function (sendInfo = {}) {
            return $http.post("/bot/insertTemplateSubscription", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },

            this.GetTemplateSubscription = function (sendInfo = {}) {
                return $http.post("/bot/getTemplateSubscription", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },

            this.DeleteTemplateSubscription = function (sendInfo = {}) {
            return $http.post("/bot/deleteTemplateSubscription", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            },

            this.crmInsertFeedApplication = function (sendInfo = {}) {
                return $http.post("/workplace/crm_insert_feed_application", sendInfo)
                    .then(function (res) {
                        return res;
                    })
                    .catch(function (err) {
                        warningtoast("Unexpected Issue 123123");
                        throw err;
                    });
            }

    }
]);