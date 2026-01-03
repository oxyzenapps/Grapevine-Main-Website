using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using oxyzenapp.Framework;
using System.Xml;
using oxyzenapp.Models;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Data;

namespace OxyzenHomes.Models
{

    //public class User_Details
    //{
    //    public string full_name { get; set; }
    //    public string email { get; set; }
    //    public string mobile { get; set; }
    //    public string Profile_Pic { get; set; }
    //    public string User_Language { get; set; }
    //    public string DisplayMode { get; set; }
    //    public LoginUser_detail _LoginUser_detail { get; set; }
    //    public Feed_Channel_List _Feed_Channel_List { get; set; }
    //    public Feed_Channel_List _Feed_Channel_List1 { get; set; }
    //    public FriendUser_detail _FriendUser_detail { get; set; }
    //    public List<User_Friends_List> _List_User_Friends_List { get; set; }
    //}
    public class User_Details
    {
        public string FeedActivityCategoryIconPath { get; set; }
        public string FeedActivityCategorySMALLIconPath { get; set; }
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string Profile_Pic { get; set; }
        public string User_Language { get; set; }
        public string DisplayMode { get; set; }
        public LoginUser_detail _LoginUser_detail { get; set; }
        public Feed_Channel_List _Feed_Channel_List { get; set; }
        public FriendUser_detail _FriendUser_detail { get; set; }

        public string FeedActivityCategoryID { get; set; }
        public string FeedActivityTypeID { get; set; }
        public string OptonTitleHint { get; set; }
        public string FeedActivityCategory { get; set; }
        public string Path { get; set; }

        public string FeedActivityCategoryIcon { get; set; }
        public string FeedActivityCategorySMALLIcon { get; set; }
        public string Performance { get; set; }
        public string FeedActivityCategoryImage { get; set; }
        public string ActivityOption { get; set; }
        public string OptionTitle { get; set; }

        public string PageInfoRequired { get; set; }
        public string PageTypeID { get; set; }
        public string PageHint { get; set; }
        public string FeedChannel_ID { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }

        public string FeedChannelParticipantTypeID { get; set; }
        public string OptionList { get; set; }
        public string FeedChannels { get; set; }

        public Feed_Channel_List _Feed_Channel_List1 { get; set; }

        public List<User_Friends_List> _List_User_Friends_List { get; set; }

        public List<User_Details> _FeedActivityCategory { get; set; }
    }
    public class LoginUser_detail
    {
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string mobile_Country_Code { get; set; }
        public string DateOfBirth { get; set; }
        public string dob_formatted { get; set; }
        public string Profile_Pic { get; set; }
        public string User_Language { get; set; }
        public string Cover_Photo { get; set; }
        public string ContactID { get; set; }
        public string FeedChannelID { get; set; }
        public string ParticipantTypeID { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string salutation { get; set; }
        public string WhatsappWebInstanceID { get; set; }
        public string WhatsappWebInstanceCreatedDateTime { get; set; }
        public string WhatsappWebInstanceLastMessageReceivedDateTime { get; set; }
    }

    public class User_Friends_List
    {

        public List<User_Friends_List> _User_Friends_List { get; set; }
        public string ProfilePic { get; set; }
        public string full_name { get; set; }
        public string ContactID { get; set; }
        public int Mutual { get; set; }
        public int Recent { get; set; }
        public string FriendSince { get; set; }
        public string FeedChannelID { get; set; }
        public int Follwoing { get; set; }
        public int IsFriend { get; set; }
        public int IsBlocked { get; set; }
        public int status { get; set; }
        public int Totalall { get; set; }
        public int TotalMutual { get; set; }
        public int TotalSuggestions { get; set; }
        public int TotalRecent { get; set; }
        public string ParticipantStatusID { get; set; }
        public string StatusDescription { get; set; }
        public string PageID { get; set; }
        public int Count { get; set; }


    }
    public class FriendUser_detail
    {
        public string JoiningDateTime { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedChannelTitle { get; set; }
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string Profile_Pic { get; set; }
        public string User_Language { get; set; }
        public string salutation { get; set; }
        public string Cover_Photo { get; set; }
        public string dob { get; set; }
        public string formatdob { get; set; }
        public int Followers { get; set; }
        public int Following { get; set; }
        public int IsFriend { get; set; }
        public int ICanPost { get; set; }
        public string LoginContactID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }   
        public int isFollowing { get; set; }
        public bool isSeeFirst { get; set; }
        public string HomeTown { get; set; }
        public string CurrentCity { get; set; }
        public string FeedChannelWebsite { get; set; }
        public string FeedChannelStatusText { get; set; }
        public string FeedChannelStatusUpdatedOn { get; set; }
        public string FeedChannelStatusMedia { get; set; }
        public string FeedChannelGroupID { get; set; }
        public string StatusText { get; set; }
        public int FriendShipStatus { get; set; }
        public string Describeyourself { get; set; }
        public string AnthemTrackFeedID { get; set; }
        public string PinAnthemToProfile { get; set; }
        public List<Feed_ObjectFilePath> _FeedObjectFilePath { get; set; }
        public List<User_EducationDetail> _List_Education { get; set; }
        public List<User_WorkDetails> _User_WorkDetails { get; set; }
        public List<FeaturedImages> _FeaturedImages { get; set; }

        public string Locked { get; set; }
        public string Gender { get; set; }
        public string LockedLine { get; set; }
        
    }

    public class Genderandorientation
    {
        public string ContactID { get; set; }
        public string GenderID { get; set; }
        public string OrientationID { get; set; }
        public string VisibilityID { get; set; }
        public List<Genders> _Genders { get; set; }
        public List<Orientations> _Orientations { get; set; }
    }

    public class Genders
    {
        public int GenderID { get; set; }
        public string Gender { get; set; }
        public int LanguageID { get; set; }
    }
    public class Orientations
    {
        public int OrientatonID { get; set; }
        public string Orientation { get; set; }
        public int LanguageID { get; set; }
    }
    public class User_EducationDetail
    {
        public string Education { get; set; }
    }
    public class LogoBannerFeed
    {
        public List<ProfileLogoFeedID> _ProfileLogoFeedID { get; set; }
        public List<ProfileBannerFeedID> _ProfileBannerFeedID { get; set; }
    }

    public class ProfileLogoFeedID
    {
        public string LogoFeedID { get; set; }
    }
    public class ProfileBannerFeedID
    {
        public string BannerFeedID { get; set; }
    }
    public class FeaturedImages
    {
        public string Images { get; set; }
    }

    public class User_WorkDetails
    {
        public string WorkDetails { get; set; }
        public string Joining { get; set; }
        public string WorkEmailID { get; set; }
        public string WorkMobileNumber { get; set; }
    }

    public class Crm_FeedWorkTeamType
    {
        public string CRM_FeedWorkTeamTypeID { get; set; }
        public string CRM_FeedWorkTeamType { get; set; }
        public string CommunityGroupTypeIcon { get; set; }
        public string Purpose { get; set; }
        public string WorkteamTypeicon { get; set; }
    }
    public class CRM_FeedChannelPrivacyType
    {
        public string FeedChannelPrivacyTypeID { get; set; }
        public string FeedChannelPrivacyType { get; set; }
        public string PrivacyText { get; set; }
    }

    public class CRM_FeedChannelJoiningType
    {
        public string FeedChannelJoiningTypeID { get; set; }
        public string FeedChannelJoiningType { get; set; }
    }


    public class CustomList
    {
        public string FeedContactID { get; set; }
        public string CustomListID { get; set; }
        public string CustomListName { get; set; }
        public string CustomListImagepath { get; set; }
        public List<CustomListMembers> _CustomListMembers { get; set; }
    }
    public class CustomListMembers
    {
        public string FeedContactID { get; set; }
        public string CustomListID { get; set; }
        public string FriendID { get; set; }
        public string VisibilityID { get; set; }
        public string CustomListName { get; set; }
        public string Profile_Pic { get; set; }
        public string name { get; set; }
        public string MemberFeedChannelID { get; set; }
    }
    public class ReviewsDetail
    {
        public int WebsiteID { get; set; }
        public string ThreadID { get; set; }
        public string Review_ThreadId { get; set; }
        public string Guestid { get; set; }
        public string GuestPic { get; set; }
        public string GuestName { get; set; }
        public string ThreadTitle { get; set; }
        public string GuestText { get; set; }
        public string ReviewDate { get; set; }
        public string Review_Status { get; set; }
        public string Thread_Type { get; set; }
        public string RootNodeId { get; set; }
        public string ParentThreadID { get; set; }
        public int Count { get; set; }
        public int ReviewCount { get; set; }
        public string CurrentCustomer { get; set; }
        public string TotalUpvote { get; set; }
        public string TotalDownvote { get; set; }
        public string TotalHelpful { get; set; }
        public string TotalReport { get; set; }
        public string TagTypeData { get; set; }
        public string TagID { get; set; }
        public int GuestUpvote { get; set; }
        public int GuestDownvote { get; set; }
        public int GuestHelpful { get; set; }
        public string GuestReport { get; set; }
        public string head { get; set; }
        public string backUrl { get; set; }

        public List<ReviewRating> _Rating { get; set; }
    }

    public class ReviewRating
    {
        public int ParameterID { get; set; }
        public int ID { get; set; }
        public string Interaction_ID { get; set; }
        public string GuestID { get; set; }
        public string PropertyID { get; set; }
        public string ReviewParameterID { get; set; }
        public int Score { get; set; }
        public int WebsiteID { get; set; }
        public string fi_id { get; set; }
        public string loan_typeid { get; set; }
        public int MaxScore { get; set; }
        public string TagTypeID { get; set; }
        public string ParameterDescription { get; set; }
    }

    public class FeedChannelTabs
    {
        public List<FeedChannelTabs> _FeedChannelTabs { get; set; }
        public string TabID { get; set; }
        public string TabName { get; set; }
        public string TabDescription { get; set; }
        public string TabIcon { get; set; }
        public string AutoID { get; set; }
        public string TabGroupID { get; set; }
        public string SortOrder { get; set; }
    }
    public class BannerLogo
    {
        public string BannerPathdatabase { get; set; }
        public string LogoPathdatabase { get; set; }
    }
    public class Skills
    {
        public string SkillID { get; set; }
        public string SkillDescription { get; set; }
        public string SkillCategoryDescription { get; set; }
        public string SkillCategoryID { get; set; }
        public string SkillImage { get; set; }
        public string ParentSkillID { get; set; }
        public string FeedChannelID { get; set; }
        public string Rating { get; set; }
        public string RatingCount { get; set; }
        public string RatingDatetime { get; set; }
        public string RatedByFeedChannelID { get; set; }
        public string SkillImageFull { get; set; }
        public string RatedByFeedChannelName { get; set; }

        public string RatedByFeedChannelPic { get; set; }


    }
    public class Feed_Channel_List
    {
        public Feed_Channel_List()
        {
            _ReviewsDetail = new List<ReviewsDetail>();
            _Country = new List<Feed_Channel_List>();
            State = new List<Feed_Channel_List>();
            _City = new List<Feed_Channel_List>();
            DeliveryType = new List<Feed_Channel_List>();
            _Currencys = new List<Feed_Channel_List>();
            DeliveryLimits = new List<Feed_Channel_List>();
            unittype = new List<Feed_Channel_List>();


        }

