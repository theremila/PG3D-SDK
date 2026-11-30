namespace UnityEngine.Purchasing;

internal interface IGoogleAdvertisingIdClient
{

	public Task<String> FetchGaidAsync() { }

}
