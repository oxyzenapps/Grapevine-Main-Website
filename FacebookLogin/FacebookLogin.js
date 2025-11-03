class FacebookAuth {
    constructor() {
        this.appId = 'YOUR_FACEBOOK_APP_ID';
        this.appSecret = 'YOUR_FACEBOOK_APP_SECRET';
        this.redirectUri = window.location.origin + '/Grapevine/Index.html?LoginFrom=Facebook';
        this.scope = 'email,public_profile,publish_actions,pages_manage_posts,pages_read_engagement';
        this.apiVersion = 'v18.0';
        this.baseUrl = 'https://graph.facebook.com';
        
        // Bind event listeners
        this.bindEvents();
    }

    bindEvents() {
        // Login button click handler
        document.getElementById('fb-login').addEventListener('click', () => {
            this.initiateLogin();
        });

        // Logout button click handler
        document.getElementById('fb-logout').addEventListener('click', () => {
            this.logout();
        });
    }

    initiateLogin() {
        this.showLoading(true);
        const authUrl = `https://www.facebook.com/${this.apiVersion}/dialog/oauth?` +
            `client_id=${this.appId}` +
            `&redirect_uri=${encodeURIComponent(this.redirectUri)}` +
            `&scope=${encodeURIComponent(this.scope)}` +
            `&response_type=token` +
            `&state=${this.generateState()}`; // Add state parameter for security
        
        console.log('Initiating login with URL:', authUrl);
        window.location.href = authUrl;
    }

    generateState() {
        // Generate a random state string for security
        return Math.random().toString(36).substring(2, 15);
    }

    async handleCallback() {
        const hash = window.location.hash.substring(1);
        const params = new URLSearchParams(hash);
        const accessToken = params.get('access_token');
        const error = params.get('error');
        const errorReason = params.get('error_reason');
        const errorDescription = params.get('error_description');

        if (error) {
            console.error('Facebook OAuth Error:', {
                error,
                errorReason,
                errorDescription
            });
            alert(`Login failed: ${errorDescription || error}`);
            this.showLoading(false);
            return;
        }

        if (accessToken) {
            try {
                console.log('Received access token, fetching user info...');
                const userInfo = await this.getUserInfo(accessToken);
                this.displayUserInfo(userInfo);
                localStorage.setItem('fb_access_token', accessToken);
            } catch (error) {
                console.error('Error in handleCallback:', error);
                alert('Failed to get user information. Please try again.');
            }
        }
        this.showLoading(false);
    }

    async getUserInfo(accessToken) {
        console.log('Fetching user info...');
        const url = `${this.baseUrl}/${this.apiVersion}/me?` +
            `fields=id,name,email,picture.type(large)` +
            `&access_token=${accessToken}`;
        
        console.log('User info URL:', url);
        
        const response = await fetch(url, {
            method: 'GET',
            headers: {
                'Accept': 'application/json'
            }
        });
        
        if (!response.ok) {
            const errorData = await response.json();
            console.error('Facebook API Error:', errorData);
            throw new Error(errorData.error?.message || 'Failed to get user info');
        }
        
        const data = await response.json();
        console.log('User info received:', data);
        return data;
    }

    async postToFacebook(message, link = null, imageUrl = null) {
        const accessToken = localStorage.getItem('fb_access_token');
        if (!accessToken) {
            throw new Error('No access token found. Please login first.');
        }

        console.log('Preparing to post to Facebook...');
        const params = new URLSearchParams({
            message: message,
            access_token: accessToken
        });

        if (link) {
            params.append('link', link);
        }

        if (imageUrl) {
            params.append('picture', imageUrl);
        }

        const url = `${this.baseUrl}/${this.apiVersion}/me/feed`;
        console.log('Post URL:', url);
        console.log('Post parameters:', Object.fromEntries(params));

        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'Accept': 'application/json'
            },
            body: params
        });

        const responseData = await response.json();
        
        if (!response.ok) {
            console.error('Facebook API Error:', responseData);
            throw new Error(responseData.error?.message || 'Failed to post to Facebook');
        }

        console.log('Post successful:', responseData);
        return responseData;
    }

    async postStatus(message, link = null, imageUrl = null) {
        try {
            this.showLoading(true);
            console.log('Starting post process...');
            const result = await this.postToFacebook(message, link, imageUrl);
            console.log('Post completed successfully');
            this.showLoading(false);
            return result;
        } catch (error) {
            console.error('Error in postStatus:', error);
            this.showLoading(false);
            throw error;
        }
    }

    displayUserInfo(user) {
        console.log('Displaying user info:', user);
        const userInfo = document.getElementById('user-info');
        const profilePic = document.getElementById('profile-pic');
        const userName = document.getElementById('user-name');
        const userEmail = document.getElementById('user-email');

        // Update user information
        profilePic.src = user.picture.data.url;
        userName.textContent = user.name;
        userEmail.textContent = user.email || 'Email not provided';

        // Show user info section
        userInfo.style.display = 'block';
        document.getElementById('fb-login').style.display = 'none';

        // Store user info in localStorage
        localStorage.setItem('fb_user', JSON.stringify(user));
    }

    logout() {
        console.log('Logging out...');
        localStorage.removeItem('fb_access_token');
        localStorage.removeItem('fb_user');
        this.hideUserInfo();
        this.showLoading(false);
    }

    hideUserInfo() {
        const userInfo = document.getElementById('user-info');
        const loginButton = document.getElementById('fb-login');

        userInfo.style.display = 'none';
        loginButton.style.display = 'block';
    }

    showLoading(show) {
        document.getElementById('loading').style.display = show ? 'block' : 'none';
    }

    async createPost(postData) {
        const accessToken = "EAAMOaC8X12EBO6nfig4d2ChXjqEFZCAsvPmPdVFKko135Bw0ZAAYSZCzZAjVvESmvmQq2X8XsUl5fdmlmuYZAZC8h3BD5HFUZAXBu0f9MZByx4gNcwLiZC8pZAfMZB3WtiAN7lF72ugKGmJZC3sRA1LFtVLTsf3qLJzmSYME2qdQjUlVVUYBnBmmxcZBtHUXoCHMSCuoCp3orvi4ZBAgZDZD";
        if (!accessToken) {
            throw new Error('No access token found. Please login first.');
        }

        console.log('Creating Facebook post with data:', postData);

        // Validate required fields
        if (!postData.message && !postData.link && !postData.photo) {
            throw new Error('Post must contain at least one of: message, link, or photo');
        }

        const params = new URLSearchParams({
            access_token: accessToken
        });

        // Add message if provided
        if (postData.message) {
            params.append('message', postData.message);
        }

        // Add link if provided
        if (postData.link) {
            params.append('link', postData.link);
        }

        // Add photo if provided
        if (postData.photo) {
            params.append('picture', postData.photo);
        }

        // Add caption if provided
        if (postData.caption) {
            params.append('caption', postData.caption);
        }

        // Add description if provided
        if (postData.description) {
            params.append('description', postData.description);
        }

        // Add name if provided
        if (postData.name) {
            params.append('name', postData.name);
        }

        // Add privacy setting if provided
        if (postData.privacy) {
            params.append('privacy', JSON.stringify({
                value: postData.privacy // 'EVERYONE', 'ALL_FRIENDS', 'SELF', etc.
            }));
        }

        const url = `${this.baseUrl}/${this.apiVersion}/me/feed`;
        console.log('Post URL:', url);
        console.log('Post parameters:', Object.fromEntries(params));

        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'Accept': 'application/json'
                },
                body: params
            });

            const responseData = await response.json();
            
            if (!response.ok) {
                console.error('Facebook API Error:', responseData);
                throw new Error(responseData.error?.message || 'Failed to create post');
            }

            console.log('Post created successfully:', responseData);
            return responseData;
        } catch (error) {
            console.error('Error creating post:', error);
            throw error;
        }
    }

    // Example usage methods
    async createTextPost(message, privacy = 'EVERYONE') {
        return this.createPost({
            message: message,
            privacy: privacy
        });
    }

    async createLinkPost(link, message = '', caption = '', description = '') {
        return this.createPost({
            link: link,
            message: message,
            caption: caption,
            description: description
        });
    }

    async createPhotoPost(photoUrl, message = '', caption = '') {
        return this.createPost({
            photo: photoUrl,
            message: message,
            caption: caption
        });
    }

    async getPageAccessToken(userAccessToken) {
        console.log('Getting page access token...');
        const url = `${this.baseUrl}/${this.apiVersion}/me/accounts?` +
            `access_token=${userAccessToken}`;
        
        const response = await fetch(url);
        const data = await response.json();
        
        if (!response.ok) {
            console.error('Error getting page access token:', data);
            throw new Error(data.error?.message || 'Failed to get page access token');
        }

        // Store all page tokens
        const pageTokens = {};
        data.data.forEach(page => {
            pageTokens[page.id] = {
                access_token: page.access_token,
                name: page.name
            };
        });

        localStorage.setItem('fb_page_tokens', JSON.stringify(pageTokens));
        return pageTokens;
    }

    async createPagePost(pageId, postData) {
        const pageToken = "EAAMOaC8X12EBO6nfig4d2ChXjqEFZCAsvPmPdVFKko135Bw0ZAAYSZCzZAjVvESmvmQq2X8XsUl5fdmlmuYZAZC8h3BD5HFUZAXBu0f9MZByx4gNcwLiZC8pZAfMZB3WtiAN7lF72ugKGmJZC3sRA1LFtVLTsf3qLJzmSYME2qdQjUlVVUYBnBmmxcZBtHUXoCHMSCuoCp3orvi4ZBAgZDZD";

        if (!pageToken) {
            throw new Error('No page access token found. Please get page access token first.');
        }

        console.log('Creating Facebook page post with data:', postData);

        // Validate required fields
        if (!postData.message && !postData.link && !postData.photo) {
            throw new Error('Post must contain at least one of: message, link, or photo');
        }

        try {
            // For simple text posts or link posts, use the feed endpoint
            const feedUrl = `${this.baseUrl}/${this.apiVersion}/${pageId}/feed`;
            
            // Create the request body
            const requestBody = {
                access_token: pageToken
            };

            if (postData.message) {
                requestBody.message = postData.message;
            }

            if (postData.link) {
                requestBody.link = postData.link;
            }

            if (postData.caption) {
                requestBody.caption = postData.caption;
            }

            if (postData.description) {
                requestBody.description = postData.description;
            }

            console.log('Posting to feed with URL:', feedUrl);
            console.log('Request body:', requestBody);

            const response = await fetch(feedUrl, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json'
                },
                body: JSON.stringify(requestBody)
            });

            console.log('Response status:', response.status);
            console.log('Response headers:', Object.fromEntries(response.headers.entries()));

            const responseText = await response.text();
            console.log('Raw response:', responseText);

            let responseData;
            try {
                responseData = JSON.parse(responseText);
            } catch (e) {
                console.error('Failed to parse response as JSON:', e);
                throw new Error('Invalid response from Facebook API');
            }

            if (!response.ok) {
                console.error('Facebook API Error:', responseData);
                const errorMessage = responseData.error?.message || 'Failed to create page post';
                console.error('Error details:', {
                    status: response.status,
                    statusText: response.statusText,
                    error: responseData.error
                });
                throw new Error(errorMessage);
            }

            console.log('Page post created successfully:', responseData);
            return responseData;

        } catch (error) {
            console.error('Error creating page post:', error);
            throw error;
        }
    }

    // Example usage methods for page posts
    async createPageTextPost(pageId, message) {
        return this.createPagePost(pageId, {
            message: message
        });
    }

    async createPageLinkPost(pageId, link, message = '', caption = '', description = '') {
        return this.createPagePost(pageId, {
            link: link,
            message: message,
            caption: caption,
            description: description
        });
    }

    async createPagePhotoPost(pageId, photoUrl, message = '', caption = '') {
        return this.createPagePost(pageId, {
            photo: photoUrl,
            message: message,
            caption: caption
        });
    }

    async createScheduledPagePost(pageId, postData, publishTime) {
        return this.createPagePost(pageId, {
            ...postData,
            scheduled_publish_time: Math.floor(publishTime.getTime() / 1000),
            published: false
        });
    }
}

