namespace UnityEngine.Purchasing.PaymentProviders;

[Nullable(0)]
[NullableContext(1)]
public class PaymentProviderToken
{
	[CompilerGenerated]
	private readonly PaymentProviderTokenStore <Store>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Nullable<ExternalPurchaseTokenType> <Type>k__BackingField; //Field offset: 0x20

	public PaymentProviderTokenStore Store
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<ExternalPurchaseTokenType> Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public PaymentProviderTokenStore get_Store() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public Nullable<ExternalPurchaseTokenType> get_Type() { }

}
