namespace HuaweiMobileServices.Analystics;

public sealed class HiAnalyticsInstance : JavaObjectWrapper
{

	public bool IsRestrictionEnabled
	{
		 get { } //Length: 103
	}

	public HiAnalyticsInstance(AndroidJavaObject hiAnalyticsInstance) { }

	public void AddDefaultEventParams(Bundle androidBundle) { }

	public void ClearCachedData() { }

	public bool get_IsRestrictionEnabled() { }

	public ITask<String> GetAAID() { }

	public Map<String, String> GetUserProfiles(bool var1) { }

	public void OnEvent(string eventId, Bundle androidBundle) { }

	public void PageEnd(string pageName) { }

	public void PageStart(string pageName, string pageClassOverride) { }

	public void RegHmsSvcEvent() { }

	public void SetAnalyticsEnabled(bool enabled) { }

	public void SetAutoCollectionEnabled(bool isEnabled) { }

	public void SetChannel(string channel) { }

	public void SetCollectAdsIdEnabled(bool isEnabled) { }

	public void SetCurrentActivity(string activityName, string activityClassOverride) { }

	public void SetMinActivitySessions(long milliseconds) { }

	public void SetPropertyCollection(string property, bool enabled) { }

	public void SetPushToken(string token) { }

	public void SetReportPolicies(Set<ReportPolicy> policies) { }

	public void SetRestrictionEnabled(bool isEnabled) { }

	public void SetSessionDuration(long milliseconds) { }

	public void SetUserId(string id) { }

	public void SetUserProfile(string name, string value) { }

	public void UnRegHmsSvcEvent() { }

}
