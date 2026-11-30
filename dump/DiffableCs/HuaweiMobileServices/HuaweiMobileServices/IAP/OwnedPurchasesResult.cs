namespace HuaweiMobileServices.IAP;

public class OwnedPurchasesResult : JavaObjectWrapper
{

	public override string ContinuationToken
	{
		 get { } //Length: 87
	}

	public override string ErrMsg
	{
		 get { } //Length: 87
	}

	public override IList<InAppPurchaseData> InAppPurchaseDataList
	{
		 get { } //Length: 1021
	}

	public override IList<String> InAppPurchaseDataListRawJSON
	{
		 get { } //Length: 149
	}

	public override IList<String> InAppSignature
	{
		 get { } //Length: 149
	}

	public override IList<String> ItemList
	{
		 get { } //Length: 149
	}

	public override IList<String> PlacedInappPurchaseDataList
	{
		 get { } //Length: 149
	}

	public override IList<String> PlacedInappSignatureList
	{
		 get { } //Length: 149
	}

	public override int ReturnCode
	{
		 get { } //Length: 103
	}

	public OwnedPurchasesResult(AndroidJavaObject javaObject) { }

	public override string get_ContinuationToken() { }

	public override string get_ErrMsg() { }

	public override IList<InAppPurchaseData> get_InAppPurchaseDataList() { }

	public override IList<String> get_InAppPurchaseDataListRawJSON() { }

	public override IList<String> get_InAppSignature() { }

	public override IList<String> get_ItemList() { }

	public override IList<String> get_PlacedInappPurchaseDataList() { }

	public override IList<String> get_PlacedInappSignatureList() { }

	public override int get_ReturnCode() { }

}
