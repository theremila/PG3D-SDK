namespace HuaweiMobileServices.IAP;

public class ProductInfoResult : JavaObjectWrapper
{

	public override string ErrMsg
	{
		 get { } //Length: 87
	}

	public override IList<ProductInfo> ProductInfoList
	{
		 get { } //Length: 166
	}

	public override int ReturnCode
	{
		 get { } //Length: 103
	}

	public ProductInfoResult(AndroidJavaObject javaObject) { }

	public override string get_ErrMsg() { }

	public override IList<ProductInfo> get_ProductInfoList() { }

	public override int get_ReturnCode() { }

}
