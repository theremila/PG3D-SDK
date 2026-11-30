namespace PGCompany.PGP_Port.Inapps.SteamModule;

internal sealed class 三丒丄上与万丛丕丟 : 万丌丟一不世丞丘丗
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__15_0; //Field offset: 0x8
		public static Func<Boolean> <>9__16_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 万丕与丗丒丏一下一() { }

		internal bool 下上七丑丑下世丞丂() { }

	}

	[CompilerGenerated]
	private struct 丁丏丒不丏丁丘丐下 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		private 业丁万一丏下丐丛丈 <>8__1; //Field offset: 0x10
		public 三丒丄上与万丛丕丟 <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丆上与丆丞三七下七
	{
		public bool initTxnResponseReceived; //Field offset: 0x10
		public string orderIdInitTxn; //Field offset: 0x18
		public string transactionId; //Field offset: 0x20
		public bool microtransactionCallbackReceived; //Field offset: 0x28
		public bool overlayCallbackFired; //Field offset: 0x29
		public bool declinedInOverlay; //Field offset: 0x2A
		public Nullable<MicroTxnAuthorizationResponse_t> callbackResult; //Field offset: 0x30
		public bool finalizeTxnResponseReceived; //Field offset: 0x50
		public Nullable<Boolean> finalizeTxnResponseResult; //Field offset: 0x51

		public 丆上与丆丞三七下七() { }

		internal bool 下丂东且丙三丁丄丑() { }

		internal bool 不丁丅世丕且不专丁() { }

		internal bool 不丑丏与丒丙丐丁丆() { }

		internal void 丏丅丘且丒丆丂与丈(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

		internal void 丑且下丌专业丗专世(MicroTxnAuthorizationResponse_t pCallback) { }

		internal bool 丘丗丒丒七丆一上上() { }

		internal void 丙丌专丌不丛丛一专(GameOverlayActivated_t pCallback) { }

		internal void 东丌专且丑三与丄丂(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

	}

	[CompilerGenerated]
	private sealed class 业丁万一丏下丐丛丈
	{
		public string currency; //Field offset: 0x10

		public 业丁万一丏下丐丛丈() { }

		internal ProductDescription 丙与下不下业丘丛丘(KeyValuePair<String, 与丗丌东丘丁一丆且> kvp) { }

	}

	[CompilerGenerated]
	private struct 丝世且与丒丝丏丘丘 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 三丒丄上与万丛丕丟 <>4__this; //Field offset: 0x10
		public ProductDefinition product; //Field offset: 0x18
		private 丆上与丆丞三七下七 <>8__1; //Field offset: 0x20
		private string <steamId>5__2; //Field offset: 0x28
		private string <languageCode>5__3; //Field offset: 0x30
		private string <productId>5__4; //Field offset: 0x38
		private string <description>5__5; //Field offset: 0x40
		private int <serverPrice>5__6; //Field offset: 0x48
		private 丗七丕万丗七丅万七 <initTransactionCallback>5__7; //Field offset: 0x50
		private Callback<GameOverlayActivated_t> <overlayCallback>5__8; //Field offset: 0x58
		private Callback<MicroTxnAuthorizationResponse_t> <microtransactionCallback>5__9; //Field offset: 0x60
		private 丗七丕万丗七丅万七 <finalizeTransactionCallback>5__10; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		private Awaiter<Int32> <>u__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string 东丗丒不且下七丌三; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <一丁与七且一上且丐>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private 一丅业东丕丐上东丟 <且丅丆且丐丟丑不专>k__BackingField; //Field offset: 0x78

	private string 丆丌丙七丛丝丝丅丟
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal virtual string 丒与丅东上且丌丗世
	{
		internal get { } //Length: 44
	}

	private 一丅业东丕丐上东丟 丝下下丘丒丟丝丈三
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal 三丒丄上与万丛丕丟() { }

	[AsyncStateMachine(typeof(丝世且与丒丝丏丘丘))]
	private UniTaskVoid 丁丟世且与丄丏丑不(ProductDefinition 七世世丒丅七丕丑下) { }

	[CompilerGenerated]
	private void 万丏丏丞丑丏丈丟不(Dictionary<String, Object> 丛丗一七下业上丄丞, Dictionary<Object, Object> 丏丙下下万世丒丏七, List<Byte[]> 丌丂丘一丑丘丘东丐) { }

	[CompilerGenerated]
	private 一丅业东丕丐上东丟 上东且丅东万丈丏与() { }

	[AsyncStateMachine(typeof(丁丏丒不丏丁丘丐下))]
	private UniTaskVoid 丌丂丄丛一业上丝与() { }

	private static string 不丁丑丞专丂与丈丝(丁丑丅丟丌专丞且业 丟丘丂丝丐万一丛丗) { }

	protected virtual void 丏不丗丏丟丟丁东丅(ProductDefinition 七世世丒丅七丕丑下, string 丆万丘业丕专丈上丅) { }

	internal virtual string 丏业且丒上丙丗丏丆() { }

	[CompilerGenerated]
	private void 丑丏三万丏丅丒丂专(一丅业东丕丐上东丟 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private string 且丈丘业丗世专一丕() { }

	protected virtual void 丕丅丒丅丐丗与下丛(ProductDefinition 七世世丒丅七丕丑下, string 丁且业丕丞丌丌丅丛) { }

	private void 丕东丆丏下丈丝丌七() { }

	protected virtual void 丞丐丗丘丞丟上世丞(ReadOnlyCollection<ProductDefinition> 丐丑世丆丌丘且专丌) { }

}
