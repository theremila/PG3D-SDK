namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "order_request_redirectUrls")]
[Preserve]
internal class OrderRequestRedirectUrls
{
	[CompilerGenerated]
	private readonly string <SuccessUrl>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CancelUrl>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "cancelUrl", EmitDefaultValue = False)]
	[Preserve]
	public string CancelUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "successUrl", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string SuccessUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public OrderRequestRedirectUrls(string successUrl, string cancelUrl = null) { }

	[CompilerGenerated]
	public string get_CancelUrl() { }

	[CompilerGenerated]
	public string get_SuccessUrl() { }

}
