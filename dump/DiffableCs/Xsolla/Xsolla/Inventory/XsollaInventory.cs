namespace Xsolla.Inventory;

public static class XsollaInventory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<VirtualCurrencyBalances> onSuccess; //Field offset: 0x18
		public string platform; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass2_0() { }

		internal void <GetVirtualCurrencyBalance>b__0(Error error) { }

		internal void <GetVirtualCurrencyBalance>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<InventoryItems> onSuccess; //Field offset: 0x18
		public int limit; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public string locale; //Field offset: 0x28
		public string platform; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass3_0() { }

		internal void <GetInventoryItems>b__0(Error error) { }

		internal void <GetInventoryItems>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public ConsumeItem item; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public string platform; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass4_0() { }

		internal void <ConsumeInventoryItem>b__0(Error error) { }

		internal void <ConsumeInventoryItem>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<TimeLimitedItems> onSuccess; //Field offset: 0x18
		public string platform; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass5_0() { }

		internal void <GetTimeLimitedItems>b__0(Error error) { }

		internal void <GetTimeLimitedItems>b__1() { }

	}


	private static string BaseUrl
	{
		private get { } //Length: 72
	}

	public static void ConsumeInventoryItem(ConsumeItem item, Action onSuccess, Action<Error> onError, string platform = null) { }

	private static string get_BaseUrl() { }

	public static void GetInventoryItems(Action<InventoryItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string platform = null) { }

	public static void GetTimeLimitedItems(Action<TimeLimitedItems> onSuccess, Action<Error> onError, string platform = null) { }

	public static void GetVirtualCurrencyBalance(Action<VirtualCurrencyBalances> onSuccess, Action<Error> onError, string platform = null) { }

}
