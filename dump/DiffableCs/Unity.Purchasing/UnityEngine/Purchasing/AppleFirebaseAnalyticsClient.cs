namespace UnityEngine.Purchasing;

[Preserve]
internal class AppleFirebaseAnalyticsClient : IFirebaseAnalyticsClient, IFirebaseDefaultAppState
{

	public override bool IsDefaultAppConfigured
	{
		 get { } //Length: 3
	}

	public AppleFirebaseAnalyticsClient() { }

	public override Task<String> FetchAppIdAsync() { }

	public override Task<String> FetchAppInstanceIdAsync() { }

	public override Task<ValueTuple`2<String, Boolean>> FetchSessionIdAsync() { }

	public override bool get_IsDefaultAppConfigured() { }

}
