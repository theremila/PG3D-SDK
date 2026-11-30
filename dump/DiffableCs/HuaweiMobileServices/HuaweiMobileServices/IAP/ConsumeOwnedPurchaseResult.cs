namespace HuaweiMobileServices.IAP;

public class ConsumeOwnedPurchaseResult : JavaObjectWrapper
{

	public InAppPurchaseData ConsumePurchaseData
	{
		 get { } //Length: 144
	}

	public string ConsumePurchaseDataRaw
	{
		 get { } //Length: 87
	}

	public string DataSignature
	{
		 get { } //Length: 87
	}

	public string ErrMsg
	{
		 get { } //Length: 87
	}

	public int ReturnCode
	{
		 get { } //Length: 103
	}

	public string SignatureAlgorithm
	{
		 get { } //Length: 87
	}

	public ConsumeOwnedPurchaseResult(AndroidJavaObject javaObject) { }

	public InAppPurchaseData get_ConsumePurchaseData() { }

	public string get_ConsumePurchaseDataRaw() { }

	public string get_DataSignature() { }

	public string get_ErrMsg() { }

	public int get_ReturnCode() { }

	public string get_SignatureAlgorithm() { }

}
