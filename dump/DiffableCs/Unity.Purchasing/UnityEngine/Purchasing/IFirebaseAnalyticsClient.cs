namespace UnityEngine.Purchasing;

internal interface IFirebaseAnalyticsClient
{

	public Task<String> FetchAppIdAsync() { }

	public Task<String> FetchAppInstanceIdAsync() { }

	public Task<ValueTuple`2<String, Boolean>> FetchSessionIdAsync() { }

}
