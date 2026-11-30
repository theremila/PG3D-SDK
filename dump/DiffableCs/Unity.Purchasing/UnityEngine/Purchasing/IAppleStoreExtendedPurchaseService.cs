namespace UnityEngine.Purchasing;

[NullableContext(2)]
public interface IAppleStoreExtendedPurchaseService
{

	[Obsolete]
	public string appReceipt
	{
		 get { } //Length: 0
	}

	public string get_appReceipt() { }

	[NullableContext(1)]
	[Obsolete]
	public void RefreshAppReceipt(Action<String> successCallback, Action<String> errorCallback) { }

}
