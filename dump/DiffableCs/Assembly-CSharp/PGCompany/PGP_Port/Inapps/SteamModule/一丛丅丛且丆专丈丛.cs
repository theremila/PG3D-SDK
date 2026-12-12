namespace PGCompany.PGP_Port.Inapps.SteamModule;

internal sealed class 一丛丅丛且丆专丈丛 : 丈丒丕七一丛万丂丂
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__15_0; //Field offset: 0x8
		public static Func<Boolean> <>9__16_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丌丏丆丛丗丗丄丏且() { }

		internal bool 专丟丏丑一不丘世专() { }

	}

	[CompilerGenerated]
	private sealed class 七丌不丑与东丕与丄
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

		public 七丌不丑与东丕与丄() { }

		internal void 丄丞丕丒丆丕丑丒丁(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

		internal bool 丆下丘世一丘下丗丕() { }

		internal void 丆丕业东丈丈丂万世(MicroTxnAuthorizationResponse_t pCallback) { }

		internal bool 万上丂丘东业丈万丐() { }

		internal bool 上与不丘丒万上业上() { }

		internal void 专丂七东丁丁与万丆(GameOverlayActivated_t pCallback) { }

		internal bool 丙万丄业与世丑业丈() { }

		internal void 丙丞丘丝万丝下丂丈(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

	}

	[CompilerGenerated]
	private struct 丏丙丌七下丗丝世丂 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 一丛丅丛且丆专丈丛 <>4__this; //Field offset: 0x10
		public ProductDefinition product; //Field offset: 0x18
		private 七丌不丑与东丕与丄 <>8__1; //Field offset: 0x20
		private string <steamId>5__2; //Field offset: 0x28
		private string <languageCode>5__3; //Field offset: 0x30
		private string <productId>5__4; //Field offset: 0x38
		private string <description>5__5; //Field offset: 0x40
		private int <serverPrice>5__6; //Field offset: 0x48
		private 丐丕世专丈东丏丛丕 <initTransactionCallback>5__7; //Field offset: 0x50
		private Callback<GameOverlayActivated_t> <overlayCallback>5__8; //Field offset: 0x58
		private Callback<MicroTxnAuthorizationResponse_t> <microtransactionCallback>5__9; //Field offset: 0x60
		private 丐丕世专丈东丏丛丕 <finalizeTransactionCallback>5__10; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		private Awaiter<Int32> <>u__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丕与东世丒丆丑一丄
	{
		public string currency; //Field offset: 0x10

		public 丕与东世丒丆丑一丄() { }

		internal ProductDescription 丛丐丕世上丞业丝业(KeyValuePair<String, 业丕上上丄业世东丁> kvp) { }

	}

	[CompilerGenerated]
	private struct 丝一丈且与上丆七且 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		private 丕与东世丒丆丑一丄 <>8__1; //Field offset: 0x10
		public 一丛丅丛且丆专丈丛 <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string 丌丈丞丝上东丟丁专; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <万不不丐不业丕与丄>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private 丙业丒丝丛丈丑丑丁 <丙东丝丄下丅丘丆丟>k__BackingField; //Field offset: 0x78

	private 丙业丒丝丛丈丑丑丁 丕不丟东上世丝东丐
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal virtual string 丙七丟万七丛东丈丌
	{
		internal get { } //Length: 44
	}

	private string 东丁一丛七七不业丌
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal 一丛丅丛且丆专丈丛() { }

	private static string 七七业丘丅一丄丑丌(业专丂丁丕丑东下丏 丌丑丛与不丙丟不与) { }

	protected virtual void 丅专业且业下上丟丞(ProductDefinition 丞丄丝丟丙丕丙丟丈, string 丒三与丛丘丂丛七丙) { }

	[CompilerGenerated]
	private void 丈上丒丌丟丝丈专七(丙业丒丝丛丈丑丑丁 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private 丙业丒丝丛丈丑丑丁 上丙丁不丘一丂丅丌() { }

	internal virtual string 下丒丁丄丕东一且丒() { }

	[CompilerGenerated]
	private string 下世专丒且世丒七东() { }

	[AsyncStateMachine(typeof(丏丙丌七下丗丝世丂))]
	private UniTaskVoid 丌一丞丈丐业丄专丒(ProductDefinition 丞丄丝丟丙丕丙丟丈) { }

	[CompilerGenerated]
	private void 丌丟三不丕丈丌下世(Dictionary<String, Object> 丂丂业丏丆且万丛丞, Dictionary<Object, Object> 且下世丛东丝丟丘丂, List<Byte[]> 丌丛丘丈丆丛丝丐下) { }

	protected virtual void 不丈丞下上丙丛丝丘(ProductDefinition 丞丄丝丟丙丕丙丟丈, string 丙丗与与且丈且一与) { }

	private void 且丅丘一丟业且东丙() { }

	protected virtual void 且且丄业丏专丅三不(ReadOnlyCollection<ProductDefinition> 丕丒丝丞下丝丅专三) { }

	[AsyncStateMachine(typeof(丝一丈且与上丆七且))]
	private UniTaskVoid 丞七三丘丌丁七丗且() { }

}
