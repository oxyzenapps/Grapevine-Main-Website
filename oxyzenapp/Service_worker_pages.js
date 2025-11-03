const cacheName = 'v1';
const cacheAssets = [
    '/Grapevine/Index.html',
    '/workplace/User_Profile.cshtml',
    '/workplace_resfile/js/IndexPage.js',
    '/workplace_resfile/js/ProfileCompany.js',
    '/workplace_resfile/js/ChatMessage.js',
    '/workplace_resfile/js/SingleUserStories.js',
    '/workplace_resfile/js/MusicPartial.js',
    '/workplace_resfile/js/CreateGrapevinePage.js',
    '/workplace_resfile/js/IndexPageListing.js',
    '/workplace_resfile/js/MyLifeProfile.js',
    '/workplace_resfile/js/GrapevineLive.js',
    '/workplace_resfile/js/UserProfileJs.js',
    '/workplace_resfile/js/ActivityCheckList.js',
    '/workplace_resfile/js/MyLifeProfile.js',
    '/workplace_resfile/css/workplace_css.css',

]

// Call Install Event

self.addEventListener('install', e => {
    console.log("Service Worker Installed");
    e.waitUntil(
        caches.open(cacheName)
        .then(cache => {
            console.log('Service Worker: Caching Files');
            cache.addAll(cacheAssets)
        })
        .then(() => self.skipWaiting())
        )
})
// Call Active Event

self.addEventListener('activate', e=> {
    console.log("Service Worker Activated");

    e.waitUntil(
        caches.keys().then(cacheNames => {
            return Promise.all(
                cacheNames.map(cache => {
                    if (cache !== cacheName) {
                        console.log('Service Worker: Clearing Old Cache');
                        return caches.delete(cache);
                    }
                }))
        })
        )
});

self.addEventListener('fetch', e => {
    console.log('Service Worker: Fetching');
    e.respondWith(
        fetch(e.request).catch(() => caches.match(e.request)))
})
