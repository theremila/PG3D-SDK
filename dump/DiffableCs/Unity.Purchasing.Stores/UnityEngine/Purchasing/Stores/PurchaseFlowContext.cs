namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(2)]
internal sealed class PurchaseFlowContext
{
	[CompilerGenerated]
	private readonly PurchaseChannel <Channel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <PaymentProviderName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <WebshopUrl>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <ImpressionId>k__BackingField; //Field offset: 0x28

	public PurchaseChannel Channel
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string ImpressionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string PaymentProviderName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string WebshopUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PurchaseFlowContext(PurchaseChannel channel, string paymentProviderName = null, string webshopUrl = null, string impressionId = null) { }

	[CompilerGenerated]
	public PurchaseChannel get_Channel() { }

	[CompilerGenerated]
	public string get_ImpressionId() { }

	[CompilerGenerated]
	public string get_PaymentProviderName() { }

	[CompilerGenerated]
	public string get_WebshopUrl() { }

	[CompilerGenerated]
	public void set_WebshopUrl(string value) { }

}
