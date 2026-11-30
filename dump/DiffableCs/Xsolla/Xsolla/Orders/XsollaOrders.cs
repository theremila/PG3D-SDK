namespace Xsolla.Orders;

public static class XsollaOrders
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public float amount; //Field offset: 0x18
		public string currency; //Field offset: 0x20
		public string description; //Field offset: 0x28
		public Action<PaymentToken> onSuccess; //Field offset: 0x30
		public string locale; //Field offset: 0x38
		public string externalID; //Field offset: 0x40
		public Nullable<Int32> paymentMethod; //Field offset: 0x48
		public object customParameters; //Field offset: 0x50
		public Action <>9__1; //Field offset: 0x58

		public <>c__DisplayClass4_0() { }

		internal void <CreatePaymentToken>b__0(Error error) { }

		internal void <CreatePaymentToken>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public float amount; //Field offset: 0x18
		public string currency; //Field offset: 0x20
		public PaymentTokenItem[] items; //Field offset: 0x28
		public Action<PaymentToken> onSuccess; //Field offset: 0x30
		public string locale; //Field offset: 0x38
		public string externalID; //Field offset: 0x40
		public Nullable<Int32> paymentMethod; //Field offset: 0x48
		public object customParameters; //Field offset: 0x50
		public Action <>9__1; //Field offset: 0x58

		public <>c__DisplayClass5_0() { }

		internal void <CreatePaymentToken>b__0(Error error) { }

		internal void <CreatePaymentToken>b__1() { }

	}


	private static string BaseUrl
	{
		private get { } //Length: 72
	}

	public static void CheckOrderStatus(int orderId, Action<OrderStatus> onSuccess, Action<Error> onError) { }

	public static void CreatePaymentToken(float amount, string currency, string description, Action<PaymentToken> onSuccess, Action<Error> onError, string locale = null, string externalID = null, Nullable<Int32> paymentMethod = null, object customParameters = null) { }

	public static void CreatePaymentToken(float amount, string currency, PaymentTokenItem[] items, Action<PaymentToken> onSuccess, Action<Error> onError, string locale = null, string externalID = null, Nullable<Int32> paymentMethod = null, object customParameters = null) { }

	private static Settings GeneratePaymentTokenSettings(string currency, string locale, string externalID, Nullable<Int32> paymentMethod) { }

	private static string get_BaseUrl() { }

	public static void OpenPurchaseUI(string paymentToken, bool forcePlatformBrowser = false, Action<BrowserCloseInfo> onBrowserClosed = null) { }

}