        public List<Feed_Channel_List> DeliveryLimits { get; set; }
        public List<Feed_Channel_List> unittype { get; set; }
        public List<Feed_Channel_List> _Country { get; set; }
        public List<Feed_Channel_List> State { get; set; }
        public List<Feed_Channel_List> _City { get; set; }
        public List<Feed_Channel_List> DeliveryType { get; set; }
        public List<Feed_Channel_List> _Currencys { get; set; }
        public List<CRM_FeedChannelJoiningType> _CRM_FeedChannelJoiningType { get; set; }
        public List<CRM_FeedChannelPrivacyType> _CRM_FeedChannelPrivacyType { get; set; }
        public List<CRM_FeedChannelPrivacyType> _CRM_FeedChannelPrivacyGroupType { get; set; }
        public List<Crm_FeedWorkTeamType> _Crm_FeedWorkTeamType { get; set; }
        public List<Crm_FeedWorkTeamType> _Crm_FeedGroupType { get; set; }
        public List<Feed_Channel_List> _Feed_Channel_List { get; set; }
        public List<Feed_Channel_List> _Feed_Channel_List_Created { get; set; }
        public List<Feed_Channel_List> _Feed_Channel_List_Member { get; set; }
        public List<Feed_Channel_List> _Feed_Channel_List_Pinned { get; set; }
        public List<GroupAdminMembers> _GroupAdminMembers { get; set; }
        public List<GroupMembers> _GroupMembers { get; set; }
        public GroupMemberShip _GroupMemberShip { get; set; }
        public List<CustomList> _CustomList { get; set; }
        public ShareLinkRecord _ShareLinkRecord { get; set; }
        public List<Notifications> _Notifications { get; set; }
        public GroupDetails _GroupDetails { get; set; }
        public List<AllChatMedia> _ListAllChatMedia { get; set; }
        public List<BackGroundImages> _BackGroundImages { get; set; }
        public List<Countries> _Countries { get; set; }
        public List<ReviewsDetail> _ReviewsDetail { get; set; }
        public List<ReviewRating> _ReviewRating { get; set; }
        public string Visible { get; set; }
        public string AddressString { get; set; }
        public string AddressNickName { get; set; }
        public string rowid { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string FirstLetter { get; set; }
        public string Unit_id { get; set; }
        public string currencyid { get; set; }
        public string currency { get; set; }
        public string country_id { get; set; }
        public string Country { get; set; }
        public string CountClass { get; set; }
        public string district_id { get; set; }
        public string district_name { get; set; }
        public string State_Id { get; set; }
        public string State_Name { get; set; }

        public string AgentMode { get; set; }

        public string FilterOnFeedChannelID { get; set; }
        public string AgentFeedChannelID { get; set; }



        public string FeedListDeliveryTypeID { get; set; }
        public string FeedListDeliveryType { get; set; }
        public string FeedChannel_ID { get; set; }
        public string FeedEmail { get; set; }
        public string FeedMobile { get; set; }
        public string PubnubChannel { get; set; }
        public string WebsiteID { get; set; }
        public string FeedChannelTypeID { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string MetaDetail { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string FeedChannelLogo { get; set; }
        public string FeedChannelBanner { get; set; }
        public string FeedListDeliveryLimitID { get; set; }
        public string FeedListDeliveryLimit { get; set; }
        public string LastUserHisaabKitaabAddressID { get; set; }
        public string StateID { get; set; }
        public string CountryID { get; set; }
        public string CityID { get; set; }
        public string TaxStatusID { get; set; }
        public string CitizenshipStatusID { get; set; }
        public string EntityName { get; set; }
        public string LastUsedHissabKitaabEntityFeedChannelID { get; set; }
        public string FeedChannelParticipantTypeID { get; set; }
        public string FeedChannelStatusID { get; set; }
        public string Title { get; set; }
        public string Applicant_ID { get; set; }
        public string ListingvalueTo { get; set; }
        public string ContactAddressType { get; set; }
        public string Mobile { get; set; }
        public string Details { get; set; }
        public string FeedChannelID { get; set; }

        public string LLoginFeedChannelID { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string FeedChannelTitle { get; set; }
        public string CreationDate_Time { get; set; }
        public string WorkTeamID { get; set; }
        public string FeedChannelParticipantTypeDescription { get; set; }
        public string ChannelParticipants { get; set; }
        public string EntityID { get; set; }
        public string FeedChannelPrivacyTypeID { get; set; }
        public string FeedChannelJoiningTypeID { get; set; }
        public string FeedCount { get; set; }
        public string LastSeenName { get; set; }
        public int UnreadFeedCount { get; set; }
        public string FriendFeedChannelID { get; set; }
        public string LastSeen { get; set; }
        public int NotificaitonScopeID { get; set; }
        public string NotificaitonScope { get; set; }
        public int Seen { get; set; }
        public int ShowTick { get; set; }
        public int IsBlocked { get; set; }
        public string FeedText { get; set; }
        public string DisappearingMessages { get; set; }
        public string Labels { get; set; }
        public string Muted { get; set; }
        public string FeedChannelContactID { get; set; }
        public string FeedChannelLogoWebsiteID { get; set; }
        public string FeedChannelBannerWebsiteID { get; set; }
        public string FeedChannelRenderingMethodID { get; set; }
        public string LastUpdatedTime { get; set; }
        public string Status { get; set; }
        public string InvitedDateTime { get; set; }
        public int pinned { get; set; }
        public int Members { get; set; }
        public int Managedby { get; set; }
        public string Posts { get; set; }
        public string MemberText { get; set; }
        public string TotalLiked { get; set; }
        public string PageCategory { get; set; }
        public string FriendsImage { get; set; }
        public int IsFriend { get; set; }
        public int IsFollow { get; set; }
        public int IsInvited { get; set; }
        public int PendingQuestions { get; set; }
        public int AreRules { get; set; }
        public string MutualFriends { get; set; }
        public string SeeFirst { get; set; }
        public string AdsButtonName { get; set; }
        public string lastPostedon { get; set; }

        public List<FeedLikeTypes> _FeedLikeTypes { get; set; }
        public List<AllFeeds> _AllFeeds { get; set; }
        public List<ActivityLogFeed> _ActivityLogFeed { get; set; }
        public List<Feed_By> _List_Feed_By { get; set; }
        public List<EntityList> _EntityList { get; set; }
        public string SearchID { get; set; }
        public string PageNo { get; set; }
        public string PageName { get; set; }
        public string PageDescription { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string FeedID { get; set; }
        public string CRMActivityChannelID { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<SuggestedFriends> _SuggestedFriends { get; set; }
        public List<PendingInvitations> _PendingInvitation { get; set; }
        public List<User_Details> _UserDetails { get; set; }
        public Feed_Likes _Feed_Likes { get; set; }
        public List<Feed_Reactions> _Feed_Reactions { get; set; }
        public List<crm_FeedChannelParticipantType> _crm_FeedChannelParticipantType { get; set; }
        public List<Crm_FeedVisiblity> _List_Crm_FeedVisiblity { get; set; }
        public List<FeedTagType> _FeedTagType { get; set; }
        public List<FilePathToPost> FileLink { get; set; }
        public List<Currency> _Currency { get; set; }
        public UserPreferences _UserPreferences { get; set; }
        public List<FriendsImages> _FriendsImages { get; set; }
        public List<loginInfo> loginInfo { get; set; }
        public string Locality { get; set; }
        public string city { get; set; }
        public string Age { get; set; }
        public string OtherCanSeeMyage { get; set; }
        public string Vehicle_Model { get; set; }
        public string TravelledDistance { get; set; }
        public string Currency { get; set; }
        public string ExpectedPrice { get; set; }

        public string Canedit { get; set; }


    }


    public class FriendsImages
    {
        public string Images { get; set; }
        public string Name { get; set; }
    }

    public class FeedStatusFeedChannel
    {
        public List<FeedStatusFeedChannel> _FeedSeenChannel { get; set; }
        public List<MessageFeedReadStatus> _MessageFeedReadStatus { get; set; }
        public string FeedChannelTitle { get; set; }
        public string ProfilePic { get; set; }
        public string FeedStatusTypeDescription { get; set; }
        public string StatusDateTime { get; set; }
        public string ReceivedDateTimeFormat { get; set; }

    }

    public class MessageFeedReadStatus
    {
        public int FeedStatusTypeID { get; set; }
        public int cnt { get; set; }
    }
    public class ToolbarbuttonAgents
    {
        public string FeedChannelID { get; set; }
        public string ToolbarButtonID { get; set; }
        public string AgentFeedChannelID { get; set; }
        public string LastAttended { get; set; }
        public string Active { get; set; }
        public string ProfilePic { get; set; }
        public string fname { get; set; }
        public string mobile_country_code { get; set; }
        public string full_name { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string Applicant_ID { get; set; }
    }
    public class KnowledgeBaseArticle
    {
        public string KnowledgeBaseId { get; set; }
        public string ArticleID { get; set; }
        public string ArticleTitle { get; set; }
        public string ArticleSynopsys { get; set; }
        public string KnowledgeBaseArticleClassDescription { get; set; }
        public string KnowledgeBaseContentDescription { get; set; }
        public string FileType { get; set; }
        public string documentDate { get; set; }
        public string DocumentValidUpto { get; set; }
        public string FileName { get; set; }
        public string DownloadLink { get; set; }
    }

    public class FeedContacts
    {
        public string FeedID { get; set; }
        public string ContactName { get; set; }
        public string ContactNo { get; set; }
        public string ContactEmail { get; set; }
        public string VcardString { get; set; }
        public string FeedChannelID { get; set; }
        public int ContactCount { get; set; }
        public string[] ContactImages { get; set; }
    }
    public class FeedContacts_Images
    {
        public string ContactImages { get; set; }
    }

    public class RealStateSingle
    {
        public string FeedID { get; set; }
        public FeedChannelPages _Listings { get; set; }

    }
    public class AlbumDetails
    {
        public string FeedChannelID { get; set; }
        public string AlbumID { get; set; }
        public string PageNo { get; set; }
        public string PostLine { get; set; }
        public string AlbumName { get; set; }
        public string AlbumPic { get; set; }
        public string AlbumDescription { get; set; }
        public string CreationDateTime { get; set; }
        public string ObjectTypeID { get; set; }
        public string VisibilityID { get; set; }
        public string VisibilityName { get; set; }
        public string FeedID { get; set; }
        public string ObjectID { get; set; }
        public string pcount { get; set; }
        public string Contributors { get; set; }
        public string SentDateTime { get; set; }
        public string SpecificFriendList { get; set; }
        public string ExceptFriendList { get; set; }
        public string CustomFriendListID { get; set; }
        public string AlbumTypeName { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string IsContributor { get; set; }
        public string IsAdmin { get; set; }
        public string AdminPic { get; set; }
        public string ContributorCount { get; set; }
        public string TimeOfUpdate { get; set; }
        public string AlbumTypeID { get; set; }
        public string ContributorFeedChannelIDs { get; set; }
        public AlbumDetails _AlbumDetail { get; set; }
        public List<AlbumDetails> _AlbumDetails { get; set; }
        public List<Feed_ObjectFilePath> _Feed_ObjectFilePath { get; set; }
        public List<AlbumObjectFiles> _AlbumObjectFiles { get; set; }
        public List<AllPhotosAndUploads> _AllPhotosAndUploads { get; set; }
        public List<SingleAlbumPhotos> _SingleAlbumPhotos { get; set; }
        public Feed_Likes _Feed_Likes { get; set; }
        public List<Output> _Output { get; set; }
    }

    public class Output
    {
        //public List<Output> _Outputs { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string Logo { get; set; }
        public string Details { get; set; }
        public string Applicant_ID { get; set; }
        public string FeedChannelID { get; set; }
        public string Title { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string Banner { get; set; }
        public string BioOrSlogan { get; set; }
        public string Views { get; set; }
        public string age { get; set; }
        public string LegalEntityID { get; set; }
       
    }
    public class AllPhotosAndUploads
    {
        public string WebsiteID { get; set; }
        public string AlbumID { get; set; }
        public string PageNo { get; set; }
        public string FeedID { get; set; }
        public string FeedTime { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string FileSize { get; set; }
        public string ObjectID { get; set; }
        public string ObjectSourceID { get; set; }
        public string ContributorPic { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedText { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string ObjectTypeID { get; set; }
        public string FeedByID { get; set; }
        public string BOTID { get; set; }
        public string FeedByContactid { get; set; }
        public string SentDateTime { get; set; }
        public string FeedVisibilityID { get; set; }
        public string Visible { get; set; }
        public string LikeCount { get; set; }
        public string CommentsCount { get; set; }
        public string SeenCount { get; set; }
        public string SharedFeedID { get; set; }
        public string FeedByApplicationID { get; set; }
        public string CommentsAllowed { get; set; }
        public string NotificationsAllowed { get; set; }
        public string ShareCount { get; set; }
        public string IsPosted { get; set; }
        public string FeedbyFeedChannelID { get; set; }
        public string FeedTypeID { get; set; }
        public string FeedTagString { get; set; }
        public string AlbumName { get; set; }
        public string ObjecttypeName { get; set; }
        public string PostLine { get; set; }
        public string PostPic { get; set; }
        public string ContactID { get; set; }
        public string FeedStatusTypeID { get; set; }
        public string StatusDateTime { get; set; }
        public string FeedObjectFilePathFull { get; set; }
        public string ContributorFeedChannelID { get; set; }
        public string AddedbyText { get; set; }
        public string PlayDuration { get; set; }
        public string VisibilityICon { get; set; }
        public List<Feed_ObjectFilePath> _Feed_ObjectFilePath { get; set; }

    }


    public class SingleAlbumPhotos
    {
        public FeedChannelPages _Listings { get; set; }
        public BookMarkProject _BookMarkProject { get; set; }
        public string ReferenceID { get; set; }
        public string Title { get; set; }
        public string PostPic { get; set; }
        public string FeedChannelID { get; set; }
        public string AlbumID { get; set; }
        public string AlbumName { get; set; }
        public string AlbumDescription { get; set; }
        public string CreationDatetime { get; set; }
        public string ObjectTypeID { get; set; }
        public string VisbilityID { get; set; }
        public string FeedID { get; set; }
        public string PageNo { get; set; }
        public string ObjectID { get; set; }
        public string SentDateTime { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string FeedTagString { get; set; }
        public string FeedTime { get; set; }
        public string VisibilityICon { get; set; }
        public string ContributorPic { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string PlayDuration { get; set; }
        public string FullVideoImagePath { get; set; }
        public string FeedObjectFilePathFull { get; set; }
        public List<Feed_ObjectFilePath> _Feed_ObjectFilePath { get; set; }

        public Feed_Likes _Feed_Likes { get; set; }

    }


    public class AlbumObjectFiles
    {
        public string FeedID { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string FileSize { get; set; }
        public string ObjectID { get; set; }
        public string ObjectSourceID { get; set; }
    }
    public class ImageFeedObjectID
    {
        public string FeedID { get; set; }
        public string FullPath { get; set; }
        public string ObjectId { get; set; }
        public string FeedChannelID { get; set; }
        public int FileCount { get; set; }

    }

    public class FeaturedPhotos
    {
        public string ImageID { get; set; }
        public string ContactID { get; set; }
        public string ImagePath { get; set; }
        public string CreationDate { get; set; }
        public string ImagePaths { get; set; }
        public string ImageNo { get; set; }
        public string FeedID { get; set; }
        public string ObjectID { get; set; }
    }


    public class GroupsUploadedPhotos
    {
        public string WebsiteID { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string FileSize { get; set; }
        public string FeedID { get; set; }
        public string FeedChannelID { get; set; }
    }


    public class FilePathToPost
    {
        public string FileLink { get; set; }
        public string FileName { get; set; }
        public string ObjectID { get; set; }
        public string TempfileID { get; set; }
        public string FeedID { get; set; }
        public string FileSize { get; set; }
        public string FeedObjectType { get; set; }
        public string Time_Duration { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string FeedText { get; set; }
    }

    public class FeedTagType
    {
        public string TagValueIconPath { get; set; }
        public string FeedTagTypeID { get; set; }
        public string FeedTagTypeDescription { get; set; }
        public string Conjunction { get; set; }
        public string FeedTagTypeValueID { get; set; }
        public string FeedTagTypeParentValueID { get; set; }
        public string Tagvalue { get; set; }

    }


    public class Crm_FeedVisiblity
    {
        public string FeedVisibilityID { get; set; }
        public string FeedVisibility { get; set; }
        public string FeedVisibilityIcon { get; set; }
    }

    public class crm_FeedChannelParticipantType
    {
        public string FeedChannelParticipantTypeID { get; set; }
        public string FeedChannelParticipantTypeDescription { get; set; }
        public string PTypeCount { get; set; }
        public string UnseenCount { get; set; }

        public string ButtonID { get; set; }
        public string ParentButtonID { get; set; }
        public string ButtonName { get; set; }

        public string FeedTypeID { get; set; }
        public string ObjectTypeID { get; set; }
        public string SortOrder { get; set; }
        public string FeedCount { get; set; }

        public string ChildCount { get; set; }

        public string ChildButton { get; set; }
        public string ChildButtonName { get; set; }
        public List<crm_FeedChannelParticipantType> _crm_FeedChannelParticipantTypeChild { get; set; }
    }

    public class GroupMemberShip
    {
        public List<GroupAdminMembers> _GroupAdminMembers { get; set; }
        public List<GroupMembers> _GroupMembers { get; set; }
        public List<GroupInvitedMembers> _GroupInvitedMembers { get; set; }
        public List<GroupBlockedMembers> _GroupBlockedMembers { get; set; }
    }

    public class PendingInvitations
    {
        public string FeedChannel_ID { get; set; }
        public string FeedChannelTitle { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string FeedChannelLogo { get; set; }
        public string FeedChannelParticipantTypeDescription { get; set; }
        public string JoiningDateTime { get; set; }
        public string InvitedByContactID { get; set; }
        public string InvitedByFeedChannel { get; set; }
        public string InvitedByFeedTitle { get; set; }
        public string MutualFriends { get; set; }
    }

    public class SuggestedFriends
    {
        public string FeedChannelLogo { get; set; }
        public string FeedChannelTitle { get; set; }
        public string MutualFriends { get; set; }
        public string FeedChannel_ID { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string Duration { get; set; }
        public string FriendFeedChannelID { get; set; }
        public string FriendSince { get; set; }
        public string PageType { get; set; }
        public int Following { get; set; }
        public int isFriend { get; set; }
        public int isBlocked { get; set; }
        public int status { get; set; }
        public int IsChecked { get; set; }
        public string PageNo { get; set; }
        public string TotalFriends { get; set; }
    }
    public class ProfileVideos
    {
        public string FeedID { get; set; }
        public string SearchID { get; set; }
        public string PageNo { get; set; }
        public List<ProfileVideos> _ProfileVideos { get; set; }
        public List<Feed_ObjectFilePath> _FeedObjectFilePath { get; set; }

    }

    public class ActivityLogFeed
    {
        public string ActivityLogFeedId { get; set; }
        public string ActivityLogDate { get; set; }
        public string ActivityLogTitle { get; set; }
        public string ActivityLogDescription { get; set; }
        public string ActivityLogPic { get; set; }
        public string ActivityLogIcon { get; set; }

        public string FeedVisibilityIcon { get; set; }


    }
    public class AllFeeds
    {
        public string SearchID { get; set; }
        public string FeedID { get; set; }
        public string WebsiteID { get; set; }
        public string FeedChannelID { get; set; }
        public EventDetail FeedText_Json { get; set; }
        public string testdata { get; set; }
        public string NotificationsAllowed { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string ObjectType { get; set; }
        public string ObjectID { get; set; }
        public string FeedByID { get; set; }
        public string BOTID { get; set; }
        public string FeedByContactid { get; set; }
        public string SentDateTime { get; set; }
        public string DateOfPost { get; set; }
        public string FeedVisibilityID { get; set; }
        public string FeedVisibilityIcon { get; set; }
        public string Visible { get; set; }
        public string FeedObjectType { get; set; }
        public string FeedText { get; set; }
        public string FileName { get; set; }
        public string FeedByContact_Img { get; set; }
        public string FeedByContact_Banner { get; set; }
        public string FeedByContact_Name { get; set; }
        public string MyFeedByContact_Name { get; set; }
        public string FeedByParticipantTypeID { get; set; }
        public string FeedByContactMobile { get; set; }
        public string FeedChannelTitle { get; set; }
        public string FeedChannel_Img { get; set; }
        public string TimeOfPost { get; set; }
        public string TimeOfPost_Full { get; set; }
        public string MDay { get; set; }
        public string vFeed_Like_Count { get; set; }
        public string vFeed_Comment_Count { get; set; }
        public string vFeed_Seen_Count { get; set; }
        public string vFeed_Share_Count { get; set; }
        public int Feed_Like_Count { get; set; }
        public int Feed_Share_Count { get; set; }
        public int Feed_Comment_Count { get; set; }
        public int Feed_Seen_Count { get; set; }
        public string FeedbyFeedChannelID { get; set; }
        public int ShareCount { get; set; }
        public int IsSeen { get; set; }
        public string ApplicationDescription { get; set; }
        public string ApplicationLogo { get; set; }
        public string MyLikeTypeID { get; set; }
        public string MyLiketypeDescription { get; set; }
        public string MyLiketypeIcon { get; set; }
        public string FeedTagString { get; set; }
        public string SharedFeedID { get; set; }
        public string FeelingIcon { get; set; }
        public string CommentsAllowed { get; set; }
        public string longitude { get; set; }
        public string Latitude { get; set; }
        public string LocalityID { get; set; }
        public string Place { get; set; }
        public string IsMessageFeed { get; set; }
        public string MyFeeds { get; set; }
        public int isDelete { get; set; }
        public int AdFeedID { get; set; }
        public int PhotoCount { get; set; }
        public int VideoCount { get; set; }
        public bool MediaShow { get; set; }
        public string ViewCount { get; set; }
        public string Starred { get; set; }
        public string LikeIcons { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string LanguageID { get; set; }
        public string LabelID { get; set; }
        public string ParticipantTypeID { get; set; }
        public string SavedCount { get; set; }
        public string FeedChannelTitleGoTo { get; set; }
        public string Announcement { get; set; }
        public string Pinned { get; set; }
        public string FeedDetailTitle { get; set; }
        public string FeedDetailDescription { get; set; }
        public string IsFollow { get; set; }
        public string ParentFileObjectType { get; set; }
        public List<Feed_ObjectFilePath> _FeedObjectFilePath { get; set; }
        public Feed_Likes _Feed_Likes { get; set; }
        public List<Feed_Likes> _List_Feed_Likes { get; set; }
        public List<Feed_Comments> _Feed_Comments { get; set; }
        public List<GroupAdminMembers> _GroupMembers { get; set; }
        public List<FeedLikeTypes> _FeedLikeTypes { get; set; }
        public AllFeeds SharedFeed { get; set; }
        public crm_FeedLocation _crm_FeedLocation { get; set; }
        public SharedLinkRecord _SharedLinkRecord { get; set; }
        public ActivityPollDetails _ActivityPollDetails { get; set; }
        public List<FeedContacts> _FeedContacts { get; set; }
        public List<FeedLabels> _FeedLabels { get; set; }
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public List<BindJobListingValueUnit> _BindJobListingValueUnit { get; set; }
        public List<CampaignMessageModel> _MessageTemplates { get; set; }
    }

    public class FeedLabels
    {
        public string FeedID { get; set; }
        public string FeedLabelID { get; set; }
        public string FeedLabelGroupID { get; set; }
        public string FeedLabelText { get; set; }
        public string FeedLabelColorCode { get; set; }
        public string FeedLabelType { get; set; }
        public string AddedbyFeedChannelID { get; set; }

    }

    public class crm_FeedLocation
    {
        public string FeedID { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string LocalityID { get; set; }
        public string Place { get; set; }
        public string PlaceID { get; set; }
        public string PlaceName { get; set; }
        public string CItyName { get; set; }
        public string DisplayString { get; set; }
        public string CheckInString { get; set; }
        public int CheckedInCount { get; set; }
        public string CheckedIn { get; set; }
    }
    public class DeskPagesGroup
    {
        public List<DeskPagesGroup> _PagesGroup { get; set; }
        public string FeedChannel_ID { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string Logo { get; set; }
        public string Title { get; set; }
        public string RowNum { get; set; }

    }

    public class Feed_ObjectFilePath
    {

        public List<Feed_ObjectFilePath> _Feed_ObjectFilePath { get; set; }
        public string WebsiteID { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string OriginalFeedObjectFilePath { get; set; }
        public string VideoImagePath { get; set; }
        public string MPDObjectFilePathFull { get; set; }
        public string HLSObjectFilePathFull { get; set; }
        public string FeedObjectAccessTypeiD { get; set; }
        public string AudioReference { get; set; }
        public string Extension { get; set; }
        public string FileSize { get; set; }
        public string FileName { get; set; }
        public string TimeOfPost { get; set; }
        public string FeedID { get; set; }
        public string ObjectID { get; set; }
        public string CommentID { get; set; }
        public string MyLikeTypeID { get; set; }
        public string MyLiketypeDescription { get; set; }
        public string MyLiketypeIcon { get; set; }
        public string LikeIcons { get; set; }
        public string PDuration { get; set; }
        public string vLikeCount { get; set; }
        public string vCommentsCount { get; set; }
        public string vSeenCount { get; set; }
        public string FeedObjectType { get; set; }
        public int FeedObjectTypeID { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public string ShortLikeCount { get; set; }
        public string ShortCommentsCount { get; set; }
        public string ShortShareCount { get; set; }
        public string ShortSeenCount { get; set; }

        public string FeedText { get; set; }
        public string ObjectText { get; set; }

        public string AdsButtonName { get; set; }
        public string AdFeedTitle { get; set; }
        public string AdFeedLogoPic { get; set; }
        public string AdFeedLink { get; set; }
        public List<Feed_Likes> _PhotosLikes { get; set; }
    }


    public class ActivityPollDetails
    {
        public string CanPost { get; set; }
        public string Option1Text { get; set; }
        public string Option2Text { get; set; }
        public string Option3Text { get; set; }
        public string Option4Text { get; set; }
        public string vShareCount { get; set; }
        public string ActivityMethod { get; set; }
        public string NewAttendees { get; set; }
        public string ActivityDisplayLine { get; set; }
        public string PageNo { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedbyFeedChannelID { get; set; }
        public string ActivityTypeID { get; set; }
        public string ActivityID { get; set; }
        public string ActivityImagePath { get; set; }
        public string ActivityDescription { get; set; }
        public string ActivityDetails { get; set; }
        public string ActivityQuestion { get; set; }
        public string PaidActivity { get; set; }
        public string FeedByContactID { get; set; }
        public string EventByLoginID { get; set; }
        public string Currency { get; set; }
        public string ParticipationAmount { get; set; }
        public string ScheduleDateTimeFormat1 { get; set; }
        public string ExpiryDateTimeFormat1 { get; set; }
        public string ScheduleDateTime { get; set; }
        public string ExpiryDateTime { get; set; }
        public string ScheduleDateTimeFormat { get; set; }
        public string ExpiryDateTimeFormat { get; set; }
        public string AllowMultipleAnswers { get; set; }
        public string AddOptionbyOthers { get; set; }
        public int GuestCanInviteFriends { get; set; }
        public int IsCohostInEvent { get; set; }
        public string Attendees { get; set; }
        public int PostToBeApprovedByAdmin { get; set; }
        public int OnlyAdminCanPostToWall { get; set; }
        public string ActiveStatus { get; set; }
        public string FeedID { get; set; }
        public string EventWeekName { get; set; }
        public string EventDateTime { get; set; }
        public string Went { get; set; }
        public string EventEndWeekName { get; set; }
        public string EventStartDate { get; set; }
        public string FeedChannelTitle { get; set; }
        public string FeedByContactName { get; set; }
        public string FeedByContactImage { get; set; }
        public string ScheduleDateTimeFormatforCalendar { get; set; }
        public string ExpiryDateTimeFormatforCalendar { get; set; }
        public string CoHosts { get; set; }
        public string ActivityTypeName { get; set; }
        public string IsPastEvent { get; set; }
        public string TicketLink { get; set; }
        public int IsPasswordOk { get; set; }
        public int IsPassword { get; set; }
        public int IsSaved { get; set; }
        public int ResponseCount { get; set; }
        public List<PollOptions> _PollOptions { get; set; }
        public crm_FeedLocation _crm_FeedLocation { get; set; }
        public List<EventCo_Hosts> _EventCo_Hosts { get; set; }
        public List<Feed_ObjectFilePath> _ActivityObjects { get; set; }
        public int IsResponded { get; set; }
        public int IsActivityByLoginID { get; set; }
        public int IsCohost { get; set; }
        public string OnlineDeliveryMethod { get; set; }
        public string OnlineActivityJoiningLink { get; set; }

    }

    public class EventCo_Hosts
    {
        public string ProfilePic { get; set; }
        public string FeedChannelTitle { get; set; }
        public string FeedChannelID { get; set; }
        public string Email { get; set; }
        public int status { get; set; }
        public int IsFriend { get; set; }
    }

    public class PollOptions
    {
        public string FeedChannelID { get; set; }
        public string ActivityID { get; set; }
        public string OptionID { get; set; }
        public string OptionText { get; set; }
        public string AddedbyFeedChannelID { get; set; }
        public string Winner { get; set; }
        public string ResponseCount { get; set; }
        public string ResponsePercentage { get; set; }
        public string MyResponse { get; set; }
        public string ActivityTYpeID { get; set; }
        public List<PollOptionReaction> _PollOptionReaction { get; set; }

    }

    public class PollOptionReaction
    {
        public string ActivityID { get; set; }
        public string OptionID { get; set; }
        public string ProfilePic { get; set; }
        public string FeedChannelTitle { get; set; }
        public string ResponseDateTime { get; set; }
    }


    public class Listkeys
    {
        public string Keys { get; set; }
    }
    public class ListValues
    {
        public string values { get; set; }
    }

    public class EventDetail
    {
        public List<Listkeys> _ListKeys { get; set; }
        public List<ListValues> _ListValues { get; set; }
    }
    public class ProjectDetail
    {
        public string Project { get; set; }
        public List<User> ci { get; set; }
    }
    public class User
    {
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public List<AssociateDetail> cia { get; set; }
    }
    public class AssociateDetail
    {
        public string Associate { get; set; }
        public List<SourceDetail> clt { get; set; }
    }

    public class SourceDetail
    {
        public string Source { get; set; }
    }


    public class GroupDetails
    {
        public string CreateDate { get; set; }
        public string TotalMembers { get; set; }
        public string Posts { get; set; }
        public string FeedChannelPrivacyType { get; set; }
        public string PrivacyText { get; set; }
        public string icon { get; set; }
        public string Type { get; set; }
        public string TypeID { get; set; }
        public string purpose { get; set; }
        public string Description { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string Title { get; set; }
        public string FeedChannelJoiningTypeID { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string LoginAdminRole { get; set; }
        public string Starred { get; set; }
        public int LabelCount { get; set; }
        public string LabelColor { get; set; }
        public int IsMember { get; set; }
        public int IsFollow { get; set; }
        public int IsInvited { get; set; }
        public int PendingQuestions { get; set; }
        public int AreRules { get; set; }
        public int AskAgreeToGroupRules { get; set; }
        public int OnlyAdminCanPost { get; set; }
        public bool Visible { get; set; }
        public int IsPinned { get; set; }
        public bool EditInfo { get; set; }
        public int FeedChannelID { get; set; }
        public List<GroupAdminMembers> _GroupAdminMembers { get; set; }
        public List<GroupMembers> _GroupMembers { get; set; }
        public List<GroupQuestions> _GroupQuestions { get; set; }
        public List<GroupRules> _GroupRules { get; set; }
        public crm_FeedLocation _crm_FeedLocation { get; set; }
        public List<GroupSettings> _GroupSettings { get; set; }
        public List<Privacy> _Privacy { get; set; }
        public List<GroupLocation> _GroupLocation { get; set; }
        public List<GroupSettingsNotifications> _GroupSettingsNotifications { get; set; }
    }
    public class Privacy
    {
        public string FeedChannelPrivacyType { get; set; }
        public string PrivacyText { get; set; }
        public string FeedChannelPrivacyTypeID { get; set; }
    }
    public class LocationFeedID
    {
        public string LocationFeedId { get; set; }
    }
    public class LinkedGroupsByPage
    {
        public string FeedChannelID1 { get; set; }
        public string FeedChannelID2 { get; set; }
        public string Titel1 { get; set; }
        public string Title2 { get; set; }
        public string Logo1 { get; set; }
        public string Logo2 { get; set; }
        public string GroupType1 { get; set; }
        public string GroupType2 { get; set; }
        public string Followers1 { get; set; }
        public string Followers2 { get; set; }
        public string IsJoined1 { get; set; }
        public string IsJoined2 { get; set; }

    }
    public class MediaSearchList
    {
        public string Mode { get; set; }
        public string TrackFeedID { get; set; }
        public string rowid { get; set; }
        public string ResultType { get; set; }
        public string ResultTypeID { get; set; }
        public string id { get; set; }
        public string title { get; set; }
        public string image { get; set; }
        public string Director { get; set; }
        public string Description { get; set; }
        public string Vlink { get; set; }
        public string PrimaryArtists { get; set; }
        public string Singers { get; set; }
        public string Language { get; set; }

    }
    public class MediaSearch
    {
        public string PageID { get; set; }
        public string ArtistID { get; set; }
        public string Type { get; set; }
        public string ArtistType { get; set; }
        public string ArtistPageID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string URL { get; set; }
        public string ArtistImage { get; set; }
        public string ResultTypeID { get; set; }
        public List<MediaSearchList> _MediaSearchList { get; set; }
        public List<MediaSearch> _MediaSearch { get; set; }
        public List<SingleMediaSearchList> _SingleMediaSearchList { get; set; }
        public List<SingleMediaSearch> _SingleMediaSearch { get; set; }
        public List<SingleMediaAlbum> _SingleMediaAlbum { get; set; }
        public List<SingleMediaDetails> _SingleMediaDetails { get; set; }
    }
    public class SingleMediaAlbum
    {
        public string MediaTagType { get; set; }
        public string PageID { get; set; }
        public string ArtistID { get; set; }
        public string Type { get; set; }
        public string ArtistType { get; set; }
        public string ArtistPageID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string URL { get; set; }
    }
    public class SingleMediaSearchList
    {
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public string TrackFeedID { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string TrackID { get; set; }
        public string AlbumID { get; set; }
        public string TrackTitle { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string LanguageID { get; set; }
        public string IsExplicitContent { get; set; }
        public string TrackReleaseDate { get; set; }
        public string EncryptedMediaURL { get; set; }
        public string EncryptedMediaPath { get; set; }
        public string MediaURL { get; set; }
        public string PermaURL { get; set; }
        public string Vcode { get; set; }
        public string Vlink { get; set; }
        public string Lyrics { get; set; }
        public string LabelURL { get; set; }
        public string TrackPic { get; set; }
        public string Track { get; set; }
        public string TrackOriginalAlbum { get; set; }
        public string AlbumPic { get; set; }
        public string TrackOriginalAlbumPic { get; set; }
        public string TrackSnippet { get; set; }
        public string TrackLanguage { get; set; }
        public string TrackRelDate { get; set; }
        public string TrackLyrics { get; set; }
        public string PlayDuration { get; set; }
        public string SeasonID { get; set; }
        public string WebsiteID { get; set; }
        public string FeedID { get; set; }
        public string CommentID { get; set; }
        public string FeedLikeTypeID { get; set; }
        public string FeedLikedbyContactID { get; set; }
        public string Likedatetime { get; set; }
        public string ObjectID { get; set; }
        public string FeedLikedbyFeedChannelID { get; set; }
        public string PageNo { get; set; }

    }
    public class SingleMediaSearch
    {
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string AlbumID { get; set; }
        public string AlbumURL { get; set; }
        public string AlbumImagePath { get; set; }
        public string AlbumReleaseDate { get; set; }
        public string AlbumReleaseYear { get; set; }
        public string IsMovie { get; set; }
        public string LanguageID { get; set; }
        public string Music { get; set; }
        public string AlbumCategory { get; set; }
        public string FeedChannelID { get; set; }
        public string AlbumName { get; set; }
        public string AlbumDescription { get; set; }
        public string CreationDatetime { get; set; }
        public string ObjectTypeID { get; set; }
        public string VisbilityID { get; set; }
        public string FeedID { get; set; }
        public string AlbumTypeID { get; set; }
        public string AlbumPic { get; set; }
        public string Tracks { get; set; }
        public string FeedIDforAlbumPage { get; set; }
        public string ArtistID { get; set; }
        public string Type { get; set; }
        public string ArtistType { get; set; }
        public string ArtistPageID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string URL { get; set; }
        public string ArtistImage { get; set; }
        public string PageNo { get; set; }

    }
    public class SingleMediaDetails
    {
        public string TrackFeedID { get; set; }
        public string MediaTagType { get; set; }
        public string Artists { get; set; }
        public string ArtistPics { get; set; }
        public List<ArtistDetails> _ArtistDetails { get; set; }
        public List<ArtistDetails> _ArtistPic { get; set; }
    }
    public class ArtistDetails
    {
        public List<ArtistDetails> _ArtistSetails { get; set; }
        public string Artists { get; set; }
        public string ArtistPics { get; set; }
        public string ArtistID { get; set; }

    }
    public class MusicTrending
    {
        public List<MusicTopPicks> _MusicTopPicks { get; set; }
        public List<MusicTrending> _MusicTrendingList { get; set; }
        public List<MusicRecent> _MusicRecent { get; set; }
        public List<MusicTrending> _FriendsListening { get; set; }
        public string SectionName { get; set; }
        public string SectionResultTypeID { get; set; }
        public string SectionID { get; set; }
        public string TrackFeedID { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string TrackID { get; set; }
        public string AlbumID { get; set; }
        public string TrackTitle { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string LanguageID { get; set; }
        public string IsExplicitContent { get; set; }
        public string TrackReleaseDate { get; set; }
        public string EncryptedMediaURL { get; set; }
        public string EncryptedMediaPath { get; set; }
        public string MediaURL { get; set; }
        public string PermaURL { get; set; }
        public string Vcode { get; set; }
        public string Vlink { get; set; }
        public string Lyrics { get; set; }
        public string LabelURL { get; set; }
        public string TrackPic { get; set; }
    }
    public class MusicRecent
    {
        public string AlbumName { get; set; }
        public string AlbumImage { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string AlbumID { get; set; }
        public string AlbumURL { get; set; }
        public string AlbumImagePath { get; set; }
        public string AlbumReleaseDate { get; set; }
        public string AlbumReleaseYear { get; set; }
        public string IsMovie { get; set; }
        public string LanguageID { get; set; }
        public string Music { get; set; }
        public string AlbumCategory { get; set; }
        public string PageCategoryID { get; set; }
        public string OtherLanguageIDs { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string SeasonID { get; set; }
        public string FirstSeasonAlbumID { get; set; }
    }
    public class MusicTopPicks
    {
        public string SectionName { get; set; }
        public string SectionResultTypeID { get; set; }
        public string SectionID { get; set; }
        public string TrackFeedID { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string TrackID { get; set; }
        public string AlbumID { get; set; }
        public string TrackTitle { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string LanguageID { get; set; }
        public string IsExplicitContent { get; set; }
        public string TrackReleaseDate { get; set; }
        public string EncryptedMediaURL { get; set; }
        public string EncryptedMediaPath { get; set; }
        public string MediaURL { get; set; }
        public string PermaURL { get; set; }
        public string Vcode { get; set; }
        public string Vlink { get; set; }
        public string Lyrics { get; set; }
        public string LabelURL { get; set; }
        public string TrackPic { get; set; }
        public string AlbumName { get; set; }
        public string AlbumImage { get; set; }
        public string UseAlbumID { get; set; }


    }
    public class Project_Subtype
    {
        public int HomepageTabID { get; set; }
        public int Project_subtypeid { get; set; }
        public int Project_Typeid { get; set; }
        public string Sub_Type_Name { get; set; }
        public string Sub_Type_Image { get; set; }
    }

    public class GroupLocation
    {
        public string WebsiteID { get; set; }
        public string CommunityGroupID { get; set; }
        public string CommunityGroupName { get; set; }
        public string CommunityGroupDescription { get; set; }
        public string CommunityGroupTypeID { get; set; }
        public string CreationDateTime { get; set; }
        public string ParentCommunityGroupID { get; set; }
        public string LocationFeedID { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string LocalityID { get; set; }
        public string Place { get; set; }
        public string PlaceID { get; set; }
        public string CheckedIn { get; set; }
        public string PlaceName { get; set; }

    }
    public class GroupSettingsNotifications
    {
        public string ContactFeedChannelID { get; set; }
        public string HomePageButtonID { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedChannelNotificationScopeID { get; set; }
        public string MuteHours { get; set; }
        public string MuteDateTime { get; set; }
        public string NotificationPurposeID { get; set; }

    }
    public class GroupSettings
    {
        public List<GroupLocation> _GroupLocation { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedChannelColour { get; set; }
        public string MemberApproval { get; set; }
        public string MemberApprovalby { get; set; }
        public string AutoJoinLocation { get; set; }
        public string PlaceID { get; set; }
        public string AutoJoinMemberFriends { get; set; }
        public string AutoJoinExistingFacebookMembers { get; set; }
        public string Membership_age { get; set; }
        public string PagesJoining { get; set; }
        public string Feedby { get; set; }
        public string FeedApproval { get; set; }
        public string InAppNotification { get; set; }
        public string MemberRequestNotification { get; set; }
        public string PushNotifications { get; set; }
        public string PostTopics { get; set; }
        public string Mentorship { get; set; }
        public string MentorshipTopicID { get; set; }
        public string Watchparty { get; set; }
        public string WatchPartyby { get; set; }
        public string AskAgreeToGroupRules { get; set; }
    }

    public class GroupAdminMembers
    {
        public string WebsiteID { get; set; }
        public string WorkTeamID { get; set; }
        public string MemberID { get; set; }
        public string MemberRole { get; set; }
        public string ReportingToMemberID { get; set; }
        public string ReportingToMemberRole { get; set; }
        public string FeedChannelParticipantStatusID { get; set; }
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string ProfilePic { get; set; }
        public string JoiningDateTime { get; set; }
        public string EducationDetails { get; set; }
        public string IsFriend { get; set; }
        public string applicant_id { get; set; }
        public string admincontactfeedchannelid { get; set; }
        public string AdminRole { get; set; }
        public string AdminroleDescription { get; set; }
        public string MutualFriends { get; set; }
        public string IsSelf { get; set; }
        public string Invited { get; set; }
        public string Blocked { get; set; }
        public string Resigned { get; set; }
        public string Removed { get; set; }
        public string Active { get; set; }
        public string Muted { get; set; }
        public string Leftt { get; set; }
        public string FeedChannel_ID { get; set; }
        public string TagXCoordinate { get; set; }
        public string TagYCoordinate { get; set; }


    }
    public class GroupMembers
    {
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string ProfilePic { get; set; }
        public string JoiningDateTime { get; set; }
        public string applicant_id { get; set; }
    }

    public class Album_types
    {
        public List<Album_types> _Album_types { get; set; }
        public string AlbumTypeID { get; set; }
        public string AlbumTypes { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string AlbumTypeName { get; set; }
    }
    public class MediaLikes
    {
        public string MediaLike { get; set; }
    }
    public class ArtistTypes
    {
        public List<ArtistTypes> _ArtistTypes { get; set; }
        public string MediaTagTypeID { get; set; }
        public string MediaTagType { get; set; }
        public string ParentTagTypeID { get; set; }
    }
    public class GenresMedia
    {
        public string PageID { get; set; }
        public string MediaTagValueID { get; set; }
        public string MediaTagValue { get; set; }
        public string MediaTagTypeID { get; set; }
    }
    public class ArtistMedia
    {
        public string PageID { get; set; }
        public string ArtistID { get; set; }
        public string Type { get; set; }
        public string ArtistType { get; set; }
        public string ArtistPageID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string URL { get; set; }
        public string PageNo { get; set; }
    }
    public class LanguageMedia
    {
        public List<LanguageMedia> _LanguageMedia { get; set; }
        public string Languageid { get; set; }
        public string Description { get; set; }
    }
    public class ContactReligion
    {
        public List<Contact_Detail> _Contact_Detail { get; set; }
        public List<Religion> _Religion { get; set; }
        public List<CastInReligions> _CastInReligions { get; set; }
        public List<SubCasteReligion> _SubCasteReligion { get; set; }
        public List<DietTypes> _DietTypes { get; set; }
        public List<Employment> _Employment { get; set; }
        public List<MaritalStatus> _MaritalStatus { get; set; }

    }
    public class Religion
    {
        public string ReligionID { get; set; }
        public string ReligionDescription { get; set; }
        public string SortOrder { get; set; }
    }
    public class CastInReligions
    {
        public string ReligionID { get; set; }
        public string CastID { get; set; }
        public string CastDescription { get; set; }
    }
    public class SubCasteReligion
    {
        public string ReligionID { get; set; }
        public string CasteID { get; set; }
        public string SubCasteID { get; set; }
        public string SubCasteDescription { get; set; }
    }
    public class DietTypes
    {
        public string DietTypeID { get; set; }
        public string DietType { get; set; }
    }
    public class Employment
    {
        public string EmploymentClassID { get; set; }
        public string EmploymentClass { get; set; }
    }
    public class MaritalStatus
    {
        public string RelationshipStatusID { get; set; }
        public string RelationshipStatus { get; set; }
    }
    public class Contact_Detail
    {
        public string AutoId { get; set; }
        public string ContactID { get; set; }
        public string ReligionID { get; set; }
        public string CasteID { get; set; }
        public string SubCasteID { get; set; }
        public string DietID { get; set; }
        public string ReligionDescription { get; set; }
        public string CastDescription { get; set; }
        public string SubCasteDescription { get; set; }
        public string DietType { get; set; }

    }
    public class Media_Details
    {
        public List<ArtistTypes> _ArtistTypes { get; set; }
        public List<ArtistMedia> _ArtistMedia { get; set; }
        public List<MediaTrack> _MediaTrack { get; set; }
        public List<AudioBitRate> _AudioBitRate { get; set; }
        public List<SpotLightMedia> _SpotLightMedia { get; set; }
        public List<SpotLightMediaList> _SpotLightMediaList { get; set; }
        public List<AlbumMedia> _AlbumMedia { get; set; }
        public List<AlbumMedia> _PlayListMedia { get; set; }
        public List<GenresMedia> _GenresMedia { get; set; }
    }
    public class AudioBitRate
    {
        public string BitrateID { get; set; }
        public string BitrateDescription { get; set; }
        public string StreamType { get; set; }
    }
    public class AlbumMedia
    {
        public string ArtistID { get; set; }
        public string FeedChannelID { get; set; }
        public string AlbumID { get; set; }
        public string AlbumName { get; set; }
        public string AlbumDescription { get; set; }
        public string CreationDatetime { get; set; }
        public string ObjectTypeID { get; set; }
        public string VisbilityID { get; set; }
        public string FeedID { get; set; }
        public string AlbumTypeID { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string AlbumURL { get; set; }
        public string AlbumImagePath { get; set; }
        public string AlbumReleaseDate { get; set; }
        public string AlbumReleaseYear { get; set; }
        public string IsMovie { get; set; }
        public string LanguageID { get; set; }
        public string Music { get; set; }
        public string AlbumCategory { get; set; }
        public string PageCategoryID { get; set; }
        public string OtherLanguageIDs { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string SeasonID { get; set; }
        public string FirstSeasonAlbumID { get; set; }
        public string language { get; set; }
        public string PageNo { get; set; }
        public string MediaTagType { get; set; }
        public string Artists { get; set; }
        public List<SeasonMedia> _SeasonMedia { get; set; }
        public List<MediaTrack> _MediaTrackSingle { get; set; }
        public List<AlbumMedia> _AlbumMedia2 { get; set; }

    }
    public class SeasonMedia
    {
        public string ArtistID { get; set; }
        public string FeedChannelID { get; set; }
        public string AlbumID { get; set; }
        public string AlbumName { get; set; }
        public string AlbumDescription { get; set; }
        public string CreationDatetime { get; set; }
        public string ObjectTypeID { get; set; }
        public string VisbilityID { get; set; }
        public string FeedID { get; set; }
        public string AlbumTypeID { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string AlbumURL { get; set; }
        public string AlbumImagePath { get; set; }
        public string AlbumReleaseDate { get; set; }
        public string AlbumReleaseYear { get; set; }
        public string IsMovie { get; set; }
        public string LanguageID { get; set; }
        public string Music { get; set; }
        public string AlbumCategory { get; set; }
        public string PageCategoryID { get; set; }
        public string OtherLanguageIDs { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string SeasonID { get; set; }
        public string FirstSeasonAlbumID { get; set; }
        public string MediaTagType { get; set; }
        public string Artists { get; set; }

        public List<SeasonMedia> _SeasonMedia2 { get; set; }
    }
    public class SpotLightMedia
    {
        public List<SpotLightMediaList> _SpotLightMediaList { get; set; }
        public string PageID { get; set; }
        public string SectionID { get; set; }
        public string AlbumName { get; set; }
        public string AlbumImage { get; set; }
        public string TrackTitle { get; set; }
        public string TrackPic { get; set; }
        public string AlbumID { get; set; }
        public string SeasonID { get; set; }
        public string TrackID { get; set; }
        public string SectionResultTypeID { get; set; }
    }
    public class SpotLightMediaList
    {
        public string PageID { get; set; }
        public string SectionID { get; set; }
        public string SectionName { get; set; }
        public string SortOrder { get; set; }
        public string SectionResultTypeID { get; set; }
        public string Active { get; set; }
        public string FeedID { get; set; }
        public string SpotlightType { get; set; }
        public string SectionImage { get; set; }
    }
    public class MediaTrack
    {
        public string ArtistID { get; set; }
        public string TrackFeedID { get; set; }
        public string PageID { get; set; }
        public string FeedAlbumID { get; set; }
        public string TrackID { get; set; }
        public string AlbumID { get; set; }
        public string TrackTitle { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string LanguageID { get; set; }
        public string IsExplicitContent { get; set; }
        public string TrackReleaseDate { get; set; }
        public string EncryptedMediaURL { get; set; }
        public string EncryptedMediaPath { get; set; }
        public string MediaURL { get; set; }
        public string PermaURL { get; set; }
        public string Vcode { get; set; }
        public string Vlink { get; set; }
        public string Lyrics { get; set; }
        public string LabelURL { get; set; }
        public string SeasonID { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string ObjectID { get; set; }
        public string InsertDateTime { get; set; }
        public string ContributorFeedChannelID { get; set; }
        public string TrackPic { get; set; }
        public string TrackSnippet { get; set; }
        public string TrackLanguage { get; set; }
        public string TrackRelDate { get; set; }
        public string PlayDuration { get; set; }
        public string TrackLyrics { get; set; }
        public string PageNo { get; set; }
        public string MediaTagType { get; set; }
        public string Artists { get; set; }
        public string ArtistPics { get; set; }
        public string AudioBitrateID { get; set; }
        public string VideoBitRateID { get; set; }
        public string VideoResolutionID { get; set; }
        public List<MediaTrack> _ArtistDetail { get; set; }
        public List<MediaTrack> _MediaTrackSingle2 { get; set; }
        public List<Feed_ObjectFilePath> _FeedObjectFilePath { get; set; }
    }
    public class Feed_Reactions
    {
        public string FeedID { get; set; }
        public string FeedLikeTypeID { get; set; }
        public string FeedLikeIcon { get; set; }
        public string FeedLikeDescription { get; set; }
        public string likecount { get; set; }
    }

    public class Feed_Likes
    {
        public List<Feed_Likes> _Feed_Like_Icons { get; set; }
        public List<Feed_Likes> _Like { get; set; }
        public string WebsiteID { get; set; }
        public string FeedID { get; set; }
        public string CommentID { get; set; }
        public string ObjectID { get; set; }
        public string FeedLikeTypeID { get; set; }
        public string FeedLikedbyContactID { get; set; }
        public string FeedLikedbyEnitytTyoeID { get; set; }
        public string FeedLikedbyEnitytID { get; set; }
        public string Likedatetime { get; set; }
        public string Contact_ProfilePic { get; set; }
        public string Contact_Name { get; set; }
        public string FeedLikeIcon { get; set; }
        public string FeedLikeDescription { get; set; }
        public string likecount { get; set; }

    }

    public class Feed_Like_Reactions
    {
        public string vLikeCount { get; set; }
        public string vCommentsCount { get; set; }
        public string vShareCount { get; set; }
        public string vSeenCount { get; set; }
        public int LikeCount { get; set; }
        public int Viewcount { get; set; }
        public int CommentsCount { get; set; }
        public int ShareCount { get; set; }
        public int SeenCount { get; set; }
        public string ShortLikeCount { get; set; }
        public string ShortCommentsCount { get; set; }
        public string ShortShareCount { get; set; }
        public string ShortSeenCount { get; set; }
        public string MyLikeTypeID { get; set; }
        public string MyLiketypeDescription { get; set; }
        public string MyLiketypeIcon { get; set; }
        public string FeedID { get; set; }
        public string ObjectID { get; set; }
        public string ExceptFriendList { get; set; }
        public string SpecificFriendList { get; set; }
        public string CustomListID { get; set; }
        public List<FeedLikeTypes> _FeedLikeTypes { get; set; }
    }

    public class FeedLikeTypes
    {
        public string FeedLikeTypeID { get; set; }
        public string FeedLikeDescription { get; set; }
        public string FeedLikeIcon { get; set; }
    }
    public class PageCommunity
    {
        public string VisitorImagePath { get; set; }

    }
    public class RolesMember
    {
        public string RoleID { get; set; }
        public string WebsiteID { get; set; }
        public string RoleDescription { get; set; }
        public string CompanyID { get; set; }
    }
    public class WorkTeamMembers
    {
        public string WebsiteID { get; set; }
        public string WorkTeamID { get; set; }
        public string MemberID { get; set; }
        public string MemberRole { get; set; }
        public string ReportingToMemberID { get; set; }
        public string ReportingToMemberRole { get; set; }
        public string FeedChannelParticipantStatusID { get; set; }
        public string JoiningDateTime { get; set; }
        public string RoleLevel { get; set; }
        public string MemberFeedChannelID { get; set; }
        public string ReportingToMemberFeedChannelID { get; set; }
        public string MemberTItle { get; set; }
        public string MemberPic { get; set; }
        public string ReportingToMemberTItle { get; set; }
        public string MemberRoleID { get; set; }
        public string ReportingToMemberRoleID { get; set; }
    }
    public class CreateBusinessPageGoogle
    {
        public string NewFeedChannelID { get; set; }
        public string CHSRWAID { get; set; }
        public string PageFeedID { get; set; }


    }
    public class Related_Participants
    {
        public string FeedChannelPageID { get; set; }
        public string PageName { get; set; }
        public string FeedID { get; set; }
        public string Banner { get; set; }
        public string Logo { get; set; }
        public string FeedChannelID { get; set; }
        public string PageType { get; set; }
        public string PageCategory { get; set; }
        public string IsLike { get; set; }
    }
    public class CalEmi
    {
        public string Sr_No { get; set; }
        public string vEMI { get; set; }
        public string vTotalInterest { get; set; }
        public string EMIID { get; set; }
        public string EMI { get; set; }
        public string Year { get; set; }
        public string Month { get; set; }
        public string Principal { get; set; }
        public string Interest { get; set; }
        public string BalancePrincipal { get; set; }
        public string TotalInterest { get; set; }
        public string ExtraPrincipalPaid { get; set; }
        public string FinalTotalInterest { get; set; }
        public int ID { get; set; }
        public float TENOR { get; set; }
        public string InterestSaved { get; set; }
        public string TenorSaved { get; set; }
        public string FormatInterestSaved { get; set; }
        public string New_Emi { get; set; }
        public string Current_Emi { get; set; }
        public string type { get; set; }
    }
    public class location_search
    {
        public string CountryID { get; set; }
        public string StateID { get; set; }
        public string CityID { get; set; }
        public string RegionID { get; set; }
        public string LocalityID { get; set; }
        public string PlaceName { get; set; }
        public string PlaceID { get; set; }
        public string PlaceType { get; set; }
        public string CityName { get; set; }
        public string LocalityName { get; set; }

        public string LocationTypeID { get; set; }

        public string TimeZoneName { get; internal set; }
        public string longitude { get; internal set; }
        public string latitude { get; internal set; }
    }
    public class Feed_Comments
    {
        public List<Feed_Comments> _List_Feed_Comments { get; set; }
        public string WebsiteID { get; set; }
        public string FeedID { get; set; }
        public string CommentID { get; set; }
        public string ReplytoCommentID { get; set; }
        public string CommentByContactID { get; set; }
        public string CommentbyFeedChannelID { get; set; }
        public string CommentByEntityTypeID { get; set; }
        public string CommentByEntityID { get; set; }
        public string Comment { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string FeedObjectType { get; set; }
        public string ObjectFilePath { get; set; }
        public string CommentDatetime { get; set; }
        public string Contact_ProfilePic { get; set; }
        public string Contact_Name { get; set; }
        public string Like_Count { get; set; }
        public string MyLikeTypeID { get; set; }
        public string MyLiketypeDescription { get; set; }
        public string MyLiketypeIcon { get; set; }
        public int IsMyComment { get; set; }
        public List<CommentsLike> _CommentsLike { get; set; }
        public List<FeedLikeTypes> _FeedLikeTypes { get; set; }

    }

    public class LiveComments
    {
        public string CommentID { get; set; }
        public string FeedID { get; set; }
        public string HtmlString { get; set; }
    }

    public class CommentsLike
    {
        public string CommentID { get; set; }
        public string ObjectID { get; set; }
        public string FeedLikeTypeID { get; set; }
        public string likecount { get; set; }
        public string LikeIcons { get; set; }
        public string FeedLikedbyContactID { get; set; }
    }

    public class Feed_By
    {
        public string FeedBy_ID { get; set; }
        public string FeedByDescription { get; set; }
        public string FeedChannelID { get; set; }
    }

    public class crm_feed_Communication_settings
    {
        public string RingToneTime { get; set; }
        public string AudioReceiverRingTone { get; set; }
        public string VideoReceiverRingTone { get; set; }
        public string AudioDiallerRingTone { get; set; }
        public string VideoDiallerRingTone { get; set; }
        public string MaxUsersonP2PVideo { get; set; }
        public string MaxUsersonP2PAudio { get; set; }

    }

    public class EntityList
    {
        public List<EntityList> _List_EntityList { get; set; }

        public string PageID { get; set; }
        public string CompanyName { get; set; }
        public string Logo { get; set; }
        public string Company_ID { get; set; }
        public string EntityName { get; set; }
        public string EntityLogo { get; set; }
        public string EntityTypeID { get; set; }
        public string EntityID { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string CanEdit { get; set; }
        public string RoleDescription { get; set; }

    }
    public class Integrations
    {
        public string FromDateTime { get; set; }
        public string LookBackPeriod { get; set; }
        public string PageID { get; set; }
        public string AssociateFeedChannelID { get; set; }
        public string AssociateName { get; set; }
        public string AssociatePic { get; set; }
        public string AppIcon { get; set; }
        public string App_id { get; set; }
        public string App_Name { get; set; }
        public string Authorization_string { get; set; }
        public string AppURL { get; set; }
        public string AppTypeID { get; set; }
        public string AppType { get; set; }
        public string SocialMediaTypeID { get; set; }
        public string Social_Media_Name { get; set; }
        public string AppAccountID { get; set; }
        public string App_ID { get; set; }
        public string AppMediaAccountID { get; set; }
        public string AppMediaADID { get; set; }
        public string Description { get; set; }
        public string AccountNumber { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Active { get; set; }
        public string Accesstoken { get; set; }
        public string nextrundatetime { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string FrequencyInMinutes { get; set; }
        public string appurl { get; set; }
        public string Frequencyinmin { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public string App_ProjectId { get; set; }
        public string Project_Id { get; set; }
        public string LastRundateTime { get; set; }
        public string ToDateTime { get; set; }
        public string FBConversionApiToken { get; set; }
        public string FBPixelID { get; set; }
        public string AccountID { get; set; }
        public string ProjectName { get; set; }
        public string Count { get; set; }
        public string ListingCount { get; set; }
        public string Mobile { get; set; }
        public string Created_Date { get; set; }
        public List<Integrations> _APP_Listigs { get; set; }
        public List<Integrations> _APP_Details { get; set; }
    }
    public class loginprofilepic
    {
        public string pic { get; set; }
        public string DOB { get; set; }
        public string picwithoutcdn { get; set; }
    }
    public class GroupInvitedMembers
    {
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string ProfilePic { get; set; }
        public string JoiningDateTime { get; set; }
        public string applicant_id { get; set; }
    }

    public class GroupBlockedMembers
    {
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string ProfilePic { get; set; }
        public string JoiningDateTime { get; set; }
        public string applicant_id { get; set; }
    }


    public class ShareLinkRecord
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string website { get; set; }
        public string post_url { get; set; }
        public string WebsiteName { get; set; }
        public List<ShareLinkImages> _ShareLinkImages { get; set; }
    }

    public class ShareLinkImages
    {
        public string Images { get; set; }
    }

    public class SharedLinkRecord
    {
        public string LinkID { get; set; }
        public string WebsiteURL { get; set; }
        public string LinkURL { get; set; }
        public string LinkTitle { get; set; }
        public string LinkDescription { get; set; }
        public string LinkImagePath { get; set; }
        public string Blocked { get; set; }
        public string WebsiteName { get; set; }
        public string SharedFirst { get; set; }
        public string FeedID { get; set; }
        public string WebsiteID { get; set; }
        public string FeedChannelPageID { get; set; }
        public string FeedChannelPageTypeID { get; set; }
        public string FeedChanelLegalEntityTypeID { get; set; }
        public string FeedChannelLegalEntityID { get; set; }
        public string PageName { get; set; }
        public string PageDescription { get; set; }
        public string PageFolder { get; set; }
        public string PageWebsite { get; set; }
        public string CreationDateTime { get; set; }
        public string PageVisible { get; set; }
        public string ParentPageID { get; set; }
        public string FeedChannelID { get; set; }
        public string PageTemplateID { get; set; }
        public string PhysicalLocation { get; set; }
        public string AppointmentInvitation { get; set; }
        public string TravelToCustomers { get; set; }
        public string OnlineGoodsServices { get; set; }
        public string PhysicalAddress { get; set; }
        public string WebsiteAddress { get; set; }
        public string LocationFeedID { get; set; }
        public string PageLogo { get; set; }
        public List<SharedLinkRecord> _List_SharedLinkRecord { get; set; }
        public WebShare_Info _WebShare_Info { get; set; }

    }


    public class WebShare_Info
    {
        public List<FriendsImages> List { get; set; }
        public string ShareText { get; set; }
    }

    public class Currency
    {
        public string Symbol { get; set; }
        public string currency { get; set; }
        public string name { get; set; }
    }

    public class Crm_ActivityType
    {
        public string FeedActivityTypeID { get; set; }
        public string FeedActivityType { get; set; }
        public string FeedActivityTypeDescription { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string FeedActivityTypeIcon { get; set; }
        public string OnlineEvent { get; set; }
    }
    public class AdAccounts
    {
        public string AdAccountID { get; set; }
        public string AdAccountFeedChannelID { get; set; }
        public string AdAccountEntityTypeID { get; set; }
        public string AdAccountEntityID { get; set; }
        public string ResponseCallBackURL { get; set; }
        public string Active { get; set; }
        public string OXYZENLead { get; set; }
        public string AdAccountName { get; set; }
    }
    public class AdCampaigns
    {
        public string AdCampaignID { get; set; }
        public string CampaignName { get; set; }
        public string CampaignCreationDateTime { get; set; }
        public string Active { get; set; }
        public string AdAccountID { get; set; }
        public string AdCampaignByFeedChannelID { get; set; }
        public string AdCampaignAudienceID { get; set; }

    }
    public class AdResponseButtons
    {
        public string AdResponseButtonID { get; set; }
        public string ButtonName { get; set; }
    }

    public class VedioFeeds
    {
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public List<VedioFeedCount> _VedioFeedCount { get; set; }
        public List<VedioFeeds> _VedioFeeds { get; set; }
        public List<FeedLikeTypes> _LikeIcons { get; set; }
        public string FeedObjectType { get; set; }
        public string ObjectID { get; set; }
        public string ObjectPath { get; set; }
        public string PlayDuration { get; set; }
        public string LikeCount { get; set; }
        public string CommentsCount { get; set; }
        public string SeenCount { get; set; }
        public string ObjectLikeCount { get; set; }
        public string ObjectCommentsCount { get; set; }
        public string FeedDateTime { get; set; }
        public string LikeIcons { get; set; }
        public string vCommentsCount { get; set; }
        public string vShareCount { get; set; }
        public string vLikeCount { get; set; }
        public string vSeenCount { get; set; }
        public string FeedID { get; set; }
        public string FeedText { get; set; }
        public string PageID { get; set; }
        public string AlbumID { get; set; }
        public string AlbumName { get; set; }
        public string VideoImagePath { get; set; }

    }
    public class VedioFeedCount
    {
        public string ObjectsCount { get; set; }
    }
    public class AdSets
    {
        public List<AdSets> _AdSets { get; set; }
        public List<AdSetsAgents> _AdSetsAgents { get; set; }
        public string AdSetID { get; set; }
        public string AdCampaignID { get; set; }
        public string AdSetName { get; set; }
        public string Currency { get; set; }
        public string Budget { get; set; }
        public string DailyBudget { get; set; }
        public string AdSetCreationDateTime { get; set; }
        public string Active { get; set; }
        public string EntityReferenceID { get; set; }
        public string AdAccountID { get; set; }
        public string AdSetbyFeedChannelID { get; set; }

    }
    public class AdSetsAgents
    {
        public string AdSetID { get; set; }
        public string CRMAssociateFeedChannelID { get; set; }
        public string LastAttendedDateTime { get; set; }

    }

    public class AdAds
    {
        public string AdID { get; set; }
        public string AdCampaignID { get; set; }
        public string AdSetID { get; set; }
        public string AdName { get; set; }
        public string FeedID { get; set; }
        public string AdResponseButtonID { get; set; }
        public string AdbyFeedChannelID { get; set; }
        public string AdImpressions { get; set; }
        public string AdCreationDateTime { get; set; }
        public string Active { get; set; }
        public string LastImpressionDatetime { get; set; }
        public string AdAccountID { get; set; }

    }
    public class AdCampaign_Audience
    {
        public string ByFeedChannelID { get; set; }
        public string AudienceID { get; set; }
        public string CountryID { get; set; }
        public string StateID { get; set; }
        public string CityID { get; set; }
        public string RegionID { get; set; }
        public string LocalityID { get; set; }
        public string AdCampaignID { get; set; }
        public string AudienceName { get; set; }
        public string SystemCreated { get; set; }
        public string AgeFrom { get; set; }
        public string AgeTo { get; set; }
        public string GenderIDList { get; set; }
        public string UpdatedOn { get; set; }

    }
    public class UserPreferences
    {
        public List<Feed_By> _List_Feed_By { get; set; }
        public string LoginID { get; set; }
        public string FeedByID { get; set; }
        public string FeedByDescription { get; set; }
        public string LastUsedMediaButtonID { get; set; }
        public string LastUsedActivityButtonID { get; set; }
        public string LastUsedMediaButton { get; set; }
        public string LastUsedActivityButton { get; set; }
        public string LastUsedListingButtonID { get; set; }
        public string LastUsedListingButton { get; set; }
        public string LastUsedListingCategoryID { get; set; }
        public string LastUsedListingCategory { get; set; }
        public string LastUsedListingTopicID { get; set; }
        public string LastUsedVisibilityID { get; set; }
        public string MessageWallPaperColorCode { get; set; }
        public string SelfMessageColorCode { get; set; }
        public string OtherMessageColorCode { get; set; }
        public string NotificationonrelevantActivities { get; set; }
        public string ListingFeedChannelID { get; set; }
        public string ListingFeedChannelTitle { get; set; }
        public string ListingFeedChannelLogo { get; set; }
        public string LastUsedNewsViewTypeID { get; set; }
        public string LastUsedEntityFeedChannelID { get; set; }
        public string LastUsedFolderID { get; set; }
        public int NotificationCount { get; set; }
        public List<ParticipantCounts> _ParticipantCounts { get; set; }
    }
    public class ParticipantCounts
    {
        public string ParticipantTypeID { get; set; }
        public string Count { get; set; }
    }

    public class ReportingReason
    {
        public string FeedReportReasonID { get; set; }
        public string FeedReportReasonText { get; set; }
    }

    public class Crm_FeedChannel_Wallpaper
    {
        public string FeedChannelID { get; set; }
        public string WallPaperTypeID { get; set; }
        public string ColorCode { get; set; }
        public string ImageFilePath { get; set; }
        public string LastUpdateDateTime { get; set; }
        public string FeedID { get; set; }
        public string WallpaperType { get; set; }
    }

    public class FeedLabel
    {
        public string FeedLabelID { get; set; }
        public string FeedLabelGroupID { get; set; }
        public string FeedLabelText { get; set; }
        public string FeedLabelColorCode { get; set; }
        public string FeedLabelType { get; set; }
        public string AddedbyFeedChannelID { get; set; }
        public string Count { get; set; }


        public string Amount { get; set; }
        public string Currency { get; set; }

    }
    public class AllChatMedia
    {
        public string feedid { get; set; }
        public string ObjectID { get; set; }
        public string ObjectSourceID { get; set; }
        public string ObjectLink { get; set; }
        public string FileSize { get; set; }
        public string PeriodDisplay { get; set; }
        public string FeedobjectType { get; set; }
        public string MediaobjectType { get; set; }
        public string Extension { get; set; }
        public string FileName { get; set; }
        public string PDuration { get; set; }
        public string FeedByContactName { get; set; }
        public string TimeOfPost { get; set; }
    }


    public class MuteNotification
    {
        public string FeedChannelNotificationScopeID { get; set; }
        public string StatusUpto { get; set; }
    }

    public class PageType
    {
        public string FeedChannelPageTypeID { get; set; }
        public string FeedChannelPageType { get; set; }
    }

    public class PageCategories
    {
        public string FeedChannelPageCategoryID { get; set; }
        public string FeedChannelPageCategory { get; set; }
        public string FeedChannelPageTypeID { get; set; }
    }

    public class GroupCategories
    {
        public string CategoryID { get; set; }
        public string CategoryDescription { get; set; }
        public string CommunitygrouptypeID { get; set; }
    }

    public class HashTags
    {
        public string HashTag { get; set; }
        public string HashTagID { get; set; }
        public string PageNo { get; set; }
        public int Count { get; set; }
        public int status { get; set; }
        public int FeedID { get; set; }
        public string HashTagClassID { get; set; }
        public string FeaturedHashTagImage { get; set; }
        public string FeedText { get; set; }
        public int TotalHashTag { get; set; }
    }
    public class Log_Activity
    {
        public List<Log_Activity> _Log_Activity { get; set; }
        public string LogByFeedChannelID { get; set; }
        public string LogActivityTypeID { get; set; }
        public string ParticipantTypeID { get; set; }
        public string FeedChannelID { get; set; }
        public string ActivityText { get; set; }
        public string LogDateTime { get; set; }
        public string LogDate { get; set; }

    }
    public class BindQuestionsjob
    {
        public string CommunityGroupID { get; set; }
        public string QuestionID { get; set; }
        public string Question { get; set; }
        public string ReplyTypeID { get; set; }
        public string ReplyChoiceList { get; set; }

    }
    public class MHDFilter
    {
        public List<MHDFilter> _MHDFilter { get; set; }
        public string Radius { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string EntityTypeID { get; set; }
        public string EntityID { get; set; }
        public string ContactID { get; set; }
        public string PurchaseHorizonID { get; set; }
        public string Currency { get; set; }
        public string AreaUnit { get; set; }
        public string DealExpiryDate { get; set; }
        public string ShareMobileNoWithSeller { get; set; }
        public string ShareEmailWithSeller { get; set; }
        public string AreaType_ID { get; set; }
        public string FeedChannelID { get; set; }
        public string DeveloperAgencyFeedChannelID { get; set; }
        public string fParameter1 { get; set; }
        public string fParameter2 { get; set; }
        public string UpdateMode { get; set; }
        public string MHDID { get; set; }
        public string FilterParameterID { get; set; }
        public string Parameter1 { get; set; }
        public string Parameter2 { get; set; }
    }
    public class InteractionDetails
    {
        public int project_id { get; set; }
        public int Interactiontype { get; set; }
        public int Interactioncount { get; set; }
    }
    public class PropertyDocuments
    {
        public string filename { get; set; }
        public string DocumentClassID { get; set; }
        public string DocumentFileTypeGroupID { get; set; }
        public string FileType { get; set; }
        public string FileTypeImage { get; set; }
        public string KnowledgeBaseArticleClassDescription { get; set; }
        public string typeis { get; set; }
        public string KnowledgeBaseContentDescription { get; set; }
        public string Document_Name { get; set; }
        public string Documenttype { get; set; }
        public Array DocumentFile_Extension { get; set; }
        public string DocumentFile_Icon { get; set; }
        public string PropertyID { get; set; }
        public string DocumentID { get; set; }
        public string DocumentAgencyName { get; set; }
        public string PropertyDocumentType { get; set; }
        public string PropertyDocumentTypeID { get; set; }
        public string DocumentFile { get; set; }
        public string DocumentTypeID { get; set; }
        public string PropertyDocumentDescription { get; set; }
        public string OriginalAvailableforInspection { get; set; }
        public string PlotApartmentUnitNumber { get; set; }
        public string DocUrl { get; set; }
    }
    public class List_PlotDetails
    {

    }
    public class List_PlotConstruction
    {
        public string PlotApartmentUnitNumber { get; set; }
        public string FloorNumber { get; set; }
        public string Description { get; set; }
        public string AreaType { get; set; }
        public string SpaceLength { get; set; }
        public string SpaceWidth { get; set; }
        public string SpaceArea { get; set; }
        public string AreaWeightage { get; set; }
        public string SaleArea { get; set; }
        public string AutoId { get; set; }
        public string PropertyId { get; set; }
        public string FlatAreaUnit { get; set; }
        public string SumSpaceArea { get; set; }
        public string SumSaleArea { get; set; }
        public string LengthUnit { get; set; }
        public string LandArea { get; set; }
        public string AreaID { get; set; }
        public string AreaTypeID { get; set; }
        public string ProjectAreaTypeID { get; set; }
        public string Partof { get; set; }
        public string AreaTypeIcon { get; set; }
        public string SortOrder { get; set; }
    }
    public class RentChargeUtility
    {
        public string TransactionID { get; set; }
        public string RentStructureID { get; set; }
        public string RentLayoutID { get; set; }
        public string ParentRentLayoutID { get; set; }
        public string RentPartName { get; set; }
        public string Currency { get; set; }
        public string Level { get; set; }
        public string ExpectedRentPerUnit { get; set; }
        public string SecurityDepositAmount { get; set; }
        public string OnboardingChargesEstimate { get; set; }
        public string RentPeriodicityID { get; set; }
        public string fExpectedRentPerUnit { get; set; }
        public string fSecurityDepositAmount { get; set; }
        public string fOnboardingChargesEstimate { get; set; }
        public string fTotal { get; set; }
        public List<RentChargeUtility> _RentChargeUtility { get; set; }

        public List<RentFixedCharge> _RentFixedCharge { get; set; }
        public List<RentEstimatesCharge> _RentEstimatesCharge { get; set; }

    }
    public class RentFixedCharge
    {

        public string UtilityTypeID { get; set; }
        public string utility { get; set; }
        public string FixedAmount { get; set; }
        public string UtilityIcon { get; set; }
    }
    public class RentEstimatesCharge
    {
        public string UtilityTypeID { get; set; }
        public string utility { get; set; }
        public string ActualEstimates { get; set; }
        public string UtilityIcon { get; set; }
    }
    public class Amenities_property
    {
        public string PropertyID { get; set; }
        public string Feature_subtypeid { get; set; }
        public string FeatureCategoryID { get; set; }
        public string Feature_typeid { get; set; }
        public string SubTypeName { get; set; }
        public string Description { get; set; }
        public string Image_Path { get; set; }
        public string Sort_Order { get; set; }
        public string icon_path { get; set; }
        public string icon_path_new { get; set; }
        public string Features_catid { get; set; }
        public string Category_Name { get; set; }
        public string TypeName { get; set; }
    }
    public class ShowParkingAmenities
    {
        public string Parking_Description { get; set; }
        public string Parking_TypeID { get; set; }
        public string ParkingType { get; set; }
        public string ParkingIcon { get; set; }

    }
    public class CategoryFeedChannel
    {
        public string FeedChannelPageTypeID { get; set; }
        public string PageType { get; set; }
        public string FeedChannelPageCategoryID { get; set; }
        public string PageCategory { get; set; }
    }
    public class PrefrenceCat
    {
        public string FeedChannelID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ManageFeedChannelID { get; set; }
        public string UserListingID { get; set; }
        public string SessionStartDatetTim { get; set; }
        public string Logo { get; set; }
        public string Title { get; set; }
    }
    public class ListingStatusHomes
    {
        public string ListingStatusID { get; set; }
        public string ListingStatusDescription { get; set; }
    }
    public class ProjectAssociate
    {
        public string RecID { get; set; }
        public string Associate_ID { get; set; }
        public string AssociateFeedChannelID { get; set; }
        public string ProjectName { get; set; }
        public string Logo { get; set; }
        public string AssociateName { get; set; }
        public string Pic { get; set; }
        public string CountryCode { get; set; }
        public string AssociateMobile { get; set; }
        public string Associate_email { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string EntityName { get; set; }
        public string EntityLogo { get; set; }
    }
    public class Project_subTypesAgency
    {
        public string Project_subtypeid { get; set; }
        public string Sub_Type_Name { get; set; }
    }
    public class BadgeTypeAgency
    {
        public string AgencyBadgeTypeID { get; set; }
        public string AgencyBadgeType { get; set; }
        public string LocalitySpecific { get; set; }
        public string BadgeImage { get; set; }
    }
    public class ListingAgencyDev
    {
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public List<ListingAgencyDev> _ListingAgencyDev { get; set; }
        public string PageID { get; set; }
        public string WebsiteID { get; set; }
        public string FeedChannelPageID { get; set; }
        public string FeedChannelPageTypeID { get; set; }
        public string PageName { get; set; }
        public string PageDescription { get; set; }
        public string PageFolder { get; set; }
        public string PageWebsite { get; set; }
        public string CreationDateTime { get; set; }
        public string PageVisible { get; set; }
        public string ParentPageID { get; set; }
        public string FeedChannelID { get; set; }
        public string PageTemplateID { get; set; }
        public string PhysicalLocation { get; set; }
        public string AppointmentInvitation { get; set; }
        public string TravelToCustomers { get; set; }
        public string OnlineGoodsServices { get; set; }
        public string PhysicalAddress { get; set; }
        public string WebsiteAddress { get; set; }
        public string FeedID { get; set; }
        public string PlaceID { get; set; }
        public string LegalEntityID { get; set; }
        public string PageSlogan { get; set; }
        public string PageLogo { get; set; }
        public string PageBanner { get; set; }
        public string FeedChannelPageType { get; set; }
        public string FeedChannelPageCategory { get; set; }
        public string googlebusinesstype { get; set; }
        public string city { get; set; }
        public string Region { get; set; }
        public string Localty { get; set; }
        public string AdminContactFeedChannelID { get; set; }
        public string title { get; set; }
        public string logo { get; set; }
        public string email { get; set; }
        public string mobile_Country_Code { get; set; }
        public string mobile { get; set; }
        public string applicant_id { get; set; }
        public string CanEdit { get; set; }
        public string AvgRatingValue { get; set; }
        public string RatingByPeople { get; set; }
        public string Experience { get; set; }

        public string OperatingRegions { get; set; }
        public string BusinessSegment { get; set; }
        public string DealsIn { get; set; }
    }
    public class SingleAgencySegments
    {
        public string AgencyBusinessTypeDescription { get; set; }
        public string WorkSpace { get; set; }
        public string Space { get; set; }

    }
    public class ReraAgency
    {
        public string fvalidupto { get; set; }
        public string State_Name { get; set; }
        public string ReraRegistrationNumber { get; set; }
        public string AgencyFeedChannelID { get; set; }
        public string ReraRegistrationStateID { get; set; }
        public string RegistrationDate { get; set; }
        public string Validupto { get; set; }
        public string RegistrationCertificate { get; set; }

    }
    public class SingleAgencyDeals
    {
        public string ProjectSubtypeID { get; set; }
        public string Sub_Type_Name { get; set; }

    }
    public class SingleAgencyRegion
    {
        public List<BadgeIcon> _BadgeIcon { get; set; }

        public string region_name { get; set; }
        public string RegionID { get; set; }
        public string LocalityID { get; set; }

        public string Locality_name { get; set; }
        public string RegionBadges { get; set; }
        public string RegionBadgesIcon { get; set; }
        public string LocalityBadges { get; set; }
        public string LocalityBadgesIcon { get; set; }
    }
    public class SingleAgency
    {
        public List<SingleAgencySegments> _SingleAgencySegments { get; set; }
        public List<SingleAgencyDeals> _SingleAgencyDeals { get; set; }
        public List<SingleAgencyRegion> _SingleAgencyRegion { get; set; }
        public List<ReraAgency> _ReraAgency { get; set; }
        public string Agency_ID { get; set; }

        public string logo { get; set; }
        public string title { get; set; }
        public string PageLogo { get; set; }
        public string PageName { get; set; }
        public string FeedChannelID { get; set; }
        public string CanEdit { get; set; }
        public string AdminContactFeedChannelID { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string IsFollow { get; set; }
        public string AgencyFeedChannelID { get; set; }
        public string Lattitude { get; set; }
        public string Longitude { get; set; }
        public string AgencyProfile { get; set; }
        public string SalesPriceRangeFrom { get; set; }
        public string fSalesPriceRangeFrom { get; set; }
        public string SalesPriceRangeTo { get; set; }
        public string fSalesPriceRangeTo { get; set; }
        public string Date_Of_Induction { get; set; }
        public string State_Name { get; set; }
        public string ReraRegistrationNumber { get; set; }
        public string CompanyAddress { get; set; }
    }
    public class SingleAgeDev
    {
        public List<SingleAgeDev> _SingleAgeDev1 { get; set; }
        public List<DevProjList> _DevProjList { get; set; }

        public string CanEdit { get; set; }
        public string PageLogo { get; set; }
        public string PageName { get; set; }
        public string IsFollow { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string mobile { get; set; }
        public string AdminContactFeedChannelID { get; set; }
        public string email { get; set; }
        public string FeedChannelID { get; set; }
        public string Developer_ID { get; set; }
        public string developer_HTML_Description { get; set; }
        public string developer_logo { get; set; }
        public string Company_id { get; set; }
        public string developer_Company_Name { get; set; }
        public string Developer_Name { get; set; }
        public string developer_Establishment_year { get; set; }
        public string ManagedByTitle { get; set; }
        public string ManagedByLogo { get; set; }
        public string Total_projects { get; set; }
        public string Current_projects { get; set; }
        public string Projects_Ongoing_no { get; set; }
        public string Projects_Finished_no { get; set; }
        public string Company_Registration { get; set; }
        public string Company_Executives { get; set; }

        public string CompanyAddress { get; set; }
    }
    public class DevProjList
    {
        public string ProjectLogo { get; set; }
        public string Name { get; set; }
        public string Project_id { get; set; }
        public string FeedChannelID { get; set; }
        public string CanEdit { get; set; }
        public string title { get; set; }
        public string mobile { get; set; }
        public string logo { get; set; }
    }
    public class Taxes
    {
        public string Tag_GroupDesc { get; set; }
        public int Tax_TypeID { get; set; }
        public string TaxType_ShortName { get; set; }
        public string Tax_Name { get; set; }
        public string Payment_StageID { get; set; }
        public string PaymentStage_Description { get; set; }
        public int Rate_applied_on { get; set; }
        public int CountryID { get; set; }
        public int StateID { get; set; }
        public int Calculation_TypeID { get; set; }
        public decimal CAmount { get; set; }
        public decimal Lamount { get; set; }
        public string TAmount { get; set; }
        public string total { get; set; }
    }

    public class SaleListProject
    {
        //public SaleListProject()
        //{
        //    Amenities = new List<Amenities_property>();
        //    _Features_subtype = new List<Features_subtype>();
        //    _Features_type = new List<Features_type>();
        //    Parking = new List<Parking_Amenities>();
        //    _PropertyDocuments = new List<PropertyDocuments>();
        //    _InteractionDetails = new List<InteractionDetails>();
        //    _Propertysearch_page = new List<Propertysearch_page>();
        //    _Taxes = new List<Taxes>();
        //    _AgencyBadge = new List<AgencyBadge>();
        //}
        public List<InteractionDetails> _InteractionDetails { get; set; }
        public List<AgencyBadge> _AgencyBadge { get; set; }
        public List<Propertysearch_page> _Propertysearch_page { get; set; }
        //public List<Taxes> _Taxes { get; set; } 
        public string pageno { get; set; }

        public string SaleListingID { get; set; }
        public string Listed_On { get; set; }
        public string Search_ID { get; set; }
        public int TransactionID { get; set; }
        public int ListingTypeID { get; set; }
        public int FeedChannelID { get; set; }
        public string SaleType { get; set; }
        public string ListingByID { get; set; }
        public int Developer_ID { get; set; }
        public string Agency_ID { get; set; }
        public string Contact_ID { get; set; }
        public string Currency { get; set; }
        public string ExpectedLandAmount { get; set; }
        public string ExpectedConstructionAmount { get; set; }
        public string ExpectedTotalAmount { get; set; }
        public string TotalValue_figure { get; set; }
        public string OfferMessage { get; set; }
        public string Taxes { get; set; }
        public string Negotiable { get; set; }
        public int ListingStatusID { get; set; }
        public string ListingStartDateTime { get; set; }
        public string ListingExpiryDateTime { get; set; }
        public string ListingLastinteractionTime { get; set; }
        public string ListingActivationDateTime { get; set; }
        public string Site_Address { get; set; }
        public int City_Id { get; set; }
        public bool isgoogle { get; set; }
        public string description { get; set; }
        public string Area_Caption { get; set; }
        public string Average_Price_Caption { get; set; }
        public string Price_Caption { get; set; }
        public int Region_ID { get; set; }
        public int Locality_Id { get; set; }
        public string Bhk_Caption { get; set; }
        public string Project_Logo { get; set; }
        public string Project_id { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string full_name { get; set; }
        public string Title_Verification { get; set; }
        public List<Amenities_property> Amenities { get; set; }
        //public List<Features_subtype> _Features_subtype { get; set; }
        //public List<Features_type> _Features_type { get; set; }
        //public List<ShowParkingAmenities> _ShowParkingAmenities { get; set; }
        public int RERACarpetArea { get; set; }
        public int ExtensionArea { get; set; }
        public int TotalArea { get; set; }
        public int SaleableArea { get; set; }
        public bool TitleVerified { get; set; }
        public bool ValuationReport { get; set; }
        public bool HomeLoantoBuyer { get; set; }
        public bool ExistingHomeLoan { get; set; }
        public string PropertyTitle { get; set; }
        public string Project_subtypeid { get; set; }
        public string locality_name { get; set; }
        public string LandMark_name { get; set; }
        public string Posted_On { get; set; }
        public string Expering_On { get; set; }
        public string full_address { get; set; }
        public string config_type_name { get; set; }
        public string SaleableLandArea { get; set; }
        public string Listing_status { get; set; }
        public string Deal_status { get; set; }
        public string Developer_Logo { get; set; }
        public string Agency_Logo { get; set; }
        public string Land_Rate { get; set; }
        public string CoveredArea_Rate { get; set; }
        public string LandAreaUnit { get; set; }
        public string ConstructionAreaUnit { get; set; }
        public bool ShareEmail { get; set; }
        public bool ShareMobile { get; set; }
        public string ManagedBy { get; set; }
        public string Agency_Name { get; set; }
        public string Developer_Name { get; set; }
        public string OwnerName { get; set; }
        public int Housing_Config_ID { get; set; }
        public string Price { get; set; }
        public string ListedBy { get; set; }
        public string ListingDate { get; set; }
        public string ProjectName { get; set; }
        public string Region_name { get; set; }
        public string City_Name { get; set; }
        public string Project_Status { get; set; }
        public string Property_Status { get; set; }
        public string FurnishedStatus { get; set; }
        public string LandOwnerShiptype { get; set; }
        public string Gated_Community { get; set; }
        public string PropertyID { get; set; }
        public string Housing_Config { get; set; }
        public string Lattitude { get; set; }
        public string Longitude { get; set; }
        public string Associate_Name { get; set; }
        public string Associate_ID { get; set; }
        public string UserStatus { get; set; }
        public string profile_pic { get; set; }
        public string Floors { get; set; }
        public string Wing { get; set; }
        public int ProjectBuildings { get; set; }
        public int ProjectUnits { get; set; }
        public string Lifts { get; set; }
        public string UnitsOnFloor { get; set; }
        public string CHSName { get; set; }
        public string ConstructionCompletionDate { get; set; }
        public string Commissionpercent { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Landmark2_Name { get; set; }
        public string ViewText { get; set; }
        public string BuildingEntryDirection { get; set; }
        public string UnitEntryDirection { get; set; }
        public string Taluka { get; set; }
        public string Village { get; set; }
        public string PlotApartmentUnitNumbers { get; set; }
        public string Survey { get; set; }
        public string LandTypeDescription { get; set; }
        public string PlotShapeDescription { get; set; }
        public string PlotLocation { get; set; }
        public string LandConstructTypeDescription { get; set; }
        public string WaterAvailabilityDescription { get; set; }
        public string ElectricityAvailabilityDescription { get; set; }
        public string MonthlyMaintenance { get; set; }
        public string PropertyLongDescription { get; set; }
        public string PropertyShortDescription { get; set; }
        public string Project_Name { get; set; }
        public string Builtup_area { get; set; }
        public string AllInclusivePrices { get; set; }
        public string Property_LandArea { get; set; }
        public string Property_BuiltupArea { get; set; }
        public string Property_ExtensionArea { get; set; }
        public string Property_RERACarpetArea { get; set; }
        public string Property_CoveredArea { get; set; }
        public string BuildupArea_Rate { get; set; }
        public string RERAArea_Rate { get; set; }
        public string RERAState_Name { get; set; }
        public string RERANumber { get; set; }
        public string BookingAmount { get; set; }
        public string PropertySub_Type_Name { get; set; }
        public string CommissionText { get; set; }
        public string PreferredEditWizard { get; set; }
        public int MainProjectID { get; set; }
        public string PropertyPic { get; set; }
        public string Image_Caption { get; set; }
        public int CountPic { get; set; }
        public List<PropertyDocuments> _PropertyDocuments = new List<PropertyDocuments>();
        public string ProjectSalable_Area { get; set; }
        public string ProjectArea_UNIT { get; set; }
        public string ProjectBasic_Config_Name { get; set; }
        public string ProjectConfig_Name_Extension { get; set; }
        public string ProjectTotal_Value { get; set; }
        public int Project_Config_ID { get; set; }
        public string AreaType { get; set; }
        public string Rera_URL { get; set; }
        public string RERA_PhaseDescription { get; set; }
        public string Salelistfull_name { get; set; }
        public string property_count { get; set; }
        public int TaxGroupID { get; set; }
        public int Property_StatusID { get; set; }
    }
    public class AgencyBadge
    {
        public string AgencyBadgeType { get; set; }
        public string BadgeImage { get; set; }

    }
    public class Propertysearch_page
    {
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public int ID { get; set; }
        public int Project_id { get; set; }
        public int Photos { get; set; }
        public string ShowProjectSinglePage { get; set; }
        public string ConstructionRate { get; set; }
        public string PropertySubType { get; set; }
        public string BadgeType { get; set; }
        public string ProjectTypeID { get; set; }
        public string MinAmount { get; set; }
        public string IsRERA { get; set; }
        public string ParkingCount { get; set; }
        public string PropertyAge { get; set; }
        public string fExpectedTotalAmount { get; set; }
        public string fExpectedConstructionAmount { get; set; }
        public string FeedChannelID { get; set; }
        public string DeveloperAgencyFeedChannelID { get; set; }
        public string DeveloperAgencyName { get; set; }
        public string DeveloeprAgencyPic { get; set; }
        public string UnitRate { get; set; }
        public string Name { get; set; }
        public string ListingAreaDisplay { get; set; }
        public string glListingStatus { get; set; }
        public string ListingID { get; set; }
        public string CHSname { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string description { get; set; }
        public string Short_Desc { get; set; }
        public string Developer_Id { get; set; }
        public string BHKConfiguration { get; set; }
        public string City_Id { get; set; }
        public string Region_ID { get; set; }
        public string Locality_Id { get; set; }
        public string project_subtypeid { get; set; }
        public string Site_Address { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public int Project_Statusid { get; set; }
        public string Bhk_Caption { get; set; }
        public string Area_Caption { get; set; }
        public string Price_Caption { get; set; }
        public string ListingSince { get; set; }
        public int Buildings { get; set; }
        public int Units { get; set; }
        public DateTime Possession_Date { get; set; }
        public DateTime Launch_Date { get; set; }
        public string Website { get; set; }
        public string Project_Logo { get; set; }
        public string Display_Active { get; set; }
        public string Exclusive_Rights { get; set; }
        public string Title_Verification { get; set; }
        public string Title_PDF { get; set; }
        public string Approving_Authority { get; set; }
        public string Approval_Number { get; set; }
        public int Tax_GroupID { get; set; }
        public int Schedule_ID { get; set; }
        public string district_name { get; set; }
        public string devloper_name { get; set; }
        public string Status_Description { get; set; }
        public string region_name { get; set; }
        public string locality_name { get; set; }
        public string Sub_Type_Name { get; set; }
        public string mobile { get; set; }
        public string Average_Price_Caption { get; set; }
        public string SaleListingID { get; set; }
        public string TransactionID { get; set; }
        public string ListingTypeID { get; set; }
        public string SaleType { get; set; }
        public string ListingByID { get; set; }
        public string Developer_ID { get; set; }
        public string Agency_ID { get; set; }
        public string Contact_ID { get; set; }
        public string Currency { get; set; }
        public string ExpectedLandAmount { get; set; }
        public string ExpectedConstructionAmount { get; set; }
        public string ExpectedTotalAmount { get; set; }
        public string ExpectedTotalAmountFormated { get; set; }
        public string TotalValue_figure { get; set; }
        public string OfferMessage { get; set; }
        public string Taxes { get; set; }
        public string Negotiable { get; set; }
        public string ListingStatusID { get; set; }
        public string ListingStartDateTime { get; set; }
        public string ListingExpiryDateTime { get; set; }
        public string ListingLastinteractionTime { get; set; }
        public string ListingActivationDateTime { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string full_name { get; set; }
        public int RERACarpetArea { get; set; }
        public int ExtensionArea { get; set; }
        public string TotalArea { get; set; }
        public string SaleableArea { get; set; }
        public bool TitleVerified { get; set; }
        public bool PropertyVerified { get; set; }
        public bool ValuationReport { get; set; }
        public bool HomeLoantoBuyer { get; set; }
        public bool ExistingHomeLoan { get; set; }
        public string PropertyTitle { get; set; }
        public string Project_subtypeid { get; set; }
        public string LandMark_name { get; set; }
        public string Posted_On { get; set; }
        public string Expering_On { get; set; }
        public string full_address { get; set; }
        public string config_type_name { get; set; }
        public string SaleableLandArea { get; set; }
        public string Listing_status { get; set; }
        public string Deal_status { get; set; }
        public string Developer_Logo { get; set; }
        public string Land_Rate { get; set; }
        public string CoveredArea_Rate { get; set; }
        public string LandAreaUnit { get; set; }
        public string ConstructionAreaUnit { get; set; }
        public bool ShareEmail { get; set; }
        public bool ShareMobile { get; set; }
        public string ManagedBy { get; set; }
        public string Agency_Name { get; set; }
        public string Developer_Name { get; set; }
        public string OwnerName { get; set; }
        public int Housing_Config_ID { get; set; }
        public string Price { get; set; }
        public string ListedBy { get; set; }
        public string ListingDate { get; set; }
        public string ProjectName { get; set; }
        public string Region_name { get; set; }
        public string City_Name { get; set; }
        public string Project_Status { get; set; }
        public string Property_Status { get; set; }
        public string FurnishedStatus { get; set; }
        public string LandOwnerShiptype { get; set; }
        public string Gated_Community { get; set; }
        public int PropertyID { get; set; }
        public string Housing_Config { get; set; }
        public string Associate_Name { get; set; }
        public string Associate_ID { get; set; }
        public string UserStatus { get; set; }
        public string profile_pic { get; set; }
        public string Floors { get; set; }
        public string Wing { get; set; }
        public int ProjectBuildings { get; set; }
        public int ProjectUnits { get; set; }
        public string Lifts { get; set; }
        public string UnitsOnFloor { get; set; }
        public string CHSName { get; set; }
        public string ConstructionCompletionDate { get; set; }
        public string Commissionpercent { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Landmark2_Name { get; set; }
        public string ViewText { get; set; }
        public string BuildingEntryDirection { get; set; }
        public string UnitEntryDirection { get; set; }
        public string Taluka { get; set; }
        public string Village { get; set; }
        public string PlotApartmentUnitNumbers { get; set; }
        public string Survey { get; set; }
        public string LandTypeDescription { get; set; }
        public string PlotShapeDescription { get; set; }
        public string PlotLocation { get; set; }
        public string LandConstructTypeDescription { get; set; }
        public string WaterAvailabilityDescription { get; set; }
        public string ElectricityAvailabilityDescription { get; set; }
        public string MonthlyMaintenance { get; set; }
        public string PropertyLongDescription { get; set; }
        public string PropertyShortDescription { get; set; }
        public string Project_Name { get; set; }
        public string Builtup_area { get; set; }
        public string AllInclusivePrices { get; set; }
        public string Property_LandArea { get; set; }
        public string Property_BuiltupArea { get; set; }
        public string Property_ExtensionArea { get; set; }
        public string Property_RERACarpetArea { get; set; }
        public string Property_CoveredArea { get; set; }
        public string BuildupArea_Rate { get; set; }
        public string RERAArea_Rate { get; set; }
        public string RERAState_Name { get; set; }
        public string RERANumber { get; set; }
        public string BookingAmount { get; set; }
        public string PropertySub_Type_Name { get; set; }
        public string CommissionText { get; set; }
        public string PreferredEditWizard { get; set; }
        public int MainProjectID { get; set; }
        public string PropertyPic { get; set; }

        public int AutoID { get; set; }
        public string RentListingID { get; set; }
        public string RentStructureID { get; set; }
        public string ListingDate_Time { get; set; }
        public string ListingExpiryDate_Time { get; set; }
        public string LandPossessionDate { get; set; }
        public string ConstructionCommencementDate { get; set; }
        public string OccupationCertificateDate { get; set; }
        public string Building { get; set; }
        public string Sector { get; set; }
        public string Landmark { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Project_Config_ID { get; set; }
        public string LandArea { get; set; }
        public string FSIArea { get; set; }
        public string LandLengthUnit { get; set; }
        public string ConstructionLengthUnit { get; set; }
        public string PropertyStatusDescription { get; set; }
        public string PurchaseType { get; set; }
        public string DeveloperName { get; set; }
        public string TransactionDate { get; set; }
        public string PossessionDate { get; set; }
        public string RentPeriodicityDescription { get; set; }
        public string RentableParts { get; set; }
        public string OnboardingChargesText { get; set; }
        public string MinimumRentPeriods { get; set; }
        public string MaximumRentPeriods { get; set; }
        public string PenaltyNoticePeriods { get; set; }
        public string TerminationNoticePeriods { get; set; }
        public string TerminationText { get; set; }
        public string PetsAllowed { get; set; }
        public string VastuCompliant { get; set; }
        public string AgeRestrictions { get; set; }
        public string AgeFrom { get; set; }
        public string AgeTo { get; set; }
        public string ComplexPowerBackup { get; set; }
        public string Inverter { get; set; }
        public string GSTIncluded { get; set; }
        public string MaintenanceIncluded { get; set; }
        public string SecurityDepositMethodDescription { get; set; }
        public string SecurityDepositPeriods { get; set; }
        public string RentPayableat { get; set; }
        public string GraceDays { get; set; }
        public string rentPreodically { get; set; }
        public string Configuration { get; set; }
        public string Amount { get; set; }
        public string totalbed { get; set; }
        public string Images { get; set; }
        public string ListingByID_name { get; set; }
        public string LandAreashortUnit { get; set; }
        public string LandLengthshortUnit { get; set; }
        public string ProfilePic { get; set; }
        public int ConfigurationID { get; set; }
        public string InteractionCount_new { get; set; }
        public string InteractionCount { get; set; }
        public string InteractionCount_new_rent { get; set; }
        public string InteractionCount_rent { get; set; }
        public string property_count { get; set; }
        public int websiteID { get; set; }
        public int wishlistnameid { get; set; }
        public string WishlistName { get; set; }
        public int PrivacySetting { get; set; }
        public int WishListDetailsID { get; set; }
        public int WishListID { get; set; }
        public string TagType { get; set; }
        public string TagValue { get; set; }
        public string Propertytype { get; set; }
    }

    public class BookMarkProject
    {
        public string Project_id { get; set; }

    }
    public class RentContract
    {
        public string ListingContractTypeID { get; set; }
        public string ListingContractType { get; set; }

    }
    public class FeedChannelPages
    {

        public string ListingTitle { get; set; }
        public string name { get; set; }
        public string ContactFeedChannelID { get; set; }
        public string CustomInt1 { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string CustomNvarchar1 { get; set; }
        public string StockUnitID { get; set; }
        public string ListingCategory { get; set; }
        public string WebsiteID { get; set; }
        public string FeedChannelPageID { get; set; }
        public string FeedChannelPageTypeID { get; set; }
        public string FeedChanelLegalEntityTypeID { get; set; }
        public string FeedChannelLegalEntityID { get; set; }
        public string PageName { get; set; }
        public string SearchID { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string PageDescription { get; set; }
        public string PageFolder { get; set; }
        public string PageWebsite { get; set; }
        public string CreationDateTime { get; set; }
        public string PageVisible { get; set; }
        public string ParentPageID { get; set; }
        public string FeedChannelID { get; set; }
        public string PageTemplateID { get; set; }
        public string FeedChannelPageType { get; set; }
        public string FeedChannelPageTemplatesID { get; set; }
        public string FeedChannelPageTemplates { get; set; }
        public string TabGroupID { get; set; }
        public string ButtonGroupID { get; set; }
        public string TemplateImage { get; set; }
        public string TemplateDescription { get; set; }
        public int IsPinned { get; set; }
        public int IsLike { get; set; }
        public string SavedFeed { get; set; }
        public string IsAdmin { get; set; }
        public string ListingTopicID { get; set; }
        public string PhysicalLocation { get; set; }
        public string AppointmentInvitation { get; set; }
        public string TravelToCustomers { get; set; }
        public string OnlineGoodsServices { get; set; }
        public FeedChannelPage_Category _FeedChannelPageCategory { get; set; }   /*index1*/
        public PostReachtable _PostReachtable { get; set; } /*index2*/
        public NewPageLikestable _NewPageLikestable { get; set; } /*index3*/
        public PageCheckInstable _PageCheckInstable { get; set; }/*index4*/
        public List<TabIcontable> _TabIcontable { get; set; }/*index5*/
        public List<ToolbarButtonIcontable> _ToolbarButtonIcontable { get; set; }  /*index6*/
        public List<PlaceNametable> _PlaceNametable { get; set; } /*index7*/
        public List<OpenStatusShortDescriptiontable> _OpenStatusShortDescriptiontable { get; set; }  /*index8*/
        public List<DigitalAddressTypeDescriptiontable> _DigitalAddressTypeDescriptiontable { get; set; } /*index9*/
        public List<ServiceArea> _ServiceArea { get; set; } /*index12*/
        public Feed_EditPage_Setting _Feed_EditPage_Setting { get; set; }/*index13*/
        public List<ToolbarTabAdd> _ToolbarTabAdd { get; set; }  /*index14*/
        public List<AdminRoles> _AdminRoles { get; set; }/*index15*/
        public List<crm_feed_ListingContractType> _crm_feed_ListingContractType { get; set; }
        public List<Units> _units { get; set; }
        public List<FriendsImages> _FriendsImage { get; set; }
        public string ResponseID { get; set; }
        public string PageID { get; set; }
        public string PageLikeString { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int LikeCount { get; set; }
        public int FollowCount { get; set; }
        public int IsFollow { get; set; }
        public string ListingTopicsID { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string LocalityID { get; set; }
        public string Place { get; set; }
        public string Type { get; set; }

        public string PlaceID { get; set; }
        public string ListingCategoryID { get; set; }
        public string PlaceName { get; set; }
        public string FeedID { get; set; }
        public string CheckedIn { get; set; }
        public string FeedListTopicID { get; set; }
        public string FeedListCategoryID { get; set; }
        public string FeedListParentTopicID { get; set; }
        public string FeedListTopic { get; set; }
        public string Icon { get; set; }
        public string Description { get; set; }
        public string ListingID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string CreatedbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string StockUnitModel { get; set; }
        public string StockUnitTopicID { get; set; }
        public string StockUnitName { get; set; }
        public string StockUnitDescription { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string BrandByName { get; set; }
        public string BrandByPic { get; set; }
        public string StockUnitVariantModel { get; set; }
        public string PackedQuantity { get; set; }
        public string QuantityUnitID { get; set; }
        public string StockUnitWeight { get; set; }
        public string StockUnitWeightUnitID { get; set; }
        public string StockUnitLength { get; set; }
        public string StockUnitWidth { get; set; }
        public string StockUnitHeight { get; set; }
        public string StockUnitDimensionunitID { get; set; }
        public string StockUnitWeightUnitName { get; set; }
        public string StockUnitDimensionunitName { get; set; }
        public string ImagePath { get; set; }
        public string FeedListTagValueID { get; set; }
        public string FeedListTagValue { get; set; }
        public string FileSize { get; set; }
        public string ObjectID { get; set; }
        public string ObjectSourceID { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string Currency_Prefix { get; set; }
        public string StockUnitVariantID { get; set; }
        public string AvailableUnit { get; set; }
        public string DeliveryPeriod { get; set; }
        public string PeriodTypeID { get; set; }
        public string Currency { get; set; }
        public string Price { get; set; }
        public string Discount { get; set; }
        public string NetPrice { get; set; }
        public string Taxes { get; set; }
        public string TotalPrice { get; set; }
        public string CountryID { get; set; }

        public string StockUnitIDName { get; set; }
        public string StockUnitWeightUnit { get; set; }
        public string QuantityUnit { get; set; }
        public string StockUnitDimensionunit { get; set; }
        public List<FeedChannelPages> StockUnit { get; set; }
        public List<FeedChannelPages> StockUnitVariant { get; set; }
        public List<FeedChannelPages> StockImages { get; set; }
        public List<FeedChannelPages> StockTagValues { get; set; }
        public List<BindQuestionsjob> _BindQuestionsjob { get; set; }
        public List<BindJobListingValueUnit> _BindJobListingValueUnit { get; set; }
        public List<BindJobFeedIDTable1> _BindJobFeedIDTable1 { get; set; }
        public List<BindJobFeedIDTable2> _BindJobFeedIDTable2 { get; set; }
        public List<BindJobFeedIDLocation> _BindJobFeedIDLocation { get; set; }
        public List<BindJobFeedIDTable3> _BindJobFeedIDTable3 { get; set; }
        public List<BindJobFeedIDTable4> _BindJobFeedIDTable4 { get; set; }
        public GroupMemberShip _GroupMemberShip { get; set; }
        public FeedChannel_Templates _FeedChannel_Templates { get; set; }
        public List<FeedChannelPages> _Place { get; set; }
        public List<FeedChannelPages> _TopicsList { get; set; }
        public List<FeedChannelPages> _lOCATIONS { get; set; }
        public List<FeedChannelPages> _STOCKS { get; set; }
        public List<DatingList> _Dating { get; set; }
        public List<Vehicle> _Vehicle { get; set; }
        public List<TopicVehicle> _TopicVehicle { get; set; }
    }
    public class TopicVehicle
    {
        public string ListingID { get; set; }
        public string ListingTopicID { get; set; }
    }
    public class DatingMatched
    {
        public List<BindJobListingValueUnit> _BindJobListingValueUnit { get; set; }
        public List<BindJobFeedIDTable2> _BindFeedIDImages { get; set; }
        public List<BindJobFeedIDLocation> _BindJobFeedIDLocation { get; set; }
        public List<DatingList> _Dating { get; set; }

    }
    public class VehicleListing
    {
        public List<BindJobListingValueUnit> _BindJobListingValueUnit { get; set; }
        public List<BindJobFeedIDTable2> _BindFeedIDImages { get; set; }
        public List<BindJobFeedIDLocation> _BindJobFeedIDLocation { get; set; }
        public List<Vehicle> _Vehicle { get; set; }

    }
    public class Vehicle
    {
        public string ListingID { get; set; }
        public string Vehicle_Colour { get; set; }
        public string Vehicle_Condition { get; set; }
        public string Vehicle_Registration { get; set; }
        public string Month { get; set; }
        public string Year_of_Purchase { get; set; }
        public string TravelledDistance { get; set; }
        public string LastInsurancePaidon { get; set; }
        public string Negotiable { get; set; }
        public string BrandByFeedChannelID { get; set; }
    }
    public class DatingList
    {
        public string ListingID { get; set; }
        public string MyGenderID { get; set; }
        public string GenderDescription { get; set; }
        public string ShowGenderOnProfile { get; set; }
        public string MyOrientationIDList { get; set; }
        public string OrientationDescription { get; set; }
        public string ShowOrientationOnProfile { get; set; }
        public string MyRelationshipPreferenceIDList { get; set; }
        public string MyRelationship_PreferencesList { get; set; }
        public string RelationshipPreferenceDescription { get; set; }
        public string ShowRelationshipPreferenceOnProfile { get; set; }
        public string OtherCanSeeMyAge { get; set; }
        public string OtherCanSeeMyDistance { get; set; }
        public string HideMyProfile { get; set; }
        public string MyAnthemFeedID { get; set; }
        public string LookingForGenderID { get; set; }
        public string LooingForDistanceInKm { get; set; }
        public string LookingforAgeFrom { get; set; }
        public string LookingForAgeTo { get; set; }
        public string LookingForRelationshipPreferenceIDList { get; set; }
        public string FeedChannelID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ListingTopicsID { get; set; }
        public string FeedID { get; set; }
        public string MyGender { get; set; }
        public string MyOrientationList { get; set; }
        public string LookingForGender { get; set; }
        public string Languages { get; set; }
        public string PreferredLanguageIDlist { get; set; }
        public string LookingforGlobalSearch { get; set; }
        public string DiscoveryGlobalSearch { get; set; }
        public string DiscoveryDistanceInKm { get; set; }
        public string DiscoveryAgeFrom { get; set; }
        public string DiscoveryAgeTo { get; set; }
        public string HaveHoroscope { get; set; }
        public string MotherTongue { get; set; }
        public string HoroscopePath { get; set; }
        public string Manglik { get; set; }
        public string FamilyBasedatLoclity { get; set; }
        public string FamilyBasedatCity { get; set; }
        public string FamilyBasedatState { get; set; }
        public string FamilyBasedatCountry { get; set; }
        public string FamilyBasedatLocalityID { get; set; }
        public string LookingforReligionStrictMatch { get; set; }
        public string LookingforCasteStrictMatch { get; set; }
        public string LookingforHoroscopeMatchRequired { get; set; }
        public string LookingforManglikStrictMatch { get; set; }
        public string LookingforDiet { get; set; }
        public string LookingforMaritalStatus { get; set; }
        public string LookingforEmploymentType { get; set; }
        public string LookingforHeightRangeFrom { get; set; }
        public string LookingforHeightRangeTo { get; set; }
        public string LookingforWeightRangeFrom { get; set; }
        public string LookingforWeightRangeTo { get; set; }
        public string LookingforAnnualIncomeRangeFrom { get; set; }
        public string LookingforAnnualIncomeRangeTo { get; set; }
        public string LookingforPreferredCountry { get; set; }
        public string LookingforPreferredCities { get; set; }
        public string FamilyDetails { get; set; }
        public string IncludeInTopPick { get; set; }
        public string IncludeinRecommendedSort { get; set; }
        public string LookingForProfileType { get; set; }
        public string LookingForProfileTypeList { get; set; }
        public string MotherIs { get; set; }
        public string FatherIs { get; set; }
        public string Sister { get; set; }
        public string SisterMarried { get; set; }
        public string BrotherMarried { get; set; }
        public string Brother { get; set; }
        public string FamilyStatus { get; set; }
        public string FamilyType { get; set; }
        public string FamilyValues { get; set; }
        public string LivingWithParents { get; set; }
        public string FamilyIncomeFrom { get; set; }
        public string FamilyIncomeTo { get; set; }
        public string DrinkingHabits { get; set; }
        public string Smoking { get; set; }
        public string ResidentialStatus { get; set; }
        public string OpenToPets { get; set; }
        public string Ownahouse { get; set; }
        public string OwnaCar { get; set; }
        public string Hiv { get; set; }
        public string Thalassemia { get; set; }
        public string Challenged { get; set; }
        public string NatureOfHandicap { get; set; }
        public string Gothra { get; set; }
        public string Gothra_maternal { get; set; }
        public string BloodGroup { get; set; }
        public string MotherIsText { get; set; }
        public string FatherIsText { get; set; }
        public List<Feed_ObjectFilePath> _FeedObjectFilePath { get; set; }

    }

    public class FeedChannelPage_Category
    {
        public string FeedChannelID { get; set; }
        public string FeedChannelPageCategoryID { get; set; }
        public string FeedChannelPageCategory { get; set; }
    }


    //nikhil work on 11-03-2020 

    public class PostReachtable
    {
        public string PostReach { get; set; }
        public string rowid { get; set; }
        public int Increase { get; set; }
        public int IncreasePercentage { get; set; }
    }

    public class NewPageLikestable
    {
        public string NewPageLikes { get; set; }
        public string rowid { get; set; }
        public int Increase { get; set; }
        public int IncreasePercentage { get; set; }
    }

    public class PageCheckInstable
    {
        public string rowid { get; set; }
        public string PageCheckIns { get; set; }
    }
    public class AdminRoles
    {
        public string FeedChannelID { get; set; }
        public string AdminContactID { get; set; }
        public string WebsiteID { get; set; }
        public string FeedChannelAdminRoleID { get; set; }
        public string JoinedDate { get; set; }
        public string AdminContactFeedChannelID { get; set; }
        public string profile_pic { get; set; }
        public string fname { get; set; }
        public string mobile_country_code { get; set; }
        public string mobile { get; set; }


    }
    public class TabIcontable
    {
        public string FeedChannelID { get; set; }
        public string TabID { get; set; }
        public string Display { get; set; }
        public string SortOrder { get; set; }
        public string TabName { get; set; }
        public string TabDescription { get; set; }
        public string TabIcon { get; set; }
        public string TabIconImagePath { get; set; }

    }
    public class ToolbarTabAdd
    {
        public string TabID { get; set; }
        public string TabName { get; set; }
        public string TabDescription { get; set; }
        public string TabIcon { get; set; }
    }

    public class PlaceNametable
    {
        public string FeedChannelID { get; set; }
        public string AddressID { get; set; }
        public string AddressTypeID { get; set; }
        public string AddressStatusID { get; set; }
        public string ParentAddressID { get; set; }
        public string ContactAddressType { get; set; }
        public string AddressStatusDescription { get; set; }
        public string AddressName { get; set; }
        public int OpenStatusID { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Landmark { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string LocalityID { get; set; }
        public string CityID { get; set; }
        public string PinCode { get; set; }
        public string FeedID { get; set; }
        public string LastUpdatedon { get; set; }
        public string UpdatedbyID { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string Place { get; set; }
        public string PlaceID { get; set; }
        public string CheckedIn { get; set; }
        public string PlaceName { get; set; }
        public string AddressStatusNow { get; set; }
        public string OpenStatus { get; set; }
        public string CanEdit { get; set; }
    }
    public class ToolbarButtonIcontable
    {
        public string FeedChannelID { get; set; }
        public string ToolbarButtonID { get; set; }
        public string WideDisplay { get; set; }
        public string FixedDisplay { get; set; }
        public string HeaderDisplay { get; set; }
        public string ButtonColour { get; set; }
        public string Display { get; set; }
        public string SortOrder { get; set; }
        public string FeedChannelToolbarButtonCategoryID { get; set; }
        public string ToolbarButtonName { get; set; }
        public string ToolbarButtonDescription { get; set; }
        public string ToolbarButtonIcon { get; set; }
        public string ButtonIconImagePath { get; set; }
        public string ButtonActionData { get; set; }

    }






    public class OpenStatusShortDescriptiontable
    {
        public string FeedChannelID { get; set; }
        public string AddressID { get; set; }
        public string Dayoftheweek { get; set; }
        public string OpenStatusID { get; set; }
        public string ShiftNo { get; set; }
        public string OpenDayStatusID { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string OpenStatus { get; set; }
        public string OpenDayStatus { get; set; }
        public string WeekDay { get; set; }



    }
    public class Feed_EditPage_Setting
    {
        public string FeedChannelID { get; set; }
        public string Favourite { get; set; }
        public string Message { get; set; }
        public string AllowPostStorySharingtoStories { get; set; }
        public string Publish { get; set; }
        public string SimilarPageSuggestion { get; set; }
        public string ProfanityFilter { get; set; }
        public string ProfnityFilterwordList { get; set; }
        public string ReplyInstant { get; set; }
        public string InstantaReply { get; set; }
        public string AwayMessage { get; set; }
        public string AwayMessageText { get; set; }
        public string CommunityTabShowTaggedPost { get; set; }
        public string FanBadge { get; set; }


    }
    public class DigitalAddressTypeDescriptiontable
    {
        public string DigitalAddressID { get; set; }
        public string FeedChannelID { get; set; }
        public string DigitalAddressTypeID { get; set; }
        public string AddressID { get; set; }
        public string EmployeeFeedChannelID { get; set; }
        public string DigitalAddressCountryID { get; set; }
        public string DigitalAddress { get; set; }
        public string DigitalAddressExtension { get; set; }
        public string DigitalAddressTypeDescription { get; set; }



    }
    public class ServiceArea
    {
        public string FeedChannelID { get; set; }
        public string ServiceAreaID { get; set; }
        public string AddressID { get; set; }
        public string ServiceAreaTypeID { get; set; }
        public string CountryID { get; set; }
        public string StateID { get; set; }
        public string CityID { get; set; }
        public string RegionID { get; set; }
        public string LocalityID { get; set; }
        public string name { get; set; }
        public string State_Name { get; set; }
        public string district_name { get; set; }
        public string region_name { get; set; }
        public string locality_name { get; set; }
    }
    public class crm_feed_ListCategory_bind
    {
        public string FeedListCategoryID { get; set; }
        public string FeedListCategory { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Banner { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string UnitType { get; set; }
        public string ListingOnlyOnTimeLine { get; set; }
    }
    public class GroupRules
    {
        public string FeedChannelID { get; set; }
        public string Rule { get; set; }
        public string RuleDetails { get; set; }
        public string RuleSortOrder { get; set; }

    }
    public class QuestionReplyType
    {
        public string QuestionReplyTypeID { get; set; }
        public string ReplyType { get; set; }
        public string QuestionReplyTypeIcon { get; set; }


    }
    //done work nikhil 11/03-2020
    public class crm_FeedChannelNotificationScope
    {
        public string FeedChannelNotificationScopeID { get; set; }
        public string FeedChannelNotificationScope { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
    }


    public class GroupQuestions
    {
        public string CommunityGroupID { get; set; }
        public string QuestionID { get; set; }
        public string Question { get; set; }
        public string ReplyTypeID { get; set; }
        public string ReplyChoiceList { get; set; }
        public List<GroupQuestionReply> _GroupQuestionReply { get; set; }
    }

    public class GroupQuestionReply
    {
        public string QuestionID { get; set; }
        public string ReplyTypeID { get; set; }
        public string ReplyChoiceList { get; set; }
    }

    public class crm_feed_ListingContractType
    {
        public string ListingCategoryID { get; set; }
        public string ListingContractTypeID { get; set; }
        public string ListingContractType { get; set; }
    }

    public class Units
    {
        public string rowid { get; set; }
        public string Unit_id1 { get; set; }
        public string Unit_name { get; set; }
    }
    //group setting section
    public class CommunityGroupTypes
    {
        public string CommunityGroupTypeID { get; set; }
        public string CommunityGroupType { get; set; }
        public string CommunityGroupTypeIcon { get; set; }
        public string GroupTypeDescription { get; set; }
        public string GroupTypeDetails { get; set; }
        public List<GroupTypeFeatures> _GroupTypeFeatures { get; set; }
    }
    public class GroupTypeFeatures
    {
        public string AutoID { get; set; }
        public string CommunitygrouptypeID { get; set; }
        public string FeatureDescription { get; set; }
        public string Featureicon { get; set; }
        public string GroupTypeDescription { get; set; }
        public string CommunityGroupType { get; set; }
    }
    //End group setting section


    public class crm_FriendsList_Approval
    {
        public string Title { get; set; }
        public string Pic { get; set; }
        public string Mutual { get; set; }
        public string GroupsInCommon { get; set; }
        public string Groups { get; set; }
        public string JoiningDate { get; set; }
        public string CurrentCity { get; set; }
        public string CurrentState { get; set; }
        public string workDetails { get; set; }
        public string EducationDetails { get; set; }
        public string Requested { get; set; }
        public string ParticipantFeedChannelID { get; set; }
        public string ParticipantsContactID { get; set; }
        public List<FriendsImages> _FriendsImages { get; set; }
    }


    public class UserProfileForApplyJob
    {
        public string JoiningDateTime { get; set; }
        public string Followers { get; set; }
        public string FeedChannelTitle { get; set; }
        public string salutation { get; set; }
        public string full_name { get; set; }
        public string mobile_country_code { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string gender { get; set; }
        public string dob { get; set; }
        public string maritial_status { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string isfriend { get; set; }
        public string ICanPost { get; set; }
        public string isFollowing { get; set; }
        public string language { get; set; }
        public string Currency { get; set; }
        public string HomeTown { get; set; }
        public string CurrentCity { get; set; }
        public string FeedChannel_ID { get; set; }
        public string FeedChannelWebsite { get; set; }
        public string FeedChannelStatusText { get; set; }
        public string FeedChannelStatusUpdatedOn { get; set; }
        public string FeedChannelStatusMedia { get; set; }

    }

    public class WorkDetailForJobApply
    {
        public string workdetails { get; set; }
        public string WorkEmailID { get; set; }
        public string WorkMobilenumber { get; set; }
        public string joining { get; set; }
        public string StartYearMonth { get; set; }
        public string CompletionYearMonth { get; set; }


    }
    public class EducationDetailForJobApply
    {
        public string EducationQualification { get; set; }
        public string StartYearMonth { get; set; }
        public string CompletionYearMonth { get; set; }
    }
    public class Bookmarks
    {
        public string FeedChannelID { get; set; }
        public string Title { get; set; }
        public string Logo { get; set; }
    }
    public class PrivacySetting
    {
        public string ContactID { get; set; }
        public int Activity_FuturePostVisibilityVID { get; set; }
        public int Activity_LimitPastPostsVID { get; set; }
        public int Activity_WhocanSeeyoufollowVID { get; set; }
        public int Activity_WhocanseestoriesVID { get; set; }
        public int Activity_WhocanseehighlightsVID { get; set; }
        public int Find_Contact_SendFriendRequestVID { get; set; }
        public int Find_Contact_SeeFriendsListVID { get; set; }
        public int Find_Contact_EmailLookupVID { get; set; }
        public int Find_Contact_PhoneNumberLookupVID { get; set; }
        public bool Find_Contact_ExternalSearchengineLinking { get; set; }
        public int TimelineWhoCanPostVID { get; set; }
        public int TimelineWhoCanSeeVID { get; set; }
        public bool TimelineAllowOtherstoshareyourPosts { get; set; }
        public int TaggingWhoCanseepostsVID { get; set; }
        public int TaggingAudienceVID { get; set; }
        public bool ReviewTagsPeopleAdd { get; set; }
        public bool ReviewTaggedinPosts { get; set; }
        public int PublicPostsWhoCanFollowVID { get; set; }
        public int PublicPostsCommentVID { get; set; }
        public int PublicProfileInfoVID { get; set; }
    }
    public class BindJobListingValueUnit
    {
        public string CustomInt2 { get; set; }
        public string CustomInt3 { get; set; }
        public string ResponseID { get; set; }
        public string ListingStatus { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string ListingCommercialPercentage { get; set; }
        public string JobBrandbyFeedChannelID { get; set; }
        public string JobBrandByFeedChannelTitle { get; set; }
        public string JobBrandByFeedChannelLogo { get; set; }
        public string ListingContractTypeId { get; set; }
        public string FeedChannelProfileImage { get; set; }
        public string Newviews { get; set; }
        public int Isposted { get; set; }
        public string NewApplicationCount { get; set; }
        public string ListingID { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ListingTitle { get; set; }
        public string ListingHeadLine { get; set; }
        public string ListingDescription { get; set; }
        public string CreationUpdationDate { get; set; }
        public string ScheduleDate { get; set; }
        public string ScheduleDateNormal { get; set; }
        public string ExpiryDateNormal { get; set; }
        public int Expires { get; set; }
        public string ExpiryDate { get; set; }
        public string Active { get; set; }
        public string Currency { get; set; }
        public string ListingValueFrom { get; set; }
        public string ListingValueTo { get; set; }
        public string ListingValueUnitID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedByContactID { get; set; }
        public string ListingTopicsID { get; set; }
        public string FeedChannelTitle { get; set; }
        public string ListingCategory { get; set; }
        public string IsPastListing { get; set; }
        public string ListingContractType { get; set; }
        public string ListingValueUnit { get; set; }
        public string Duration { get; set; }
        public string DurationforSinglePage { get; set; }
        public string ButtonColor { get; set; }
        public string FullWide { get; set; }
        public string ButtonName { get; set; }
        public string ButtonIcon { get; set; }
        public string PageCategory { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string AllowResponseDocument { get; set; }
        public string Members { get; set; }
        public string ChannelCreationDateTime { get; set; }
        public string FeedChannellogo { get; set; }
        public string StockUnitID { get; set; }
        public string StockUnitVariantID { get; set; }
        public string AvailableUnit { get; set; }
        public string Price { get; set; }
        public string Discount { get; set; }
        public string NetPrice { get; set; }
        public string Taxes { get; set; }
        public string TotalPrice { get; set; }
        public string CountryID { get; set; }
        public string SellerNote { get; set; }
        public string DeliveryPeriod { get; set; }
        public string PeriodTypeID { get; set; }
        public string CancellationPolicy { get; set; }
        public string RefundPolicy { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelTitle { get; set; }
        public string StockUnitName { get; set; }
        public string StockUnitModel { get; set; }
        public string PackedQuantity { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string BrandbyFeedChannelProfileImage { get; set; }
        public string StockUnitDescription { get; set; }
        public string FeedListTopic { get; set; }
        public string FeedChannelParticiapntType { get; set; }
        public string Place { get; set; }
        public string ListingCommercial { get; set; }
        public string BrandByFeedChannelLogo { get; set; }
        public string CustomInt1 { get; set; }
        public string CustomNvarchar1 { get; set; }
        public string CustomNvarchar2 { get; set; }
        public string PromoCode { get; set; }
        public string Websitelink { get; set; }
        public string Age { get; set; }
        public string DurationforManagePage { get; set; }
        public int DistanceInKM { get; set; }
        public string PageNo { get; set; }

        //public List<BindJobFeedIDTable2> _BindImages { get; set; }
        public List<Feed_ObjectFilePath> _BindImages { get; set; }
        public SaleListProject _RealStateLisiting { get; set; }
        public BindJobFeedIDTable4 _Place { get; set; }
        public BindJobFeedIDTable4 _BindJobFeedIDTable4 { get; set; }
        public BindJobFeedIDLocation _BindJobFeedIDLocation { get; set; }
        public BindJobFeedIDTable2 _BindJobFeedIDTable2 { get; set; }
        public BindJobFeedIDTable1 _BindJobFeedIDTable1 { get; set; }
        public BindJobFeedIDTable3 _BindJobFeedIDTable3 { get; set; }
        public Contact_Detail _Contact_Detail { get; set; }
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public UserEditPagedetails _UserEditPagedetails { get; set; }
        public DatingList _Dating { get; set; }
        public Vehicle _Vehicle { get; set; }
    }



    public class BindJobFeedIDTable4
    {

        public string FeedChannelID { get; set; }
        public string FeedChannelDigitalContactID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ListingTopicsID { get; set; }
        public string ListingID { get; set; }
        public string name { get; set; }
        public string FeedID { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }

    }
    //                    
    public class BindJobFeedIDTable1
    {
        public string ListingID { get; set; }
        public string QuestionID { get; set; }
        public string QuestionText { get; set; }
        public string QuestionHint { get; set; }
        public string QuestionReplyTypeID { get; set; }
        public string ReplyChoiseList { get; set; }
        public string FeedChannelID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ListingTopicsID { get; set; }
        public string FeedID { get; set; }

    }
    //                      

    public class BindJobFeedIDTable2
    {
        public string WebsiteID { get; set; }
        public string FeedID { get; set; }
        public string FileSize { get; set; }
        public string ObjectID { get; set; }
        public string ObjectSourceID { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string FeedChannelID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ListingTopicsID { get; set; }
        public string ListingID { get; set; }


        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string LocalityID { get; set; }
        public string Place { get; set; }


        public string PlaceID { get; set; }
        public string CheckedIn { get; set; }
        public string PlaceName { get; set; }

        public List<Feed_ObjectFilePath> _Feed_ObjectFilePath { get; set; }


    }
    //                      
    public class BindJobFeedIDLocation
    {
        public string FeedID { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string LocalityID { get; set; }
        public string Place { get; set; }
        public string PlaceID { get; set; }
        public string CheckedIn { get; set; }
        public string PlaceName { get; set; }
        public string FeedChannelID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ListingTopicsID { get; set; }
        public string ListingID { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }

    }
    //             
    public class BindJobFeedIDTable3
    {
        public string ListingID { get; set; }
        public string ListingTopicID { get; set; }
        public string FeedChannelID { get; set; }
        public string ListingCategoryID { get; set; }
        public string ListingTopicsID { get; set; }
        public string FeedID { get; set; }
        public string FeedListTopic { get; set; }


    }
    public class UserEditPagedetails
    {
        public string Graduate { get; set; }
        public string CurrentCityID { get; set; }
        public string CurrentDesignation { get; set; }
        public string CompanyName { get; set; }
        public string maritial_statusText { get; set; }
        public string maritial_status { get; set; }
        public string EmploymentClassID { get; set; }
        public string EmploymentClass { get; set; }
        public string Height { get; set; }
        public string Weight { get; set; }
        public string AnnualIncomeCurrency { get; set; }
        public string AnnualIncome { get; set; }
        public List<Hobbies> _Hobbies { get; set; }
        public List<Applyjob> _Education { get; set; }
        public List<Applyjob> _WorkData { get; set; }
        public Contact_Detail _Contact_Detail { get; set; }
    }
    public class Hobbies
    {
        public string HobbyID { get; set; }
        public string ContactID { get; set; }
        public string Hobby { get; set; }
        public string HobbyIcon { get; set; }
    }
    public class Notifications
    {
        public string NotificationTypeID { get; set; }
        public string NotificationObject { get; set; }
        public string Triggers { get; set; }
        public string Icon { get; set; }
        public string NDateTime { get; set; }
        public string NotificationText { get; set; }
        public string ProfilePic { get; set; }
        public string Title { get; set; }
        public string FeedID { get; set; }
        public string NotificationOBjectID { get; set; }
        public string NotificationDisplayType { get; set; }
        public string ByFeedChnnelID { get; set; }
        public string ByFeedChannelContactID { get; set; }
        public int IsRecent { get; set; }
        public int IsFriendRequest { get; set; }
        public string MutualFriends { get; set; }
        public string Seen { get; set; }
        public string UpdateDateTime { get; set; }
        public string NotificationID { get; set; }
        public string ShowSeeAllButton { get; set; }
        public string PageType { get; set; }

    }

    public class BackGroundImages
    {
        public string BackgroundImageId { get; set; }
        public string FontColorCode { get; set; }
        public string Createdate { get; set; }
        public string SortOrder { get; set; }
        public string ThumbNail { get; set; }
        public string BgImage { get; set; }
        public string IsRecent { get; set; }
    }
    public class FeedChannel_Templates
    {
        public List<Page_Templates> _Page_Templates { get; set; }
        public List<Page_Templates_Details> _Page_Templates_Details { get; set; }
        public List<Template_ToolbarButton_Group> _Template_ToolbarButton_Group { get; set; }
    }
    public class Page_Templates
    {
        public string FeedChannelPageTemplatesID { get; set; }
        public string FeedChannelPageTemplates { get; set; }
        public string TabGroupID { get; set; }
        public string ButtonGroupID { get; set; }
        public string TemplateImage { get; set; }
        public string TemplateDescription { get; set; }
        public int CurrentTemplate { get; set; }

    }
    public class Page_Templates_Details
    {
        public string TabGroupID { get; set; }
        public string TabGroupName { get; set; }
        public string TabGroupDescription { get; set; }
        public string FeedChannelParticipantTypeID { get; set; }
        public string FeedChannelPageTemplatesID { get; set; }
        public string FeedChannelPageTemplates { get; set; }
        public string ButtonGroupID { get; set; }
        public string TemplateImage { get; set; }
        public string TemplateDescription { get; set; }
        public string TabName { get; set; }
        public string TabDescription { get; set; }
        public string TabID { get; set; }
        public string SortOrder { get; set; }
        public string TabIconImagePath { get; set; }
    }
    public class Template_ToolbarButton_Group
    {
        public string ToolbarButtonGroupID { get; set; }
        public string ToolbarButtonGroupName { get; set; }
        public string FeedChannelParticipantTypeID { get; set; }
        public string FeedChannelPageTemplatesID { get; set; }
        public string FeedChannelPageTemplates { get; set; }
        public string TabGroupID { get; set; }
        public string ButtonGroupID { get; set; }
        public string TemplateImage { get; set; }
        public string TemplateDescription { get; set; }
        public string ToolbarButtonDescription { get; set; }
        public string ToolbarButtonName { get; set; }
        public string ButtonIconImagePath { get; set; }
        public string ToolbarButtonID { get; set; }
        public string SortOrder { get; set; }
    }

    public class ShowContactAddressType
    {
        public string ContactAddressTypeID { get; set; }
        public string ContactAddressType { get; set; }
        public int Selected { get; set; }
    }


    public class FeedChannel_AddressName
    {
        public List<FeedChannel_AddressName> _FeedChannel_AddressName { get; set; }
        public string FeedChannelID { get; set; }
        public string AddressID { get; set; }
        public string AddressTypeID { get; set; }
        public string AddressStatusID { get; set; }
        public string ParentAddressID { get; set; }
        public string ContactAddressType { get; set; }
        public string AddressStatusDescription { get; set; }
        public string AddressName { get; set; }
        public string ChildAddress { get; set; }
        public string OpenStatusID { get; set; }
        public string TemporaryServiceCharges { get; set; }
        public string TemporaryServiceMode { get; set; }
        public string PickupDeliveryServiceURL { get; set; }
        public string DefaultAddress { get; set; }
        public string AddressCode { get; set; }
        public string City { get; set; }

    }

    public class Countries
    {
        public string CountryID { get; set; }
        public string CountryName { get; set; }
        public string idd_prefix { get; set; }
        public string currency_symbol { get; set; }
    }
    public class GetCurrentLocation
    {
        public string AutoId { get; set; }
        public string WebsiteID { get; set; }
        public string ContactID { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string CityID { get; set; }
        public string LocalityID { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string LocationMode { get; set; }
        public string ModeCityID { get; set; }
        public string ModeLocalityID { get; set; }
        public string DateTime { get; set; }
        public string distance { get; set; }
        public string IPAddress { get; set; }
        public string DeviceID { get; set; }
        public string district_name { get; set; }
        public string locality_name { get; set; }
        public string RegionID { get; set; }
        public string Region { get; set; }
        public string StateID { get; set; }
        public string State { get; set; }
        public string CountryID { get; set; }
        public string Country { get; set; }

    }
    public class BrandLogo
    {
        public string Title { get; set; }
        public string logo { get; set; }
        public string FeedChannelID { get; set; }
        public string PageName { get; set; }
    }
    public class DatingResponse
    {
        public string ListingID { get; set; }
        public string ResponseByListingID { get; set; }
        public string ResponseID { get; set; }
        public string ResponseStatusID { get; set; }
        public string ResponseByResponseStatusID { get; set; }
        public string ResponseByFeedChannelID { get; set; }
        public string ListingTitle { get; set; }
        public string ListingHeadLine { get; set; }

        public string ListingImage { get; set; }
        public string Age { get; set; }
        public string OthersCanSeeMyage { get; set; }
        public string PageNo { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string ListingContractTypeId { get; set; }
        public string Currency { get; set; }
        public string ListingValueFrom { get; set; }
        public string ListingValueTo { get; set; }
        public string ResponseText { get; set; }
        public string ResponseByProfilePic { get; set; }
        public string RespponseName { get; set; }
        public string ResponseByContactId { get; set; }
        public string FormattedResponseText { get; set; }
        public string FormattedListingValueFrom { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string SelfResponseStatus { get; set; }
        public string MatchedStatus { get; set; }
        public string MatchedProfilePic { get; set; }
        public string MatchedName { get; set; }
        public string MatchedFeedChannelID { get; set; }
        public string MatchedContactID { get; set; }
        public string SelfListingID { get; set; }
        public string MatchedListingID { get; set; }
        public string MatchedListingType { get; set; }
        public string ListingByProfilePic { get; set; }
        public string ListingByName { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string ListingByContactId { get; set; }
        public string StatusUpdateDateTime { get; set; }
        public string ResponseStatus { get; set; }
        public FeedChannelPages _BindJobListingValueUnit { get; set; }

    }
    public class Report1
    {
        public string FeedID { get; set; }
        public string FeedChannelID { get; set; }
        public string ReportedbyFeedChannelID { get; set; }
        public string FeedReportReasonID { get; set; }
        public string ReportReasonText { get; set; }
        public List<Report1> _ReportList { get; set; }
        public List<ReportStringFields> _ReportStringFields { get; set; }
        public List<ReportReasonList> _ReportReasonList { get; set; }
        public List<ReportReasonSubList> _ReportReasonSubList { get; set; }

    }
    public class ReportStringFields
    {
        public string FeedID { get; set; }
        public string ReportString { get; set; }
    }
    public class ReportReasonList
    {
        public string FeedReportReasonID { get; set; }
        public string FeedReportSubReasonID { get; set; }
        public string FeedReportReasonText { get; set; }
        public string FeedReportSubReasonText { get; set; }
    }
    public class ReportReasonSubList
    {
        public string FeedReportReasonID { get; set; }
        public string FeedReportSubReasonID { get; set; }
        public string FeedReportReasonText { get; set; }
        public string FeedReportSubReasonText { get; set; }
    }
    public class JobTitle
    {
        public string FeedListCategoryID { get; set; }
        public string ListingTitleOptions { get; set; }

    }
    public class Applyjob
    {
        public LoginUser_detail _LoginUser_detail { get; set; }
        public Applyjob _Applyjob { get; set; }
        public Applyjob _Resume { get; set; }
        public string views { get; set; }
        public string StatusUpdateDateTime { get; set; }

        public string ListingByProfilePic { get; set; }
        public string JobBrandByFeedChannelLogo { get; set; }
        public string JobBrandByFeedChannelTitle { get; set; }

        public string ListingByName { get; set; }
        public string BioOrSlogan { get; set; }
        public string LegalEntityID { get; set; }
        public string AnnualIncomeCurrency { get; set; }
        public string AnnualIncome { get; set; }
        public string age { get; set; }
        public string gender { get; set; }
        public string applicant_id { get; set; }
        public string Salutation { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string ProfileStatusName { get; set; }
        public string IncomeCurrency { get; set; }
        public string Income { get; set; }
        public string IncomePeriod { get; set; }
        public string locality { get; set; }
        public string City { get; set; }
        public string WorkExpInYears { get; set; }
        public string Locality { get; set; }
        public string Currency { get; set; }
        public string ListingValueFrom { get; set; }
        public string ListingValueTo { get; set; }
        public string FormattedListingValueFrom { get; set; }
        public string FormattedListingValueTo { get; set; }
        public string FormattedResponseText { get; set; }
        public string ListingTitle { get; set; }
        public string ListingImage { get; set; }
        public string ListingDescription { get; set; }
        public string DurationforSinglePage { get; set; }
        public string ListingCommercial { get; set; }
        public string ListingCommercialPercentage { get; set; }
        public string ExpiryDate { get; set; }
        public string Expires { get; set; }
        public string IsPastListing { get; set; }
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public string ListingCategoryID { get; set; }
        public string PrevResponseStatusID { get; set; }
        public string ResponseID { get; set; }
        public string ListingID { get; set; }
        public string ListingOnlyOnTimeLine { get; set; }
        public string ResponseByFeedChannelID { get; set; }
        public string ResponseByListingID { get; set; }
        public string ResponseByContactId { get; set; }
        public string LeadThreadID { get; set; }
        public string ResponseButtonID { get; set; }
        public string ResponseStatusID { get; set; }
        public string Starred { get; set; }
        public string ResponseLabelID { get; set; }
        public string ResponseDateTime { get; set; }
        public string ResponseText { get; set; }
        public string ProfilePic { get; set; }
        public string RespponseName { get; set; }
        public string FeedChnnelID { get; set; }
        public string FeedChannelID { get; set; }
        public string full_name { get; set; }
        public string FeedChannelTitle { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string User_Language { get; set; }
        public string ResponseMobile { get; set; }
        public string ResponseEmail { get; set; }
        public string Profile_Pic { get; set; }
        public string Cover_Photo { get; set; }
        public string HomeTown { get; set; }
        public string CurrentCity { get; set; }
        public string Education { get; set; }
        public string workdetails { get; set; }
        public string ResponseStatus { get; set; }
        public string CompletionYearMonth { get; set; }
        public string StockUnitVariantID { get; set; }
        public string DocumentName { get; set; }
        public string DocumentPath { get; set; }

        public string Path { get; set; }
        public string FeedListTopicID { get; set; }
        public string FeedListParentTopicID { get; set; }
        public string FeedListTopic { get; set; }
        public string ListingContractTypeID { get; set; }
        public string ListingContractType { get; set; }
        public string FeedListCategoryID { get; set; }
        public string FeedListCategory { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string UnitType { get; set; }
        public string IconPath { get; set; }
        public string rowid { get; set; }
        public string Unit_id1 { get; set; }
        public string Unit_name { get; set; }
        public string Unit_type { get; set; }
        public string FeedListTagTypeID { get; set; }
        public string FeedListTagTypeName { get; set; }
        public string FeedListTagValueID { get; set; }
        public string FeedListTagValue { get; set; }
        public string StockUnitID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string CreatedbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string StockUnitModel { get; set; }
        public string StockUnitTopicID { get; set; }
        public string StockUnitName { get; set; }
        public string PackedQuantity { get; set; }
        public string QuantityUnitID { get; set; }
        public string StockUnitDescription { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string Address { get; set; }
        public string ListingCategory { get; set; }
        public string ListingCount { get; set; }
        public List<Applyjob> _WorkDetailForJobApply { get; set; }
        public List<Applyjob> _Education { get; set; }
        public List<Applyjob> _Profiledata { get; set; }
        public List<Applyjob> _WorkData { get; set; }
        public List<Applyjob> _ResponseStatus { get; set; }
        public List<Applyjob> _ProfileDocuments { get; set; }
        public List<Applyjob> _GetCommonJobPages { get; set; }
        public List<Applyjob> _TopicsList { get; set; }
    }
    public class ListingSettingPrefrences
    {
        public string FeedChannelID { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string CurrentLocationFlag { get; set; }
        public string DistanceinKM { get; set; }
        public string Global { get; set; }
        //public string ListingTitlePreferences { get; set; }
        public List<ListingTitlePreference> _ListingTitlePreference { get; set; }
        public List<ListingTopicPreference> _ListingTopicPreference { get; set; }
        public List<PreferredBrands> _PreferredBrands { get; set; }
        public string ListingCategoryID { get; set; }
        public string LastUsedFeedChannelTitle { get; set; }
        public string LastUsedFeedChannelLogo { get; set; }
        public string LastUsedFeedChannelID { get; set; }
        public string PreferredBrandFeedchannelIDs { get; set; }
        public string ListingContractTypeID { get; set; }
        public string ListingValueCurrency { get; set; }
        public string ListingValueFrom { get; set; }
        public string ListingValueTo { get; set; }
        public string Lat { get; set; }
        public string Lng { get; set; }
        public string ListingTopics { get; set; }
        public string ListingTopicPreference { get; set; }
        public string ListingValueUnit { get; set; }
        public string ProfileStatus { get; set; }
        public string CityID { get; set; }
        public string LocalityID { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }
        public string HideMyProfile { get; set; }

    }
    public class PreferredBrands
    {
        public string PreferredBrand { get; set; }
        public string BrandText { get; set; }

    }
    public class ListingTitlePreference
    {
        public string ListingTitlePreferences { get; set; }
    }
    public class BadgeIcon
    {
        public string RegionBadgesIcon { get; set; }
        public string RegionBadges { get; set; }
    }
    public class ListingTopicPreference
    {
        public string ListingTopicPreferences { get; set; }
    }
    public class SearchJobCandidate
    {
        public FeedChannelPages _Listings { get; set; }
        public string ListingTitle { get; set; }
        public string CustomInt1 { get; set; }
        public string CustomNvarchar1 { get; set; }
        public string ResponseByFeedChannelID { get; set; }
        public string ResponseByProfilePic { get; set; }
        public string RespponseName { get; set; }
        public string FormattedResponseText { get; set; }
        public string FormattedResponseTextSum { get; set; }
        public string StatusUpdateDateTime { get; set; }
        public string Locality { get; set; }
        public string ResponseID { get; set; }
        public string ListingID { get; set; }
        public string Starred { get; set; }
        public string email { get; set; }
        public string ResponseStatusID { get; set; }
        public string FeedChannelID { get; set; }
        public string views { get; set; }
        public string BioOrSlogan { get; set; }
        public string LegalEntityID { get; set; }
        public string AnnualIncomeCurrency { get; set; }
        public string AnnualIncome { get; set; }
        public string age { get; set; }
        public string gender { get; set; }
        public string applicant_id { get; set; }
        public string Salutation { get; set; }
        public string Title { get; set; }
        public string mobile { get; set; }
        public string Email { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string ProfileStatusName { get; set; }
        public string IncomeCurrency { get; set; }
        public string Income { get; set; }
        public string IncomePeriod { get; set; }
        public string locality { get; set; }
        public string City { get; set; }
        public string ResponseStatus { get; set; }
        public string ResponseDateTime { get; set; }
        public string WorkExpInYears { get; set; }
    }
    public class FeedMediaQueue
    {
        public List<FeedMediaQueue> _FeedMediaQueue { get; set; }
        public List<SingleMediaDetails> _SingleMediaDetails { get; set; }
        public string FeedChannelID { get; set; }
        public string Type { get; set; }

        public string PageID { get; set; }
        public string TrackFeedID { get; set; }
        public string InsertDateTime { get; set; }
        public string Played { get; set; }
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public string FeedAlbumID { get; set; }
        public string TrackID { get; set; }
        public string AlbumID { get; set; }
        public string TrackTitle { get; set; }
        public string Label { get; set; }
        public string CopyrightText { get; set; }
        public string LanguageID { get; set; }
        public string IsExplicitContent { get; set; }
        public string TrackReleaseDate { get; set; }
        public string EncryptedMediaURL { get; set; }
        public string EncryptedMediaPath { get; set; }
        public string MediaURL { get; set; }
        public string PermaURL { get; set; }
        public string Vcode { get; set; }
        public string Vlink { get; set; }
        public string Lyrics { get; set; }
        public string LabelURL { get; set; }
        public string TrackPic { get; set; }
        public string Track { get; set; }
        public string TrackOriginalAlbum { get; set; }
        public string AlbumPic { get; set; }
        public string TrackOriginalAlbumPic { get; set; }
        public string TrackSnippet { get; set; }
        public string TrackLanguage { get; set; }
        public string TrackRelDate { get; set; }
        public string TrackLyrics { get; set; }
        public string PlayDuration { get; set; }
        public string Music { get; set; }
        public string AlbumName { get; set; }
    }


    public class VehicleModel
    {
        public List<VehicleModel> StockUnit { get; set; }
        public List<VehicleModelTagTypeValue> _VehicleModelTagTypeValue { get; set; }
        public string StockUnitID { get; set; }
        public string StockUnitVariantID { get; set; }
        public string StockUnitName { get; set; }
        public string StockUnitVariantModel { get; set; }
        public string BrandBy { get; set; }
        public string BrandLogo { get; set; }
        public string BrandbyFeedChannelID { get; set; }

    }
    public class VehicleModelTagTypeValue
    {
        public string ListingID { get; set; }
        public string StockUnitID { get; set; }
        public string StockUnitVariantID { get; set; }
        public string FeedListTagValueID { get; set; }
        public string FeedListTagTypeID { get; set; }
        public string FeedListTagValue { get; set; }
        public string FeedListTagValueFeedChannelID { get; set; }
        public string FeedListTagTypeName { get; set; }
    }
    public class ListingIDResponse
    {
        public string ResponseByProfilePic { get; set; }
        public string RespponseName { get; set; }
        public string ListingImage { get; set; }
        public string ListingTitle { get; set; }
        public string ListingHeadLine { get; set; }

        public string ResponseText { get; set; }
        public string FormattedResponseText { get; set; }
        public string StatusUpdateDateTime { get; set; }
        public string ResponseStatus { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string ListingCommercial { get; set; }
        public string DurationforSinglePage { get; set; }
        public string mobile { get; set; }
        public string ListingUrl { get; set; }
        public string JobBrandByFeedChannelLogo { get; set; }
        public string JobBrandByFeedChannelTitle { get; set; }
        public string FeedChannelTitle { get; set; }
        public string FeedChannelProfileImage { get; set; }
        public string ListingContractType { get; set; }
        public string FeedListTopic { get; set; }
        public string Expires { get; set; }
        public string ExpiryDate { get; set; }


        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
    }
    public class ListingResponseLogs
    {
        public string ListingID { get; set; }
        public string ResponseID { get; set; }
        public string ResponseButtonID { get; set; }
        public string ResponseStatusID { get; set; }
        public string ResponseText { get; set; }
        public string StatusUpdateDateTime { get; set; }
        public string ResponseOfferCurrency { get; set; }
        public string ResponseOfferValue { get; set; }
        public string ListingCategoryID { get; set; }
        public string ResponseStatus { get; set; }
        public string PrevResponseStatusID { get; set; }
        public string fStatusUpdateDateTime { get; set; }
    }
    public class filterParameterdetail
    {
        public List<filterParameterdetail> obj { get; set; }

        public int parameterid { get; set; }
        public int searchforid { get; set; }
        public string pameter1 { get; set; }
        public string parameter2 { get; set; }
        public int projecttypeid { get; set; }
        public string SearchName { get; set; }
        public string ParameterValueName { get; set; }
        public string FIlterParameterDescription { get; set; }
        public string result { get; set; }
        public double Distance { get; set; }

    }
    public class ShpingPages
    {


        public string FeedChannelParticipantGroupID { get; set; }
        public string Image { get; set; }
        public string GoogleMapsApi { get; set; }
        public string DeliveryTYpe { get; set; }
        public string OptionID { get; set; }
        public string DeliveryID { get; set; }

        public string FlatUnitNo { get; set; }



        public string Title { get; set; }
        public string city { get; set; }
        public string locality { get; set; }
        public string DeliveryRouteID { get; set; }
        public string DeliveryTimeSlotID { get; set; }
        public string DeliveriesPerRoute { get; set; }
        public string DeliveryLimit { get; set; }
        public string SchedulerBasedDelivery { get; set; }
        public string BuildingName { get; set; }
        public string DeliveryAddressID { get; set; }
        public string WarehouseStreetAddressID { get; set; }
        public string WarehouseName { get; set; }
        public string DeliveryRangeinKM { get; set; }
        public string PrimaryDeliveryTypeID { get; set; }
        public string AverageDeliveryWeight { get; set; }
        public string MaximumWeightPerRoute { get; set; }
        public string WeightUnitID { get; set; }
        public string DeliveryRangeInKm { get; set; }
        public string PaymentInstrument_Description { get; set; }
        public string CartTotalCounts { get; set; }
        public string RedeemRewardPonitsValues { get; set; }
        public string FinalTotalValues { get; set; }
        public string DeliveryChargesNow { get; set; }
        public string UserSelectsDateTimeSlot { get; set; }
        public string DeliveryCharges { get; set; }
        public string ZeroDeliveryChargesOrderAmount { get; set; }
        public string ParticipateInRewardPoints { get; set; }
        public string OnlinePayment { get; set; }
        public string DirectDelivery { get; set; }
        public string DeliveryType { get; set; }
        public string Leaf { get; set; }
        public string StockUnitVariantText { get; set; }
        public string currencyid { get; set; }
        public string OrderLineDeliveryStatusID { get; set; }
        public string TransactionTypeID { get; set; }
        public string TotalCount { get; set; }
        public string ActiveCount { get; set; }
        public string ListingCategoryID { get; set; }
        public string PrevResponseStatusID { get; set; }
        public string ResponseID { get; set; }
        public string ListingID { get; set; }
        public string ResponseByFeedChannelID { get; set; }
        public string LeadThreadID { get; set; }
        public string ResponseButtonID { get; set; }
        public string ResponseStatusID { get; set; }
        public string Starred { get; set; }
        public string ResponseLabelID { get; set; }
        public string ResponseDateTime { get; set; }
        public string ResponseText { get; set; }
        public string ProfilePic { get; set; }
        public string RespponseName { get; set; }
        public string FeedChnnelID { get; set; }
        public string FeedChannelID { get; set; }
        public string full_name { get; set; }
        public string FeedChannelTitle { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string User_Language { get; set; }
        public string Profile_Pic { get; set; }
        public string Cover_Photo { get; set; }
        public string HomeTown { get; set; }
        public string CurrentCity { get; set; }
        public string Education { get; set; }
        public string workdetails { get; set; }
        public string ResponseStatus { get; set; }
        public string CompletionYearMonth { get; set; }
        public string StockUnitVariantID { get; set; }
        public string StockUnitWeight { get; set; }
        public string TotalItemcount { get; set; }
        public string DocumentName { get; set; }
        public string Path { get; set; }
        public string FeedListTopicID { get; set; }
        public string FeedListParentTopicID { get; set; }
        public string FeedListTopic { get; set; }
        public string ListingContractTypeID { get; set; }
        public string ListingContractType { get; set; }
        public string FeedListCategoryID { get; set; }
        public string FeedListCategory { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Banner { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string UnitType { get; set; }
        public string IconPath { get; set; }
        public string rowid { get; set; }
        public string Unit_id1 { get; set; }
        public string Unit_name { get; set; }
        public string Unit_type { get; set; }
        public string FeedListTagTypeID { get; set; }
        public string FeedListTagTypeName { get; set; }
        public string FeedListTagValueID { get; set; }
        public string FeedListTagValue { get; set; }
        public string StockUnitID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string CreatedbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string StockUnitModel { get; set; }
        public string StockUnitTopicID { get; set; }
        public string StockUnitName { get; set; }
        public string PackedQuantity { get; set; }
        public string QuantityUnitID { get; set; }
        public string StockUnitDescription { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string Address { get; set; }
        public string QuantityUnit { get; set; }
        public string StockUnitWeightUnit { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string ListingId { get; set; }
        public string ListingTitle { get; set; }
        public string ListingHeadLine { get; set; }
        public string ListingDescription { get; set; }
        public string ScheduleDate { get; set; }
        public string Expires { get; set; }
        public string ExpiryDate { get; set; }
        public string Active { get; set; }
        public string AllowResponseDocument { get; set; }
        public string ListingContractTypeId { get; set; }
        public string Currency { get; set; }
        public string ListingValueFrom { get; set; }
        public string ListingValueTo { get; set; }
        public string ListingValueUnitID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SellerNote { get; set; }
        public string CancellationPolicy { get; set; }
        public string RefundPolicy { get; set; }
        public string AvailableUnit { get; set; }
        public string DeliveryPeriod { get; set; }
        public string PeriodTypeID { get; set; }
        public string Price { get; set; }
        public string BrandLogo { get; set; }
        public string Discount { get; set; }
        public string NetPrice { get; set; }
        public string Taxes { get; set; }
        public string TotalPrice { get; set; }
        public string CountryID { get; set; }
        public string ImagePath { get; set; }
        public string TotalPriceWithoutOffer { get; set; }
        public string ListingOrderID { get; set; }
        public string OrderByFeedChannelID { get; set; }
        public string OrderStatusID { get; set; }
        public string OrderLineID { get; set; }
        public string Amount { get; set; }
        public string Total { get; set; }
        public string Quantity { get; set; }
        public string LineTotal { get; set; }
        public string OrderLineStatusID { get; set; }
        public string CityId { get; set; }
        public string ContactAddressId { get; set; }
        public string ContactaddressRecordID { get; set; }
        public string ContactId { get; set; }
        public string ContactAddressTypeID { get; set; }
        public string AddressNickName { get; set; }
        public string RWA_CHS_ID { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string ProjectId { get; set; }
        public string StreetName { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string addresstype { get; set; }
        public string Landmark1 { get; set; }
        public string Landmark2 { get; set; }
        public string VisibilityID { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string district_id { get; set; }
        public string district_name { get; set; }
        public string ContactAddressType { get; set; }
        public string RequestedDeliveryDate { get; set; }
        public string Name { get; set; }
        public string PackingSlipID { get; set; }
        public string BillingID { get; set; }
        public string ShippingID { get; set; }
        public string locality_id { get; set; }
        public string locality_name { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string city_id { get; set; }
        public string region_id { get; set; }
        public string StringAddress { get; set; }
        public string LocalityIDs { get; set; }
        public string CityIDs { get; set; }
        public string CHSRWAID { get; set; }
        public string SocietyRWADescription { get; set; }
        public string ProjectDescription { get; set; }

        public string Pincode { get; set; }
        public string LocalityID { get; set; }
        public string RegionID { get; set; }
        public string CityID { get; set; }
        public string ItemCount { get; set; }
        public string DeliveryDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string OrderStatus { get; set; }
        public string FlatUnitNoBuildingName { get; set; }
        public string StockUnitVariantModel { get; set; }
        public string PackTabTotal { get; set; }
        public string BillTabTotal { get; set; }
        public string ShipTabTotal { get; set; }
        public string ResultType { get; set; }
        public string ResultTypeID { get; set; }
        public string DisplayString { get; set; }
        public string SearchString { get; set; }
        public string AddressID { get; set; }
        public string TimeSlotID { get; set; }
        public string StockUnitWeightname { get; set; }
        public string BillingDateTime { get; set; }
        public string ShippingDateTime { get; set; }
        public string ShippingVendorTrackingID { get; set; }
        public string OrderLineStatus { get; set; }
        public string stockSoldByName { get; set; }
        public string StockSoldProfilePic { get; set; }
        public string OrderDatetime { get; set; }
        public string LastModifiedDateTime { get; set; }
        public string AmountInWords { get; set; }
        public string BillID { get; set; }
        public string BillVID { get; set; }
        public string ByFeedChannelID { get; set; }
        public string ToFeedChannelID { get; set; }
        public string BillingAddressID { get; set; }
        public string FormatBillingDateTime { get; set; }
        public string type { get; set; }
        public string ID_Number { get; set; }
        public string ToFeedChannelName { get; set; }
        public string ToFeedChannelPic { get; set; }
        public string CGST { get; set; }
        public string SGST { get; set; }
        public string CheckBoxValue { get; set; }
        public string StockUnitWeightUnitID { get; set; }
        public string StockUnitLength { get; set; }
        public string StockUnitWidth { get; set; }
        public string StockUnitHeight { get; set; }
        public string StockUnitDimensionunitID { get; set; }
        public string StockUnitWeightUnitName { get; set; }
        public string StockUnitDimensionunitName { get; set; }
        public string MyItem { get; set; }
        public string BrandByName { get; set; }
        public string BrandByPic { get; set; }
        public string VariantText { get; set; }
        public string counts { get; set; }
        public string GrapeVinePonts { get; set; }
        public float TotalOrderAmount { get; set; }
        public float GrapesPoints { get; set; }
        public float RedeemRewardPonits { get; set; }
        public string ImageFileLength { get; set; }
        public string FileUrl { get; set; }
        public float FinalTotal { get; set; }
        public string ListingOrderVID { get; set; }
        public string PackedLineTotal { get; set; }
        public string PackedTaxes { get; set; }
        public string PackedAmount { get; set; }
        public string BillPackedLineTotal { get; set; }
        public string DeliveryStatusID { get; set; }
        public string CustomerDeliveryStatus { get; set; }
        public string DeliveryLogID { get; set; }
        public string ShippingVID { get; set; }
        public string ShippingVendor { get; set; }
        public string CustomerName { get; set; }
        public string formatShippingDateTime { get; set; }
        public string DeliveryStatusText { get; set; }
        public string DeliveryReceivedBy { get; set; }
        public string formatStatusDateTime { get; set; }
        public string WidgetID { get; set; }
        public string WidgetTitle { get; set; }
        public string WidgetHTML { get; set; }
        public string WidgetTypeID { get; set; }
        public string WidgetActionTypeID { get; set; }
        public string WidgetIDList { get; set; }
        public string WidgeTitleParent { get; set; }
        public string ShippingToName { get; set; }
        public string ShippingToMobile { get; set; }
        public string ShippingToEmail { get; set; }
        public string BillingAddress { get; set; }
        public string ShippingVendorFeedChannelID { get; set; }
        public string TotalPayableAmount { get; set; }
        public string TotalAmount { get; set; }
        public string Totaltaxes { get; set; }
        public string NetPayment { get; set; }
        public string gateway_txn_PAYMENTMODE { get; set; }
        public string PaymentPrintNo { get; set; }
        public string PaymentDate { get; set; }
        public string Rate { get; set; }
        public string AmountinWord { get; set; }
        public string QuontityUnit { get; set; }
        public string DeliveryAddress { get; set; }
        public string GiftMessage { get; set; }
        public string DeliveryInstructions { get; set; }
        public string LoginMobile { get; set; }
        public string LoginName { get; set; }
        public string Loginemail { get; set; }
        public string FormatOrderDatetime { get; set; }
        public string OrderByMobile { get; set; }
        public string OrderByEmail { get; set; }
        public string amount { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentID { get; set; }
        public string PaymentStatusID { get; set; }
        public string PaymentInstrumentNumber { get; set; }
        public string PaymentInstrumentFIIFSC { get; set; }
        public string Commission { get; set; }
        public string gateway_txn_TXNAMOUNT { get; set; }
        public string gateway_txn_CURRENCY { get; set; }
        public string paytm_txn_TXNDATE { get; set; }
        public string gateway_txn_status { get; set; }
        public string gateway_txn_RESPCODE { get; set; }
        public string gateway_txn_RESPMSG { get; set; }
        public string gateway_txn_BANKNAME { get; set; }
        public string TransactionType { get; set; }
        public string TransactionDocumentID { get; set; }
        public string TransactionDocumentVID { get; set; }
        public string TransactionID { get; set; }
        public string Datetime { get; set; }
        public string AccountID { get; set; }
        public string Balance { get; set; }
        public string FormatTransactionDateTime { get; set; }
        public string RegistrationNumber { get; set; }
        public string RegistrationTypeShortName { get; set; }
        public string Companyname { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string PinCode { get; set; }
        public string DiscountText { get; set; }
        public string WidgetButtonID { get; set; }
        public string PageURL { get; set; }
        public string PostParameters { get; set; }
        public string StockUnitIDList { get; set; }
        public string StockUnitVariantIDList { get; set; }
        public string TagIDList { get; set; }
        public string TopicIDList { get; set; }
        public string ButtonDescription { get; set; }
        public string ID { get; set; }
        public string VWeight { get; set; }
        public string VendorFeedChannelID { get; set; }
        public string CartID { get; set; }
        public string CartName { get; set; }
        public string CartDescription { get; set; }
        public string CartImage { get; set; }
        public string MinimumCartValue { get; set; }
        public string CartCategoryIDList { get; set; }
        public string Counts { get; set; }
        public string CartImages { get; set; }
        public string ShowCart { get; set; }
        public string FixedCart { get; set; }
        public string Stockfor { get; set; }
        public string PromotionValues { get; set; }
        public string LedBalance { get; set; }
        public string BillAmount { get; set; }
        public string ShippingIDs { get; set; }
        public string BillIDs { get; set; }
        public string ShippingCustomer { get; set; }
        public string ShippingMobile { get; set; }
        public string PackingSlipVID { get; set; }
        public string PackingDateTime { get; set; }
        public string CreationUpdationDate { get; set; }
        public string PageName { get; set; }
        public string PageDescription { get; set; }
        public string PageFolder { get; set; }
        public string PageWebsite { get; set; }
        public string CreationDateTime { get; set; }
        public string PageVisible { get; set; }
        public string ParentPageID { get; set; }
        public string PageTemplateID { get; set; }
        public string PhysicalLocation { get; set; }
        public string AppointmentInvitation { get; set; }
        public string TravelToCustomers { get; set; }
        public string OnlineGoodsServices { get; set; }
        public string PhysicalAddress { get; set; }
        public string WebsiteAddress { get; set; }
        public string FeedChannelPageType { get; set; }
        public string CategoryList { get; set; }
        public string BannerView { get; set; }
        public string Logo { get; set; }
        public string WebsiteID { get; set; }
        public string FeedChannelPageID { get; set; }
        public string FeedChannelPageTypeID { get; set; }
        public string FeedChanelLegalEntityTypeID { get; set; }
        public string FeedChannelLegalEntityID { get; set; }
        public string StockUnitId { get; set; }
        public string StateID { get; set; }
        public string Tax { get; set; }
        public string State_Name { get; set; }
        public string ContryName { get; set; }
        public string Mode { get; set; }
        public string Country_Id { get; set; }
        public string State_Id { get; set; }
        public string CountryName { get; set; }
        public string currency { get; set; }
        public string currency_symbol { get; set; }
        public string ActionType { get; set; }
        public string Mobile { get; set; }
        public string Place { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string websiteID { get; set; }
        public string WishListID { get; set; }
        public string wishlistnameid { get; set; }
        public string TagType { get; set; }
        public string TagValue { get; set; }
        public string Rating { get; set; }
        public int Users { get; set; }
        public string BrandBy { get; set; }
        public string Currency_Prefix { get; set; }
        public string SVImages { get; set; }
        public string FinalTotal1 { get; set; }
        public string RedeemRewardPonits1 { get; set; }
        public string TotalOrderAmount1 { get; set; }
        public string LedBalance1 { get; set; }
        public string BillAmount1 { get; set; }
        public string PlaceName { get; set; }
        public string PlaceType { get; set; }
        public string FromPickup { get; set; }
        public string ToPickup { get; set; }
        public string BrandCount { get; set; }
        public string StockCount { get; set; }
        public string VariantCount { get; set; }
        public string ActiveBrandCount { get; set; }
        public string ActiveStockCount { get; set; }
        public string ActiveVariantCount { get; set; }
        public string LoginID { get; set; }
        public string FeedByID { get; set; }
        public string LastUsedMediaButtonID { get; set; }
        public string LastUsedActivityButtonID { get; set; }
        public string LastUsedListingButtonID { get; set; }
        public string LastUsedListingCategoryID { get; set; }
        public string LastUsedListingTopicID { get; set; }
        public string LastUsedVisibilityID { get; set; }
        public string NotificationonrelevantActivities { get; set; }
        public string ListingFeedChannelID { get; set; }
        public string ListingFeedChannelTitle { get; set; }
        public string AddressString { get; set; }
        public string ListingTopicID { get; set; }
        public string DiscountType { get; set; }
        public string DeliveryPeriodID { get; set; }
        public string FeedListDeliveryLimitID { get; set; }
        public string FeedListDeliveryTypeID { get; set; }
        public string DeliveryRange { get; set; }
        public string IsWishListed { get; set; }
        public string DiscountedPrice { get; set; }
        public string MinOrderString { get; set; }
        public string DistanceInKM { get; set; }
        public string ListFeedCategoryID { get; set; }
        public string ListFeedTopicID { get; set; }
        public string LastVisitedOn { get; set; }
        public string formatOrderDatetime { get; set; }
        public string WareHouseStreetAddressID { get; set; }
        public string AddressTypeID { get; set; }
        public string AddressStatusID { get; set; }
        public string AddressName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Landmark { get; set; }
        public string State { get; set; }
        public string AddressStatusDescription { get; set; }
        public string OpenStatus { get; set; }
        public string AddressStatusNow { get; set; }
        public string DeliveryLine { get; set; }
        public string deliveryType { get; set; }
        public string DeliveryTypeID { get; set; }
        public string OrderAmountPlus { get; set; }
        public string FeedListDeliveryLimit { get; set; }
        public string FormatDeliveryDate { get; set; }
        public string ShippingPartnerFeedChannelID { get; set; }
        public string CourierPartnerFeedChannelID { get; set; }
        public string ShippingPartner { get; set; }
        public string CourierPartner { get; set; }
        public string districtname { get; set; }
        public string ImageID { get; set; }
        public string Brand { get; set; }
        public string Languageid { get; set; }
        public string ShortCode { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string Culture { get; set; }
        public string LanguageID { get; set; }
        public string PostInterCompany { get; set; }
        public string DeafaultFeetChannel { get; set; }
        public List<ShpingPages> timeslots2 { get; set; }
        public List<ShpingPages> DeliveryOptionslist { get; set; }
        public List<ShpingPages> _Delivery { get; set; }
        public List<ShpingPages> GetFeedlistStore { get; set; }
        public List<ShpingPages> missedimages { get; set; }
        public List<ShpingPages> MissedSomethings { get; set; }
        public List<ShpingPages> ListingingOptedTopics { get; set; }
        public List<ShpingPages> VendorCategory { get; set; }
        public List<ShpingPages> _WorkDetailForJobApply { get; set; }
        public List<ShpingPages> _Education { get; set; }
        public List<ShpingPages> _Profiledata { get; set; }
        public List<ShpingPages> _WorkData { get; set; }
        public List<ShpingPages> _ResponseStatus { get; set; }
        public List<ShpingPages> _ProfileDocuments { get; set; }
        public List<ShpingPages> _GetCommonJobPages { get; set; }
        public List<ShpingPages> _TopicsList { get; set; }
        public List<ShpingPages> ListingTopics { get; set; }
        public List<ShpingPages> stockunits { get; set; }
        public List<ShpingPages> Topics { get; set; }
        public List<ShpingPages> Images { get; set; }
        public List<ShpingPages> OrderHeader { get; set; }
        public List<ShpingPages> OderDetailsLines { get; set; }
        public List<ShpingPages> _AddressType { get; set; }
        public List<ShpingPages> _City { get; set; }
        public List<ShpingPages> PackTab { get; set; }
        public List<ShpingPages> BillTab { get; set; }
        public List<ShpingPages> ShipTab { get; set; }
        public List<ShpingPages> TagTypes { get; set; }
        public List<ShpingPages> SubTagTypes { get; set; }
        public List<ShpingPages> _CustomerOrder { get; set; }
        public List<ShpingPages> _documents_List { get; set; }
        public List<ShpingPages> StockUnit { get; set; }
        public List<ShpingPages> StockUnitVariant { get; set; }
        public List<ShpingPages> StockImages { get; set; }
        public List<ShpingPages> StockTagValues { get; set; }
        public List<ShpingPages> _Order_status { get; set; }
        public List<ShpingPages> LogStatus { get; set; }
        public List<ShpingPages> Ship_info { get; set; }
        public List<ShpingPages> Ship_Log { get; set; }
        public List<ShpingPages> Widgets { get; set; }
        public List<ShpingPages> _BillDetailesLines { get; set; }
        public List<ShpingPages> _BillDetails { get; set; }
        public List<ShpingPages> _ShipDetails { get; set; }
        public List<ShpingPages> PaymentsList { get; set; }
        public List<ShpingPages> _VendorCart { get; set; }
        public List<ShpingPages> _VendorCartDetails { get; set; }
        public List<ShpingPages> StockUnitVarriant { get; set; }
        public List<ShpingPages> _Packaging { get; set; }
        public List<ShpingPages> _NerByStore { get; set; }
        public List<ShpingPages> _PriceList { get; set; }
        public List<ShpingPages> _state { get; set; }
        public List<ShpingPages> _Country { get; set; }
        public List<ShpingPages> _Currency { get; set; }
        public List<ShpingPages> shopImages { get; set; }
        public List<ShpingPages> timeslots { get; set; }
        public List<ShpingPages> WareHouseList { get; set; }
        public List<loginInfo> loginInfo { get; set; }
        public List<ShpingPages> StockUnitPrice { get; set; }
    }

    public class UserAddressList
    {
        public string AddressID { get; set; }
        public string AddressName { get; set; }

        public string AddressTypeID { get; set; }

        public string ContactAddressType { get; set; }
        public string AddressStatusDescription { get; set; }

        public string DefaultAddress { get; set; }


        public string City { get; set; }
        public List<ShpingPages> _Address { get; set; }
    }
    public class Crm_Ecommerce
    {
        public string deliveryType { get; set; }
        public string DeliveryTypeID { get; set; }
        public string OrderAmountPlus { get; set; }
        public string FeedListDeliveryLimit { get; set; }
        public string FeedListDeliveryLimitID { get; set; }
        public string currencyid { get; set; }
        public string currency { get; set; }
        public string country_id { get; set; }
        public string Country { get; set; }
        public string district_id { get; set; }
        public string district_name { get; set; }
        public string State_Id { get; set; }
        public string State_Name { get; set; }
        public string FeedListDeliveryTypeID { get; set; }
        public string FeedListDeliveryType { get; set; }
        public string rowid { get; set; }
        public string Unit_id { get; set; }
        public List<Crm_Ecommerce> unittype { get; set; }
        public List<Crm_Ecommerce> _Country { get; set; }
        public List<Crm_Ecommerce> State { get; set; }
        public List<Crm_Ecommerce> _City { get; set; }
        public List<Crm_Ecommerce> _Currencys { get; set; }
        public List<Crm_Ecommerce> DeliveryType { get; set; }
        public List<Crm_Ecommerce> DeliveryLimits { get; set; }
    }

    public class ListingCreation
    {
        public string LikeUrl { get; set; }
        public string Message2 { get; set; }
        public string Message3 { get; set; }
        public string totalbed { get; set; }
        public string FormattedResponseValue { get; set; }
        public string RentAmount { get; set; }
        public string BuyAmount { get; set; }
        public string MessageUrl { get; set; }
        public string Display { get; set; }
        public string MinAmount { get; set; }
        public string SaleableArea { get; set; }
        public string LandAreaUnit { get; set; }
        public string ManagedBy { get; set; }
        public string Project_subtypeid { get; set; }
        public string ExpectedTotalAmountFormated { get; set; }
        public string ListingAreaDisplay { get; set; }
        public string BHKConfiguration { get; set; }
        public string PropertyPic { get; set; }
        public string ListedBy { get; set; }
        public string PropertyTitle { get; set; }
        public string Region_name { get; set; }
        public string City_Name { get; set; }
        public string ListingSince { get; set; }
        public string ProjectName { get; set; }
        public string Project_Status { get; set; }
        public string PropertyVerified { get; set; }
        public string TitleVerified { get; set; }
        public string UserStatus { get; set; }
        public string Subject { get; set; }
        public string ListingCategoryID { get; set; }
        public string PrevResponseStatusID { get; set; }
        public string ResponseID { get; set; }
        public string ListingID { get; set; }
        public string ListingImage { get; set; }
        public string gender { get; set; }
        public string age { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string AnnualIncomeCurrency { get; set; }
        public string AnnualIncome { get; set; }
        public string IncomePeriod { get; set; }
        public string FormattedResponseTextLand { get; set; }
        public string FormattedResponseTextCons { get; set; }
        public string FormattedResponseTextSum { get; set; }

        public string ListingUrl { get; set; }
        public string Message { get; set; }
        public string ResponseByFeedChannelID { get; set; }
        public string LeadThreadID { get; set; }
        public string ResponseButtonID { get; set; }
        public string ResponseStatusID { get; set; }
        public string Starred { get; set; }
        public string ResponseLabelID { get; set; }
        public string ResponseDateTime { get; set; }
        public string StatusUpdateDateTime { get; set; }
        public string ResponseText { get; set; }
        public string ProfilePic { get; set; }
        public string ResponseByProfilePic { get; set; }

        public string RespponseName { get; set; }
        public string FeedChnnelID { get; set; }
        public string FeedChannelID { get; set; }
        public string full_name { get; set; }
        public string FeedChannelTitle { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string User_Language { get; set; }
        public string Profile_Pic { get; set; }
        public string Cover_Photo { get; set; }
        public string HomeTown { get; set; }
        public string CurrentCity { get; set; }
        public string Education { get; set; }
        public string workdetails { get; set; }
        public string ResponseStatus { get; set; }
        public string CompletionYearMonth { get; set; }
        public string StockUnitVariantID { get; set; }
        public string StockUnitWeight { get; set; }
        public string TotalItemcount { get; set; }
        public string DocumentName { get; set; }
        public string Path { get; set; }
        public string FeedListTopicID { get; set; }
        public string FeedListParentTopicID { get; set; }
        public string FeedListTopic { get; set; }
        public string ListingContractTypeID { get; set; }
        public string ListingContractType { get; set; }
        public string FeedListCategoryID { get; set; }
        public string FeedListCategory { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Banner { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string UnitType { get; set; }
        public string IconPath { get; set; }
        public string rowid { get; set; }
        public string Unit_id1 { get; set; }
        public string Unit_name { get; set; }
        public string Unit_type { get; set; }
        public string FeedListTagTypeID { get; set; }
        public string FeedListTagTypeName { get; set; }
        public string FeedListTagValueID { get; set; }
        public string FeedListTagValue { get; set; }
        public string StockUnitID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string CreatedbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string StockUnitModel { get; set; }
        public string StockUnitTopicID { get; set; }
        public string StockUnitName { get; set; }
        public string PackedQuantity { get; set; }
        public string QuantityUnitID { get; set; }
        public string StockUnitDescription { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string Address { get; set; }
        public string QuantityUnit { get; set; }
        public string StockUnitWeightUnit { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string ListingTitle { get; set; }
        public string ListingHeadLine { get; set; }
        public string ListingDescription { get; set; }
        public string ScheduleDate { get; set; }
        public string Expires { get; set; }
        public string ExpiryDate { get; set; }
        public string Active { get; set; }
        public string AllowResponseDocument { get; set; }
        public string ListingContractTypeId { get; set; }
        public string Currency { get; set; }
        public string ListingValueFrom { get; set; }
        public string ListingValueTo { get; set; }
        public string ListingValueUnitID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SellerNote { get; set; }
        public string CancellationPolicy { get; set; }
        public string RefundPolicy { get; set; }
        public string AvailableUnit { get; set; }
        public string DeliveryPeriod { get; set; }
        public string PeriodTypeID { get; set; }
        public string Price { get; set; }
        public string Discount { get; set; }
        public string NetPrice { get; set; }
        public string Taxes { get; set; }
        public string TotalPrice { get; set; }
        public string CountryID { get; set; }
        public string ImagePath { get; set; }
        public string TotalPriceWithoutOffer { get; set; }
        public string ListingOrderID { get; set; }
        public string OrderByFeedChannelID { get; set; }
        public string OrderStatusID { get; set; }
        public string OrderLineID { get; set; }
        public string Amount { get; set; }
        public string Total { get; set; }
        public string Quantity { get; set; }
        public string LineTotal { get; set; }
        public string OrderLineStatusID { get; set; }
        public string CityId { get; set; }
        public string ContactAddressId { get; set; }
        public string ContactaddressRecordID { get; set; }
        public string ContactId { get; set; }
        public string ContactAddressTypeID { get; set; }
        public string AddressNickName { get; set; }
        public string RWA_CHS_ID { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string ProjectId { get; set; }
        public string StreetName { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string addresstype { get; set; }
        public string Landmark1 { get; set; }
        public string Landmark2 { get; set; }
        public string VisibilityID { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string district_id { get; set; }
        public string district_name { get; set; }
        public string ContactAddressType { get; set; }
        public string RequestedDeliveryDate { get; set; }
        public string Name { get; set; }
        public string JobBrandByFeedChannelLogo { get; set; }
        public string JobBrandByFeedChannelTitle { get; set; }
        public string FeedChannelProfileImage { get; set; }
        public string DurationforSinglePage { get; set; }
        public string LikeIcon { get; set; }
        public string LikeCount { get; set; }
        public string SeenCount { get; set; }

        public string PackingSlipID { get; set; }
        public string BillingID { get; set; }
        public string ShippingID { get; set; }
        public string locality_id { get; set; }
        public string locality_name { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string city_id { get; set; }
        public string region_id { get; set; }
        public string StringAddress { get; set; }
        public string LocalityIDs { get; set; }
        public string CityIDs { get; set; }
        public string CHSRWAID { get; set; }
        public string SocietyRWADescription { get; set; }
        public string Pincode { get; set; }
        public string LocalityID { get; set; }
        public string RegionID { get; set; }
        public string CityID { get; set; }
        public string ItemCount { get; set; }
        public string DeliveryDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string OrderStatus { get; set; }
        public string FlatUnitNoBuildingName { get; set; }
        public string StockUnitVariantModel { get; set; }
        public float PackTabTotal { get; set; }
        public float BillTabTotal { get; set; }
        public float ShipTabTotal { get; set; }
        public string ResultType { get; set; }
        public string ResultTypeID { get; set; }
        public string DisplayString { get; set; }
        public string SearchString { get; set; }
        public string AddressID { get; set; }
        public string TimeSlotID { get; set; }
        public string StockUnitWeightname { get; set; }
        public string BillingDateTime { get; set; }
        public string ShippingDateTime { get; set; }
        public string ShippingVendorTrackingID { get; set; }
        public string OrderLineStatus { get; set; }
        public string stockSoldByName { get; set; }
        public string StockSoldProfilePic { get; set; }
        public string OrderDatetime { get; set; }
        public string LastModifiedDateTime { get; set; }
        public string AmountInWords { get; set; }
        public string BillID { get; set; }
        public string BillVID { get; set; }
        public string ByFeedChannelID { get; set; }
        public string ToFeedChannelID { get; set; }
        public string BillingAddressID { get; set; }
        public string FormatBillingDateTime { get; set; }
        public string type { get; set; }
        public string ID_Number { get; set; }
        public string ToFeedChannelName { get; set; }
        public string ToFeedChannelPic { get; set; }
        public string CGST { get; set; }
        public string SGST { get; set; }
        public string StockUnitWeightUnitID { get; set; }
        public string StockUnitLength { get; set; }
        public string StockUnitWidth { get; set; }
        public string StockUnitHeight { get; set; }
        public string StockUnitDimensionunitID { get; set; }
        public string StockUnitWeightUnitName { get; set; }
        public string StockUnitDimensionunitName { get; set; }
        public string MyItem { get; set; }
        public string BrandByName { get; set; }
        public string BrandByPic { get; set; }
        public string VariantText { get; set; }
        public string counts { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string ListingCategory { get; set; }
        public string ListingtitleOption { get; set; }
        public string ListingHeadline { get; set; }
        public string ListingCommercial { get; set; }
        public string LoginMobile { get; set; }
        public string LoginName { get; set; }
        public string PageCategory { get; set; }
        public string FeedChannelParticiapntType { get; set; }
        public string Members { get; set; }
        public string ChannelCreationDateTime { get; set; }
        public string LocalityCity { get; set; }
        public string Customeremail { get; set; }
        public string customername { get; set; }
        public string ListingOrderVID { get; set; }
        public string GiftMessage { get; set; }
        public string DeliveryInstructions { get; set; }
        public string Loginemail { get; set; }
        public string FormatOrderDatetime { get; set; }
        public string BillingAddress { get; set; }
        public string DeliveryAddress { get; set; }
        public string NetPayment { get; set; }
        public string gateway_txn_PAYMENTMODE { get; set; }
        public string PaymentPrintNo { get; set; }
        public string PaymentDate { get; set; }
        public string OrderByMobile { get; set; }
        public string OrderByEmail { get; set; }
        public string PackedAmount { get; set; }
        public string PackedTaxes { get; set; }
        public string PackedLineTotal { get; set; }
        public string Rate { get; set; }
        public string GrapeVinePonts { get; set; }
        public string QuontityUnit { get; set; }
        public string TotalPayableAmount { get; set; }
        public string TotalAmount { get; set; }
        public string Totaltaxes { get; set; }
        public string ShippingToName { get; set; }
        public string ShippingToMobile { get; set; }
        public string ShippingToEmail { get; set; }
        public string formatBillingDateTime { get; set; }
        public string formatShippingDateTime { get; set; }
        public string ShippingVID { get; set; }
        public string ShippingVendor { get; set; }
        public string CustomerName { get; set; }
        public string CustomerDeliveryStatus { get; set; }
        public string PackingSlipVID { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentID { get; set; }
        public string PaymentStatusID { get; set; }
        public string PaymentInstrumentNumber { get; set; }
        public string Commission { get; set; }
        public string gateway_txn_TXNAMOUNT { get; set; }
        public string gateway_txn_CURRENCY { get; set; }
        public string paytm_txn_TXNDATE { get; set; }
        public string gateway_txn_status { get; set; }
        public string gateway_txn_RESPCODE { get; set; }
        public string gateway_txn_RESPMSG { get; set; }
        public string gateway_txn_BANKNAME { get; set; }
        public string ListingByMobile { get; set; }
        public string ListingByEmail { get; set; }
        public string ListingByTitle { get; set; }
        public string AmountinWord { get; set; }
        public string DeliveryCharges { get; set; }
        public List<ListingCreation> OderDetailsLines { get; set; }
        public List<ListingCreation> _documents_List { get; set; }
        public List<ListingCreation> GetShipping { get; set; }
        public List<ListingCreation> GetVendorOrderTotal { get; set; }

    }
    public struct SMSmessages
    {
        public string recipient;
        public string message;
        public string Type;
        public string from;
        public string sms_id;

        public static implicit operator SMSmessages(Exception v)
        {
            throw new NotImplementedException();
        }
    }
    public class ALertMessageTemplatess
    {
        public string LikeUrl { get; set; }
        public string Message2 { get; set; }
        public string Message3 { get; set; }
        public string totalbed { get; set; }
        public string MessageUrl { get; set; }
        public string Display { get; set; }
        public string MinAmount { get; set; }
        public string SaleableArea { get; set; }
        public string LandAreaUnit { get; set; }
        public string ManagedBy { get; set; }
        public string Project_subtypeid { get; set; }
        public string ExpectedTotalAmountFormated { get; set; }
        public string FormattedResponseValue { get; set; }
        public string ListingAreaDisplay { get; set; }
        public string BHKConfiguration { get; set; }
        public string PropertyPic { get; set; }
        public string ListedBy { get; set; }
        public string PropertyTitle { get; set; }
        public string Region_name { get; set; }
        public string City_Name { get; set; }
        public string ListingSince { get; set; }
        public string ProjectName { get; set; }
        public string Project_Status { get; set; }
        public string PropertyVerified { get; set; }
        public string TitleVerified { get; set; }
        public string UserStatus { get; set; }
        public string gender { get; set; }
        public string age { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string AnnualIncomeCurrency { get; set; }
        public string AnnualIncome { get; set; }
        public string IncomePeriod { get; set; }
        public string FormattedResponseTextLand { get; set; }
        public string FormattedResponseTextCons { get; set; }
        public string FormattedResponseTextSum { get; set; }
        public string ResponseByLocality { get; set; }
        public string ResponsebyCity { get; set; }
        public string ListingCategory { get; set; }
        public string ListingUrl { get; set; }
        public string ListingImage { get; set; }
        public string Message { get; set; }
        public string ListingtitleOption { get; set; }
        public string ListingHeadline { get; set; }
        public string ListingCommercial { get; set; }
        public string ListingCategoryID { get; set; }
        public string PrevResponseStatusID { get; set; }
        public string ResponseID { get; set; }
        public string ListingID { get; set; }
        public string ResponseByFeedChannelID { get; set; }
        public string LeadThreadID { get; set; }
        public string ResponseButtonID { get; set; }
        public string ResponseStatusID { get; set; }
        public string Starred { get; set; }
        public string Email { get; set; }
        public string OrgName { get; set; } 
        public string AttachmentBase64 { get;set; }
        public string AttachmentName { get; set; }
        public string AttachmentType { get; set; }  
        public string JobBrandByFeedChannelLogo { get; set; }
        public string JobBrandByFeedChannelTitle { get; set; }
        public string FeedChannelProfileImage { get; set; }
        public string DurationforSinglePage { get; set; }
        public string StatusUpdateDateTime { get; set; }
        public string ResponseLabelID { get; set; }
        public string ResponseDateTime { get; set; }
        public string ResponseText { get; set; }
        public string ProfilePic { get; set; }
        public string ResponseByProfilePic { get; set; }
        public string RespponseName { get; set; }
        public string FeedChnnelID { get; set; }
        public string FeedChannelID { get; set; }
        public string full_name { get; set; }
        public string FeedChannelTitle { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string User_Language { get; set; }
        public string Profile_Pic { get; set; }
        public string Cover_Photo { get; set; }
        public string HomeTown { get; set; }
        public string CurrentCity { get; set; }
        public string Education { get; set; }
        public string workdetails { get; set; }
        public string ResponseStatus { get; set; }
        public string CompletionYearMonth { get; set; }
        public string StockUnitVariantID { get; set; }
        public string StockUnitWeight { get; set; }
        public string TotalItemcount { get; set; }
        public string DocumentName { get; set; }
        public string Path { get; set; }
        public string FeedListTopicID { get; set; }
        public string FeedListParentTopicID { get; set; }
        public string FeedListTopic { get; set; }
        public string ListingContractTypeID { get; set; }
        public string ListingContractType { get; set; }
        public string FeedListCategoryID { get; set; }
        public string FeedListCategory { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Banner { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string UnitType { get; set; }
        public string IconPath { get; set; }
        public string rowid { get; set; }
        public string Unit_id1 { get; set; }
        public string Unit_name { get; set; }
        public string Unit_type { get; set; }
        public string FeedListTagTypeID { get; set; }
        public string FeedListTagTypeName { get; set; }
        public string FeedListTagValueID { get; set; }
        public string FeedListTagValue { get; set; }
        public string StockUnitID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string CreatedbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string StockUnitModel { get; set; }
        public string StockUnitTopicID { get; set; }
        public string StockUnitName { get; set; }
        public string PackedQuantity { get; set; }
        public string QuantityUnitID { get; set; }
        public string StockUnitDescription { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string Address { get; set; }
        public string QuantityUnit { get; set; }
        public string StockUnitWeightUnit { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string ListingTitle { get; set; }
        public string ListingHeadLine { get; set; }
        public string ListingDescription { get; set; }
        public string ScheduleDate { get; set; }
        public string Expires { get; set; }
        public string ExpiryDate { get; set; }
        public string Active { get; set; }
        public string AllowResponseDocument { get; set; }
        public string ListingContractTypeId { get; set; }
        public string Currency { get; set; }
        public string ListingValueFrom { get; set; }
        public string ListingValueTo { get; set; }
        public string ListingValueUnitID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SellerNote { get; set; }
        public string CancellationPolicy { get; set; }
        public string RefundPolicy { get; set; }
        public string AvailableUnit { get; set; }
        public string DeliveryPeriod { get; set; }
        public string PeriodTypeID { get; set; }
        public string Price { get; set; }
        public string Discount { get; set; }
        public string NetPrice { get; set; }
        public string Taxes { get; set; }
        public string TotalPrice { get; set; }
        public string CountryID { get; set; }
        public string ImagePath { get; set; }
        public string TotalPriceWithoutOffer { get; set; }
        public string ListingOrderID { get; set; }
        public string OrderByFeedChannelID { get; set; }
        public string OrderStatusID { get; set; }
        public string OrderLineID { get; set; }
        public string Amount { get; set; }
        public string Total { get; set; }
        public string Quantity { get; set; }
        public string LineTotal { get; set; }
        public string OrderLineStatusID { get; set; }
        public string CityId { get; set; }
        public string ContactAddressId { get; set; }
        public string ContactaddressRecordID { get; set; }
        public string ContactId { get; set; }
        public string ContactAddressTypeID { get; set; }
        public string AddressNickName { get; set; }
        public string RWA_CHS_ID { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string ProjectId { get; set; }
        public string StreetName { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string addresstype { get; set; }
        public string Landmark1 { get; set; }
        public string Landmark2 { get; set; }
        public string VisibilityID { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string district_id { get; set; }
        public string district_name { get; set; }
        public string ContactAddressType { get; set; }
        public string RequestedDeliveryDate { get; set; }
        public string Name { get; set; }
        public string PackingSlipID { get; set; }
        public string BillingID { get; set; }
        public string ShippingID { get; set; }
        public string locality_id { get; set; }
        public string locality_name { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string city_id { get; set; }
        public string region_id { get; set; }
        public string StringAddress { get; set; }
        public string LocalityIDs { get; set; }
        public string CityIDs { get; set; }
        public string CHSRWAID { get; set; }
        public string SocietyRWADescription { get; set; }
        public string Pincode { get; set; }
        public string LocalityID { get; set; }
        public string RegionID { get; set; }
        public string CityID { get; set; }
        public string ItemCount { get; set; }
        public string DeliveryDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string OrderStatus { get; set; }
        public string FlatUnitNoBuildingName { get; set; }
        public string StockUnitVariantModel { get; set; }
        public float PackTabTotal { get; set; }
        public float BillTabTotal { get; set; }
        public float ShipTabTotal { get; set; }
        public string ResultType { get; set; }
        public string ResultTypeID { get; set; }
        public string DisplayString { get; set; }
        public string SearchString { get; set; }
        public string AddressID { get; set; }
        public string TimeSlotID { get; set; }
        public string StockUnitWeightname { get; set; }
        public string BillingDateTime { get; set; }
        public string ShippingDateTime { get; set; }
        public string ShippingVendorTrackingID { get; set; }
        public string OrderLineStatus { get; set; }
        public string stockSoldByName { get; set; }
        public string StockSoldProfilePic { get; set; }
        public string OrderDatetime { get; set; }
        public string LastModifiedDateTime { get; set; }
        public string AmountInWords { get; set; }
        public string BillID { get; set; }
        public string BillVID { get; set; }
        public string ByFeedChannelID { get; set; }
        public string ToFeedChannelID { get; set; }
        public string BillingAddressID { get; set; }
        public string FormatBillingDateTime { get; set; }
        public string type { get; set; }
        public string ID_Number { get; set; }
        public string ToFeedChannelName { get; set; }
        public string ToFeedChannelPic { get; set; }
        public string CGST { get; set; }
        public string SGST { get; set; }
        public string StockUnitWeightUnitID { get; set; }
        public string StockUnitLength { get; set; }
        public string StockUnitWidth { get; set; }
        public string StockUnitHeight { get; set; }
        public string StockUnitDimensionunitID { get; set; }
        public string StockUnitWeightUnitName { get; set; }
        public string StockUnitDimensionunitName { get; set; }
        public string MyItem { get; set; }
        public string BrandByName { get; set; }
        public string BrandByPic { get; set; }
        public string VariantText { get; set; }
        public string counts { get; set; }
        public string LocalityCity { get; set; }
        public string LoginMobile { get; set; }
        public string LoginName { get; set; }
        public string Loginemail { get; set; }
        public string PageCategory { get; set; }
        public string FeedChannelParticiapntType { get; set; }
        public string Members { get; set; }
        public string ChannelCreationDateTime { get; set; }
        public string ListingOrderVID { get; set; }
        public string FeedObjectFilePath { get; set; }
        public string FormatOrderDatetime { get; set; }
        public string BillingAddress { get; set; }
        public string DeliveryAddress { get; set; }
        public string NetPayment { get; set; }
        public string gateway_txn_PAYMENTMODE { get; set; }
        public string PaymentPrintNo { get; set; }
        public string PaymentDate { get; set; }
        public string OrderByMobile { get; set; }
        public string OrderByEmail { get; set; }
        public string PackedAmount { get; set; }
        public string PackedTaxes { get; set; }
        public string PackedLineTotal { get; set; }
        public string Rate { get; set; }
        public string QuontityUnit { get; set; }
        public string TotalPayableAmount { get; set; }
        public string TotalAmount { get; set; }
        public string Totaltaxes { get; set; }
        public string ShippingToName { get; set; }
        public string ShippingToMobile { get; set; }
        public string ShippingToEmail { get; set; }
        public string ShippingVID { get; set; }
        public string ShippingVendor { get; set; }
        public string CustomerName { get; set; }
        public string formatShippingDateTime { get; set; }
        public string CustomerDeliveryStatus { get; set; }
        public string PackingSlipVID { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentID { get; set; }
        public string PaymentStatusID { get; set; }
        public string PaymentInstrumentNumber { get; set; }
        public string Commission { get; set; }
        public string gateway_txn_TXNAMOUNT { get; set; }
        public string gateway_txn_CURRENCY { get; set; }
        public string paytm_txn_TXNDATE { get; set; }
        public string gateway_txn_status { get; set; }
        public string gateway_txn_RESPCODE { get; set; }
        public string gateway_txn_RESPMSG { get; set; }
        public string gateway_txn_BANKNAME { get; set; }
        public string ListingByMobile { get; set; }
        public string ListingByEmail { get; set; }
        public string ListingByTitle { get; set; }
        public string DeliveryCharges { get; set; }
        public List<ShpingPages> _WorkDetailForJobApply { get; set; }
        public List<ShpingPages> _Education { get; set; }
        public List<ShpingPages> _Profiledata { get; set; }
        public List<ShpingPages> _WorkData { get; set; }
        public List<ShpingPages> _ResponseStatus { get; set; }
        public List<ShpingPages> _ProfileDocuments { get; set; }
        public List<ShpingPages> _GetCommonJobPages { get; set; }
        public List<ShpingPages> _TopicsList { get; set; }
        public List<ShpingPages> ListingTopics { get; set; }
        public List<ShpingPages> stockunits { get; set; }
        public List<ShpingPages> Topics { get; set; }
        public List<ShpingPages> Images { get; set; }
        public List<ShpingPages> OrderHeader { get; set; }
        public List<ShpingPages> OderDetailsLines { get; set; }
        public List<ShpingPages> _AddressType { get; set; }
        public List<ShpingPages> _City { get; set; }
        public List<ShpingPages> PackTab { get; set; }
        public List<ShpingPages> BillTab { get; set; }
        public List<ShpingPages> ShipTab { get; set; }
        public List<ShpingPages> TagTypes { get; set; }
        public List<ShpingPages> SubTagTypes { get; set; }
        public List<ShpingPages> _CustomerOrder { get; set; }
        public List<ShpingPages> _documents_List { get; set; }
        public List<ShpingPages> StockUnit { get; set; }
        public List<ShpingPages> StockUnitVariant { get; set; }
        public List<ShpingPages> StockImages { get; set; }
        public List<ShpingPages> StockTagValues { get; set; }
        public List<ShpingPages> _Order_status { get; set; }
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
    }




    public class ServiceTab
    {
        public List<ServiceTab> _ServiceTab { get; set; }
        public List<ServiceLocation> _ServiceLocation { get; set; }
        public List<ServiceTimeSlot> _ServiceTimeSlot { get; set; }
        public string FeedChannelID { get; set; }
        public string ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceDescription { get; set; }
        public string ServiceDeliveryAt { get; set; }
        public string OtherPlace { get; set; }
        public string ServiceDuration { get; set; }
        public string SetupDuration { get; set; }
        public string ServiceDurationPrefix { get; set; }
        public string ServiceDurationSuffix { get; set; }
        public string ServiceDurationAdvice { get; set; }
        public string ServiceImage { get; set; }
        public string ShowService { get; set; }

    }
    public class ServiceLocation
    {
        public string FeedChannelID { get; set; }
        public string ServiceID { get; set; }
        public string StreetAddressID { get; set; }
        public string Currency { get; set; }
        public string Charges { get; set; }
        public string TaxInclusive { get; set; }
        public string ServiceLines { get; set; }
        public string FixedTimeSlots { get; set; }
        public string AddressName { get; set; }

    }
    public class ServiceTimeSlot
    {
        public string FeedChannelID { get; set; }
        public string StreetAddressID { get; set; }
        public string ServiceLineID { get; set; }
        public string SlotID { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }

    public class Group_Settings
    {
        public string WebsiteID { get; set; }
        public string CommunityGroupID { get; set; }
        public string CommunityGroupName { get; set; }
        public string CommunityGroupDescription { get; set; }
        public string CommunityGroupTypeID { get; set; }
        public string CreationDateTime { get; set; }
        public string ParentCommunityGroupID { get; set; }
        public string LocationFeedID { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string LocalityID { get; set; }
        public string Place { get; set; }
        public string PlaceID { get; set; }
        public string CheckedIn { get; set; }
        public string PlaceName { get; set; }
    }

    public class Connection_PCIndex
    {

        public string ChannelID { get; set; }
        public string ServiceID { get; set; }
        public string UUID { get; set; }
        public string Status { get; set; }
        public string RoleID { get; set; }
    }
    public class UI_ACTION_RESULT
    {
        internal object errors;

        public UI_ACTION_RESULT(bool isCheckSession = true)
        {
            result = new List<object>();
        }

        public string ErrMsg { get; set; }
        public List<object> result { get; set; }
        public int Length { get; set; }
        public bool success { get; set; }
        public string RoleType { get; set; }
        public string callBackData { get; set; }
        public ErrMsgType ErrMsgType { get; set; }
        public byte[] data { get; set; }
    }

    public enum ErrMsgType
    {
        success = 0,
        danger = 1,
        warning = 2,
        info = 3,
        primary = 4,
    }

    public class UploadedFileResult
    {
        public string FileUniqueID { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int FileSize { get; set; }
        public byte[] FileBytes { get; set; }
        public string ActualFileName { get; set; }
        public bool UploadStatus { get; set; }
        public string UploadFailedErrMsg { get; set; }

    }
    public class UI_COMMON_ACTION
    {
        public static string ToXml(String jsonString)
        {
            XmlDocument xd = new XmlDocument();
            jsonString = "{ \"ds\": {" + jsonString.Trim().TrimStart('{').TrimEnd('}') + @"} }";
            xd = JsonConvert.DeserializeXmlNode(jsonString);
            Regex regex = new Regex(@"(\s)*<(\w:\w|\w)*(\s)*/>");
            string xml = regex.Replace(xd.InnerXml, string.Empty);
            return xml;
        }
        public static string ToXml_DataTable(String jsonString, int handleNull = 0)
        {
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(jsonString);
            if (dt == null)
            {
                dt = new DataTable();
            }
            dt.TableName = "dt";
            if (handleNull == 1)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (var j = 0; j < dt.Columns.Count; j++)
                    {
                        if (dt.Rows[i][j] == DBNull.Value)
                        {
                            dt.Rows[i][j] = "";
                        }
                    }
                }
            }
            DataSet ds = new DataSet();
            ds.DataSetName = "ds";
            ds.Tables.Add(dt.Copy());
            return ds.GetXml();
        }
    }


    public class ReviewMaster
    {
        public ReviewMaster()
        {
            _Rating = new List<Rating>();
            _List_ReviewMaster = new List<ReviewMaster>();
            _ReviewRating = new List<ReviewRating>();
        }
        public List<ReviewRating> _ReviewRating { get; set; }
        public List<ReviewMaster> _List_ReviewMaster { get; set; }
        public List<Rating> _Rating { get; set; }
        public int ThreadID { get; set; }
        public string Review_ThreadId { get; set; }
        public string Guestid { get; set; }
        public string GuestPic { get; set; }
        public string GuestName { get; set; }
        public string ThreadTitle { get; set; }
        public string GuestText { get; set; }
        public string ReviewDate { get; set; }
        public int WebsiteID { get; set; }
        public string Review_Status { get; set; }
        public string Thread_Type { get; set; }
        public string RootNodeId { get; set; }
        public string ParentThreadID { get; set; }
        public int Count { get; set; }
        public int ReviewCount { get; set; }
        public string CurrentCustomer { get; set; }
        public int TotalUpvote { get; set; }
        public int TotalDownvote { get; set; }
        public int TotalHelpful { get; set; }
        public int TotalReport { get; set; }
    }
    public class Rating
    {
        public int ID { get; set; }
        public string Interaction_ID { get; set; }
        public string GuestID { get; set; }
        public int PropertyID { get; set; }
        public int ReviewParameterID { get; set; }
        public int Score { get; set; }
        public int WebsiteID { get; set; }
        public int fi_id { get; set; }
        public int loan_typeid { get; set; }
        public string ReviewThreadID { get; set; }
        public string ratingID { get; set; }
        public string TagTypeID { get; set; }
        public string TagValue { get; set; }

        public string ParameterDescription { get; set; }

    }

    public class ShippingDetails
    {
        public string ShippingPartnerFeedChannelID { get; set; }
        public string CourierPartnerFeedChannelID { get; set; }
        public string ShippingPartner { get; set; }
        public string CourierPartner { get; set; }
        public string FeedChannel_ID { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string FeedChannelParticipantTypeDescription { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string FeedChannelTitle { get; set; }
        public string logo { get; set; }
        public List<ShippingDetails> unittype { get; set; }

    }

    public class BankDetails
    {
        public string ContactCardsID { get; set; }
        public string ContactID { get; set; }
        public string CardNumber { get; set; }
        public string NameonCard { get; set; }
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; }
        public string cvv { get; set; }
        public string LinkedBankAccount { get; set; }
        public string Currency { get; set; }
        public string CardNetworkcardTypeID { get; set; }
        public string CardNetworkLogo { get; set; }
        public string UPIID { get; set; }
        public string UPIVirtualAddress { get; set; }
        public string Status { get; set; }
        public string Primary { get; set; }
        public string UPIRefNo { get; set; }
        public string Wallet_Network_Description { get; set; }
        public string WalletAccountNo { get; set; }
        public string WalletID { get; set; }
        public string LinkedMobileNo { get; set; }
        public string WalletNetworkID { get; set; }
        public string ImagePath { get; set; }
        public string PaymentServiceProviderID { get; set; }
        public string BankID { get; set; }
        public string NetBankingBankCode { get; set; }
        public string BankLongName { get; set; }
        public string BankSmallDisplayLogo { get; set; }
        public string BankLogo { get; set; }
        public string BankShortName { get; set; }
        public string DefaultCardID { get; set; }
        public string DefaultBankID { get; set; }
        public string DefaultWalletID { get; set; }
        public string DefaultUPIID { get; set; }
        public string DefaultRtgsBankID { get; set; }
        public List<BankDetails> ContactCard { get; set; }
        public List<BankDetails> ContactUPI { get; set; }
        public List<BankDetails> ContactWallet { get; set; }
        public List<BankDetails> UpiAcconuts { get; set; }
        public List<BankDetails> _GetApplicantWallitAccounts { get; set; }
        public List<BankDetails> _PaymentGatewaybankList { get; set; }
        public List<BankDetails> _Get_RTGSbanks { get; set; }

    }
    public class StockVarrianPrice
    {
        public string FeedListTagValueID { get; set; }
        public string Brands { get; set; }
        public string StockUnits { get; set; }
        public string Variants { get; set; }
        public string StockUnitID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string CreatedbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string StockUnitModel { get; set; }
        public string StockUnitTopicID { get; set; }
        public string StockUnitName { get; set; }
        public string StockUnitDescription { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string FeedListTopic { get; set; }
        public string MyItem { get; set; }
        public string Brand { get; set; }
        public string BrandByFeedChannelID { get; set; }
        public List<StockVarrianPrice> BrandList { get; set; }
        public List<StockVarrianPrice> StockUnitList { get; set; }
    }

    public class WareHouse
    {
        public string VendorFeedChannelID { get; set; }
        public string WarehouseStreetAddressID { get; set; }
        public string DeliveryRouteID { get; set; }
        public string DeliveryRouteName { get; set; }
        public string DeliveryRouteDescription { get; set; }
        public string RWACHSID { get; set; }
        public string SocietyRWADescription { get; set; }
        public List<WareHouse> Get_Warehouse { get; set; }

    }

    public class UserPreference
    {
        public string Name { get; set; }
        public string LastUsedHissabKitaabEntityFeedChannelID { get; set; }
        public string LastUserHisaabKitaabAddressID { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
    }

    public class transaction_type
    {
        public string TransactionTypeID { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeAction { get; set; }
        public string SlideQuestion1 { get; set; }
        public string SlideHint1 { get; set; }
        public string SlideQuestion2 { get; set; }
        public string SlideHint2 { get; set; }
        public string InterCompanyTransactionTypeID { get; set; }
        public string ReverseTransactionTypeID { get; set; }
        public string Direction { get; set; }
        public string DefaultAccountHeadNumber { get; set; }
        public string DefaultGroupNumber { get; set; }
        public string AccountHeadDescription { get; set; }
        public string Directions { get; set; }
        public string AccountGroup { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string TransactionTypeLogo { get; set; }
        public string LineID { get; set; }
        public string SlideQuestion { get; set; }
        public string SlideHint { get; set; }
        public string AccountHeadDigits { get; set; }
        public string AccountHeadNumber { get; set; }
        public string ControlAccount { get; set; }
        public string AccountGroupNumber { get; set; }
        public string AccountHeadPic { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string AccountGroupDescription { get; set; }
        public string AccountGroupDigits { get; set; }
        public string AccountGroupPic { get; set; }
        public string AmountDirection { get; set; }
        public string AccountOrEntity { get; set; }
        public string Time { get; set; }
        public string Date { get; set; }
        public string PaymentDetailsRequired { get; set; }
        public string GSTDetailsRequired { get; set; }
        public string TDSDetailsRequired { get; set; }
        public string QtyDirection { get; set; }
        public string ContactAddressID { get; set; }
        public string ContactAddressTypeID { get; set; }
        public string AddressNickName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string FlatUnitNo { get; set; }
        public string BuildingName { get; set; }
        public string LocalityID { get; set; }
        public string CityID { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string PinCode { get; set; }
        public string Landmark1 { get; set; }
        public string Landmark2 { get; set; }
        public string Longitude { get; set; }
        public string latitude { get; set; }
        public string ContactAddressType { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string StateID { get; set; }
        public string TaxStatusID { get; set; }
        public string CitizenshipStatusID { get; set; }
        public string CountryID { get; set; }
        public List<transaction_type> _TransactionType { get; set; }
        public List<transaction_type> _HintsList { get; set; }
    }

    public class AccountsHeads
    {
        public string AccountHeadDescription { get; set; }
        public string AccountHeadDigits { get; set; }
        public string AccountHeadNumber { get; set; }
        public string ControlAccount { get; set; }
        public string AccountGroupNumber { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string AccountGroup { get; set; }
        public string AccountHeadPicImage { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string AccountHeadPic { get; set; }
        public string AccountGroupPic { get; set; }
        public string EntityFeedchannelID { get; set; }
        public string AccountGroupDigits { get; set; }
        public string AccountGroupDescription { get; set; }
        public string AccountOrEntity { get; set; }
    }

    public class HisabKitabTransactions
    {
        public string test3 { get; set; }
        public string test2 { get; set; }

        public string OpeningBalanceNegative { get; set; }
        public string OpeningBalancePositive { get; set; }

        public string PFormattedBalance { get; set; }
        public string NFormattedBalance { get; set; }

        public string Addres { get; set; }
        public string GroupOrAccountTitle { get; set; }
        public string FormattedBalancePositive { get; set; }
        public string FormattedBalanceNegative { get; set; }
        public string AddressString { get; set; }
        public string TaxForLineID { get; set; }
        public string GSTDetailsRequired { get; set; }
        public string TDSDetailsRequired { get; set; }
        public string PaymentDetailsRequired { get; set; }
        public string ShowInSettlement { get; set; }
        public string AddressID { get; set; }
        public string EntityFeedChannelTitle { get; set; }
        public string AdressString2 { get; set; }
        public string BankCode { get; set; }
        public string BankAccountNumber { get; set; }
        public string ConnectedSince { get; set; }
        public string AccountOrEntity { get; set; }
        public string ShowReconcile { get; set; }
        public string FormatRecoDateTime { get; set; }
        public string Instrument_Acquirer_Type { get; set; }
        public string SearchColumn { get; set; }
        public string Bank { get; set; }
        public int RowNumber { get; set; }
        public int TotalRowCount { get; set; }
        public string Direction { get; set; }
        public string Directions { get; set; }
        public string formattedFromDate { get; set; }
        public string formattedToDate { get; set; }
        public double ProfitLossAmount { get; set; }
        public string FormattedAmountDirection { get; set; }
        public string PNL { get; set; }
        public string Type { get; set; }
        public int SerialNumber { get; set; }
        public string SerialNumber2 { get; set; }
        public float Balance2 { get; set; }
        public string TotalTaxPercentage { get; set; }
        public string TaxSectionCode { get; set; }
        public string IFSC { get; set; }
        public string AdressString { get; set; }
        public string LoginFeedChannelID { get; set; }
        public string EntityFeedChannel { get; set; }
        public string FormattedProfitLoss { get; set; }
        public string GSTComponentType { get; set; }
        public string TransactionValue { get; set; }
        public string TaxAmount { get; set; }
        public string InterCompanyConfirmationStatus { get; set; }
        public string Confirmed { get; set; }
        public string InterCompanyConfirmationPending { get; set; }
        public string ShowConfirmButton { get; set; }
        public string ShowConfirmationButton { get; set; }
        public string PaymentChannel_ID { get; set; }
        public string PaymentChannel { get; set; }
        public string TotalBankCash { get; set; }
        public string OverDueCount { get; set; }
        public string OverDueBalance { get; set; }
        public string FormattedFixedAssets { get; set; }
        public string TransationTypeID { get; set; }
        public string SeriesResets { get; set; }
        public string SeriesFormat { get; set; }
        public string TransationType { get; set; }
        public string Transaction_Series { get; set; }
        public string OpeningBalance { get; set; }
        public string Balance { get; set; }
        public string ClosingBalance { get; set; }
        public string AccountHeadNumber { get; set; }
        public string FeedChannelID { get; set; }
        public string Currency { get; set; }
        public string EntityFeedchannelID { get; set; }
        public string AccountGroupDescription { get; set; }
        public string AccountGroupDigits { get; set; }
        public string AccountGroupNumber { get; set; }
        public string AccountGroupPic { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string TransactionDateTIme { get; set; }
        public string TransactionTypeID { get; set; }
        public string TransactionPrintID { get; set; }
        public string UniversalTransactionID { get; set; }
        public string Amount { get; set; }
        public string AccountHeadDescription { get; set; }
        public string Title { get; set; }
        public string Currency_Prefix { get; set; }
        public string Logo { get; set; }
        public string TransactionTypeAction { get; set; }
        public string FormatTransactionDateTime { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeLogo { get; set; }
        public string TransacionSeriesVar { get; set; }
        public string TransactionID { get; set; }
        public string LineID { get; set; }
        public string FeedChannelProfilePic { get; set; }
        public string AccountHeadPic { get; set; }
        public string amount { get; set; }
        public string Level { get; set; }
        public string GroupOrAccount { get; set; }
        public string FormattedClosingBalance { get; set; }
        public string AccountGroupType { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string TransactionStatusID { get; set; }
        public string TransactionLineStatusID { get; set; }
        public string CreatedFeedChannelID { get; set; }
        public string FormattedOpeningBalance { get; set; }
        public string FormattedBalance { get; set; }
        public string RowNum { get; set; }
        public string logo { get; set; }
        public string SettledAmount { get; set; }
        public string SettleNow { get; set; }
        public string FormattedAmount { get; set; }
        public string FormattedSettledAmount { get; set; }
        public string FormattedSttleNow { get; set; }
        public string AccountHeadDigits { get; set; }
        public string ControlAccount { get; set; }
        public string FeedChannelTitle { get; set; }
        public string NotesID { get; set; }
        public string Notes { get; set; }
        public string NotesbyFeedChannelID { get; set; }
        public string NotesDateTime { get; set; }
        public string FormattedTtransactionDate { get; set; }
        public string FormatTime { get; set; }
        public string OtherAccountsName { get; set; }
        public string OtherAccountsAmount { get; set; }
        public string amount1 { get; set; }
        public string Balance1 { get; set; }
        public string FormattedDueDateTime { get; set; }
        public string Reminders { get; set; }
        public string FormatTransactionTime { get; set; }
        public string DueDateID { get; set; }
        public string ReminderID { get; set; }
        public string ReminderDateTime { get; set; }
        public string ReminnderMessage { get; set; }
        public string ReminderMessageFeediD { get; set; }
        public string TotalCr { get; set; }
        public string TotalDb { get; set; }
        public string TotalBalance { get; set; }
        public string FromDates { get; set; }
        public string Todates { get; set; }
        public string FormattedDueDate { get; set; }
        public string TotalCrafterclosing { get; set; }
        public string TotalDbafterclosing { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string PaymentTermID { get; set; }
        public string PaymentTermName { get; set; }
        public string LineDescription { get; set; }
        public string TermTypeID { get; set; }
        public string PaymendDueBasedOn { get; set; }
        public string PaymentDueValue { get; set; }
        public string Completion { get; set; }
        public string FormatPaymentDueValue { get; set; }
        public string AccountHeadPicImage { get; set; }
        public string LiabilitiesTotal { get; set; }
        public string AssetsTotal { get; set; }
        public string IncomeTotal { get; set; }
        public string ExpensesTotal { get; set; }
        public string SrNo { get; set; }
        public string Totdate { get; set; }
        public string ProfitLoss { get; set; }
        public string Sales { get; set; }
        public string OtherIncome { get; set; }
        public string Purchases { get; set; }
        public string CostofSales { get; set; }
        public string OperationalExpenses { get; set; }
        public string pOpeningBalance { get; set; }
        public string pBalance { get; set; }
        public string pClosingBalance { get; set; }
        public string pFormattedOpeningBalance { get; set; }
        public string pFormattedBalance { get; set; }
        public string pFormattedClosingBalance { get; set; }
        public string ToReceive { get; set; }
        public string ToPay { get; set; }
        public string BankCash { get; set; }
        public string AssetsLiabilities { get; set; }
        public string FixedAssets { get; set; }
        public string InventoryStock { get; set; }
        public string FormattedToReceive { get; set; }
        public string FormattedToPay { get; set; }
        public string FormattedBankCash { get; set; }
        public string FormattedAssetsLiabilities { get; set; }
        public string FormattedCostofSales { get; set; }
        public string overdue { get; set; }
        public string FormattedBalanceAmount { get; set; }
        public string ZeroAtPeriodBeginning { get; set; }
        public string BalanceType { get; set; }
        public string AccountGroupTypeDigits { get; set; }
        public string PaymentTermType { get; set; }
        public string SeriesResetsID { get; set; }
        public string BankAccountsTotal { get; set; }
        public string CashAccountsTotal { get; set; }
        public string DimensionSetID { get; set; }
        public string PresetID { get; set; }
        public string DimensionID { get; set; }
        public string DimensionValueID { get; set; }
        public string SetDescription { get; set; }
        public string PaymentInstrumentChannelID { get; set; }
        public string InstrumentAcquirerID { get; set; }
        public string InstrumentID { get; set; }
        public string InstrumentDate { get; set; }
        public string PaymentStatusID { get; set; }
        public string DimensionDescription { get; set; }
        public string DimensionValue { get; set; }
        public string PaymentInstrument_Description { get; set; }
        public string PaymentInstrument_TypeID { get; set; }
        public string InstrumentAcquirerTypeID { get; set; }
        public string BankID { get; set; }
        public string BankShortName { get; set; }
        public string BankLongName { get; set; }
        public string BRANCH { get; set; }
        public string DISTRICT { get; set; }
        public string id { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentDirection { get; set; }
        public string QuickRatio { get; set; }
        public string InventoryTurnoverRatio { get; set; }
        public string AssetTurnOverRatio { get; set; }
        public string GrossMargin { get; set; }
        public string NetMargin { get; set; }
        public string DebtEquityRatio { get; set; }
        public string InterestCoverageRatio { get; set; }
        public string CheckStatus { get; set; }
        public string BANK { get; set; }
        public string PaymentChannelID { get; set; }
        public string PaymentInstrumentTypeID { get; set; }
        public string NewInstrumentID { get; set; }
        public string ContactID { get; set; }
        public string FeedChannelParticipantTypeID { get; set; }
        public string Banner { get; set; }
        public string Applicant_ID { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Details { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string FormatAmount { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string Reconciled { get; set; }
        public string RecoNote { get; set; }
        public string TaxCode { get; set; }
        public string TaxPercentage { get; set; }
        public string TaxAddressID { get; set; }
        public string ReconcileTransactions { get; set; }
        public string AmountDirection { get; set; }
        public string AmountInWords { get; set; }
        public string LineNo { get; set; }
        public string TotalTaxAmount { get; set; }
        public string[] DimensionData { get; set; }
        public string[] OtherAccountsAmountValues { get; set; }
        public float FAmount { get; set; }
        public float FAAmount { get; set; }
        public string Date { get; set; }
        public string TaxNo { get; set; }
        public string TxnType { get; set; }
        public string Entity { get; set; }
        public string Addresss { get; set; }
        public string AccountHead { get; set; }
        public string DimensionColumns { get; set; }
        public string Total { get; set; }
        public int TreeLevel { get; set; }
        public string Government_ID_Description { get; set; }
        public string ShortName { get; set; }
        public string ID_Issue_Date { get; set; }
        public string ID_Validity_Date { get; set; }
        public string ID_number { get; set; }
        public string Status { get; set; }
        public string fq { get; set; }
        public string frate { get; set; }
        public string famount { get; set; }
        public string Settlements { get; set; }
        public List<HisabKitabTransactions> Headerlines { get; set; }
        public List<HisabKitabTransactions> hk_transactions { get; set; }
        public List<HisabKitabTransactions> hk_transaction_ledger { get; set; }
        public List<HisabKitabTransactions> hk_transaction_sub_ledger { get; set; }
        public List<HisabKitabTransactions> crm_feed_hk_transaction_notes { get; set; }
        public List<HisabKitabTransactions> crm_feed_hk_transaction_Reminders { get; set; }
        public List<HisabKitabTransactions> AllEntries { get; set; }
        public List<HisabKitabTransactions> DueDatesList { get; set; }
        public List<HisabKitabTransactions> BalanceList { get; set; }
        public List<HisabKitabTransactions> Paymentterms { get; set; }
        public List<HisabKitabTransactions> Paymenttermdetails { get; set; }
        public List<HisabKitabTransactions> PaymentTerms { get; set; }
        public List<HisabKitabTransactions> PaymentTermsDetailsLines { get; set; }
        public List<HisabKitabTransactions> AcountGroupTypelist { get; set; }
        public List<HisabKitabTransactions> AcountGroup { get; set; }
        public List<HisabKitabTransactions> AcountHeadGroup { get; set; }
        public List<HisabKitabTransactions> Transaction_hk_Series { get; set; }
        public List<HisabKitabTransactions> ToRecieve_List { get; set; }
        public List<HisabKitabTransactions> ToPay_list { get; set; }
        public List<HisabKitabTransactions> DimensionValues { get; set; }
        public List<HisabKitabTransactions> PaymentDetails { get; set; }
        public List<HisabKitabTransactions> Presets { get; set; }
        public List<HisabKitabTransactions> _PersonalDetails { get; set; }
        public List<HisabKitabTransactions> GstLines { get; set; }
        public List<HisabKitabTransactions> SplitString { get; set; }
        public List<HisabKitabTransactions> TaxList { get; set; }
        public List<HisabKitabTransactions> FromTaxDocument { get; set; }
        public List<HisabKitabTransactions> ToTaxDocument { get; set; }
    }


    public class AllEntriesLines
    {
        public string EntityFeedChannelID { get; set; }
        public string UniversalTransactionID { get; set; }
        public string TransactionDateTIme { get; set; }
        public string TransactionTypeID { get; set; }
        public string AccountOrEntity { get; set; }
        public string TransacionSeriesVar { get; set; }
        public string TransactionID { get; set; }
        public string TransactionPrintID { get; set; }
        public string TransactionStatusID { get; set; }
        public string LineID { get; set; }
        public string AccountHeadNumber { get; set; }
        public string Currency { get; set; }
        public string Amount { get; set; }
        public string TransactionLineStatusID { get; set; }
        public string FeedChannelID { get; set; }
        public string AccountHeadDescription { get; set; }
        public string AccountGroupDescription { get; set; }
        public string Title { get; set; }
        public string Logo { get; set; }
        public string FormatTransactionDateTime { get; set; }
        public string ShowConfirmButton { get; set; }
        public string TransactionType { get; set; }
        public string CreatedFeedChannelID { get; set; }
        public string AddressID { get; set; }
        public string InterCompanyConfirmationStatus { get; set; }
        public string FeedChannelParticipantTypeID { get; set; }
        public string Banner { get; set; }
        public string Applicant_ID { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Details { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string LoginFeedChannelID { get; set; }
        public List<AllEntriesLines> _PersonalDetails { get; set; }
        public List<AllEntriesLines> AllEntries { get; set; }

    }







    public class A_G_H
    {
        public string EntityFeedChannelID { get; set; }
        public string AccountGroupType { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string ZeroAtPeriodBeginning { get; set; }
        public string BalanceType { get; set; }
        public string AccountGroupTypeDigits { get; set; }
        public string AccountGroupDescription { get; set; }
        public string AccountGroupDigits { get; set; }
        public string AccountGroupNumber { get; set; }
        public string AccountGroupPic { get; set; }
        public string EntityFeedchannelID { get; set; }
        public int GroupLevel { get; set; }

        public string AccountHeadDescription { get; set; }
        public string AccountHeadDigits { get; set; }
        public string AccountHeadNumber { get; set; }
        public string ControlAccount { get; set; }
        public string AccountHeadPic { get; set; }
        public string AccountHeadPicImage { get; set; }
        public List<A_G_H> AcountHeadGroup { get; set; }
        public List<A_G_H> AcountGroupTypelist { get; set; }
        public List<A_G_H> AcountGroup { get; set; }

    }

    public class VaucherPrint
    {

        public string FTitle { get; set; }
        public string AccoountOrEntity { get; set; }
        public string FeedChannel_ID { get; set; }
        public string TotalAmount { get; set; }
        public string TotalTaxAmounts { get; set; }
        public string TAmountInWords { get; set; }
        public string FromAdressString { get; set; }
        public string ToAddress { get; set; }
        public string FromAddarCard { get; set; }
        public string ToAdharCard { get; set; }
        public string FromPancard { get; set; }
        public string ToPancard { get; set; }
        public string AlternateUnitID { get; set; }
        public int Showstatus { get; set; }
        public string fq { get; set; }
        public string frate { get; set; }
        public string famount { get; set; }
        public string HarmonicCode { get; set; }
        public string ItemUnit { get; set; }
        public int LineNo { get; set; }
        public string ItemDimensionPresetID { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string DimensionSetID { get; set; }
        public int TotalRowCount { get; set; }
        public int RowNumber { get; set; }
        public string UniversalTransactionID { get; set; }
        public string TransactionDateTIme { get; set; }
        public string TransactionTypeID { get; set; }
        public string TransacionSeriesVar { get; set; }
        public string TransactionID { get; set; }
        public string TransactionPrintID { get; set; }
        public string TransactionStatusID { get; set; }
        public string CreatedFeedChannelID { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeAction { get; set; }
        public string TransactionTypeLogo { get; set; }
        public string FormattedTtransactionDate { get; set; }
        public string FormatTime { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Title { get; set; }
        public string AmountInWords { get; set; }
        public string AddressID { get; set; }
        public string AdressString { get; set; }
        public string AdressString2 { get; set; }
        public string AccountOrEntity { get; set; }
        public string LineID { get; set; }
        public string AccountHeadNumber { get; set; }
        public string Currency { get; set; }
        public string Amount { get; set; }
        public string TransactionLineStatusID { get; set; }
        public string Reconciled { get; set; }
        public string RecoNote { get; set; }
        public string TaxCode { get; set; }
        public string TaxSectionCode { get; set; }
        public string TaxPercentage { get; set; }
        public string TaxAddressID { get; set; }
        public string AccountHeadDescription { get; set; }
        public string AccountHeadDigits { get; set; }
        public string AccountGroupNumber { get; set; }
        public string AccountHeadPic { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string ReconcileTransactions { get; set; }
        public string AccountGroupDescription { get; set; }
        public string FormattedAmount { get; set; }
        public string FormatAmount { get; set; }
        public double FAmount { get; set; }
        public string TaxForLineID { get; set; }
        public string Direction { get; set; }
        public string Directions { get; set; }
        public string FormattedClosingBalance { get; set; }
        public string FeedChannelTitle { get; set; }
        public string logo { get; set; }
        public string FeedChannelID { get; set; }
        public string NotesID { get; set; }
        public string Notes { get; set; }
        public string NotesbyFeedChannelID { get; set; }
        public string NotesDateTime { get; set; }
        public string DueDateID { get; set; }
        public string ReminderID { get; set; }
        public string ReminderDateTime { get; set; }
        public string ReminnderMessage { get; set; }
        public string ReminderMessageFeediD { get; set; }
        public string FormattedDueDate { get; set; }
        public string PaymentTermID { get; set; }
        public string PaymentTermName { get; set; }
        public string PresetID { get; set; }
        public string DimensionID { get; set; }
        public string DimensionValueID { get; set; }
        public string SetDescription { get; set; }
        public string DimensionDescription { get; set; }
        public string DimensionValue { get; set; }
        public string PaymentInstrumentChannelID { get; set; }
        public string InstrumentAcquirerID { get; set; }
        public string InstrumentID { get; set; }
        public string InstrumentDate { get; set; }
        public string PaymentStatusID { get; set; }
        public string BANK { get; set; }
        public string IFSC { get; set; }
        public string PaymentStatus { get; set; }
        public string BRANCH { get; set; }
        public string PaymentChannel { get; set; }
        public string GSTComponentType { get; set; }
        public int Q { get; set; }
        public string TransactionValue { get; set; }
        public string TaxAmount { get; set; }
        public string WarehouseAddressID { get; set; }
        public string ItemNumber { get; set; }
        public string Rate { get; set; }
        public string BatchNumber { get; set; }
        public string SerialNumber { get; set; }
        public string Cost { get; set; }
        public string WarehouseBinID { get; set; }
        public string ItemShortName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemDigits { get; set; }
        public string ItemGroupNumber { get; set; }
        public string ItemGroupTypeNumber { get; set; }
        public string ItemWt { get; set; }
        public string ItemWtUnit { get; set; }
        public string ItemLength { get; set; }
        public string ItemBreadth { get; set; }
        public string ItemHeight { get; set; }
        public string ItemLengthUnit { get; set; }
        public string FormattedSettledAmount { get; set; }
        public string FormattedBalanceAmount { get; set; }
        public string overdue { get; set; }
        public string Government_ID_Description { get; set; }
        public string ShortName { get; set; }
        public string ID_Issue_Date { get; set; }
        public string ID_Validity_Date { get; set; }
        public string ID_number { get; set; }
        public string Status { get; set; }
        public string TotalTaxPercentage { get; set; }
        public string TotalTaxAmount { get; set; }
        public string TaxFAmount { get; set; }
        public string FormatedTaxAmount { get; set; }
        public double FAAmount { get; set; }
        public string Logo { get; set; }
        public string FormatTransactionDateTime { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string EntityFeedChannel { get; set; }
        public string Addresss { get; set; }
        public string OrderNo { get; set; }
        public string OrderDateTime { get; set; }
        public string PaymentBankAccountNumber { get; set; }
        public string DeliveryNoteNo { get; set; }
        public string DeliveryDateTime { get; set; }
        public string PartyReferences { get; set; }
        public string OtherReferences { get; set; }
        public string DispatchDocumentNo { get; set; }
        public string DispatchThrough { get; set; }
        public string FormatOrderDateTime { get; set; }
        public string FormatDeliveryDateTime { get; set; }
        public string TermsofDelivery { get; set; }
        public string BankCode { get; set; }
        public string BankAccountNumber { get; set; }
        public string locality_name { get; set; }
        public string TotalInAmount { get; set; }
        public string TotalOutAMount { get; set; }
        public string TotalInQty { get; set; }
        public string TotalOutQty { get; set; }
        public string FBatchManufacturingDateTime { get; set; }
        public string FBatchExpiryDateTime { get; set; }
        public string AccountGroupType { get; set; }
        public string Level { get; set; }
        public string GroupOrAccount { get; set; }
        public string OpeningBalance { get; set; }
        public string Balance { get; set; }
        public string ClosingBalance { get; set; }
        public string FormattedOpeningBalance { get; set; }
        public string FormattedBalance { get; set; }
        public string pOpeningBalance { get; set; }
        public string pBalance { get; set; }
        public string pClosingBalance { get; set; }
        public string pFormattedOpeningBalance { get; set; }
        public string pFormattedBalance { get; set; }
        public string pFormattedClosingBalance { get; set; }
        public int TreeLevel { get; set; }
        public string Type { get; set; }
        public string ProfitLoss { get; set; }
        public string FormattedAmountDirection { get; set; }
        public string LiabilitiesTotal { get; set; }
        public string AssetsTotal { get; set; }
        public string FormattedProfitLoss { get; set; }
        public double ProfitLossAmount { get; set; }
        public List<VaucherPrint> AllEntries { get; set; }
        public List<VaucherPrint> hk_transactions { get; set; }
        public List<VaucherPrint> hk_transaction_ledger { get; set; }
        public List<VaucherPrint> hk_transaction_sub_ledger { get; set; }
        public List<VaucherPrint> crm_feed_hk_transaction_notes { get; set; }
        public List<VaucherPrint> crm_feed_hk_transaction_Reminders { get; set; }
        public List<VaucherPrint> DueDatesList { get; set; }
        public List<VaucherPrint> PaymentTerms { get; set; }
        public List<VaucherPrint> PaymentTermsDetailsLines { get; set; }
        public List<VaucherPrint> DimensionValues { get; set; }
        public List<VaucherPrint> PaymentDetails { get; set; }
        public List<VaucherPrint> GstLines { get; set; }
        public List<VaucherPrint> FromTaxDocument { get; set; }
        public List<VaucherPrint> ToTaxDocument { get; set; }
        public List<VaucherPrint> ItemLine { get; set; }
        public List<VaucherPrint> DimensionLines { get; set; }
        public List<VaucherPrint> HeaderLines { get; set; }
        public List<VaucherPrint> InvoiceData { get; set; }
        public List<VaucherPrint> BalanceList { get; set; }

    }
    public class InvoiceBill
    {
        public int LineNo { get; set; }
        public string Particulars { get; set; }
        public string UnitValue { get; set; }
        public string PercentageRate { get; set; }
        public string fBillLineAmount { get; set; }
        public string fNetAmount { get; set; }
        public string AmountInwords { get; set; }
        public string fbillDateTime { get; set; }
        public string BillNumber { get; set; }
        public string SalesBillID { get; set; }
        public string ItemDescription { get; set; }
        public string BillByTitle { get; set; }
        public string BillByLogo { get; set; }
        public string BillToTitle { get; set; }
        public string BilltoLogo { get; set; }
        public string fSalesbillDateTime { get; set; }
        public string BillToFeedChannelID { get; set; }
        public string BillByFeedChannelID { get; set; }
        public string BillByAddressID { get; set; }
        public string BillToAddressID { get; set; }
        public string BillByPAN { get; set; }
        public string BillToPAN { get; set; }
        public string BillByGST { get; set; }
        public string BillToGST { get; set; }
        public string ByAddress { get; set; }
        public string ToAddress { get; set; }
        public string ByState_name { get; set; }
        public string ByPinCode { get; set; }
        public string ToState_name { get; set; }
        public string ToPinCode { get; set; }
        public List<InvoiceBill> Billdata { get; set; }
        public List<InvoiceBill> BillData2 { get; set; }
        public List<GSTInvoiceBill> GstLines { get; set; }
        public List<CompanyReg> BillByCompanyReg { get; set; }
        public List<FeedChannelAddress> BillByAddress { get; set; }
        public List<CompanyReg> BilltoCompanyReg { get; set; }
        public List<FeedChannelAddress> BillToAddress { get; set; }
    }
    public class CompanyReg
    {
        public string RegistrationTypeID { get; set; }
        public string RegistrationNumber { get; set; }
        public string AddressName { get; set; }
    }
    public class FeedChannelAddress
    {
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string city { get; set; }
        public string state_name { get; set; }
        public string PinCode { get; set; }
    }
    public class BankDetail
    {
        public string Account_No { get; set; }
        public string BANK { get; set; }
        public string BRANCH { get; set; }
        public string IFSC { get; set; }
    }
    public class GSTInvoiceBill
    {

        public int LineNo { get; set; }
        public int index { get; set; }
        public string TaxCode { get; set; }
        public string HSNSAC { get; set; }
        public string TaxComponentType { get; set; }
        public string fsTaxableValue { get; set; }
        public string TaxPercentage { get; set; }
        public string fsAmount { get; set; }
        public string fTaxTotal { get; set; }
    }
    public class feedchanneldetails
    {
        public string FeedChannelParticipantTypeID { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string Title { get; set; }
        public string Applicant_ID { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Details { get; set; }
        public string FeedChannelID { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string currencyid { get; set; }
        public string currency { get; set; }
        public string TaxStatusID { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string LLoginFeedChannelID { get; set; }
        public string FeedChannelStatusID { get; set; }
        public string ConnectedSince { get; set; }


    }
    public class UserProfileDetails
    {
        public string salutation { get; set; }
        public string mobile_Country_Code { get; set; }
        public string Contact_ID { get; set; }
        public string Government_ID { get; set; }
        public string ID_Issue_Date { get; set; }
        public string ID_Validity_Date { get; set; }
        public string ID_Number { get; set; }
        public string Record_ID { get; set; }
        public string Status { get; set; }
        public string created_date { get; set; }
        public string DcoumentImageID { get; set; }
        public string DcoumentRecord_ID { get; set; }
        public string doc_image { get; set; }
        public string description { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string Title { get; set; }
        public string Applicant_ID { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Details { get; set; }
        public string FeedChannelID { get; set; }
        public string FeedChannel_ID { get; set; }
        public string DocumentTypeID { get; set; }
        public string DocumentType_Name { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string FeedChannelParticipantTypeID { get; set; }
        public string FeedChannelStatusID { get; set; }
        public string ContactAddressID { get; set; }
        public string ContactAddressTypeID { get; set; }
        public string AddressNickName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string FlatUnitNo { get; set; }
        public string BuildingName { get; set; }
        public string LocalityID { get; set; }
        public string CityID { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string PinCode { get; set; }
        public string Landmark1 { get; set; }
        public string Landmark2 { get; set; }
        public string Longitude { get; set; }
        public string latitude { get; set; }
        public string ContactAddressType { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string StateID { get; set; }
        public string TaxStatusID { get; set; }
        public string CitizenshipStatusID { get; set; }
        public string CountryID { get; set; }
        public string State_Name { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string district_id { get; set; }
        public string RegionID { get; set; }
        public string PlaceName { get; set; }
        public string PlaceType { get; set; }
        public string gender { get; set; }
        public string dob { get; set; }
        public string doa { get; set; }
        public GovnIDImageHome _GovnIDImageHome { get; set; }

        public List<UserProfileDetails> _GovermentDocument { get; set; }
        public List<UserProfileDetails> AllAddress { get; set; }
        public List<UserProfileDetails> _AddressType { get; set; }
        public List<UserProfileDetails> _City { get; set; }
    }
    public class GovnIDImageHome
    {
        public string Document { get; set; }
        public string doc_description { get; set; }
    }
    public class CompanyProfileDetails
    {
        public string Company_ID { get; set; }
        public string name { get; set; }
        public string created_date { get; set; }
        public string Company_Typeid { get; set; }
        public string TaxStatusID { get; set; }
        public string website_Id { get; set; }
        public string Established_Since { get; set; }
        public string Website_Url { get; set; }
        public string Profile { get; set; }
        public string Active { get; set; }
        public string Subscription_Number { get; set; }
        public string Applicant_ID { get; set; }
        public string CompanyLogo { get; set; }
        public string CompanyBanner { get; set; }
        public string Status { get; set; }
        public string BusinessCategoryID { get; set; }
        public string BusinessSubCategoryID { get; set; }
        public string CompanyAddressID { get; set; }
        public string Company_Address_typeID { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string district_id { get; set; }
        public string region_id { get; set; }
        public string locality_id { get; set; }
        public string Landmark { get; set; }
        public string PinCode { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string PageLogo { get; set; }
        public string PageBanner { get; set; }
        public string PageTitle { get; set; }
        public string PageFeedChannelID { get; set; }
        public string CanEdit { get; set; }

        public List<CompanyProfileDetails> CompanyListing { get; set; }
    }
    public class Address
    {
        public string ContactAddressID { get; set; }
        public string ContactAddressTypeID { get; set; }
        public string AddressNickName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string FlatUnitNo { get; set; }
        public string BuildingName { get; set; }
        public string LocalityID { get; set; }
        public string CityID { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string PinCode { get; set; }
        public string Landmark1 { get; set; }
        public string Landmark2 { get; set; }
        public string Longitude { get; set; }
        public string latitude { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string ContactAddressType { get; set; }
        public string StateID { get; set; }
        public string CountryID { get; set; }
        public string TaxStatusID { get; set; }
        public string CitizenshipStatusID { get; set; }



    }

    public class FinancialYears
    {
        public string EntityFeedChannelID { get; set; }
        public string FinancialYearID { get; set; }
        public string FinancialYear { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string FYStatusID { get; set; }
        public string Currency { get; set; }
        public List<FinancialYears> Fin_list { get; set; }

    }

    public class OxyProjects
    {
        public string Project_id { get; set; }
        public string Project_Name { get; set; }
        public string Project_SubType { get; set; }
        public string City_Id { get; set; }
        public string Locality_Id { get; set; }
        public string Pincode { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public string Site_Address { get; set; }
        public string Developer_Id { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string AutoID { get; set; }
        public string Company_ID { get; set; }
        public string CompanyAddressID { get; set; }
        public string CompanyDesignationID { get; set; }
        public string ProfilePic { get; set; }
        public string Designations { get; set; }
        public string applicant_id { get; set; }
        public string FeedChannelID { get; set; }
        public string From_Date { get; set; }
        public string To_Date { get; set; }
        public string Status { get; set; }
        public string ProjectLogo { get; set; }
        public string ProjectBanner { get; set; }
        public List<OxyProjects> Project_List { get; set; }
    }
    public class GSt
    {

        public string FeedChannel_ID { get; set; }
        public int TransactionStatusID { get; set; }
        public string LineIDNumber { get; set; }
        public string TaxForLineID { get; set; }
        public int LineIDes { get; set; }
        public string Directions { get; set; }
        public string slidequestion { get; set; }
        public string LineNumber { get; set; }
        public string FormattedClosingBalance { get; set; }
        public string TDSRatesID { get; set; }
        public string lineid { get; set; }
        public string CountryCode { get; set; }
        public string GSTRateShortCode { get; set; }
        public string RatePersentage { get; set; }
        public string RateDescription { get; set; }
        public string CountryID { get; set; }
        public string StateShortCode { get; set; }
        public string HarmonicCode { get; set; }
        public string GSTComponentType { get; set; }
        public string ShortName { get; set; }
        public string HarmonicID { get; set; }
        public string AccountHeadnumber { get; set; }
        public string AccountHeadDescription { get; set; }
        public string Amount { get; set; }
        public string amountdirection { get; set; }
        public string AccountGroupDescription { get; set; }
        public string FormattedAmount { get; set; }
        public string FormatAmount { get; set; }
        public string FormattedAmountDirection { get; set; }
        public string TotalAmountAmount { get; set; }
        public string Percentage { get; set; }
        public string FromDate { get; set; }
        public string StateID { get; set; }
        public string ContryName { get; set; }
        public string ServiceGoodsDescription { get; set; }
        public string TDSID { get; set; }
        public string TDSDescription { get; set; }
        public string SelectionDescription { get; set; }
        public string DueOn { get; set; }
        public string CitizenshipTypeID { get; set; }
        public string CompanyTaxStatusID { get; set; }
        public string TDSPercentage { get; set; }
        public string ThresholdValue { get; set; }
        public string Thresholdon { get; set; }
        public string Thresholdperiod { get; set; }
        public string ToDate { get; set; }
        public string TDSSection { get; set; }
        public string TaxCode { get; set; }
        public string CitizenDescription { get; set; }
        public string TaxStatusDescription { get; set; }
        public string Culture { get; set; }
        public string LineID { get; set; }
        public string Type { get; set; }
        public string EntityCountryID { get; set; }
        public string EntityStateID { get; set; }
        public string FeedChannelStateID { get; set; }
        public string TaxSectionCode { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string TransactionTypeID { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeAction { get; set; }
        public string TransactionTypeLogo { get; set; }
        public string InterCompanyTransactionTypeID { get; set; }
        public string ReverseTransactionTypeID { get; set; }
        public string Time { get; set; }
        public string Date { get; set; }
        public string SlideQuestion { get; set; }
        public string SlideHint { get; set; }
        public string DefaultAccountHeadNumber { get; set; }
        public string DefaultGroupNumber { get; set; }
        public string Direction { get; set; }
        public string AmountDirection { get; set; }
        public string AccountOrEntity { get; set; }
        public string PaymentDetailsRequired { get; set; }
        public string GSTDetailsRequired { get; set; }
        public string TDSDetailsRequired { get; set; }
        public string AccountHeadDigits { get; set; }
        public string AccountHeadNumber { get; set; }
        public string ControlAccount { get; set; }
        public string AccountGroupNumber { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string AccountGroup { get; set; }
        public string AccountHeadPicImage { get; set; }
        public string AccountGroupPic { get; set; }
        public string AccountHeadPic { get; set; }
        public string EntityFeedchannelID { get; set; }
        public string AccountGroupDigits { get; set; }
        public string UniversalTransactionID { get; set; }
        public string Currency { get; set; }
        public string TransactionLineStatusID { get; set; }
        public string Reconciled { get; set; }
        public string RecoNote { get; set; }
        public string TaxPercentage { get; set; }
        public string TaxAddressID { get; set; }
        public string AccoountorEntity { get; set; }
        public string AmountInWords { get; set; }
        public string FeedChannelID { get; set; }
        public string Title { get; set; }
        public string ProfilePic { get; set; }
        public string TaxAddToLineNo { get; set; }

        public string TaxAmountMultiplier { get; set; }
        public string TaxAccountDirection { get; set; }

        public List<GSt> hk_transaction_ledger { get; set; }
        public List<GSt> _RateList { get; set; }
        public List<GSt> _TransactionType { get; set; }
        public List<GSt> _HintsList { get; set; }
        public List<GSt> AccountHeads { get; set; }

        public List<GSt> AddNewItemFirstTable { get; set; }
        public List<GSt> AddNewItemSecondTables { get; set; }
    }
    public class Dimensions
    {
        public string EntityFeedChannelID { get; set; }
        public string DimensionID { get; set; }
        public string Description { get; set; }
        public string ValueID { get; set; }
        public string Value { get; set; }
        public string ParentValueID { get; set; }
        public string DimensionSetID { get; set; }
        public string LineID { get; set; }
        public string TransactionTypeID { get; set; }
        public string TransactionType { get; set; }
        public string SetDescription { get; set; }
        public string ParentValue { get; set; }
        public string DimensionDescription { get; set; }



        public List<Dimensions> GetDimensionsValues { get; set; }
        public List<Dimensions> GetDimensions { get; set; }
        public List<Dimensions> GetDimensionsSet { get; set; }
        public List<Dimensions> GetDimensionsValuesSet { get; set; }

    }

    public class ItemGroups
    {

        public string RatePersentage { get; set; }
        public string RateDescription { get; set; }
        public string GSTRateShortCode { get; set; }


        public string ReturnCode { get; set; }
        public string ProductionReceiptAccount { get; set; }
        public string ProductionReceiptAccounts { get; set; }
        public string ProductionIssueAccount { get; set; }
        public string ProductionIssueAccounts { get; set; }
        public string GoodsInTransitAccount { get; set; }
        public string GoodsInTransitAccounts { get; set; }
        public string fSerialDate { get; set; }
        public string fSerialtime { get; set; }
        public string fBatchDate { get; set; }
        public string fBatchtime { get; set; }
        public string fBatchManufacturingDate { get; set; }
        public string fBatchManufacturingtime { get; set; }
        public string fBatchExpiryDate { get; set; }
        public string fBatchExpirytime { get; set; }
        public string CanEdit { get; set; }
        public string PriceLevelName { get; set; }
        public string FromType { get; set; }
        public string LineID { get; set; }
        public string AccountHeadNumber { get; set; }
        public string AccountHeadDescription { get; set; }
        public string IssueAccountHeadNumber { get; set; }
        public string IssueAccountHeadDescription { get; set; }
        public string PurchaseAccountHeadNumber { get; set; }
        public string SalesAccountHeadNumber { get; set; }
        public string ConsumptionAccountHeadNumber { get; set; }
        public string ExpenseAccountHeadNumber { get; set; }
        public string SaleAccountHeadDescription { get; set; }
        public string PurchaseAccountHeadDescription { get; set; }
        public string ExpenseAccountHeadDescription { get; set; }
        public string ConsumptionsSaleAccountHeadDescription { get; set; }
        public string MesurementUnit { get; set; }
        public string AlternativeUnit { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string ItemGroupType { get; set; }
        public string ItemGroupTypeNumber { get; set; }
        public string ItemGroupTypeDigits { get; set; }
        public string RequireWarehouse { get; set; }
        public string ConsumptionPosting { get; set; }
        public string ItemGroupTypeID { get; set; }
        public string ItemGroupDescrption { get; set; }
        public string ItemGroupDigits { get; set; }
        public string ItemGroupNumber { get; set; }
        public string ItemGroupPic { get; set; }
        public string MesurementUnitID { get; set; }
        public string AlternativeUnitID { get; set; }
        public string ItemShortName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemDigits { get; set; }
        public string ItemNumber { get; set; }
        public string ItemWtItemWtUnit { get; set; }
        public string ItemLength { get; set; }
        public string ItemBreadth { get; set; }
        public string ItemHeight { get; set; }
        public string ItemLengthUnit { get; set; }
        public string LinkedtoStockUnitID { get; set; }
        public string FeedID { get; set; }
        public string ItemWtUnitName { get; set; }
        public string ItemLengthUnitName { get; set; }
        public string StockUnitName { get; set; }
        public string HarmonicCode { get; set; }
        public string ItemWt { get; set; }
        public string ItemWtUnit { get; set; }
        public string Setdescription { get; set; }
        public string DimensionSetID { get; set; }
        public string Rate { get; set; }
        public string QuantityUnit { get; set; }
        public string Currency { get; set; }
        public string FromDate { get; set; }
        public string QuantityUnitName { get; set; }
        public string FormatFromDate { get; set; }
        public string TotalPrice { get; set; }
        public string ItemQuantityUnitName { get; set; }
        public string QuantityUnitID { get; set; }
        public string UniversalTransactionID { get; set; }
        public string WarehouseAddressID { get; set; }
        public string ItemDimensionPresetID { get; set; }
        public string Q { get; set; }
        public string Amount { get; set; }
        public string StockUnitID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string CreatedbyFeedChannelID { get; set; }
        public string BrandbyFeedChannelID { get; set; }
        public string StockUnitModel { get; set; }
        public string StockUnitTopicID { get; set; }
        public string StockUnitDescription { get; set; }
        public string StockUnitServiceDescription { get; set; }
        public string StockUnitWarrantyDescription { get; set; }
        public string UpdateDateTime { get; set; }
        public string DimensionPresetID { get; set; }
        public string ItemQUnitName { get; set; }
        public string ItemRate { get; set; }
        public string CountryID { get; set; }
        public string StateShortCode { get; set; }
        public string TaxCode { get; set; }
        public string TaxSectionCode { get; set; }
        public string GSTComponentType { get; set; }
        public string ShortName { get; set; }
        public string HarmonicID { get; set; }
        public string AccountHeadnumber { get; set; }
        public string Percentage { get; set; }
        public string AccountGroupDescription { get; set; }
        public string Culture { get; set; }
        public string TaxAddToLineNo { get; set; }
        public string FormattedAmount { get; set; }
        public string FormatAmount { get; set; }
        public string FormattedAmountDirection { get; set; }
        public string SetDescription { get; set; }
        public string Direction { get; set; }
        public string Directions { get; set; }
        public string ItemInventoryCostingMethodID { get; set; }
        public string ItemInventoryCostingMethod { get; set; }
        public string ShortDescription { get; set; }
        public string BatchNumber { get; set; }
        public string SerialNumber { get; set; }
        public string Cost { get; set; }
        public string WarehouseBinID { get; set; }
        public string FQ { get; set; }
        public string FRate { get; set; }
        public string FAmount { get; set; }
        public string DimensionValueID { get; set; }
        public string DimensionID { get; set; }
        public string DimensionPresetWiseCosting { get; set; }
        public string WarehouseWiseCosting { get; set; }
        public string EntitySetID { get; set; }
        public string EntitySetName { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeID { get; set; }
        public string StockQ { get; set; }
        public string ItemLineID { get; set; }
        public string RateAmount { get; set; }
        public string PresetID { get; set; }
        public string ValueID { get; set; }
        public string Value { get; set; }
        public string ParentValueID { get; set; }
        public string fCurrency { get; set; }
        public string ItemUnit { get; set; }
        public string Location { get; set; }
        public string ToDate { get; set; }
        public float Qs { get; set; }
        public string AdressString2 { get; set; }
        public string EntityFeedChannelTitle { get; set; }
        public string FAmountOut { get; set; }
        public string FRateOut { get; set; }
        public string FQOut { get; set; }
        public string OQ { get; set; }
        public string OAmount { get; set; }
        public string FOQ { get; set; }
        public string FOAmount { get; set; }
        public string FORate { get; set; }
        public string BatchNoSeriesResetsat { get; set; }
        public string BatchNoSeries { get; set; }
        public string SerialNoSeriesResetsat { get; set; }
        public string SerialNoSeries { get; set; }
        public string IsBatchLine { get; set; }
        public string StockCurrency { get; set; }
        public string BatchID { get; set; }
        public string SerialID { get; set; }
        public string BatchNo { get; set; }
        public string BatchDescription { get; set; }
        public string BatchDateTime { get; set; }
        public string SerialNo { get; set; }
        public string SerialDateTime { get; set; }
        public string BatchManufacturingDateTime { get; set; }
        public string BatchExpiryDateTime { get; set; }
        public string InterStateGSTPercentage { get; set; }
        public string CentralGSTPercentage { get; set; }
        public string StateGSTPercentage { get; set; }
        public string ReturnValue { get; set; }

        public List<ItemGroups> _item_inventory { get; set; }
        public List<ItemGroups> _item_inventory_Details { get; set; }
        public List<ItemGroups> _ItemGroupTypes { get; set; }
        public List<ItemGroups> _item_groups { get; set; }

    }

    public class GstRates
    {
        public string GstID { get; set; }
        public string CountryID { get; set; }
        public string CountryCode { get; set; }
        public string GSTRateShortCode { get; set; }
        public string RatePersentage { get; set; }
        public string RateDescription { get; set; }
        public string ServicesOrGoods { get; set; }
        public string ServiceGoodsDescription { get; set; }
        public string HarmonicCode { get; set; }

        public List<GstRates> _GstLines { get; set; }
    }
    public class EntitySet
    {
        public string EntitySetID { get; set; }
        public string PriceLevelName { get; set; }
        public string EntitySetName { get; set; }
        public string EntityFeedChanelID { get; set; }
        public string EntityFeedChannel { get; set; }

        public List<EntitySet> _Entitysetlist { get; set; }
        public List<EntitySet> _Entitysetentitieslist { get; set; }


    }


    public class ArapReOrderLevels
    {
        public string EntityFeedChannelID { get; set; }
        public string WareHouseAddressID { get; set; }
        public string ItemNumber { get; set; }
        public string ItemDimensionPresetID { get; set; }
        public string ReOrderLevelQuantity { get; set; }
        public string ReOrderQuantity { get; set; }
        public string ItemShortName { get; set; }
        public string AlternateUnitName { get; set; }
        public List<ArapReOrderLevels> _Arap_Re_Order_Lines { get; set; }
    }

    public class ARAPTransationType
    {
        public string EntityFeedChannelID { get; set; }
        public string ARAPTransactionTypeID { get; set; }
        public string ARAPTransactionType { get; set; }
        public string ARAPFlag { get; set; }
        public string EntityCompulsory { get; set; }
        public List<ARAPTransationType> _ArapTransactionType { get; set; }

    }

    public class ARAPHeader
    {


        public string PostToAccounts { get; set; }
        public string ItemLineCount { get; set; }
        public double TotalAmount { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string ARAPTransactionTypeID { get; set; }
        public string ARAPTransactionType { get; set; }
        public string ARAPFlag { get; set; }
        public string ARAPUniversalTransactionID { get; set; }
        public string FeedChannelID { get; set; }
        public string AddressID { get; set; }
        public string ARAPTransactionSeries { get; set; }
        public string ARAPTransactionID { get; set; }
        public string ARAPTransactionPrintID { get; set; }
        public string TransactionDateTime { get; set; }
        public string TransactionModificationDatetime { get; set; }
        public string TransactionPostingStatusID { get; set; }
        public string FormattedTtransactionDate { get; set; }
        public string FeedChannelITitle { get; set; }
        public string WareHouseAddressID { get; set; }
        public string ItemLineID { get; set; }
        public string EntitySetID { get; set; }
        public string ItemNumber { get; set; }
        public string ItemDimensionPresetID { get; set; }
        public string Currency { get; set; }
        public string Q { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string ReferenceLineID { get; set; }
        public string ReferenceARAPUniversalTransactionID { get; set; }
        public string ItemShortName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemDigits { get; set; }
        public string ItemGroupNumber { get; set; }
        public string ItemWt { get; set; }
        public string ItemWtUnit { get; set; }
        public string ItemLength { get; set; }
        public string ItemBreadth { get; set; }
        public string ItemHeight { get; set; }
        public string ItemLengthUnit { get; set; }
        public string LinkedtoStockUnitID { get; set; }
        public string FeedID { get; set; }
        public string ItemGroupDescrption { get; set; }
        public string ItemGroupDigits { get; set; }
        public string ItemGroupPic { get; set; }
        public string MesurementUnitID { get; set; }
        public string AlternativeUnitID { get; set; }
        public string HarmonicCode { get; set; }
        public string DimensionSetID { get; set; }
        public string ItemInventoryCostingMethodID { get; set; }
        public string DimensionPresetWiseCosting { get; set; }
        public string WarehouseWiseCosting { get; set; }
        public string MesurementUnit { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string FeedChannelStatusID { get; set; }
        public string logo { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string Banner { get; set; }
        public string title { get; set; }
        public string BalanceQ { get; set; }
        public string ActionType { get; set; }
        public double FAmount { get; set; }
        public string EntityFeedChannelTitle { get; set; }
        public string AdressString2 { get; set; }
        public string Government_ID_Description { get; set; }
        public string ShortName { get; set; }
        public string ID_Issue_Date { get; set; }
        public string ID_Validity_Date { get; set; }
        public string ID_number { get; set; }
        public string Status { get; set; }
        public string AmountInWords { get; set; }
        public string TotalTaxAmount { get; set; }
        public string Logo { get; set; }
        public string QSettled { get; set; }
        public string Address { get; set; }
        public string From_ShortName { get; set; }
        public string From_ID_number { get; set; }
        public string To_ShortName { get; set; }
        public string To_ID_number { get; set; }
        public double TotalAmounts { get; set; }
        public List<ARAPHeader> _Header { get; set; }
        public List<ARAPHeader> _H_Details { get; set; }
        public List<ARAPHeader> _D_Header { get; set; }
        public List<ARAPHeader> _D_H_Details { get; set; }
        public List<ARAPHeader> FromTaxDocument { get; set; }
        public List<ARAPHeader> ToTaxDocument { get; set; }
    }

    public class Invoicedata
    {
        public string EntityFeedChannelID { get; set; }
        public string UniversalTransactionID { get; set; }
        public string OrderNo { get; set; }
        public string OrderDateTime { get; set; }
        public string PaymentTerms { get; set; }
        public string PaymentModeID { get; set; }
        public string PaymentBankAccountNumber { get; set; }
        public string DeliveryNoteNo { get; set; }
        public string DeliveryDateTime { get; set; }
        public string DestinationLocalityID { get; set; }
        public string TermsofDelivery { get; set; }
        public string PartyReferences { get; set; }
        public string OtherReferences { get; set; }
        public string DispatchDocumentNo { get; set; }
        public string DispatchThrough { get; set; }
        public string PaymentTermName { get; set; }
        public string PaymentChannel { get; set; }
        public string FormatOrderDateTime { get; set; }
        public string FormatDeliveryDateTime { get; set; }
        public string locality_name { get; set; }
        public string AccountHeadDescription { get; set; }
        public string BankCode { get; set; }
        public string BankAccountNumber { get; set; }
        public List<Invoicedata> _item_inventory { get; set; }

    }



    public class AccountHeads
    {
        public string AccountGroupNumber { get; set; }
        public string AccountHeadNumber { get; set; }
        public string AccountGroupDescription { get; set; }
        public string AccountHeadDescription { get; set; }
        public string AccountHeadPicImage { get; set; }
        public string ConnectedSince { get; set; }
        public string AccountOrEntity { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string AccountHeadDigits { get; set; }
        public string ControlAccount { get; set; }
        public string AccountHeadPic { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string ReconcileTransactions { get; set; }
        public string BankCode { get; set; }
        public string BankAccountNumber { get; set; }
        public string AccountGroupDigits { get; set; }
        public string AccountGroupPic { get; set; }
        public List<AccountHeads> langauges { get; set; }
    }


    public class ShareLedger
    {
        public string DisplayPlay { get; set; }
        public string FromType { get; set; }
        public string AddressID { get; set; }
        public string AccountHeadNumber { get; set; }
        public string FeedChannelID { get; set; }
        public string ShareWithFeedChannelID { get; set; }
        public string ShareEndDate { get; set; }
        public string EntityFeedChannelTitle { get; set; }
        public string ShareWithFeedChannelTitle { get; set; }
        public string FeedChannelTitle { get; set; }
        public string AccountHeadDescription { get; set; }
        public string formatShareEndDate { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string ShareType { get; set; }
        public string Address { get; set; }
        public string ProfilePic { get; set; }
        public string TransactionPrintID { get; set; }
        public string UniversalTransactionID { get; set; }

        public string TransactionTypeID { get; set; }
        public string TransactionID { get; set; }
        public string PostingTypeID { get; set; }
        public int Count { get; set; }
        public List<ShareLedger> _item_inventory { get; set; }
    }

    public class StockRegister
    {

        public string OpeningQBalance { get; set; }
        public string OpeningABalance { get; set; }
        public string OpeningRate { get; set; }
        public string fOpeningQBalance { get; set; }
        public string fopeningRBalance { get; set; }
        public string fOpeningABalance { get; set; }
        public string AlternateUnitID { get; set; }
        public int Qtys { get; set; }
        public string TotalInRate { get; set; }
        public string TotalRateOut { get; set; }
        public string TotalQRate { get; set; }
        public string lineid { get; set; }
        public string UniversalTransactionID { get; set; }
        public string TransactionDateTIme { get; set; }
        public string FormatTransactionDate { get; set; }
        public string FormatTransactionTime { get; set; }
        public string TransactionTypeID { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeLogo { get; set; }
        public string TransacionSeriesVar { get; set; }
        public string TransactionID { get; set; }
        public string TransactionPrintID { get; set; }
        public string EntityFeedChannelTitle { get; set; }
        public string WarehouseAddressID { get; set; }
        public string ItemDimensionPresetID { get; set; }
        public int Q { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string AdressString2 { get; set; }
        public string ItemUnit { get; set; }
        public string QBalance { get; set; }
        public string ABalance { get; set; }
        public string fQ { get; set; }
        public string fRate { get; set; }
        public string fAmount { get; set; }
        public string fQBalance { get; set; }
        public string fABalane { get; set; }
        public string EntityTitle { get; set; }
        public string DimensionValues { get; set; }
        public string fRBalance { get; set; }
        public string fABalance { get; set; }
        public string ItemNumber { get; set; }
        public string ItemDescription { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string TotalInQ { get; set; }
        public string TotalInA { get; set; }
        public string TotalOutWQ { get; set; }
        public string TotalOutWA { get; set; }
        public string TotalQQ { get; set; }
        public string TotalQA { get; set; }
        public string ItemInventoryCostingMethodID { get; set; }
        public string ItemInventoryCostingMethod { get; set; }
        public string ShortDescription { get; set; }
        public string ItemGroupDescrption { get; set; }
        public string ActionType { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string ItemLineID { get; set; }
        public string EntitySetID { get; set; }
        public string Currency { get; set; }
        public string BatchNumber { get; set; }
        public string SerialNumber { get; set; }
        public string Cost { get; set; }
        public string WarehouseBinID { get; set; }
        public string ItemShortName { get; set; }
        public string ItemDigits { get; set; }
        public string ItemGroupNumber { get; set; }
        public string ItemGroupTypeNumber { get; set; }
        public string ItemWt { get; set; }
        public string ItemWtUnit { get; set; }
        public string ItemLength { get; set; }
        public string ItemBreadth { get; set; }
        public string ItemHeight { get; set; }
        public string ItemLengthUnit { get; set; }
        public string LinkedtoStockUnitID { get; set; }
        public string FeedID { get; set; }
        public string DimensionSetID { get; set; }
        public string PresetID { get; set; }
        public string DimensionID { get; set; }
        public string DimensionValueID { get; set; }
        public string SetDescription { get; set; }
        public string ValueID { get; set; }
        public string Value { get; set; }
        public string ParentValueID { get; set; }
        public string FQ { get; set; }
        public string FRate { get; set; }
        public string FAmount { get; set; }
        public string fCurrency { get; set; }
        public string LineID { get; set; }
        public string FromType { get; set; }
        public string PositivefQ { get; set; }
        public string PositivefRate { get; set; }
        public string PositivefAmount { get; set; }
        public string NegativefQ { get; set; }
        public string NegativefRate { get; set; }
        public string NegativePositivefAmount { get; set; }
        public List<StockRegister> _item_inventory { get; set; }
        public List<StockRegister> StockList { get; set; }
    }
    public class BannerImage
    {
        public string ProjectName { get; set; }
        public string Full_File_Path { get; set; }
    }
    public class ProjectDoc
    {
        public string ProjectID { get; set; }
        public string ProjectName { get; set; }
        public string Full_File_Path { get; set; }
        public string Title { get; set; }
        public string ContentID { get; set; }
        public string ContentType { get; set; }
        public string KnowledgeBaseArticleClassID { get; set; }
        public string KnowledgeBaseArticleClassDescription { get; set; }
        public string typeis { get; set; }
        public string FileType { get; set; }
        public string FileTypeImage { get; set; }

    }
    public class UtilityRent
    {

        public string RentLayoutID { get; set; }
        public string UtilityType { get; set; }
        public string TotalFixedAmount { get; set; }
        public string TotalActualEstimates { get; set; }
        public string TotalUtilityCharges { get; set; }
    }
    public class UtilityListRent
    {

        public string Utility { get; set; }
        public string utilityicon { get; set; }
    }
    public class RentRules
    {

        public string AutoId { get; set; }
        public string TransactionID { get; set; }
        public string RentStructureID { get; set; }
        public string RentalOccupantsTypeID { get; set; }
        public string StandardRuleID { get; set; }
        public string CustomRuleText { get; set; }
        public string SortOrder { get; set; }
        public string RentalOccupants { get; set; }
        public string RuleText { get; set; }
    }
    public class ShowImageTabGrid
    {
        public string KnowledgeBaseContentDescription { get; set; }
        public string PropertyDocumentDescription { get; set; }
        public string KnowledgeBaseArticleClassDescription { get; set; }
        public string FileType { get; set; }
        public string ImageType { get; set; }
        public string PicDescription { get; set; }
        public string PicFileName { get; set; }
        public string PicDateTime { get; set; }
        public string SortOrder { get; set; }
        public string PicType { get; set; }
        public string PicID { get; set; }
        public string Img_Caption { get; set; }
        public int AutoId { get; set; }
        public string PropertyID { get; set; }
        public string PicUrl { get; set; }
        public string DocumentFile { get; set; }
        public string ProjectName { get; set; }
        public string Full_File_Path { get; set; }
        public string File_Path { get; set; }
        public string Title { get; set; }
        public string ContentID { get; set; }
        public string ContentType { get; set; }
        public string KnowledgeBaseArticleClassID { get; set; }
        public string typeis { get; set; }
        public string KnowledgeBaseFileTypeGroupID { get; set; }
        public string KnowledgeBaseFileTypeID { get; set; }
        public string FileTypeImage { get; set; }
        public string FullPath { get; set; }
    }

    public class SingleSaleProperty
    {
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public List<ShowImageTabGrid> _ShowImageTabGrid { get; set; }

        public List<PropertyDocuments> _PropertyDocuments = new List<PropertyDocuments>();
        public List<Amenities_property> Amenities { get; set; }
        public List<ShowParkingAmenities> _ShowParkingAmenities { get; set; }
        public List<List_PlotConstruction> _List_PlotConstruction { get; set; }
        public List<List_PlotDetails> _List_PlotDetails { get; set; }
        public List<AgencyBadge> _AgencyBadge { get; set; }
        public string Region { get; set; }
        public string Project_Logo { get; set; }
        public string fExpectedLandAmount { get; set; }
        public string fExpectedConstructionAmount { get; set; }
        public string f2ExpectedTotalAmount { get; set; }
        public string RERAState { get; set; }
        public string SLProjectName { get; set; }
        public string SLProject_Logo { get; set; }
        public string fExpectedTotalAmount { get; set; }
        public string Project_subtypeid { get; set; }
        public string FlatOwnershipTypeID { get; set; }
        public string FlatHousingConfigID { get; set; }
        public string FlatProject_Config_Id { get; set; }
        public string ListingAreaDisplay { get; set; }
        public string ListingbyFeedChanelID { get; set; }
        public string ListingByName { get; set; }
        public string ListingByPic { get; set; }
        public string ContactFeedChannelID { get; set; }
        public string ContactName { get; set; }
        public string ContactPic { get; set; }
        public string devloper_name { get; set; }
        public string RRERACarpetArea { get; set; }
        public string RERAAreaUnit { get; set; }
        public string Project_Logo_logo { get; set; }
        public string FlatSaleableArea { get; set; }
        public string Area_Caption { get; set; }
        public string AllInclusivePrices { get; set; }
        public string Average_Price_Caption { get; set; }
        public string ProjectBuildings { get; set; }
        public string ProjectUnits { get; set; }
        public string CityID { get; set; }
        public string LocalityID { get; set; }
        public string MaintenancePeriods { get; set; }
        public string FlatSaleAbleRate { get; set; }
        public string FlatTotalFloors { get; set; }
        public string Lifts { get; set; }
        public string UnitsOnFloor { get; set; }
        public string FlatViewText { get; set; }
        public string FlatViewTypeID { get; set; }
        public string FlatViewTypeDescriptions { get; set; }
        public string FlatUnitEntryDirection { get; set; }
        public string FlatBuildingEntryDirection { get; set; }
        public string Sub_Type_Name { get; set; }
        public string ConstructionCompletion { get; set; }
        public string OccupationCertificate { get; set; }
        public string ManagedById { get; set; }
        public string ManagedBy { get; set; }
        public string TransactionID { get; set; }
        public string PreferredEditWizard { get; set; }
        public string FeedChannelID { get; set; }
        public string PropertyTitle { get; set; }
        public string CHSID { get; set; }
        public string CHSName { get; set; }
        public string Cityname { get; set; }
        public string locality_name { get; set; }
        public string ProjectName { get; set; }
        public string Project_ID { get; set; }
        public string GatedCommunityType { get; set; }
        public string GatedCommunityTypeID { get; set; }
        public string Sector { get; set; }
        public string Project_Config_ID { get; set; }
        public string ProjectSubtype1 { get; set; }
        public string Pincode { get; set; }
        public string Landmark { get; set; }
        public string Landmark2 { get; set; }
        public string PlotApartmentUnitNumbers { get; set; }
        public string Floors { get; set; }
        public string Wing { get; set; }
        public string Building { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Taluka { get; set; }
        public string Village { get; set; }
        public string Lattitude { get; set; }
        public string Longitude { get; set; }
        public string SurveyNumber { get; set; }
        public string LandTypeID { get; set; }
        public string LandTypeDescription { get; set; }
        public string LandConstructTypeDescription { get; set; }
        public string LandOwnershipTypeID { get; set; }
        public string LandOwnershipDescription { get; set; }
        public string LandConstructionTypeID { get; set; }
        public string HousingConfigID { get; set; }
        public string PlotShapeID { get; set; }
        public string PlotShapeDescription { get; set; }
        public string PlotLocationDescription { get; set; }
        public string PlotEntryDirection { get; set; }
        public string PlotLocationID { get; set; }
        public string ViewTypeID { get; set; }
        public string UnitEntryDirection { get; set; }
        public string ViewText { get; set; }
        public string FrontLength { get; set; }
        public string Width { get; set; }
        public string BuildingEntryDirection { get; set; }
        public string LandArea { get; set; }
        public string FSIArea { get; set; }
        public string SaleableLandArea { get; set; }
        public string LandLengthUnit { get; set; }
        public string LandAreaUnit { get; set; }
        public string fLandlegthUnit { get; set; }
        public string fLandAreaUnit { get; set; }
        public string LandRate { get; set; }
        public string SaleAbleRate { get; set; }
        public string FSIValue { get; set; }
        public string RERACarpetArea { get; set; }
        public string ExtensionArea { get; set; }
        public string TotalArea { get; set; }
        public string SaleableArea { get; set; }
        public string TotalFloors { get; set; }
        public string ConstructionCompletionDate { get; set; }
        public string OccupationCertificateDate { get; set; }
        public string ConstructionLengthUnit { get; set; }
        public string ConstructionAreaUnit { get; set; }
        public string LengthUnit { get; set; }
        public string AreaUnit { get; set; }
        public string FurnishedStatusID { get; set; }
        public string FurnishedStatus { get; set; }
        public string PropertyStatusID { get; set; }
        public string PropertyStatusDescription { get; set; }
        public string WaterAvailabilityID { get; set; }
        public string WaterAvailabilityDescription { get; set; }
        public string ElectricityAvailabilityID { get; set; }
        public string ElectricityAvailabilityDescription { get; set; }
        public string MaintenancePeriodsID { get; set; }
        public string MonthlyMaintenance { get; set; }
        public string Currency { get; set; }
        public string Currency_Prefix { get; set; }
        public string PurchaseType { get; set; }
        public string DeveloperID { get; set; }
        public string SellerContactID { get; set; }
        public string SellerGroupID { get; set; }
        public string BuyerContactID { get; set; }
        public string BuyerGroupID { get; set; }
        public string TransactionDate { get; set; }
        public string PossessionDate { get; set; }
        public string CurrencyTrans { get; set; }
        public string TotalAmount { get; set; }
        public string SellerFeedChannelID { get; set; }
        public string BuyerFeedChannelID { get; set; }
        public string BuyerName { get; set; }
        public string SellerName { get; set; }
        public string PropertyShortDescription { get; set; }
        public string PropertyLongDescription { get; set; }
        public string TitleVerified { get; set; }
        public string ValuationReport { get; set; }
        public string ExistingHomeLoan { get; set; }
        public string HomeLoantoBuyer { get; set; }
        public string RERARegistered { get; set; }
        public string RERAStateID { get; set; }
        public string RERANumber { get; set; }
        public string RERAExtensionArea { get; set; }
        public string RERAUsableArea { get; set; }
        public string RERACarpetRate { get; set; }
        public string RERAUsableRate { get; set; }
        public string Project_Status { get; set; }
        public string SaleListingID { get; set; }
        public string ListingTypeID { get; set; }
        public string SaleType { get; set; }
        public string ListingByID { get; set; }
        public string Developer_ID { get; set; }
        public string Agency_ID { get; set; }
        public string Contact_ID { get; set; }
        public string ExpectedLandAmount { get; set; }
        public string ExpectedConstructionAmount { get; set; }
        public string ExpectedTotalAmount { get; set; }
        public string BookingAmount { get; set; }
        public string CommissionText { get; set; }
        public string OfferMessage { get; set; }
        public string TaxInclusive { get; set; }
        public string Negotiable { get; set; }
        public string TaxGroupID { get; set; }
        public string ShareEmail { get; set; }
        public string ShareMobile { get; set; }
        public string ListingStatusID { get; set; }
        public string ListingStartDateTime { get; set; }
        public string Listed_On { get; set; }
        public string ListingExpiryDateTime { get; set; }
        public string ListingLastinteractionTime { get; set; }
        public string ListingActivationDateTime { get; set; }
        public string ModifiedDate { get; set; }
        public string FeedChannelListingID { get; set; }
        public string ListingTypeDescription { get; set; }
        public string ListingStatusDescription { get; set; }
        public string Tax_GroupID { get; set; }
        public string Tax_GroupDesc { get; set; }
        public string Taxgroup_ShortName { get; set; }
        public string ApplyOnRuralLocality { get; set; }
        public string ApplyOnAffordableHomes { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string FeedChannelStatusID { get; set; }
        public string logo { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string Banner { get; set; }
        public string title { get; set; }
        public string ConnectedSince { get; set; }
        public string age { get; set; }
        public string gender { get; set; }
        public string salutation { get; set; }
        public string applicant_id { get; set; }
        public string fname { get; set; }
        public string lname { get; set; }
        public string mobile_Country_Code { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string dob { get; set; }
        public string doa { get; set; }
        public string Details { get; set; }
        public string Following { get; set; }
        public string views { get; set; }
        public string BioOrSlogan { get; set; }
        public string LegalEntityID { get; set; }
        public string AnnualIncomeCurrency { get; set; }
        public string AnnualIncome { get; set; }
        public string IncomePeriod { get; set; }
        public string Listingby { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Config_Name_Extension { get; set; }
        public string ProjectSalable_Area { get; set; }
        public string ProjectArea_UNIT { get; set; }
        public string ProjectBasic_Config_Name { get; set; }
        public string ProjectConfig_Name_Extension { get; set; }
        public string ProjectTotal_Value { get; set; }
        public string AreaType { get; set; }
    }

    public class SingleRent
    {
        public string PropertyTitle { get; set; }
        public string SocietyRWADescription { get; set; }
        public string CHSName { get; set; }
        public string Cityname { get; set; }
        public string LocalityID { get; set; }
        public string locality_name { get; set; }
        public string Region { get; set; }
        public string ProjectName { get; set; }
        public string Project_ID { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Config_Name_Extension { get; set; }
        public string ConfigurationID { get; set; }
        public string ProjectSubtype1 { get; set; }
        public string Sub_Type_Name { get; set; }
        public string Sub_Type_Image { get; set; }
        public string Pincode { get; set; }
        public string Landmark { get; set; }
        public string Landmark2 { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string SaleListingID { get; set; }
        public string TransactionID { get; set; }
        public string ListingTypeID { get; set; }
        public string ListingByID { get; set; }
        public string Currency { get; set; }
        public string BookingAmount { get; set; }
        public string ShareEmail { get; set; }
        public string ShareMobile { get; set; }
        public string ListingStatusID { get; set; }
        public string ListingStartDateTime { get; set; }
        public string ModifiedDate { get; set; }
        public string FeedChannelListingID { get; set; }
        public string ListingTypeDescription { get; set; }
        public string ListingStatusDescription { get; set; }
        public string DeveloperAgencyFeedChannelID { get; set; }
        public string AgencyDeveloperName { get; set; }
        public string AgencyDeveloperPic { get; set; }
        public string FeedChannelID { get; set; }
        public string RentStructureID { get; set; }
        public string RentPeriodicityID { get; set; }
        public string RentablePartsID { get; set; }
        public string FurnishedStatusID { get; set; }
        public string FurnishedStatus { get; set; }
        public string OnboardingChargesText { get; set; }
        public string MinimumRentPeriods { get; set; }
        public string MaximumRentPeriods { get; set; }
        public string Lock_InPeriod { get; set; }
        public string PenaltyNoticePeriods { get; set; }
        public string TerminationNoticePeriods { get; set; }
        public string TerminationText { get; set; }
        public string PetsAllowed { get; set; }
        public string VastuCompliant { get; set; }
        public string AgeRestrictions { get; set; }
        public string AgeFrom { get; set; }
        public string AgeTo { get; set; }
        public string ComplexPowerBackup { get; set; }
        public string Inverter { get; set; }
        public string GSTIncluded { get; set; }
        public string MaintenanceIncluded { get; set; }
        public string Negotiable { get; set; }
        public string SecurityDepositMethodID { get; set; }
        public string SecurityDepositPeriods { get; set; }
        public string RentPayableat { get; set; }
        public string GraceDays { get; set; }
        public string LandArea { get; set; }
        public string SaleableArea { get; set; }
        public string LandAreaUnit { get; set; }
        public string ConstructionAreaUnit { get; set; }
        public string RentPeriodicityDescription { get; set; }
        public string Mobile { get; set; }
        public string email { get; set; }
        public string FixedAmount { get; set; }
        public string ActualEstimates { get; set; }
        public string TotalUtilityCharges { get; set; }

        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }
        public List<ShowImageTabGrid> _ShowImageTabGrid { get; set; }
        public List<UtilityRent> _UtilityRent { get; set; }
        public List<UtilityListRent> _UtilityListRent { get; set; }
        public List<RentRules> _RentRules { get; set; }
        public List<Roompart> _Roompart { get; set; }
        public List<RoomBed> _RoomBed { get; set; }
        public List<RentOccupant> _RentOccupant { get; set; }
        public List<RentFoodType> _RentFoodType { get; set; }
        public List<RentProfessionList> _RentProfessionList { get; set; }
        public List<RentReligionList> _RentReligionList { get; set; }
        public List<Amenities_property> Amenities { get; set; }
        public List<ShowParkingAmenities> _ShowParkingAmenities { get; set; }
        public List<RentAmenities> _RentAmenities { get; set; }
        public List<AmenitiesMaster> _AmenitiesMaster { get; set; }

    }
    public class RentAmenities
    {
        public int RentAmenitiesID { get; set; }
        public int RentAmenitiesTypeID { get; set; }
        public string RentAmenitiesTypeDescription { get; set; }
        public string TransactionID { get; set; }
        public string RentStructureID { get; set; }
        public string RentAmenitiesIcon { get; set; }

    }
    public class AmenitiesMaster
    {
        public int InventoryAssetTypeID { get; set; }
        public string AssetID { get; set; }
        public string AreaID { get; set; }
        public string AssetSpecs { get; set; }
        public string ItemCount { get; set; }

    }
    public class RentOccupant
    {
        public string RentalOccupantsTypeID { get; set; }
        public string RentalOccupants { get; set; }
    }
    public class RentFoodType
    {
        public string FoodTypes { get; set; }
        public string FoodTypeID { get; set; }
    }
    public class RentProfessionList
    {
        public string ProfessionID { get; set; }
        public string Profession { get; set; }
    }
    public class RentReligionList
    {
        public string ReligionID { get; set; }
        public string ReligionDescription { get; set; }
    }
    public class Roompart
    {
        public string TransactionID { get; set; }
        public string RentStructureID { get; set; }
        public string RentLayoutID { get; set; }
        public string RentPartID { get; set; }
        public string ParentRentLayoutID { get; set; }
        public string AreaID { get; set; }
        public string AttachedBathroom { get; set; }
        public string AvailableFrom { get; set; }
        public string Booked { get; set; }
        public string RentPartName { get; set; }
        public string Persons { get; set; }
        public string AreaType { get; set; }
        public string AreaTypeIcon { get; set; }
        public string Currency { get; set; }
        public string ExpectedRentPerUnit { get; set; }
        public string SecurityDepositMethodID { get; set; }
        public string SecurityDepositRentPeriods { get; set; }
        public string SecurityDepositAmount { get; set; }
        public string OnboardingChargesEstimate { get; set; }
        public string UtilitiesFixedAmount { get; set; }
        public string UtilitiesActualEstimates { get; set; }
    }
    public class RoomBed
    {

        public string BedType { get; set; }
        public string RoomLayoutID { get; set; }
        public string RentStructureID { get; set; }
        public string RentLayoutID { get; set; }
        public string BedName { get; set; }
        public string BedID { get; set; }
        public string BedIcon { get; set; }
        public int PersonsPerBed { get; set; }
        public int BedtypeID { get; set; }
        public string BedtypeName { get; set; }
        public int RentPartID { get; set; }
        public string Currency { get; set; }
        public string ExpectedRentPerUnit { get; set; }
        public string SecurityDepositMethodID { get; set; }
        public string SecurityDepositRentPeriods { get; set; }
        public string SecurityDepositAmount { get; set; }
        public string OnboardingChargesEstimate { get; set; }
        public string UtilitiesFixedAmount { get; set; }
        public string UtilitiesActualEstimates { get; set; }
        public string Availablefrom { get; set; }
        public string Booked { get; set; }
        public int TransactionID { get; set; }
    }
    public class ModulesList
    {

        public string ModuleID { get; set; }
        public string ModuleName { get; set; }
        public string Active { get; set; }

        public List<ModulesList> M_List { get; set; }

    }

    public class ItemGroupUnits
    {

        public string EntityFeedChannelID { get; set; }
        public string ItemGroupNumber { get; set; }
        public string AlternateUnitID { get; set; }
        public string AlternateUnitName { get; set; }
        public string Multiplier { get; set; }
        public string Unit_id1 { get; set; }
        public string ItemGroupDescrption { get; set; }
        public List<ItemGroupUnits> _Item_Group_Units { get; set; }

    }


    public class SalePurchaseRegister
    {

        public string FormatTransactionDateTime { get; set; }
        public string TransactionPrintID { get; set; }
        public string TransactionType { get; set; }
        public string Title { get; set; }
        public string[] DimensionData { get; set; }
        public string Amount { get; set; }
        public string Addres { get; set; }
        public string EntityFeedChannel { get; set; }
        public string OtherAccountsName { get; set; }
        public string DimensionData0 { get; set; }
        public string DimensionData1 { get; set; }
        public string DimensionData2 { get; set; }
        public string DimensionData3 { get; set; }
        public string DimensionData4 { get; set; }
        public string DimensionData5 { get; set; }
        public string DimensionData6 { get; set; }
        public string DimensionData7 { get; set; }
        public string DimensionData8 { get; set; }
        public string DimensionData9 { get; set; }
        public string DimensionData10 { get; set; }
        public string OtherAccountsAmount0 { get; set; }
        public string OtherAccountsAmount1 { get; set; }
        public string OtherAccountsAmount2 { get; set; }
        public string OtherAccountsAmount3 { get; set; }
        public string OtherAccountsAmount4 { get; set; }
        public string OtherAccountsAmount5 { get; set; }
        public string OtherAccountsAmount6 { get; set; }
        public string OtherAccountsAmount7 { get; set; }
        public string OtherAccountsAmount8 { get; set; }
        public string OtherAccountsAmount9 { get; set; }
        public string Logo { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Date { get; set; }
        public string TaxNo { get; set; }
        public string TxnType { get; set; }
        public string Entity { get; set; }
        public string DimensionColumns0 { get; set; }
        public string DimensionColumns1 { get; set; }
        public string DimensionColumns2 { get; set; }
        public string DimensionColumns3 { get; set; }
        public string DimensionColumns4 { get; set; }
        public string DimensionColumns5 { get; set; }
        public string DimensionColumns6 { get; set; }
        public string DimensionColumns7 { get; set; }
        public string DimensionColumns8 { get; set; }
        public string DimensionColumns9 { get; set; }
        public string OtherAccountsName0 { get; set; }
        public string OtherAccountsName1 { get; set; }
        public string OtherAccountsName2 { get; set; }
        public string OtherAccountsName3 { get; set; }
        public string OtherAccountsName4 { get; set; }
        public string OtherAccountsName5 { get; set; }
        public string OtherAccountsName6 { get; set; }
        public string OtherAccountsName7 { get; set; }
        public string OtherAccountsName8 { get; set; }
        public string OtherAccountsName9 { get; set; }
        public string Total { get; set; }
        public List<SalePurchaseRegister> HeaderLines { get; set; }
        public List<SalePurchaseRegister> DataLines { get; set; }

    }

    public class HisabDashboard
    {
        public string Revenue { get; set; }
        public string Expense { get; set; }
        public string ExpenseP { get; set; }
        public string RevenueP { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string OpeningBalance { get; set; }
        public string Balance { get; set; }
        public string ClosingBalance { get; set; }
        public string pFromDate { get; set; }
        public string pToDate { get; set; }
        public string pOpeningBalance { get; set; }
        public string pBalance { get; set; }
        public string pClosingBalance { get; set; }
        public List<HisabDashboard> Dahsboard { get; set; }
    }


    public class ItemProfit
    {

        public string fTotalProfit { get; set; }
        public string ItemGroupNumber { get; set; }
        public string ItemGroupDescrption { get; set; }
        public string ItemNumber { get; set; }
        public string ItemDescription { get; set; }
        public string WarehouseAddressID { get; set; }
        public string ItemDimensionPresetID { get; set; }
        public string ItemUnit { get; set; }
        public string Q { get; set; }
        public string Amount { get; set; }
        public string Cost { get; set; }
        public string Profit { get; set; }
        public string fQ { get; set; }
        public string fRate { get; set; }
        public string fAmount { get; set; }
        public string fProfit { get; set; }
        public string fCost { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string EntityFeedChannelTitle { get; set; }
        public string AdressString2 { get; set; }


        public string ItemGroupType { get; set; }
        public string ItemShortName { get; set; }
        public string WareHouseAdressString2 { get; set; }

        public List<ItemProfit> ItemHeaders { get; set; }
        public List<ItemProfit> ItemProfitlist { get; set; }
    }


    public class VendorData
    {
        public string perc { get; set; }
        public string FeedChannelID { get; set; }
        public string Currency { get; set; }
        public string title { get; set; }
        public string logo { get; set; }
        public string cAmount { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Expense { get; set; }
        public List<VendorData> data { get; set; }
    }


    public class CvGraph
    {
        public string yr { get; set; }
        public string mth { get; set; }
        public string mthname { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string Currency { get; set; }
        public double Income { get; set; }
        public double Expense { get; set; }
        public double ProfitLoss { get; set; }
        public List<CvGraph> data { get; set; }
    }


    public class KhataBook
    {
        public string FormatAmount { get; set; }
        public string FormatedTotalAmount { get; set; }
        public double Amount { get; set; }
        public string FeedChannelParticipantTypeID { get; set; }
        public string Logo { get; set; }
        public string Banner { get; set; }
        public string Title { get; set; }
        public string Applicant_ID { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Details { get; set; }
        public string FeedChannelID { get; set; }
        public string Followers { get; set; }
        public string Following { get; set; }
        public string Address { get; set; }
        public string DrAmount { get; set; }
        public string CrAmount { get; set; }
        public string overdue { get; set; }
        public string FormattedTransactionDateTime { get; set; }
        public string FormattedBalance { get; set; }
        public string FormatTransactionDateTime { get; set; }
        public string FormatTime { get; set; }
        public string AccountHeadDescription { get; set; }
        public string amount { get; set; }
        public string Balance { get; set; }
        public string TransactionPrintID { get; set; }
        public string FormattedAmount { get; set; }
        public string OtherAccountsName { get; set; }
        public string OtherAccountsAmount { get; set; }
        public string AmountDirection { get; set; }
        public string Settlements { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeID { get; set; }
        public string UniversalTransactionID { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public List<KhataBook> PersonalData { get; set; }
        public List<KhataBook> Khatabook_Open_Lines { get; set; }

    }

    public class AttachmentsLinks
    {
        public string UniversalTransactionID { get; set; }
        public string FeedId { get; set; }
        public List<AttachmentsLinks> Docs { get; set; }

    }
    public class RegistrationModel
    {
        public string Message { get; set; }
        public string ApplicantId { get; set; }
        public string FeedChannelID { get; set; }
        public string ReturnValue { get; set; }

    }

}