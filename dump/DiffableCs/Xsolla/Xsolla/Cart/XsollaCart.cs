namespace Xsolla.Cart;

public static class XsollaCart
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<OrderData> onSuccess; //Field offset: 0x18
		public string cartId; //Field offset: 0x20
		public PurchaseParams purchaseParams; //Field offset: 0x28
		public Dictionary<String, String> customHeaders; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass10_0() { }

		internal void <CreateOrder>b__0(Error error) { }

		internal void <CreateOrder>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public Action<OrderId> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18
		public string cartId; //Field offset: 0x20
		public PurchaseParams purchaseParams; //Field offset: 0x28
		public Dictionary<String, String> customHeaders; //Field offset: 0x30
		public Action <>9__2; //Field offset: 0x38

		public <>c__DisplayClass11_0() { }

		internal void <CreateOrderWithFreeCart>b__0(OrderId purchaseData) { }

		internal void <CreateOrderWithFreeCart>b__1(Error error) { }

		internal void <CreateOrderWithFreeCart>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public Action<BrowserCloseInfo> onBrowseClosed; //Field offset: 0x10
		public Action<OrderStatus> onSuccess; //Field offset: 0x18
		public Action<Error> onError; //Field offset: 0x20

		public <>c__DisplayClass12_0() { }

		internal void <Purchase>b__0(OrderData orderData) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_1
	{
		public OrderData orderData; //Field offset: 0x10
		public <>c__DisplayClass12_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass12_1() { }

		internal void <Purchase>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public Action<OrderStatus> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <PurchaseFreeCart>b__0(OrderId orderId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_1
	{
		public OrderId orderId; //Field offset: 0x10
		public <>c__DisplayClass13_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass13_1() { }

		internal void <PurchaseFreeCart>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<Cart> onSuccess; //Field offset: 0x18
		public string cartId; //Field offset: 0x20
		public string locale; //Field offset: 0x28
		public string currency; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass2_0() { }

		internal void <GetCartItems>b__0(Error error) { }

		internal void <GetCartItems>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public List<CartFillItem> items; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public string cartId; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass3_0() { }

		internal void <FillCart>b__0(Error error) { }

		internal void <FillCart>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string itemSku; //Field offset: 0x18
		public int quantity; //Field offset: 0x20
		public Action onSuccess; //Field offset: 0x28
		public string cartId; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass4_0() { }

		internal void <UpdateItemInCart>b__0(Error error) { }

		internal void <UpdateItemInCart>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string itemSku; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public string cartId; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass5_0() { }

		internal void <RemoveItemFromCart>b__0(Error error) { }

		internal void <RemoveItemFromCart>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action onSuccess; //Field offset: 0x18
		public string cartId; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass6_0() { }

		internal void <ClearCart>b__0(Error error) { }

		internal void <ClearCart>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string promocode; //Field offset: 0x18
		public string cartId; //Field offset: 0x20
		public Action<Cart> onSuccess; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass7_0() { }

		internal void <RedeemPromocode>b__0(Error error) { }

		internal void <RedeemPromocode>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string promocode; //Field offset: 0x18
		public Action<PromocodeReward> onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal void <GetPromocodeReward>b__0(Error error) { }

		internal void <GetPromocodeReward>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string cartId; //Field offset: 0x18
		public Action<RemovePromocodeFromCartResult> onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass9_0() { }

		internal void <RemovePromocodeFromCart>b__0(Error error) { }

		internal void <RemovePromocodeFromCart>b__1() { }

	}


	private static string BaseUrl
	{
		private get { } //Length: 72
	}

	public static void ClearCart(Action onSuccess, Action<Error> onError, string cartId = null) { }

	public static void CreateOrder(Action<OrderData> onSuccess, Action<Error> onError, string cartId = null, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	public static void CreateOrderWithFreeCart(Action<OrderId> onSuccess, Action<Error> onError, string cartId = null, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	public static void FillCart(List<CartFillItem> items, Action onSuccess, Action<Error> onError, string cartId = null) { }

	private static string get_BaseUrl() { }

	public static void GetCartItems(Action<Cart> onSuccess, Action<Error> onError, string cartId = null, string locale = null, string currency = null) { }

	public static void GetPromocodeReward(string promocode, Action<PromocodeReward> onSuccess, Action<Error> onError) { }

	public static void Purchase(Action<OrderStatus> onSuccess, Action<Error> onError, string cartId = null, Action<BrowserCloseInfo> onBrowseClosed = null, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	public static void PurchaseFreeCart(Action<OrderStatus> onSuccess, Action<Error> onError, string cartId = null, PurchaseParams purchaseParams = null, Dictionary<String, String> customHeaders = null) { }

	public static void RedeemPromocode(string promocode, string cartId, Action<Cart> onSuccess, Action<Error> onError) { }

	public static void RemoveItemFromCart(string itemSku, Action onSuccess, Action<Error> onError, string cartId = null) { }

	public static void RemovePromocodeFromCart(string cartId, Action<RemovePromocodeFromCartResult> onSuccess, Action<Error> onError = null) { }

	public static void UpdateItemInCart(string itemSku, int quantity, Action onSuccess, Action<Error> onError, string cartId = null) { }

}
