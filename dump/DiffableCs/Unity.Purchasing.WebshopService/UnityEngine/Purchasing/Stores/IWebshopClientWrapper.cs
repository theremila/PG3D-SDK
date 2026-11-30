namespace UnityEngine.Purchasing.Stores;

internal interface IWebshopClientWrapper
{

	public bool WebshopClientIsAvailable
	{
		 get { } //Length: 0
	}

	public void CreateWebshopService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	public bool get_WebshopClientIsAvailable() { }

	public IWebshopService GetWebshopService() { }

}
