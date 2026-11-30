namespace UnityEngine.Purchasing.Stores;

internal class PaymentProviderClientWrapper : IPaymentProviderClientWrapper
{
	private IPaymentProviderService m_PaymentProviderService; //Field offset: 0x10

	public override bool PaymentProviderClientIsAvailable
	{
		 get { } //Length: 9
	}

	public PaymentProviderClientWrapper() { }

	public override void CreatePaymentProviderService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	public override bool get_PaymentProviderClientIsAvailable() { }

	public override IPaymentProviderService GetPaymentProviderService() { }

}
