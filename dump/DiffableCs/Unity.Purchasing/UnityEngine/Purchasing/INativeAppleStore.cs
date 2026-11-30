namespace UnityEngine.Purchasing;

internal interface INativeAppleStore : INativeStore
{

	public bool canMakePayments
	{
		 get { } //Length: 0
	}

	public void AddTransactionObserver() { }

	public string AppReceipt() { }

	public void DeallocateMemory(IntPtr pointer) { }

	public string FetchAdvertisingIdentifier() { }

	public string FetchNativeDeviceInfo() { }

	public void FetchStorefront() { }

	public string FetchVendorIdentifier() { }

	public bool get_canMakePayments() { }

	public void InterceptPromotionalPurchases() { }

	public void RefreshAppReceipt() { }

	public void RestoreTransactions() { }

	public void SetUnityPurchasingCallback(UnityPurchasingCallback asyncCallback) { }

	public void Sk1SetUnityPurchasingCallback(Sk1UnityPurchasingCallback asyncCallback) { }

	public void TransactionObserved(string transactionId, string productId, string productJsonRepresentation, double transactionUnixTime, string transactionJsonRepresentation, string signatureJws) { }

}
