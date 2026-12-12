namespace Rilisoft;

internal abstract class GameEventSetsViewBase : MonoBehaviour, 丝丆专丄丂七一丆丟, 丛丘不丐丑丆丒专下, 丅上丗丝且丄万丑丘, 且丂世万丕业世丒丏<丝丒七不丟丄丕下丄, 业东业且丅丆三世丛>
{
	[CompilerGenerated]
	private sealed class 业下丗丒丏丗下东下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业下丗丒丏丗下东下(int <>1__state) { }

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
	private static Action 上下丄丄与丈丅丗丞; //Field offset: 0x0
	protected static readonly Dictionary<String, String> 三丏丛丏世丞丅七不; //Field offset: 0x8
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x20
	[CompilerGenerated]
	private 丝丒七不丟丄丕下丄 <三丛上万丗丆专与七>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private 业东业且丅丆三世丛 <东下丞丝丘丒丐上上>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Action<丈世丌丄专丐万丌丏> 丅三七丏上丂不与丙; //Field offset: 0x38
	private BankShopViewGuiElement 下丈七业世丘与上丐; //Field offset: 0x40
	[SerializeField]
	private UILabel _timeLeftLabel; //Field offset: 0x48
	[SerializeField]
	private GameObject _bankHolder; //Field offset: 0x50
	[SerializeField]
	protected GameEventRewardView _rewardView; //Field offset: 0x58
	[SerializeField]
	protected Transform _subWindowsPlaceHolder; //Field offset: 0x60

	public override event Action<丈世丌丄专丐万丌丏> 丅三七丏上丂不与丙
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal static event Action 上下丄丄与丈丅丗丞
	{
		[CompilerGenerated]
		internal add { } //Length: 238
		[CompilerGenerated]
		internal remove { } //Length: 238
	}

	public GameEventRewardView 丒丂与丄七万丐上丑
	{
		 get { } //Length: 5
	}

	internal abstract string 丒丆丟下丆丟丅丏不
	{
		internal get { } //Length: 0
	}

	public override 业东业且丅丆三世丛 丗丁丞丛丑丗丛丙丂
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private override 丝丒七不丟丄丕下丄 东三丕东丟万世专丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool 丝丈丌丞一丆下丄丑
	{
		 get { } //Length: 35
	}

	private static GameEventSetsViewBase() { }

	protected GameEventSetsViewBase() { }

	[CompilerGenerated]
	public override void add_OnVisibilityChanged(Action<丈世丌丄专丐万丌丏> 丞丟丙丅下万丒丙七) { }

	public override bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public override 丝丒七不丟丄丕下丄 get_Context() { }

	[CompilerGenerated]
	public override 业东业且丅丆三世丛 get_Parameter() { }

	public GameEventRewardView get_RewardView() { }

	public override void HideWindow() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	public override void remove_OnVisibilityChanged(Action<丈世丌丄专丐万丌丏> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void set_Parameter(业东业且丅丆三世丛 丞丟丙丅下万丒丙七) { }

	public override void Setup(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 业东业且丅丆三世丛 丁丘丙丏丙丏万丝世) { }

	public override void ShowWindow() { }

	protected override void Start() { }

	public void U_BackRequest() { }

	public void U_SpinManyRequest(int 一丐丘丅丛丑丆丈丞) { }

	public void U_SpinRequest() { }

	protected override void Update() { }

	internal override void 一丐上东丘上不不丂(GameEventItem 三与丟丌丄丝丝丘丙) { }

	[CompilerGenerated]
	private void 丁丘丈丝丐丗下七丕(丝丒七不丟丄丕下丄 丞丟丙丅下万丒丙七) { }

	protected override void 丅不丑丁不丈丗丏东() { }

	protected void 万丝丒丏世丞丏世丂() { }

	[IteratorStateMachine(typeof(业下丗丒丏丗下东下))]
	private IEnumerator 下丐东下不丅丛丁世() { }

	protected override string 丏七丙专丕与丆世东() { }

	[CompilerGenerated]
	internal static void 丑丌丏万丝丘丞世丏(Action 丞丟丙丅下万丒丙七) { }

	protected override void 丒万下上丕丒三丙专() { }

	internal abstract string 专丌七丌丈丈万丝丐() { }

	private void 且丑且丌不万丄世不() { }

	protected override void 世业丗丅丙丒与专丕() { }

	[CompilerGenerated]
	internal static void 东且世丟丕上丅丞万(Action 丞丟丙丅下万丒丙七) { }

}
