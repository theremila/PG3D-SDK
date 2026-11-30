namespace Rilisoft;

internal abstract class GameEventSetsViewBase : MonoBehaviour, 丂下丌万丆下七下且, 丙且丐不丙丐专世丐, 东且丐万丒不丛丘丅, 且丈丘丝丗丆业与丌<丘丌丑专七专七世丈, 丕丗东丑丒专丒丆丛>
{
	[CompilerGenerated]
	private sealed class 不丝三丟一且丐丅与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewBase <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 不丝三丟一且丐丅与(int <>1__state) { }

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
	private static Action 丌丘七丑丏世下丗东; //Field offset: 0x0
	protected static readonly Dictionary<String, String> 丘丄丘且万丞丆三东; //Field offset: 0x8
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x20
	[CompilerGenerated]
	private 丘丌丑专七专七世丈 <与丌丄专东业上丐丑>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private 丕丗东丑丒专丒丆丛 <丐三丏专业丒丞且丄>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Action<丕业丅丛丒丙不丕世> 万丝一丘三下万丐丟; //Field offset: 0x38
	private BankShopViewGuiElement 且不不专丏丅丘丛丛; //Field offset: 0x40
	[SerializeField]
	private UILabel _timeLeftLabel; //Field offset: 0x48
	[SerializeField]
	private GameObject _bankHolder; //Field offset: 0x50
	[SerializeField]
	protected GameEventRewardView _rewardView; //Field offset: 0x58
	[SerializeField]
	protected Transform _subWindowsPlaceHolder; //Field offset: 0x60

	public override event Action<丕业丅丛丒丙不丕世> 万丝一丘三下万丐丟
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal static event Action 丌丘七丑丏世下丗东
	{
		[CompilerGenerated]
		internal add { } //Length: 238
		[CompilerGenerated]
		internal remove { } //Length: 238
	}

	internal abstract string 丁七丙丆丙三丟丘丞
	{
		internal get { } //Length: 0
	}

	public override 丕丗东丑丒专丒丆丛 丁业三丅丕丆丁丑世
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override bool 七丆丐丂一业丁与上
	{
		 get { } //Length: 35
	}

	public private override 丘丌丑专七专七世丈 与丐七与下丞丘丘丐
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventRewardView 丟七丗丆丝丂丙丟世
	{
		 get { } //Length: 5
	}

	private static GameEventSetsViewBase() { }

	protected GameEventSetsViewBase() { }

	[CompilerGenerated]
	public override void add_OnVisibilityChanged(Action<丕业丅丛丒丙不丕世> 丞丟丟上七丗不下丐) { }

	public override bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public override 丘丌丑专七专七世丈 get_Context() { }

	[CompilerGenerated]
	public override 丕丗东丑丒专丒丆丛 get_Parameter() { }

	public GameEventRewardView get_RewardView() { }

	public override void HideWindow() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	public override void remove_OnVisibilityChanged(Action<丕业丅丛丒丙不丕世> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void set_Parameter(丕丗东丑丒专丒丆丛 丞丟丟上七丗不下丐) { }

	public override void Setup(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 丕丗东丑丒专丒丆丛 业丕丆且丞与万上丈) { }

	public override void ShowWindow() { }

	protected override void Start() { }

	public void U_BackRequest() { }

	public void U_SpinManyRequest(int 东不丅丞丞一与丗一) { }

	public void U_SpinRequest() { }

	protected override void Update() { }

	[CompilerGenerated]
	private void 丁丐七丂丄丌与不丒(丘丌丑专七专七世丈 丞丟丟上七丗不下丐) { }

	private void 丁丗与丙丗丄一丄业() { }

	protected override void 丁业专丗丐且丌丆丙() { }

	internal abstract string 丂丒下丘丛丐丝丄丅() { }

	[CompilerGenerated]
	internal static void 丂丗丙丌专丕丂业且(Action 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(不丝三丟一且丐丅与))]
	private IEnumerator 丂丝下丐丕丆丌不业() { }

	protected override void 丌丈七丁七不丟上上() { }

	internal override void 丐丈三上丅丂丒丛业(GameEventItem 丟与七丛丐三丄专丗) { }

	[CompilerGenerated]
	internal static void 丗丏丝丁且丐东下不(Action 丞丟丟上七丗不下丐) { }

	protected void 丗丙丄一丈丒业且丞() { }

	protected override string 丛丕专丝丙且丑万不() { }

	protected override void 东丅丌东丕丄丁丝丄() { }

}
