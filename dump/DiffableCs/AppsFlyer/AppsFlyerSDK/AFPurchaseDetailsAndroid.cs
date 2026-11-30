namespace AppsFlyerSDK;

public class AFPurchaseDetailsAndroid
{
	[CompilerGenerated]
	private AFPurchaseType <purchaseType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <purchaseToken>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <productId>k__BackingField; //Field offset: 0x20

	public private string productId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string purchaseToken
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AFPurchaseType purchaseType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AFPurchaseDetailsAndroid(AFPurchaseType type, string purchaseToken, string productId) { }

	[CompilerGenerated]
	public string get_productId() { }

	[CompilerGenerated]
	public string get_purchaseToken() { }

	[CompilerGenerated]
	public AFPurchaseType get_purchaseType() { }

	[CompilerGenerated]
	private void set_productId(string value) { }

	[CompilerGenerated]
	private void set_purchaseToken(string value) { }

	[CompilerGenerated]
	private void set_purchaseType(AFPurchaseType value) { }

}
