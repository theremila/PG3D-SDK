namespace UnityEngine.Purchasing.PaymentProviderService;

[Nullable(0)]
[NullableContext(1)]
internal struct OrderData
{
	public Guid id; //Field offset: 0x0
	public Guid projectId; //Field offset: 0x10
	public Guid environmentId; //Field offset: 0x20
	public string playerId; //Field offset: 0x30
	public string paymentProvider; //Field offset: 0x38
	public string paymentProviderResourceId; //Field offset: 0x40
	public string paymentProviderUrl; //Field offset: 0x48
	public IReadOnlyList<LineItem> lineItems; //Field offset: 0x50
	public OrderStatus status; //Field offset: 0x58
	public Nullable<DateTime> fulfilledAt; //Field offset: 0x60
	public Nullable<DateTime> revokedAt; //Field offset: 0x70
	[Nullable(2)]
	public string customReferenceId; //Field offset: 0x80
	public Dictionary<String, String> metadata; //Field offset: 0x88
	public string url; //Field offset: 0x90
	public DateTime createdAt; //Field offset: 0x98
	public DateTime updatedAt; //Field offset: 0xA0

}
