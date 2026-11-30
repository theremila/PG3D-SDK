namespace UnityEngine.Purchasing.WebshopService;

[IsReadOnly]
internal struct WebshopExternalToken
{
	[CompilerGenerated]
	private readonly WebshopExternalTokenType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x8

	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WebshopExternalTokenType Type
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public WebshopExternalToken(WebshopExternalTokenType type, string token) { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public WebshopExternalTokenType get_Type() { }

}
