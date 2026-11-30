namespace UnityEngine.Purchasing;

[NullableContext(1)]
internal interface IAppleStoreCallbacks
{

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public event Action<PendingOrder, ConfirmedOrder> OnExpiredPurchaseFinished
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnExpiredPurchaseFinished(Action<PendingOrder, ConfirmedOrder> value) { }

	[CompilerGenerated]
	public void remove_OnExpiredPurchaseFinished(Action<PendingOrder, ConfirmedOrder> value) { }

	public void SetRefreshAppReceiptCallbacks(Action<String> successCallback, Action<String> errorCallback) { }

	[NullableContext(2)]
	public void SetRestoreTransactionsCallback(Action<Boolean, String> successCallback) { }

}