// Initialize Facebook Authentication
const fbAuth = new FacebookAuth();

// Check for callback
if (window.location.hash) {
    console.log('Detected callback URL, handling...');
    fbAuth.handleCallback();
}

var appId = "";
function GetAppID(ActionType, WebsiteID) {
    $.ajax({
        type: "GET",
        url: "/workplace/ode_Insert_website_social_media",
        data: { ActionType: ActionType, WebsiteID: WebsiteID },
        async: false,
        success: function (response) {
            var obj = $.parseJSON(response.ActionResult.result);
            if (obj.length > 0) {
                $.each(obj, function (i) {
                    if (obj[i].social_media_id == 1) {
                        appId = obj[i].appid;
                    }
                })
            }
        }
    });
}
GetAppID("Get", "9");

fbAuth.appId = appId;

// Example usage methods
var pageID = "498677863318961";

fbAuth.createPageTextPost(pageID, "Hello from my app!");
//async function CreateTextPost() {
//    try {
//        const result = await fbAuth.createPageTextPost("Hello from my app!");
//        console.log('Post created successfully:', result);
//    } catch (error) {
//        console.error('Failed to create post:', error);
//        alert('Failed to create post: ' + error.message);
//    }
//}

//CreateTextPost();

//// New example usage method
//async function CreateLinkPost() {
//    try {
//        const result = await fbAuth.createLinkPost(
//            "https://example.com",
//            "Check out this link!",
//            "Link Title",
//            "Link Description"
//        );
//        console.log('Post created successfully:', result);
//    } catch (error) {
//        console.error('Failed to create post:', error);
//        alert('Failed to create post: ' + error.message);
//    }
//}

