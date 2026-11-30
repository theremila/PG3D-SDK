namespace UnityEngine.Purchasing;

public class Product
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CatalogListing, String> <>9__49_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__49_0(CatalogListing l) { }

	}

	private readonly Dictionary<String, CatalogListing> m_CatalogListings; //Field offset: 0x10
	private CatalogListing m_BaseListing; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <uSku>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ProductType <type>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<String, CatalogListing> <catalogListings>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <transactionID>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <appleOriginalTransactionID>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <appleProductIsRestored>k__BackingField; //Field offset: 0x48
	private string m_Receipt; //Field offset: 0x50

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	internal string appleOriginalTransactionID
	{
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	public internal bool appleProductIsRestored
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool availableToPurchase
	{
		 get { } //Length: 15
	}

	internal CatalogListing baseListing
	{
		internal get { } //Length: 5
	}

	public IReadOnlyDictionary<String, CatalogListing> catalogListings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ProductDefinition definition
	{
		 get { } //Length: 15
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	public bool hasReceipt
	{
		 get { } //Length: 60
	}

	public ProductMetadata metadata
	{
		 get { } //Length: 15
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	public internal string receipt
	{
		 get { } //Length: 263
		internal set { } //Length: 107
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	public internal string transactionID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public ProductType type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string uSku
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Obsolete("This constructor is obsolete and should not be used. Use the Product(ProductDefinition, ProductMetadata) constructor and assign the receipt separately if needed.")]
	internal Product(ProductDefinition definition, ProductMetadata metadata, string receipt) { }

	internal Product(ProductDefinition definition, ProductMetadata metadata, bool availableToPurchase = false) { }

	internal void AddCatalogListing(CatalogListing listing) { }

	private static string CreateUnifiedReceipt(string rawReceipt, string transactionId, string storeName) { }

	internal static Product CreateUnknownProduct(string productId) { }

	internal static Product CreateUnknownProduct(string uSku, string storeSpecificId, ProductType type) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_appleProductIsRestored() { }

	public bool get_availableToPurchase() { }

	internal CatalogListing get_baseListing() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<String, CatalogListing> get_catalogListings() { }

	public ProductDefinition get_definition() { }

	public bool get_hasReceipt() { }

	public ProductMetadata get_metadata() { }

	public string get_receipt() { }

	[CompilerGenerated]
	public string get_transactionID() { }

	[CompilerGenerated]
	public ProductType get_type() { }

	[CompilerGenerated]
	public string get_uSku() { }

	public virtual int GetHashCode() { }

	private string GetReceipt() { }

	[CompilerGenerated]
	internal void set_appleOriginalTransactionID(string value) { }

	[CompilerGenerated]
	internal void set_appleProductIsRestored(bool value) { }

	internal void set_receipt(string value) { }

	[CompilerGenerated]
	internal void set_transactionID(string value) { }

	private void SetReceipt(string curReceipt) { }

	public virtual string ToString() { }

}
