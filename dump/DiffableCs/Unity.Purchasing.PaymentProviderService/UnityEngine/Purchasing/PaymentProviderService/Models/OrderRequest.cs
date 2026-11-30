namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "order-request")]
[Preserve]
internal class OrderRequest
{
	[CompilerGenerated]
	private readonly Player <Player>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<String> <Skus>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<String> <CatalogListingIds>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Currency>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Country>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <PaymentProvider>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <UiMode>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly List<OrderRequestExternalTransactionTokensInner> <ExternalTransactionTokens>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly OrderRequestRedirectUrls <RedirectUrls>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly string <CustomReferenceId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Guid <LinkOutSessionId>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Dictionary<String, String> <Metadata>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly DeviceInfo <DeviceInfo>k__BackingField; //Field offset: 0x78

	[DataMember(Name = "catalogListingIds", EmitDefaultValue = False)]
	[Preserve]
	public List<String> CatalogListingIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "country", EmitDefaultValue = False)]
	[Preserve]
	public string Country
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "currency", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Currency
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "customReferenceId", EmitDefaultValue = False)]
	[Preserve]
	public string CustomReferenceId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "deviceInfo", EmitDefaultValue = False)]
	[Preserve]
	public DeviceInfo DeviceInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "externalTransactionTokens", EmitDefaultValue = False)]
	[Preserve]
	public List<OrderRequestExternalTransactionTokensInner> ExternalTransactionTokens
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "linkOutSessionId", EmitDefaultValue = False)]
	[Preserve]
	public Guid LinkOutSessionId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[DataMember(Name = "metadata", EmitDefaultValue = False)]
	[Preserve]
	public Dictionary<String, String> Metadata
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "paymentProvider", EmitDefaultValue = False)]
	[Preserve]
	public string PaymentProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "player", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public Player Player
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "redirectUrls", EmitDefaultValue = False)]
	[Preserve]
	public OrderRequestRedirectUrls RedirectUrls
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "skus", EmitDefaultValue = False)]
	[Preserve]
	public List<String> Skus
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "uiMode", EmitDefaultValue = False)]
	[Preserve]
	public string UiMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public OrderRequest(Player player, string currency, List<String> skus = null, List<String> catalogListingIds = null, string country = null, string paymentProvider = null, string uiMode = "hosted", List<OrderRequestExternalTransactionTokensInner> externalTransactionTokens = null, OrderRequestRedirectUrls redirectUrls = null, string customReferenceId = null, Guid linkOutSessionId = null, Dictionary<String, String> metadata = null, DeviceInfo deviceInfo = null) { }

	[CompilerGenerated]
	public List<String> get_CatalogListingIds() { }

	[CompilerGenerated]
	public string get_Country() { }

	[CompilerGenerated]
	public string get_Currency() { }

	[CompilerGenerated]
	public string get_CustomReferenceId() { }

	[CompilerGenerated]
	public DeviceInfo get_DeviceInfo() { }

	[CompilerGenerated]
	public List<OrderRequestExternalTransactionTokensInner> get_ExternalTransactionTokens() { }

	[CompilerGenerated]
	public Guid get_LinkOutSessionId() { }

	[CompilerGenerated]
	public Dictionary<String, String> get_Metadata() { }

	[CompilerGenerated]
	public string get_PaymentProvider() { }

	[CompilerGenerated]
	public Player get_Player() { }

	[CompilerGenerated]
	public OrderRequestRedirectUrls get_RedirectUrls() { }

	[CompilerGenerated]
	public List<String> get_Skus() { }

	[CompilerGenerated]
	public string get_UiMode() { }

}
