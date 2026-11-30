namespace UnityEngine.Purchasing.Stores;

internal interface ILiveContentAdapterClientWrapper
{

	public void CreateLiveContentAdapterService(IAccessToken accessToken, IEnvironmentId environmentId, string baseUrl) { }

	public ILiveContentAdapterService GetLiveContentAdapterService() { }

}
