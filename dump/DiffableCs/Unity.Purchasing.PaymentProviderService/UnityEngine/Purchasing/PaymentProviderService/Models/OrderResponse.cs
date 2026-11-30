namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "order-response")]
[Preserve]
internal class OrderResponse
{
	[CompilerGenerated]
	private readonly Guid <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Guid <ProjectId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Guid <EnvironmentId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <PlayerId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <PaymentProvider>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <PaymentProviderResourceId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly string <UiMode>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly OrderResponseEmbeddedInfo <EmbeddedInfo>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly List<OrderResponseLineItemsInner> <LineItems>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly string <Status>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Nullable<DateTime> <FulfilledAt>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Nullable<DateTime> <RevokedAt>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly string <CustomReferenceId>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Dictionary<String, String> <Metadata>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly DateTime <CreatedAt>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly DateTime <UpdatedAt>k__BackingField; //Field offset: 0xB8

	[DataMember(Name = "createdAt", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public DateTime CreatedAt
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "customReferenceId", EmitDefaultValue = False)]
	[Preserve]
	public string CustomReferenceId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "embeddedInfo", EmitDefaultValue = False)]
	[Preserve]
	public OrderResponseEmbeddedInfo EmbeddedInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "environmentId", EmitDefaultValue = False)]
	[Preserve]
	public Guid EnvironmentId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[DataMember(Name = "fulfilledAt", EmitDefaultValue = False)]
	[Preserve]
	public Nullable<DateTime> FulfilledAt
	{
		[CompilerGenerated]
		 get { } //Length: 14
	}

	[DataMember(Name = "id", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public Guid Id
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[DataMember(Name = "lineItems", EmitDefaultValue = False)]
	[Preserve]
	public List<OrderResponseLineItemsInner> LineItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "metadata", EmitDefaultValue = False)]
	[Preserve]
	public Dictionary<String, String> Metadata
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "paymentProvider", EmitDefaultValue = False)]
	[Preserve]
	public string PaymentProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "paymentProviderResourceId", EmitDefaultValue = False)]
	[Preserve]
	public string PaymentProviderResourceId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "playerId", EmitDefaultValue = False)]
	[Preserve]
	public string PlayerId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "projectId", EmitDefaultValue = False)]
	[Preserve]
	public Guid ProjectId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[DataMember(Name = "revokedAt", EmitDefaultValue = False)]
	[Preserve]
	public Nullable<DateTime> RevokedAt
	{
		[CompilerGenerated]
		 get { } //Length: 14
	}

	[DataMember(Name = "status", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Status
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

	[DataMember(Name = "updatedAt", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public DateTime UpdatedAt
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "url", EmitDefaultValue = False)]
	[Preserve]
	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public OrderResponse(Guid id, string status, DateTime createdAt, DateTime updatedAt, Guid projectId = null, Guid environmentId = null, string playerId = null, string paymentProvider = null, string paymentProviderResourceId = null, string url = null, string uiMode = null, OrderResponseEmbeddedInfo embeddedInfo = null, List<OrderResponseLineItemsInner> lineItems = null, Nullable<DateTime> fulfilledAt = null, Nullable<DateTime> revokedAt = null, string customReferenceId = null, Dictionary<String, String> metadata = null) { }

	[CompilerGenerated]
	public DateTime get_CreatedAt() { }

	[CompilerGenerated]
	public string get_CustomReferenceId() { }

	[CompilerGenerated]
	public OrderResponseEmbeddedInfo get_EmbeddedInfo() { }

	[CompilerGenerated]
	public Guid get_EnvironmentId() { }

	[CompilerGenerated]
	public Nullable<DateTime> get_FulfilledAt() { }

	[CompilerGenerated]
	public Guid get_Id() { }

	[CompilerGenerated]
	public List<OrderResponseLineItemsInner> get_LineItems() { }

	[CompilerGenerated]
	public Dictionary<String, String> get_Metadata() { }

	[CompilerGenerated]
	public string get_PaymentProvider() { }

	[CompilerGenerated]
	public string get_PaymentProviderResourceId() { }

	[CompilerGenerated]
	public string get_PlayerId() { }

	[CompilerGenerated]
	public Guid get_ProjectId() { }

	[CompilerGenerated]
	public Nullable<DateTime> get_RevokedAt() { }

	[CompilerGenerated]
	public string get_Status() { }

	[CompilerGenerated]
	public string get_UiMode() { }

	[CompilerGenerated]
	public DateTime get_UpdatedAt() { }

	[CompilerGenerated]
	public string get_Url() { }

}
