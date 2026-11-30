namespace UnityEngine.Purchasing;

internal class GooglePlayStoreConnectionService : IGooglePlayStoreConnectionService
{
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10
	private readonly IBillingClientStateListener m_BillingClientStateListener; //Field offset: 0x18
	private readonly IStoreLocationContext m_StoreLocationContext; //Field offset: 0x20
	private IStoreConnectCallback m_ConnectCallback; //Field offset: 0x28

	[Preserve]
	public GooglePlayStoreConnectionService(IBillingClient billingClient, IBillingClientStateListener billingClientStateListener, IStoreLocationContext storeLocationContext) { }

	public override void Connect() { }

	private void OnBillingConfigReceived(IGoogleBillingResult result, string countryCode) { }

	private void OnConnected() { }

	private void OnDisconnected(GoogleBillingResponseCode responseCode) { }

	public override void SetConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}
