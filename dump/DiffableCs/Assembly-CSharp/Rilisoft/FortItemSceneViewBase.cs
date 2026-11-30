namespace Rilisoft;

public abstract class FortItemSceneViewBase : MonoBehaviour, 丁丞七丌丟丒业七丑
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Boolean> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 七世丏与丝丘丐万与(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class 丞丝丅丂丟丁东丏丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortItemSceneViewBase <>4__this; //Field offset: 0x20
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
		public 丞丝丅丂丟丁东丏丏(int <>1__state) { }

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
	protected FortCraftController 丕业业丝丝丏丆东丄; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Объекты которые нужно скрывать при крафте")]
	private List<GameObject> _disableIfCrafting; //Field offset: 0x28
	private bool 丝丝丗丁丂丞丕一专; //Field offset: 0x30
	private 丐丏丕丕业丁专丙丞 丈万丞丑万七专与下; //Field offset: 0x38
	private 三丆丑与世丐丞丏丆 丛专与东丂一丙丁丘; //Field offset: 0x40
	protected Dictionary<Renderer, Material[]> 三一丏丗丘丞世丝丘; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<Boolean> <一与与丘丟万专丄丗>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private List<Renderer> <丄丂万丝丕且丙丏与>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <丒丁丈丁丈丁丒下丒>k__BackingField; //Field offset: 0x60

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

	public override 丐丏丕丕业丁专丙丞 丐丏丕丕业丁专丙丞
	{
		 get { } //Length: 5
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

	public 三丆丑与世丐丞丏丆 且世丌上丑万世万不
	{
		 get { } //Length: 4
	}

	protected FortItemSceneViewBase() { }

	public override 丐丏丕丕业丁专丙丞 get_FortItem() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	public override bool get_IsSelected() { }

	public 三丆丑与世丐丞丏丆 get_Slot() { }

	public override void Hide() { }

	public override void Kill() { }

	public override void Kill(bool 专丐丝丟万下一且丞) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丞丟丟上七丗不下丐) { }

	public override void set_IsSelected(bool 丞丟丟上七丗不下丐) { }

	public override void Setup(Transform 世丆七丆丐丝丗七丁, FortCraftController 丌丏与丂不丘专不丛, 丐丏丕丕业丁专丙丞 世丅丐丆丘业丂丒丂, 三丆丑与世丐丞丏丆 东上业丞丂丕一丕丌 = 0) { }

	public override void UpdateView() { }

	[CompilerGenerated]
	private void 丁下万丆丛丕丄丁与(Nullable<Boolean> 丞丟丟上七丗不下丐) { }

	protected override void 丁业专丗丐且丌丆丙() { }

	protected void 丂丏丙丞业丄东丕丄() { }

	[IteratorStateMachine(typeof(丞丝丅丂丟丁东丏丏))]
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
