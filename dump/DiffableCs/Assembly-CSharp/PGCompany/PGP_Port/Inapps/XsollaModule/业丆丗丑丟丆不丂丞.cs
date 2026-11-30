namespace PGCompany.PGP_Port.Inapps.XsollaModule;

internal class 业丆丗丑丟丆不丂丞 : 万丌丟一不世丞丘丗
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__34_0; //Field offset: 0x8
		public static Func<StoreItem, ProductDescription> <>9__34_1; //Field offset: 0x10
		public static Func<Boolean> <>9__39_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丐与丛丟上丈丕世下() { }

		internal ProductDescription 丑丑业丕丞丘万丞丞(StoreItem x) { }

		internal bool 丞上下丄丙丗丗且丞() { }

	}

	[CompilerGenerated]
	private struct 丅丞世丒七万丅丆丕 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 业丆丗丑丟丆不丂丞 <>4__this; //Field offset: 0x10
		private Awaiter <>u__1; //Field offset: 0x18
		private Awaiter<丆丆七下丝丆丑七丒<List<StoreItem>>> <>u__2; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 万专不丐丒丅丌世下 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		private 丞三丂丆上且丈与丘 <>8__1; //Field offset: 0x18
		private 丗七丕万丗七丅万七 <webSocketCallback>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 下丈业与不丙丒丟七
	{
		public 业丆丗丑丟丆不丂丞 <>4__this; //Field offset: 0x10
		public string productId; //Field offset: 0x18
		public Action<BrowserCloseInfo> <>9__2; //Field offset: 0x20

		public 下丈业与不丙丒丟七() { }

		internal void 下丂东且丙三丁丄丑(BrowserCloseInfo closeInfo) { }

		internal void 且丛不丙七丄与丂上(Action<Nullable`1<丆丆七下丝丆丑七丒<String>>> setResult, Action markResponseReceived, Action<Error> onError) { }

	}

	[CompilerGenerated]
	private struct 下专与丝专丗丕丞东 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<丆丆七下丝丆丑七丒<T>> <>t__builder; //Field offset: 0x0
		public bool shouldFailOnUncriticalErrors; //Field offset: 0x0
		private 丗丕东丛且丑丄丏丅<T> <>8__1; //Field offset: 0x0
		public Action<Action`1<Nullable`1<丆丆七下丝丆丑七丒<T>>>, Action, Action`1<Error>> request; //Field offset: 0x0
		private Action<Nullable`1<丆丆七下丝丆丑七丒<T>>> <setResult>5__2; //Field offset: 0x0
		private Action <markResponseReceived>5__3; //Field offset: 0x0
		private Action<Error> <onError>5__4; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丌三丆且丑丕丝丞专
	{
		public Action markResponseReceived; //Field offset: 0x10
		public Action<Nullable`1<丆丆七下丝丆丑七丒<String>>> setResult; //Field offset: 0x18

		public 丌三丆且丑丕丝丞专() { }

		internal void 东丌专且丑三与丄丂(OrderStatus orderStatus) { }

	}

	[CompilerGenerated]
	private sealed class 与丌下丕丈丙丅丛上
	{
		public Action markResponseReceived; //Field offset: 0x10
		public Action<Nullable`1<丆丆七下丝丆丑七丒<List`1<StoreItem>>>> setResult; //Field offset: 0x18
		public 业世丒万丏专万丂丐 CS$<>8__locals1; //Field offset: 0x20

		public 与丌下丕丈丙丅丛上() { }

		internal void 丂丗丂丅上万三丞下(StoreItems catalogItemsPage) { }

	}

	[CompilerGenerated]
	private struct 丑业与丑丌七业丞丗 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 业丆丗丑丟丆不丂丞 <>4__this; //Field offset: 0x10
		public ProductDefinition product; //Field offset: 0x18
		private 下丈业与不丙丒丟七 <>8__1; //Field offset: 0x20
		private Awaiter<丆丆七下丝丆丑七丒<String>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丗丕东丛且丑丄丏丅
	{
		public Nullable<丆丆七下丝丆丑七丒<T>> result; //Field offset: 0x0
		public bool responseReceived; //Field offset: 0x0
		public bool shouldRequestToken; //Field offset: 0x0
		public bool shouldFailOnUncriticalErrors; //Field offset: 0x0

		public 丗丕东丛且丑丄丏丅() { }

		internal void 三七丝丕且丑丌丁上() { }

		internal void 丏丝下丟丑丘丆丄专(Error error) { }

		internal void 世丈丟丄丅丌丘丁丅(Nullable<丆丆七下丝丆丑七丒<T>> newResultValue) { }

	}

	[CompilerGenerated]
	private struct 丙三不丟丕上丞丑不 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<丆丆七下丝丆丑七丒<List`1<StoreItem>>> <>t__builder; //Field offset: 0x8
		private Awaiter<丆丆七下丝丆丑七丒<List<StoreItem>>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 业世丒万丏专万丂丐
	{
		public int currentOffset; //Field offset: 0x10
		public List<StoreItem> catalogItems; //Field offset: 0x18

		public 业世丒万丏专万丂丐() { }

		internal void 丅丟丙丛丅丙丛丛丏(Action<Nullable`1<丆丆七下丝丆丑七丒<List`1<StoreItem>>>> setResult, Action markResponseReceived, Action<Error> onError) { }

	}

	[CompilerGenerated]
	private sealed class 丞三丂丆上且丈与丘
	{
		public bool responseReceived; //Field offset: 0x10
		public bool shouldRequestToken; //Field offset: 0x11

		public 丞三丂丆上且丈与丘() { }

		internal void 万上丁下业三丈东世(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

		internal bool 丏丙丗且不三丏不丑() { }

	}

	[CompilerGenerated]
	private static Nullable<Boolean> <丕不万上丅丐丐丞丙>k__BackingField; //Field offset: 0x0
	private const string 东丗丒不且下七丌三; //Field offset: 0x0
	public static Dictionary<String, Dictionary`2<String, String>> 丗业丟丑丂丑万丏下; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <且丅丒丗下丕丅与丙>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<String> <东丗世丟且丑下丏上>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <丅专东七丞丏丈丑丈>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private ProductDefinition <一丈万丑丅东丒丗七>k__BackingField; //Field offset: 0x80

	private static Nullable<Boolean> 万下上丙丟丏丕丆丆
	{
		[CompilerGenerated]
		private get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private static bool 下七一丟丞不下且东
	{
		[CompilerGenerated]
		private get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private ProductDefinition 丒丄且丘上丈丏与丙
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal virtual string 丒与丅东上且丌丗世
	{
		internal get { } //Length: 44
	}

	internal static bool 丘丑且丁丆与丁七丅
	{
		internal get { } //Length: 88
	}

	private HashSet<String> 丛且丅丂业丘七专丂
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private bool 丛丕丂世与丅丟丅世
	{
		private get { } //Length: 12
	}

	private bool 丟丝丗丁丒与且丞丆
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static 业丆丗丑丟丆不丂丞() { }

	public 业丆丗丑丟丆不丂丞() { }

	private static void 丁丑丑业丕丁丁东丗() { }

	[AsyncStateMachine(typeof(丑业与丑丌七业丞丗))]
	private UniTaskVoid 丁丟世且与丄丏丑不(ProductDefinition 七世世丒丅七丕丑下) { }

	[CompilerGenerated]
	private void 丂丁三丌专三丙业丂(bool 丞丟丟上七丗不下丐) { }

	private void 七东丆丗丒丕万东与() { }

	private void 丄丈丌三丁七丆丘丏(bool 丗专七丟丛万丒七三) { }

	[AsyncStateMachine(typeof(万专不丐丒丅丌世下))]
	private static UniTask 丅丐丗丌丗下丑丞丏() { }

	[CompilerGenerated]
	private ProductDefinition 丆丈七丆丂丘七万丐() { }

	[CompilerGenerated]
	private static void 万丅丌丅丘上丞丟丁(Nullable<Boolean> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private static bool 丈丈万丙一丏三丝上() { }

	private void 丈丐丕丆丟丝丑七丏(bool 且丞且丄丂东一且丏) { }

	[AsyncStateMachine(typeof(丙三不丟丕上丞丑不))]
	private UniTask<丆丆七下丝丆丑七丒<List`1<StoreItem>>> 下一丐丂且丌下丑与() { }

	private bool 下丁丞丌且丄丁丁丝() { }

	[AsyncStateMachine(typeof(丅丞世丒七万丅丆丕))]
	private UniTaskVoid 丌丂丄丛一业上丝与() { }

	internal static bool 丌丂丅丞丅且世丑丞() { }

	private void 丏丂丞三下丙丌丛丕(object 丂且一丙丅丄丆丕下, 一丏丏丈东丒且上丂 三丆专丒丆丙丗丕上) { }

	protected virtual void 丏不丗丏丟丟丁东丅(ProductDefinition 七世世丒丅七丕丑下, string 丆万丘业丕专丈上丅) { }

	internal virtual string 丏业且丒上丙丗丏丆() { }

	[CompilerGenerated]
	private void 丐不丅丈丙万丘丂丘(ProductDefinition 丞丟丟上七丗不下丐) { }

	[AsyncStateMachine(typeof(下专与丝专丗丕丞东))]
	private static UniTask<丆丆七下丝丆丑七丒<T>> 丐世丁与丛丗丑丑丝(Action<Action`1<Nullable`1<丆丆七下丝丆丑七丒<T>>>, Action, Action`1<Error>> 业七丟丛丏丞专丒丂, bool 丙且丝丂丑三丒丆下 = false) { }

	[CompilerGenerated]
	private HashSet<String> 丒丑丅七丁丞丝丞丌() { }

	[CompilerGenerated]
	private static Nullable<Boolean> 丗七丏丟丛丛丏丗丗() { }

	protected virtual void 丕丅丒丅丐丗与下丛(ProductDefinition 七世世丒丅七丕丑下, string 丁且业丕丞丌丌丅丛) { }

	private void 丕东丆丏下丈丝丌七() { }

	private void 丘丂下丘下一丄丟丈(Dictionary<String, Object> 丛丗一七下业上丄丞, Dictionary<Object, Object> 业七丟丛丏丞专丒丂, List<Byte[]> 世万丄丟东丐丘丂丙) { }

	[CompilerGenerated]
	private bool 丙七丘丐且不丅丑万() { }

	[CompilerGenerated]
	private static void 东丆丆丟专丆丑丟专(bool 丞丟丟上七丗不下丐) { }

	protected virtual void 丞丐丗丘丞丟上世丞(ReadOnlyCollection<ProductDefinition> 丐丑世丆丌丘且专丌) { }

}
