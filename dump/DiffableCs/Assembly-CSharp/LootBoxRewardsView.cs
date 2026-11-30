//Type is in global namespace

internal class LootBoxRewardsView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅不丘且丁丈丄上下
	{
		public bool answered; //Field offset: 0x10
		public 丆丝丅丕丕东丁专丘 openedData; //Field offset: 0x18

		public 丅不丘且丁丈丄上下() { }

		internal void 丐丐一丏与丂且丅丄(丆丝丅丕丕东丁专丘 data) { }

		internal void 专丁且丙专丈丑丟七(string _) { }

	}

	[CompilerGenerated]
	private sealed class 丈世丙业丑一丟不丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丈世丙业丑一丟不丈(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丟丘丂专上七世丁丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丐上万世丆丕丌上且 provider; //Field offset: 0x20
		private 丅不丘且丁丈丄上下 <>8__1; //Field offset: 0x28
		public LootBoxRewardsView <>4__this; //Field offset: 0x30
		private float <deadline>5__2; //Field offset: 0x38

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
		public 丟丘丂专上七世丁丙(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private static Action<丐上万世丆丕丌上且> 世丕丝丒丝丕丂丙丐; //Field offset: 0x0
	private const float 丆丐丑丞丈世丞丐丈; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<丐上万世丆丕丌上且> 丆丄下东三一丝丙三; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丐上万世丆丕丌上且> 丈丙与丅丘丕世东丕; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<丐上万世丆丕丌上且> 专丄丌丗与与丞丕丄; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<丐上万世丆丕丌上且> 世世丟丟七丅丏下丙; //Field offset: 0x20
	[CompilerGenerated]
	private Action 丕丂万丆丕丂专下下; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丆丆上不下三下丐丂; //Field offset: 0x58
	[CompilerGenerated]
	private Action 业丒东世丂丒丗与丐; //Field offset: 0x60
	[CompilerGenerated]
	private Action 丅丑三丘三丆丐丄专; //Field offset: 0x68
	[CompilerGenerated]
	private Action 丑专专丆一丅万丂丗; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丅丂丛不丅丟世丌东; //Field offset: 0x78
	[CompilerGenerated]
	private Action 丟丁世与丌丟丝丙丐; //Field offset: 0x80
	[CompilerGenerated]
	private Action 丌丅业丄丌丈丘丆丒; //Field offset: 0x88
	private Coroutine 丕且丑东丝一丂丑丅; //Field offset: 0x90
	[SerializeField]
	private List<LootBoxUI_Listener> listeners; //Field offset: 0x98
	private bool 丟专万丌丕丌丅万丂; //Field offset: 0xA0
	[Header("Common Settings")]
	[SerializeField]
	protected ItemLootBoxView lootBoxItemView; //Field offset: 0xA8
	[SerializeField]
	protected MiniPoolMonoBehaviour repeatedRewardViewPool; //Field offset: 0xB0
	[SerializeField]
	protected List<GameObject> allRewardsViewHolder; //Field offset: 0xB8
	[SerializeField]
	protected GuiApplyersGroup guiApplyersGroup; //Field offset: 0xC0
	[SerializeField]
	protected AudioClip onSetupClip; //Field offset: 0xC8
	[SerializeField]
	protected AudioClip onOpenChestClip; //Field offset: 0xD0
	[SerializeField]
	protected AudioClip onAnimationStartClip; //Field offset: 0xD8
	[SerializeField]
	protected AudioClip onAnimationFinishClip; //Field offset: 0xE0
	[SerializeField]
	protected AudioClip onCollectRewardsClip; //Field offset: 0xE8
	protected List<LootBoxRewardView> 丕万丞丟丙且丒不丆; //Field offset: 0xF0
	private 丐上万世丆丕丌上且 东丂七业丄丑不丙丕; //Field offset: 0xF8
	[CompilerGenerated]
	private 丆丝丅丕丕东丁专丘 <业上丞一丅丞与一丒>k__BackingField; //Field offset: 0x100
	private int 丏上丟丒三万丁丛丁; //Field offset: 0x108
	private bool 一且丞七丑专丌丈丕; //Field offset: 0x10C
	private Coroutine 丕丐丛丒丆一丝与丌; //Field offset: 0x110

	internal event Action 丅丂丛不丅丟世丌东
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丅丑三丘三丆丐丄专
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丐上万世丆丕丌上且> 丆丄下东三一丝丙三
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action 丆丆上不下三下丐丂
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丐上万世丆丕丌上且> 丈丙与丅丘丕世东丕
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action 丌丅业丄丌丈丘丆丒
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丑专专丆一丅万丂丗
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丐上万世丆丕丌上且> 专丄丌丗与与丞丕丄
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action 丕丂万丆丕丂专下下
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丐上万世丆丕丌上且> 世丕丝丒丝丕丂丙丐
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<丐上万世丆丕丌上且> 世世丟丟七丅丏下丙
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action 业丒东世丂丒丗与丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丟丁世与丌丟丝丙丐
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal bool 且丑七丘七与一丌三
	{
		internal get { } //Length: 8
	}

	internal 丆丝丅丕丕东丁专丘 世丙丘且下丑丘丌世
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丐上万世丆丕丌上且 丙丒业一丅丄下丟丐
	{
		internal get { } //Length: 8
	}

	public LootBoxRewardsView() { }

	private void Update() { }

	protected override void 一七下丝丕一丂丐三() { }

	[CompilerGenerated]
	internal static void 丁丙与丐丑丞丑上丂(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丂丛丑丄丑与三丑世(Action 丞丟丟上七丗不下丐) { }

	private void 七丌丒三与丟丈丑上() { }

	[CompilerGenerated]
	internal void 七丏丙万丘丟丒专丛(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 七丑丝丘丏丈丌万不(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal 丆丝丅丕丕东丁专丘 丄丛丙丈丑七丂丝且() { }

	[IteratorStateMachine(typeof(丈世丙业丑一丟不丈))]
	protected override IEnumerator 丅丕万丂丅专丂丐丈() { }

	[CompilerGenerated]
	internal static void 丅东丟丏下七丗丌丐(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 万下三万丁东丘丞世(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丈下丆丘与下东丁丑(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三七丛丑上丟三万上(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三万丝东世丕一丁丛(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三与丏业丂丙三专下(Action 丞丟丟上七丗不下丐) { }

	internal override void 三专丝丗丄丘丑下业() { }

	[CompilerGenerated]
	internal static void 上业七七专丄万一丏(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丌丗丌丙丙丅丟丏丒(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丌丕专业丏丆三丈丗(Action 丞丟丟上七丗不下丐) { }

	protected override void 不丈万万不丄与不丄() { }

	[CompilerGenerated]
	internal static void 不丈不丗世丅丏丅丌(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 不与丅丐东丄丂丒丞(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 不东丙丁丆丆业业丞(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	protected override void 不丞丈与丙七丌上一() { }

	[CompilerGenerated]
	internal static void 丏丂世业丙丌丏上丝(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	internal override void 丏丝丗专丗与丕专专() { }

	protected override void 丐丆丄万丅一丒丄业() { }

	[CompilerGenerated]
	internal void 丑七丒与业丑丛丙丌(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丑丌丅业三丌一丆丌(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丟丘丂专上七世丁丙))]
	private IEnumerator 专七丈丙丌丌丙东丟(丐上万世丆丕丌上且 丝丈丝丝丄丐丛上丒) { }

	[CompilerGenerated]
	internal void 专三丏丒丙丌与不与(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 专下丗且七世东丕丘(丆丝丅丕丕东丁专丘 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 专丛丌丅丁丑丛上东(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	internal override void 专丛与丝七东丛不一() { }

	[CompilerGenerated]
	internal void 且一丗丕丆且不丄丝(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 且上丂丟丈一丈丞丂(Action<丐上万世丆丕丌上且> 丞丟丟上七丗不下丐) { }

	protected override void 且东丞丄丐丏丟与丁() { }

	[CompilerGenerated]
	internal void 丕丞丙专丂丅丄专丕(Action 丞丟丟上七丗不下丐) { }

	protected override void 世一丈丒丟丗丆丏一() { }

	protected override LootBoxRewardView 丘上丅丒丐且丝丗万(上万业丂丑丒下业丁 丐不丄业丛丆丂东世) { }

	internal override void 丙一丈丞上万丑业丝(丐上万世丆丕丌上且 上专丘丙丐一丂丒丗) { }

	internal override void 业丛丞与丛丝与丙丟() { }

	internal override void 东下丘业丅丞丌丈且() { }

	internal bool 丝一丛万丄丂丁丁丆() { }

	protected override void 丝丁丈丕万东丑丅丙(AudioClip 丛丝专丘且丞丒丝丅) { }

	[CompilerGenerated]
	internal void 丝丙东下且万世业万(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丝丟丈一丝一且丒世(Action 丞丟丟上七丗不下丐) { }

	internal 丐上万世丆丕丌上且 丞丆丂丏丞一丈专专() { }

}