//CreateLinkPost();

//// New example usage method
//async function CreatePhotoPost() {
//    try {
//        const result = await fbAuth.createPhotoPost(
//            "https://example.com/image.jpg",
//            "Look at this photo!",
//            "Photo Caption"
//        );
//        console.log('Post created successfully:', result);
//    } catch (error) {
//        console.error('Failed to create post:', error);
//        alert('Failed to create post: ' + error.message);
//    }
//}

//CreatePhotoPost();

//// New example usage method
//async function CreateLinkPhotoPost() {
//    try {
//        const result = await fbAuth.createPost({
//            message: "Custom post with multiple elements",
//            link: "https://example.com",
//            photo: "https://example.com/image.jpg",
//            caption: "Custom Caption",
//            description: "Custom Description",
//            name: "Custom Name",
//            privacy: "EVERYONE" // or "ALL_FRIENDS", "SELF", etc.
//        });
//        console.log('Post created successfully:', result);
//    } catch (error) {
//        console.error('Failed to create post:', error);
//        alert('Failed to create post: ' + error.message);
//    }
//}

//CreateLinkPhotoPost();

// Example usage for page posts:
/*
// First, get page access tokens after user login
const userAccessToken = localStorage.getItem('fb_access_token');
const pageTokens = await fbAuth.getPageAccessToken(userAccessToken);

// Get the first page's ID
const pageId = Object.keys(pageTokens)[0];

// Create a simple text post on the page
await fbAuth.createPageTextPost(pageId, "Hello from my page!");

// Create a post with a link
await fbAuth.createPageLinkPost(
    pageId,
    "https://example.com",
    "Check out this link!",
    "Link Title",
    "Link Description"
);

// Create a post with a photo
await fbAuth.createPagePhotoPost(
    pageId,
    "https://example.com/image.jpg",
    "Look at this photo!",
    "Photo Caption"
);

// Create a scheduled post
const publishTime = new Date();
publishTime.setHours(publishTime.getHours() + 24); // Schedule for 24 hours later
await fbAuth.createScheduledPagePost(
    pageId,
    {
        message: "This is a scheduled post",
        link: "https://example.com"
    },
    publishTime
);
*/ 