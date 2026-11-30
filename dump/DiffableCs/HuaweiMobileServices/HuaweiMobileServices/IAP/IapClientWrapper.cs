namespace HuaweiMobileServices.IAP;

internal class IapClientWrapper : JavaObjectWrapper, IIapClient
{

	public override ITask<EnvReadyResult> EnvReady
	{
		 get { } //Length: 176
	}

	public override ITask<IsSandboxActivatedResult> SandboxActivated
	{
		 get { } //Length: 345
	}

	public IapClientWrapper(AndroidJavaObject iapClientJava) { }

	public override ITask<ConsumeOwnedPurchaseResult> ConsumeOwnedPurchase(ConsumeOwnedPurchaseReq consumeOwnedPurchaseReq) { }

	public override ITask<PurchaseIntentResult> CreatePurchaseIntent(PurchaseIntentReq purchaseIntentReq) { }

	public override ITask<PurchaseIntentResult> CreatePurchaseIntentWithPrice(PurchaseIntentWithPriceReq purchaseIntentWithPriceReq) { }

	public override void EnablePendingPurchase() { }

	public override ITask<EnvReadyResult> get_EnvReady() { }

	public override ITask<IsSandboxActivatedResult> get_SandboxActivated() { }

	public override ITask<OwnedPurchasesResult> ObtainOwnedPurchaseRecord(OwnedPurchasesReq ownedPurchasesReq) { }

	public override ITask<OwnedPurchasesResult> ObtainOwnedPurchases(OwnedPurchasesReq ownedPurchasesReq) { }

	public override ITask<ProductInfoResult> ObtainProductInfo(ProductInfoReq productInfoReq) { }

	public override PurchaseResultInfo ParsePurchaseResultInfoFromIntent(AndroidIntent paramIntent) { }

	public override ITask<StartIapActivityResult> StartIapActivity(StartIapActivityReq startIapActivityReq) { }

}
