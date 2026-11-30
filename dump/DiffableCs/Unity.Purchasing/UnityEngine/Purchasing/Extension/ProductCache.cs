namespace UnityEngine.Purchasing.Extension;

[Nullable(0)]
[NullableContext(1)]
internal class ProductCache : IProductCache, IReadOnlyProductCache
{
	[CompilerGenerated]
	private struct <FindOrResolveAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Product> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string storeSpecificId; //Field offset: 0x20
		[Nullable(0)]
		public ProductCache <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<ResolvedUSku> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private IStoreOverrideReverseLookupService m_ReverseLookup; //Field offset: 0x10
	private ObservableCollection<Product> m_Products; //Field offset: 0x18
	private readonly ReadOnlyObservableCollection<Product> m_ProductsReadOnly; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<String, Product> <productsByUSku>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Dictionary<String, Product> <productsByCatalogListingId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Dictionary<String, Product> <productsByStoreSpecificId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Dictionary<String, CatalogListing> <catalogListingsByStoreSpecificId>k__BackingField; //Field offset: 0x40

	private Dictionary<String, CatalogListing> catalogListingsByStoreSpecificId
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public override Dictionary<String, Product> productsByCatalogListingId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private Dictionary<String, Product> productsByStoreSpecificId
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public override Dictionary<String, Product> productsByUSku
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal ProductCache() { }

	public override void Add(Product product) { }

	[NullableContext(2)]
	public override Product AddCatalogListing(string uSku, CatalogListing listing) { }

	[NullableContext(2)]
	public override Product Find(string uSku) { }

	[NullableContext(2)]
	public override Product FindByCatalogListingId(string catalogListingId) { }

	[NullableContext(2)]
	public override Product FindByStoreSpecificId(string storeSpecificId) { }

	[NullableContext(2)]
	public override CatalogListing FindCatalogListingByStoreSpecificId(string storeSpecificId) { }

	public override Product FindOrDefault(string uSku) { }

	[AsyncStateMachine(typeof(<FindOrResolveAsync>d__29))]
	public override Task<Product> FindOrResolveAsync(string storeSpecificId) { }

	[CompilerGenerated]
	private Dictionary<String, CatalogListing> get_catalogListingsByStoreSpecificId() { }

	[CompilerGenerated]
	public override Dictionary<String, Product> get_productsByCatalogListingId() { }

	[CompilerGenerated]
	private Dictionary<String, Product> get_productsByStoreSpecificId() { }

	[CompilerGenerated]
	public override Dictionary<String, Product> get_productsByUSku() { }

	public override ReadOnlyObservableCollection<Product> GetProducts() { }

	[NullableContext(2)]
	public override Task<ResolvedUSku> ResolveByStoreSpecificIdAsync(string storeSpecificId) { }

	public override void SetReverseLookupService(IStoreOverrideReverseLookupService service) { }

}
