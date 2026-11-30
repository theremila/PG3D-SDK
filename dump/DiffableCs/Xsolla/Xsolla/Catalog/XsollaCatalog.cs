namespace Xsolla.Catalog;

public static class XsollaCatalog
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string couponCode; //Field offset: 0x18
		public Action<CouponRedeemedItems> onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass10_0() { }

		internal void <RedeemCouponCode>b__0(Error error) { }

		internal void <RedeemCouponCode>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string couponCode; //Field offset: 0x18
		public Action<CouponReward> onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass11_0() { }

		internal void <GetCouponRewards>b__0(Error error) { }

		internal void <GetCouponRewards>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string itemSku; //Field offset: 0x18
		public Action<OrderData> onSuccess; //Field offset: 0x20
		public PurchaseParams purchaseParams; //Field offset: 0x28
		public Dictionary<String, String> customHeaders; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass12_0() { }

		internal void <CreateOrder>b__0(Error error) { }

		internal void <CreateOrder>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string itemSku; //Field offset: 0x18
		public string priceSku; //Field offset: 0x20
		public Action<OrderId> onSuccess; //Field offset: 0x28
		public PurchaseParams purchaseParams; //Field offset: 0x30
		public string platform; //Field offset: 0x38
		public Dictionary<String, String> customHeaders; //Field offset: 0x40
		public Action <>9__1; //Field offset: 0x48

		public <>c__DisplayClass13_0() { }

		internal void <CreateOrderByVirtualCurrency>b__0(Error error) { }

		internal void <CreateOrderByVirtualCurrency>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Action<OrderId> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18
		public string itemSku; //Field offset: 0x20
		public PurchaseParams purchaseParams; //Field offset: 0x28
		public Dictionary<String, String> customHeaders; //Field offset: 0x30
		public Action <>9__2; //Field offset: 0x38

		public <>c__DisplayClass14_0() { }

		internal void <CreateOrderWithFreeItem>b__0(OrderId purchaseData) { }

		internal void <CreateOrderWithFreeItem>b__1(Error error) { }

		internal void <CreateOrderWithFreeItem>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public Action<BrowserCloseInfo> onBrowseClosed; //Field offset: 0x10
		public Action<OrderStatus> onSuccess; //Field offset: 0x18
		public Action<Error> onError; //Field offset: 0x20

		public <>c__DisplayClass15_0() { }

		internal void <Purchase>b__0(OrderData orderData) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_1
	{
		public OrderData orderData; //Field offset: 0x10
		public <>c__DisplayClass15_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass15_1() { }

		internal void <Purchase>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public Action<OrderStatus> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal void <PurchaseForVirtualCurrency>b__0(OrderId orderId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_1
	{
		public OrderId orderId; //Field offset: 0x10
		public <>c__DisplayClass16_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass16_1() { }

		internal void <PurchaseForVirtualCurrency>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Action<OrderStatus> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal void <PurchaseFreeItem>b__0(OrderId orderId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_1
	{
		public OrderId orderId; //Field offset: 0x10
		public <>c__DisplayClass17_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass17_1() { }

		internal void <PurchaseFreeItem>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<StoreItems> onSuccess; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public string locale; //Field offset: 0x28
		public string country; //Field offset: 0x30
		public string additionalFields; //Field offset: 0x38
		public Action <>9__1; //Field offset: 0x40

		public <>c__DisplayClass2_0() { }

		internal void <GetCatalog>b__0(Error error) { }

		internal void <GetCatalog>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<StoreShortItems> onSuccess; //Field offset: 0x18
		public string locale; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass3_0() { }

		internal void <GetCatalogSimplified>b__0(Error error) { }

		internal void <GetCatalogSimplified>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string groupExternalId; //Field offset: 0x18
		public Action<StoreItems> onSuccess; //Field offset: 0x20
		public Nullable<Int32> limit; //Field offset: 0x28
		public Nullable<Int32> offset; //Field offset: 0x30
		public string locale; //Field offset: 0x38
		public string country; //Field offset: 0x40
		public string additionalFields; //Field offset: 0x48
		public Action <>9__1; //Field offset: 0x50

		public <>c__DisplayClass4_0() { }

		internal void <GetGroupItems>b__0(Error error) { }

		internal void <GetGroupItems>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<Groups> onSuccess; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public string locale; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass5_0() { }

		internal void <GetItemGroups>b__0(Error error) { }

		internal void <GetItemGroups>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<VirtualCurrencyItems> onSuccess; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public string locale; //Field offset: 0x28
		public string country; //Field offset: 0x30
		public string additionalFields; //Field offset: 0x38
		public Action <>9__1; //Field offset: 0x40

		public <>c__DisplayClass6_0() { }

		internal void <GetVirtualCurrencyList>b__0(Error error) { }

		internal void <GetVirtualCurrencyList>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<VirtualCurrencyPackages> onSuccess; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public string locale; //Field offset: 0x28
		public string country; //Field offset: 0x30
		public string additionalFields; //Field offset: 0x38
		public Action <>9__1; //Field offset: 0x40

		public <>c__DisplayClass7_0() { }

		internal void <GetVirtualCurrencyPackagesList>b__0(Error error) { }

		internal void <GetVirtualCurrencyPackagesList>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<BundleItems> onSuccess; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public string locale; //Field offset: 0x28
		public string country; //Field offset: 0x30
		public string additionalFields; //Field offset: 0x38
		public Action <>9__1; //Field offset: 0x40

		public <>c__DisplayClass8_0() { }

		internal void <GetBundles>b__0(Error error) { }

		internal void <GetBundles>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string sku; //Field offset: 0x18
		public Action<BundleItem> onSuccess; //Field offset: 0x20
		public string locale; //Field offset: 0x28
		public string country; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass9_0() { }

		internal void <GetBundle>b__0(Error error) { }

		internal void <GetBundle>b__1() { }

	}


	private static string BaseUrl
	{
		private get { } //Length: 72
	}

	public static void CreateOrder(string itemSku, Action<OrderData> onSuccess, Action<Error> onError, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	public static void CreateOrderByVirtualCurrency(string itemSku, string priceSku, Action<OrderId> onSuccess, Action<Error> onError, PurchaseParams purchaseParams = null, string platform = null, Dictionary<String, String> customHeaders = null) { }

	public static void CreateOrderWithFreeItem(string itemSku, Action<OrderId> onSuccess, Action<Error> onError, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	private static string get_BaseUrl() { }

	public static void GetBundle(string sku, Action<BundleItem> onSuccess, Action<Error> onError, string locale = null, string country = null) { }

	public static void GetBundles(Action<BundleItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string country = null, string additionalFields = null) { }

	public static void GetCatalog(Action<StoreItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string country = null, string additionalFields = "long_description") { }

	public static void GetCatalogSimplified(Action<StoreShortItems> onSuccess, Action<Error> onError, string locale = null) { }

	public static void GetCouponRewards(string couponCode, Action<CouponReward> onSuccess, Action<Error> onError) { }

	public static void GetGroupItems(string groupExternalId, Action<StoreItems> onSuccess, Action<Error> onError, Nullable<Int32> limit = null, Nullable<Int32> offset = null, string locale = null, string country = null, string additionalFields = null) { }

	public static void GetItemGroups(Action<Groups> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null) { }

	public static void GetVirtualCurrencyList(Action<VirtualCurrencyItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string country = null, string additionalFields = null) { }

	public static void GetVirtualCurrencyPackagesList(Action<VirtualCurrencyPackages> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string country = null, string additionalFields = null) { }

	public static void Purchase(string itemSku, Action<OrderStatus> onSuccess, Action<Error> onError, Action<BrowserCloseInfo> onBrowseClosed = null, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	public static void PurchaseForVirtualCurrency(string itemSku, string priceSku, Action<OrderStatus> onSuccess, Action<Error> onError, PurchaseParams purchaseParams = null, string platform = null, Dictionary<String, String> customHeaders = null) { }

	public static void PurchaseFreeItem(string itemSku, Action<OrderStatus> onSuccess, Action<Error> onError, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	public static void RedeemCouponCode(string couponCode, Action<CouponRedeemedItems> onSuccess, Action<Error> onError) { }

}
