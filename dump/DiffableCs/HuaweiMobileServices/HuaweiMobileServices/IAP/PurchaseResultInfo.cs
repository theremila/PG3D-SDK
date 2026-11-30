namespace HuaweiMobileServices.IAP;

public class PurchaseResultInfo : JavaObjectWrapper
{

	public override string ErrMsg
	{
		 get { } //Length: 87
	}

	public override string InAppDataSignature
	{
		 get { } //Length: 87
	}

	public override InAppPurchaseData InAppPurchaseData
	{
		 get { } //Length: 144
	}

	public override string InAppPurchaseDataRawJSON
	{
		 get { } //Length: 87
	}

	public override int ReturnCode
	{
		 get { } //Length: 103
	}

	public PurchaseResultInfo(AndroidJavaObject javaObject) { }

	public override string get_ErrMsg() { }

	public override string get_InAppDataSignature() { }

	public override InAppPurchaseData get_InAppPurchaseData() { }

	public override string get_InAppPurchaseDataRawJSON() { }

	public override int get_ReturnCode() { }

}
