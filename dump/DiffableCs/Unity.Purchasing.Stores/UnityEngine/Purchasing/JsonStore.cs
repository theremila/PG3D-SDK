namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class JsonStore : InternalStore
{
	protected ICartValidator m_CartValidator; //Field offset: 0x60
	protected string m_StoreName; //Field offset: 0x68
	[Nullable(2)]
	private INativeStore m_Store; //Field offset: 0x70
	protected readonly ILogger Logger; //Field offset: 0x78
	[Nullable(2)]
	private PurchaseFailureDescription LastPurchaseFailureDescription; //Field offset: 0x80
	private StoreSpecificPurchaseErrorCode m_LastPurchaseErrorCode; //Field offset: 0x88

	internal JsonStore(ICartValidator cartValidator, ILogger logger, string storeName) { }

	public virtual void CheckEntitlement(ProductDefinition product) { }

	public virtual void Connect() { }

	internal List<Order> CreateOrdersFromFetchedPurchases(List<ProductDescription> productDescriptions) { }

	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	public virtual void FetchPurchases() { }

	protected Product FindProductById(string productId) { }

	protected override void FinishTransaction(ProductDefinition productDefinition, string transactionId) { }

	public virtual void FinishTransaction(PendingOrder pendingOrder) { }

	protected ConfirmedOrder GenerateConfirmedOrder(string id, string receipt, string transactionID) { }

	protected DeferredOrder GenerateDeferredOrder(string id, string receipt, string transactionID) { }

	protected PendingOrder GeneratePendingOrder(string id, string receipt, string transactionID) { }

	public override void OnPurchaseDeferred(string productDetails) { }

	public override void OnPurchaseFailed(string json) { }

	public void OnPurchaseFailed(PurchaseFailureDescription failure, string json = null) { }

	public override void OnPurchasesFetched(string json) { }

	public override void OnPurchaseSucceeded(string id, string receipt, string transactionID) { }

	public override void OnStoreConnectionSucceeded() { }

	[NullableContext(2)]
	private static StoreSpecificPurchaseErrorCode ParseStoreSpecificPurchaseErrorCode(string json) { }

	public virtual void Purchase(ICart cart) { }

	protected override void Purchase(ProductDefinition productDefinition, string developerPayload) { }

	public void SetNativeStore(INativeStore native) { }

}
