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

		internal void 与不七业丐与东东丄(InventoryItemView x) { }

	}

	[CompilerGenerated]
	private sealed class 丌与丘丕丄丁丄上万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxRewardUI <>4__this; //Field offset: 0x20
		private List<丂七丙丟丛东丄丑丑> <allRewardList>5__2; //Field offset: 0x28
		private Enumerator<List<丂七丙丟丛东丄丑丑>> <>7__wrap2; //Field offset: 0x30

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
		public 丌与丘丕丄丁丄上万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[CompilerGenerated]
	private sealed class 丙丅丅七且丗丕丙丙 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙丅丅七且丗丕丙丙(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	internal static bool 下丙丘东丝丗且且三; //Field offset: 0x0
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
	private ModuleChestAnimationController 丅七世万丆丌上丟丅; //Field offset: 0xD8
	private List<InventoryItemView> 丄丂丑丝丆且丂世丙; //Field offset: 0xE0
	private int 丐与丞上丝丛七丄丞; //Field offset: 0xE8
	private 丄丒丂下三且丕万与 三丂世三万丝三丂一; //Field offset: 0xF0
	private Coroutine 丕下丈丆丑丈业专东; //Field offset: 0xF8
	private bool 与丅业丈丝万丕丐专; //Field offset: 0x100
	private 丁丕三丟业丟七专不 丑世丞丑且丕上丙世; //Field offset: 0x104
	private Dictionary<Int32, List`1<Int32>> 丕丄与上专丟丌丕万; //Field offset: 0x110
	private IDisposable 丛专业丁不万丝三丞; //Field offset: 0x118
	private List<InventoryItemView> 一丐丘丒丆一且不东; //Field offset: 0x120
	private AudioClip 丘业丄下丏上丏丞丕; //Field offset: 0x128

	private AudioClip 下且丗丝业丐丏丂丞
	{
		private get { } //Length: 100
	}

	private AudioClip 丛不下世丒丅且丝七
	{
		private get { } //Length: 202
	}

	public ClanLootBoxRewardUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void U_Hide() { }

	private AudioClip 一上丙专东丒上七上() { }

	private bool 丅丂专上一一三业世(OfferItem 七丙丑且三业丙业丁) { }

	protected virtual void 三丄丕丟丕三业丞丝() { }

	private bool 三丝丑万丗且东丙丟(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	[IteratorStateMachine(typeof(丙丅丅七且丗丕丙丙))]
	private IEnumerator 上丁业专与丕丙七丝() { }

	private void 丗上丟丝万丗一丄不() { }

	[IteratorStateMachine(typeof(丌与丘丕丄丁丄上万))]
	private IEnumerator 丗丗三丕东丁丞丘丘() { }

	internal Dictionary<String, 丂七丙丟丛东丄丑丑> 丗丙丕业丙丑一丁专(List<丂七丙丟丛东丄丑丑> 下专万丞丌丘不不丂) { }

	private AudioClip 且丑与一丈业三业丐() { }

	private void 丘丕丛东丈丗东业丏() { }

	internal void 丙一丈丞上万丑业丝(丄丒丂下三且丕万与 专丗丏与东三万丌丁, List<丂七丙丟丛东丄丑丑> 下专万丞丌丘不不丂) { }

	internal virtual void 丙一丈丞上万丑业丝(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈, List<丂七丙丟丛东丄丑丑> 下专万丞丌丘不不丂, object 丗不专下丒丗丞丝丄) { }

	private void 丙一丌丆丞丙丌丛丄() { }

	private void 丙不丙且丅且丛丆丌() { }

	[CompilerGenerated]
	private void 丟丆丁丂丝丆业东七() { }

}
