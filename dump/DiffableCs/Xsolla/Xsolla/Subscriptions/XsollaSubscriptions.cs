namespace Xsolla.Subscriptions;

public static class XsollaSubscriptions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<PlanItems> onSuccess; //Field offset: 0x18
		public Int32[] planId; //Field offset: 0x20
		public String[] planExternalId; //Field offset: 0x28
		public int limit; //Field offset: 0x30
		public int offset; //Field offset: 0x34
		public string locale; //Field offset: 0x38
		public string country; //Field offset: 0x40
		public Action <>9__1; //Field offset: 0x48

		public <>c__DisplayClass10_0() { }

		internal void <GetSubscriptionPlans>b__0(Error error) { }

		internal void <GetSubscriptionPlans>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<SubscriptionItems> onSuccess; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public string locale; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass4_0() { }

		internal void <GetSubscriptions>b__0(Error error) { }

		internal void <GetSubscriptions>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public int subscriptionId; //Field offset: 0x18
		public Action<SubscriptionDetails> onSuccess; //Field offset: 0x20
		public string locale; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass5_0() { }

		internal void <GetSubscriptionDetails>b__0(Error error) { }

		internal void <GetSubscriptionDetails>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public int subscriptionId; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass6_0() { }

		internal void <CancelSubscription>b__0(Error error) { }

		internal void <CancelSubscription>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public int subscriptionId; //Field offset: 0x18
		public Action<PaymentLink> onSuccess; //Field offset: 0x20
		public PaymentSettings settings; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass7_0() { }

		internal void <GetSubscriptionRenewalUrl>b__0(Error error) { }

		internal void <GetSubscriptionRenewalUrl>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string planExternalId; //Field offset: 0x18
		public Action<PaymentLink> onSuccess; //Field offset: 0x20
		public PaymentSettings settings; //Field offset: 0x28
		public string country; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass8_0() { }

		internal void <GetSubscriptionPurchaseUrl>b__0(Error error) { }

		internal void <GetSubscriptionPurchaseUrl>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<PaymentLink> onSuccess; //Field offset: 0x18
		public PaymentSettings settings; //Field offset: 0x20
		public string country; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass9_0() { }

		internal void <GetSubscriptionManagementUrl>b__0(Error error) { }

		internal void <GetSubscriptionManagementUrl>b__1() { }

	}

	private const string BaseUrl; //Field offset: 0x0

	private static string StoreProjectId
	{
		private get { } //Length: 30
	}

	public static void CancelSubscription(int subscriptionId, Action onSuccess, Action<Error> onError) { }

	private static PaymentSettings CheckAndFillPaymentSettings(PaymentSettings settings) { }

	private static string get_StoreProjectId() { }

	public static void GetSubscriptionDetails(int subscriptionId, Action<SubscriptionDetails> onSuccess, Action<Error> onError, string locale = null) { }

	public static void GetSubscriptionManagementUrl(Action<PaymentLink> onSuccess, Action<Error> onError, PaymentSettings settings = null, string country = null) { }

	public static void GetSubscriptionPlans(Action<PlanItems> onSuccess, Action<Error> onError, Int32[] planId = null, String[] planExternalId = null, int limit = 50, int offset = 0, string locale = null, string country = null) { }

	public static void GetSubscriptionPublicPlans(Action<PlanItems> onSuccess, Action<Error> onError, Int32[] planId = null, String[] planExternalId = null, int limit = 50, int offset = 0, string locale = null, string country = null) { }

	public static void GetSubscriptionPurchaseUrl(string planExternalId, Action<PaymentLink> onSuccess, Action<Error> onError, PaymentSettings settings = null, string country = null) { }

	public static void GetSubscriptionRenewalUrl(int subscriptionId, Action<PaymentLink> onSuccess, Action<Error> onError, PaymentSettings settings = null) { }

	public static void GetSubscriptions(Action<SubscriptionItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null) { }

}
