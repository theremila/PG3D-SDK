namespace UnityEngine.Purchasing;

internal class iOSStoreBindings : INativeAppleStore, INativeStore
{

	public override bool canMakePayments
	{
		 get { } //Length: 62
	}

	public iOSStoreBindings() { }

	public override void AddTransactionObserver() { }

	public override string AppReceipt() { }

	public override bool CheckEntitlement(string productJSON) { }

	public override void Connect() { }

	public override void DeallocateMemory(IntPtr pointer) { }

	public override string FetchAdvertisingIdentifier() { }

	public override void FetchExistingPurchases() { }

	public override string FetchNativeDeviceInfo() { }

	public override void FetchProducts(string json) { }

	public override void FetchStorefront() { }

	public override string FetchVendorIdentifier() { }

	public override void FinishTransaction(string productJSON, string transactionID) { }

	public override bool get_canMakePayments() { }

	public override void InterceptPromotionalPurchases() { }

	public override void Purchase(string productJSON, string developerPayload) { }

	public override void RefreshAppReceipt() { }

	public override void RestoreTransactions() { }

	public override void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback) { }

	public override void Sk1SetUnityPurchasingCallback(Sk1UnityPurchasingCallback asyncCallback) { }

	public override void TransactionObserved(string transactionId, string productId, string productJsonRepresentation, double transactionUnixTime, string transactionJsonRepresentation, string signatureJws) { }

}
