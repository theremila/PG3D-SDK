namespace HuaweiMobileServices.IAP;

public class PurchaseIntentResult : Result
{

	public override string ErrMsg
	{
		 get { } //Length: 87
	}

	public override string PaymentData
	{
		 get { } //Length: 87
	}

	public override string PaymentSignature
	{
		 get { } //Length: 87
	}

	public override int ReturnCode
	{
		 get { } //Length: 103
	}

	public PurchaseIntentResult(AndroidJavaObject javaObject) { }

	public override string get_ErrMsg() { }

	public override string get_PaymentData() { }

	public override string get_PaymentSignature() { }

	public override int get_ReturnCode() { }

}
