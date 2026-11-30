namespace UnityEngine.Purchasing.Stores;

internal interface IPaymentProviderClientWrapper
{

	public bool PaymentProviderClientIsAvailable
	{
		 get { } //Length: 0
	}

	public void CreatePaymentProviderService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	public bool get_PaymentProviderClientIsAvailable() { }

	public IPaymentProviderService GetPaymentProviderService() { }

}
