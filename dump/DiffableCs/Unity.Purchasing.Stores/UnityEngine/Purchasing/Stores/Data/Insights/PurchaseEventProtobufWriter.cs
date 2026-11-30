namespace UnityEngine.Purchasing.Stores.Data.Insights;

[Nullable(0)]
[NullableContext(1)]
internal static class PurchaseEventProtobufWriter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Stream> <>9__4_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Stream> <>9__4_4; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <WriteEventVariant>b__4_0(Stream _) { }

		internal void <WriteEventVariant>b__4_4(Stream _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public OrderData o; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <WriteOrder>b__0(Stream sub) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public long seconds; //Field offset: 0x10
		public int nanos; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <WriteTimestampField>b__0(Stream sub) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public IAPSDKEvent e; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <SerializeIaps>b__0(Stream sub) { }

		internal void <SerializeIaps>b__1(Stream sub) { }

		internal void <SerializeIaps>b__2(Stream sub) { }

		internal void <SerializeIaps>b__3(Stream sub) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public PurchasePaidEvent <paid>5__2; //Field offset: 0x10
		[Nullable(0)]
		public PurchaseFailedEvent <failed>5__3; //Field offset: 0x18
		[Nullable(0)]
		public PurchaseFulfilledEvent <fulfilled>5__4; //Field offset: 0x20
		[Nullable(0)]
		public PaymentOptionsShownEvent <shown>5__5; //Field offset: 0x28

		public <>c__DisplayClass4_0() { }

		internal void <WriteEventVariant>b__1(Stream sub) { }

		internal void <WriteEventVariant>b__2(Stream sub) { }

		internal void <WriteEventVariant>b__3(Stream sub) { }

		internal void <WriteEventVariant>b__5(Stream sub) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public AppStorePayload <apple>5__2; //Field offset: 0x10
		[Nullable(0)]
		public GooglePlayPayload <google>5__3; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <WriteStorePayload>b__0(Stream sub) { }

		internal void <WriteStorePayload>b__1(Stream sub) { }

	}


	private static void SerializeIaps(Stream s, IAPSDKEvent e) { }

	public static Byte[] Write(IAPSDKEvent e) { }

	private static void WriteAppStorePayload(Stream s, AppStorePayload p) { }

	private static void WriteDeviceInfo(Stream s, DeviceInfo d) { }

	private static void WriteEventVariant(Stream s, IEventVariant variant) { }

	private static void WriteGooglePlayPayload(Stream s, GooglePlayPayload p) { }

	private static void WriteMessageField(Stream s, int fieldNumber, Action<Stream> writeBody) { }

	private static void WriteOptionalString(Stream s, int fieldNumber, string value) { }

	private static void WriteOrder(Stream s, OrderData o) { }

	private static void WritePaymentOptionsShown(Stream s, PaymentOptionsShownEvent e) { }

	private static void WritePlayerIdentity(Stream s, PlayerIdentity p) { }

	private static void WritePurchaseFailed(Stream s, PurchaseFailedEvent e) { }

	private static void WriteReporting(Stream s, Reporting r) { }

	private static void WriteSku(Stream s, Sku sku) { }

	private static void WriteStorePayload(Stream s, IStorePayload payload) { }

	private static void WriteString(Stream s, int fieldNumber, string value) { }

	private static void WriteTag(Stream s, int fieldNumber, int wireType) { }

	private static void WriteTimestampField(Stream s, int fieldNumber, DateTime dt) { }

	private static void WriteUInt64Field(Stream s, int fieldNumber, ulong value) { }

	private static void WriteVarint(Stream s, ulong value) { }

	private static void WriteVarintField(Stream s, int fieldNumber, long value) { }

}
