namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "order_request_externalTransactionTokens_inner")]
[Preserve]
internal class OrderRequestExternalTransactionTokensInner
{
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	internal enum StoreOptions : int
	{
		Apple = 1,
		Google = 2,
	}

	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	internal enum TypeOptions : int
	{
		Acquisition = 1,
		Services = 2,
		LinkOut = 3,
	}

	[CompilerGenerated]
	private readonly StoreOptions <Store>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TypeOptions <Type>k__BackingField; //Field offset: 0x20

	[DataMember(Name = "store", IsRequired = True, EmitDefaultValue = True)]
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	public StoreOptions Store
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[DataMember(Name = "token", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "type", EmitDefaultValue = False)]
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	public TypeOptions Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[Preserve]
	public OrderRequestExternalTransactionTokensInner(StoreOptions store, string token, TypeOptions type = 0) { }

	[CompilerGenerated]
	public StoreOptions get_Store() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public TypeOptions get_Type() { }

}
