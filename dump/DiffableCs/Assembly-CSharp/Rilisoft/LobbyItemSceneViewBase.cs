namespace Rilisoft;

public abstract class LobbyItemSceneViewBase : MonoBehaviour, 丄下下丒丗丄丝丗丘
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Boolean> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丑丕下丕丛业丄丕下(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class 万一业与丞下丈丙且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyItemSceneViewBase <>4__this; //Field offset: 0x20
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
		public 万一业与丞下丈丙且(int <>1__state) { }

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

	private static Material 丝丞三丗丆丅上丐丏; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Объекты которые нужно скрывать при крафте")]
	private List<GameObject> _disableIfCrafting; //Field offset: 0x20
	private bool 一业专丅业丛丑丌丐; //Field offset: 0x28
	private 丁下丝丕丞丈不丘与 且专丆与丞丐业且丑; //Field offset: 0x30
	protected Dictionary<Renderer, Material[]> 丏丄丛且东丐丙丘丆; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Boolean> <丄一东东丑一丐丕丙>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private List<Renderer> <专丅与丟上丗与丄世>k__BackingField; //Field offset: 0x48
	public bool notUnload; //Field offset: 0x50
	[CompilerGenerated]
	private bool <丌丗丒丝专丗丟丂丄>k__BackingField; //Field offset: 0x51

	public override 丁下丝丕丞丈不丘与 丁下丝丕丞丈不丘与
	{
		 get { } //Length: 5
	}

	protected private List<Renderer> 丂丄丘专丞丑丐业丕
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static Material 丅东丐业丄上上且丝
	{
		private get { } //Length: 239
	}

	public override bool 丆与且与丌丕专丐丆
	{
		 get { } //Length: 5
		 set { } //Length: 23
	}

	public override bool 丈丈上丟丁与一与丙
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected private Nullable<Boolean> 丈下丟业丑不丒丆丒
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	protected abstract GameObject 三东丄丛丝丕东丄与
	{
		 get { } //Length: 0
	}

	protected LobbyItemSceneViewBase() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	public override bool get_IsSelected() { }

	public override 丁下丝丕丞丈不丘与 get_LobbyItem() { }

	public override void Hide() { }

	public override void Kill() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丞丟丙丅下万丒丙七) { }

	public override void set_IsSelected(bool 丞丟丙丅下万丒丙七) { }

	public override void Setup(Transform 下丑丆丘专丙丌与丆, 丁下丝丕丞丈不丘与 万丙且丕丑丛丕下下) { }

	public override void UpdateView() { }

	protected override void 丁丒上丙专丐丘七丌() { }

	[CompilerGenerated]
	private void 下三下丏丛上丗东上(Nullable<Boolean> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(万一业与丞下丈丙且))]
	private IEnumerator 下丐东下不丅丛丁世() { }

	[CompilerGenerated]
	protected Nullable<Boolean> 不上丈上东丌丈一一() { }

	protected void 丑丆丏世丟丆丏丝丝() { }

	private static Material 且丘丁丘专丌且万丈() { }

	protected abstract GameObject 世丁丝丈七丟三丅丁() { }

	protected override void 世业丗丅丙丒与专丕() { }

	[CompilerGenerated]
	protected List<Renderer> 丙且专丐丌七丅丈丏() { }

	protected override void 丟不丙东下丟丏丒专() { }

	[CompilerGenerated]
	private void 丟东丒丏丞丞一丂丞(List<Renderer> 丞丟丙丅下万丒丙七) { }

}
