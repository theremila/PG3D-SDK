namespace Rilisoft;

public abstract class LobbyItemSceneViewBase : MonoBehaviour, 丄七丟且丕与丅专世
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Boolean> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丛丗丌业丄丒丈丌七(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class 丅丄丐丁东业丆丑丙 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丅丄丐丁东业丆丑丙(int <>1__state) { }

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

	private static Material 三七三丆丑丒不丁不; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Объекты которые нужно скрывать при крафте")]
	private List<GameObject> _disableIfCrafting; //Field offset: 0x20
	private bool 丝丝丗丁丂丞丕一专; //Field offset: 0x28
	private 上丝与丘丅丕丄丝一 丈万丞丑万七专与下; //Field offset: 0x30
	protected Dictionary<Renderer, Material[]> 三一丏丗丘丞世丝丘; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Boolean> <一与与丘丟万专丄丗>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private List<Renderer> <丄丂万丝丕且丙丏与>k__BackingField; //Field offset: 0x48
	public bool notUnload; //Field offset: 0x50
	[CompilerGenerated]
	private bool <丒丁丈丁丈丁丒下丒>k__BackingField; //Field offset: 0x51

	public override bool 一与丏丄丕丆丂丛且
	{
		 get { } //Length: 5
		 set { } //Length: 23
	}

	protected private List<Renderer> 丄丌七丘丟丄丅三万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override 上丝与丘丅丕丄丝一 上丝与丘丅丕丄丝一
	{
		 get { } //Length: 5
	}

	protected private Nullable<Boolean> 丏丆丁不丒七丄丗丁
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	private static Material 丐不且丈丅丒丂世丁
	{
		private get { } //Length: 239
	}

	public override bool 丒专专业世业丅与丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected abstract GameObject 专不东丆丏丘不与丙
	{
		 get { } //Length: 0
	}

	protected LobbyItemSceneViewBase() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	public override bool get_IsSelected() { }

	public override 上丝与丘丅丕丄丝一 get_LobbyItem() { }

	public override void Hide() { }

	public override void Kill() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丞丟丟上七丗不下丐) { }

	public override void set_IsSelected(bool 丞丟丟上七丗不下丐) { }

	public override void Setup(Transform 世丆七丆丐丝丗七丁, 上丝与丘丅丕丄丝一 世丅丐丆丘业丂丒丂) { }

	public override void UpdateView() { }

	[CompilerGenerated]
	private void 丁下万丆丛丕丄丁与(Nullable<Boolean> 丞丟丟上七丗不下丐) { }

	protected override void 丁业专丗丐且丌丆丙() { }

	protected void 丂丏丙丞业丄东丕丄() { }

	[IteratorStateMachine(typeof(丅丄丐丁东业丆丑丙))]
	private IEnumerator 丂丝下丐丕丆丌不业() { }

	protected override void 丄一一东丐丑世丕丗() { }

	[CompilerGenerated]
	private void 丅丁丘丄专三丙下世(List<Renderer> 丞丟丟上七丗不下丐) { }

	protected abstract GameObject 丈下丂丞丞丙丗丝东() { }

	[CompilerGenerated]
	protected List<Renderer> 丈丌与丞且业一丑丝() { }

	protected override void 三丘且丘与丅丛不不() { }

	[CompilerGenerated]
	protected Nullable<Boolean> 丙世七丈丘与一一丈() { }

	private static Material 东丒丂丒丙且丈丑丕() { }

}
