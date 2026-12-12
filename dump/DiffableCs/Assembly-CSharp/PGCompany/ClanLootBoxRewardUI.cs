namespace PGCompany;

internal sealed class ClanLootBoxRewardUI : StorePromotionRewardUIAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<InventoryItemView> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丛丏丛丐丅万丘丙丘(InventoryItemView x) { }

	}

	[CompilerGenerated]
	private sealed class 丙丞丅丞专丗与丙上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxRewardUI <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28
		private Enumerator<InventoryItemView> <>7__wrap2; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丙丞丅丞专丗与丙上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	[CompilerGenerated]
	private sealed class 丛上丏丌不不丛丆丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxRewardUI <>4__this; //Field offset: 0x20
		private List<上丕丂业丈丐七丆上> <allRewardList>5__2; //Field offset: 0x28
		private Enumerator<List<上丕丂业丈丐七丆上>> <>7__wrap2; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丛上丏丌不不丛丆丕(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	internal static bool 丗三丈上一丛上丁万; //Field offset: 0x0
	[SerializeField]
	private UILabel _titleLabel; //Field offset: 0x68
	[SerializeField]
	private UITable _itemTable; //Field offset: 0x70
	[SerializeField]
	private InventoryItemView _itemView; //Field offset: 0x78
	[SerializeField]
	private float animateRewardDelay; //Field offset: 0x80
	[SerializeField]
	private PositionHolder positionHolder; //Field offset: 0x88
	[SerializeField]
	private GameObject _bgSuperchest; //Field offset: 0x90
	[SerializeField]
	private GameObject button_collect; //Field offset: 0x98
	[SerializeField]
	private Transform chestObjectHolder; //Field offset: 0xA0
	[SerializeField]
	private Transform rewardAnimationStartPoint; //Field offset: 0xA8
	[SerializeField]
	private GameObject tapToCloseLabel; //Field offset: 0xB0
	[Header("DynamicUI")]
	[SerializeField]
	private GameObject window_processReward; //Field offset: 0xB8
	[SerializeField]
	private ClanLootBoxMultiRewardContainer window_multiRewardResult; //Field offset: 0xC0
	[SerializeField]
	private ClanLootBoxCraftWeaponWindow window_CraftableWeapon; //Field offset: 0xC8
	[Header("Multi Open Animation Speed Scaler")]
	[SerializeField]
	private float multiOpenSpeedScale; //Field offset: 0xD0
	private ModuleChestAnimationController 下丘丏丈不丄世丄一; //Field offset: 0xD8
	private List<InventoryItemView> 万下七丞专丐丁丅丌; //Field offset: 0xE0
	private int 一与丝丟丟丕丝丗业; //Field offset: 0xE8
	private 丗下丏丐丁且丗一丂 丒专世丂专丘一丂七; //Field offset: 0xF0
	private Coroutine 丅不世丕丄丐丌世三; //Field offset: 0xF8
	private bool 下东丆且上不业三专; //Field offset: 0x100
	private 丑丑丗丂丝丗丕三专 丞丁万丙一与世丗七; //Field offset: 0x104
	private Dictionary<Int32, List`1<Int32>> 丛东东丌下丈丘一丗; //Field offset: 0x110
	private IDisposable 丟一丟丒业丒丛丈丟; //Field offset: 0x118
	private List<InventoryItemView> 丞丌丑不丕丐丆与业; //Field offset: 0x120
	private AudioClip 丛丌上一下丘专丞万; //Field offset: 0x128

	private AudioClip 丂丆丆丄丙丙丒下丐
	{
		private get { } //Length: 100
	}

	private AudioClip 专且且业丒丒丒丘与
	{
		private get { } //Length: 202
	}

	public ClanLootBoxRewardUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void U_Hide() { }

	internal Dictionary<String, 上丕丂业丈丐七丆上> 丅七世三不丄七下丟(List<上丕丂业丈丐七丆上> 丗丂下丐东下一三丅) { }

	[CompilerGenerated]
	private void 三丆丐丈万丌丌丈一() { }

	private bool 上丆丙丏万丝丞丗东(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	[IteratorStateMachine(typeof(丛上丏丌不不丛丆丕))]
	private IEnumerator 丌与丞丌丆丟丌一世() { }

	private AudioClip 丐世丐丗上丁一丑丏() { }

	private bool 丑丄丁丆丄下丁丂与(OfferItem 丏丅丙丐丐丗业上丐) { }

	protected virtual void 丒丁万丄与丕一专丆() { }

	private void 专一三专业丏且且万() { }

	private void 且丄丕丕丁七东丟丝() { }

	internal virtual void 世丅专与且万丌丗七(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不, List<上丕丂业丈丐七丆上> 丗丂下丐东下一三丅, object 上丗丝万七丅丏万且) { }

	internal void 世丅专与且万丌丗七(丗下丏丐丁且丗一丂 丞丄丞丌上丅丘丐丁, List<上丕丂业丈丐七丆上> 丗丂下丐东下一三丅) { }

	private void 世丘丅世丛丑丗七与() { }

	private void 丛丁丅丆与丒东世下() { }

	private AudioClip 东丂丛丝丒丁丝丛丕() { }

	[IteratorStateMachine(typeof(丙丞丅丞专丗与丙上))]
	private IEnumerator 东丛丅一上丐丐丐与() { }

}
