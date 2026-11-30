namespace Facebook.Unity.Mobile.Android;

internal sealed class AndroidFacebook : MobileFacebook
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, String>, String> <>9__76_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, String>, Object> <>9__76_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, String>, String> <>9__77_0; //Field offset: 0x18
		public static Func<KeyValuePair`2<String, String>, Object> <>9__77_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <CreateTournament>b__76_0(KeyValuePair<String, String> pair) { }

		internal object <CreateTournament>b__76_1(KeyValuePair<String, String> pair) { }

		internal string <ShareTournament>b__77_0(KeyValuePair<String, String> pair) { }

		internal object <ShareTournament>b__77_1(KeyValuePair<String, String> pair) { }

	}

	private class JavaMethodCall : MethodCall<T>
	{
		private AndroidFacebook androidImpl; //Field offset: 0x0

		public JavaMethodCall`1(AndroidFacebook androidImpl, string methodName) { }

		public virtual void Call(MethodArguments args = null) { }

	}

	private bool limitEventUsage; //Field offset: 0x28
	private IAndroidWrapper androidWrapper; //Field offset: 0x30
	private string userID; //Field offset: 0x38
	[CompilerGenerated]
	private string <KeyHash>k__BackingField; //Field offset: 0x40

	private string KeyHash
	{
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual bool LimitEventUsage
	{
		 get { } //Length: 5
		 set { } //Length: 108
	}

	public virtual string SDKName
	{
		 get { } //Length: 44
	}

	public virtual string SDKVersion
	{
		 get { } //Length: 87
	}

	public AndroidFacebook() { }

	public AndroidFacebook(IAndroidWrapper androidWrapper, CallbackManager callbackManager) { }

	public virtual void ActivateApp(string appId) { }

	public virtual void AppEventsLogEvent(string logEvent, Nullable<Single> valueToSum, Dictionary<String, Object> parameters) { }

	public virtual void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<String, Object> parameters) { }

	public virtual void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to, IEnumerable<Object> filters, IEnumerable<String> excludeIds, Nullable<Int32> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	private void CallFB(string method, string args) { }

	public virtual void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public virtual void ChooseGamingContext(List<String> filters, int minSize, int maxSize, FacebookDelegate<IChooseGamingContextResult> callback) { }

	public virtual void ConsumePurchase(string purchaseToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public virtual void CreateGamingContext(string playerID, FacebookDelegate<ICreateGamingContextResult> callback) { }

	public virtual void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, FacebookDelegate<ITournamentResult> callback) { }

	public virtual AuthenticationToken CurrentAuthenticationToken() { }

	public virtual Profile CurrentProfile() { }

	public virtual void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	public virtual void GameLoadComplete(FacebookDelegate<IGameLoadCompleteResult> callback) { }

	public virtual bool get_LimitEventUsage() { }

	public virtual string get_SDKName() { }

	public virtual string get_SDKVersion() { }

	private static IAndroidWrapper GetAndroidWrapper() { }

	public virtual void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public virtual void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public virtual void GetCurrentGamingContext(FacebookDelegate<IGetCurrentGamingContextResult> callback) { }

	public virtual void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void GetPayload(FacebookDelegate<IPayloadResult> callback) { }

	public virtual void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public virtual void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public virtual void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public virtual void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public virtual void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public void Init(string appId, string clientToken, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete) { }

	public virtual void InitCloudGame(FacebookDelegate<IInitCloudGameResult> callback) { }

	public virtual bool IsImplicitPurchaseLoggingEnabled() { }

	public virtual void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public virtual void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public virtual void LogInWithPublishPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogInWithReadPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogOut() { }

	public virtual void OnIAPReady(FacebookDelegate<IIAPReadyResult> callback) { }

	public void OnLoginStatusRetrieved(ResultContainer resultContainer) { }

	public virtual void OpenAppStore(FacebookDelegate<IOpenAppStoreResult> callback) { }

	public virtual void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public virtual void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public virtual void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public virtual void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public virtual void PurchaseSubscription(string productID, FacebookDelegate<ISubscriptionResult> callback) { }

	public virtual void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	private void set_KeyHash(string value) { }

	public virtual void set_LimitEventUsage(bool value) { }

	public virtual void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public virtual void ShareTournament(int score, Dictionary<String, String> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public virtual void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public virtual void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public virtual void SwitchGamingContext(string gamingContextID, FacebookDelegate<ISwitchGamingContextResult> callback) { }

	public virtual void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public virtual void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}
