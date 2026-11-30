namespace AppsFlyerSDK;

public class AFSDKPurchaseDetailsIOS
{
	[CompilerGenerated]
	private string <productId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <transactionId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private AFSDKPurchaseType <purchaseType>k__BackingField; //Field offset: 0x20

	public private string productId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AFSDKPurchaseType purchaseType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string transactionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private AFSDKPurchaseDetailsIOS(string productId, string transactionId, AFSDKPurchaseType purchaseType) { }

	[CompilerGenerated]
	public string get_productId() { }

	[CompilerGenerated]
	public AFSDKPurchaseType get_purchaseType() { }

	[CompilerGenerated]
	public string get_transactionId() { }

	public static AFSDKPurchaseDetailsIOS Init(string productId, string transactionId, AFSDKPurchaseType purchaseType) { }

	[CompilerGenerated]
	private void set_productId(string value) { }

	[CompilerGenerated]
	private void set_purchaseType(AFSDKPurchaseType value) { }

	[CompilerGenerated]
	private void set_transactionId(string value) { }

}
