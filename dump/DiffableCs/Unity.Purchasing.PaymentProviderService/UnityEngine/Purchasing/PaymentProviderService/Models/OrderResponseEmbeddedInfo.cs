namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "order_response_embeddedInfo")]
[Preserve]
internal class OrderResponseEmbeddedInfo
{
	[CompilerGenerated]
	private readonly string <ClientSecret>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <PublishableKey>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "clientSecret", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string ClientSecret
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "publishableKey", EmitDefaultValue = False)]
	[Preserve]
	public string PublishableKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public OrderResponseEmbeddedInfo(string clientSecret, string publishableKey = null) { }

	[CompilerGenerated]
	public string get_ClientSecret() { }

	[CompilerGenerated]
	public string get_PublishableKey() { }

}
