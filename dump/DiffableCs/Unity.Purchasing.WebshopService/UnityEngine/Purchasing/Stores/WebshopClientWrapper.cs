namespace UnityEngine.Purchasing.Stores;

internal class WebshopClientWrapper : IWebshopClientWrapper
{
	private IWebshopService m_WebshopService; //Field offset: 0x10

	public override bool WebshopClientIsAvailable
	{
		 get { } //Length: 9
	}

	public WebshopClientWrapper() { }

	public override void CreateWebshopService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	public override bool get_WebshopClientIsAvailable() { }

	public override IWebshopService GetWebshopService() { }

}
