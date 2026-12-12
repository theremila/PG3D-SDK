namespace Rilisoft;

public abstract class FortItemSceneViewBase : MonoBehaviour, 丁东丄丁丛丆三与丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Boolean> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 万丁专丏丝东东丗东(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class 不丈丞丄且与且丈世 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 不丈丞丄且与且丈世(int <>1__state) { }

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
	protected FortCraftController 丏丈丆丘丁丒不丕万; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Объекты которые нужно скрывать при крафте")]
	private List<GameObject> _disableIfCrafting; //Field offset: 0x28
	private bool 一业专丅业丛丑丌丐; //Field offset: 0x30
	private 丐与丘世一一不丁丕 且专丆与丞丐业且丑; //Field offset: 0x38
	private 丏一七丁丞丈丈丞业 一世丗丑业丌丟丕丆; //Field offset: 0x40
	protected Dictionary<Renderer, Material[]> 丏丄丛且东丐丙丘丆; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<Boolean> <丄一东东丑一丐丕丙>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private List<Renderer> <专丅与丟上丗与丄世>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <丌丗丒丝专丗丟丂丄>k__BackingField; //Field offset: 0x60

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

	public 丏一七丁丞丈丈丞业 不丙丗丑丞丘丙丒丟
	{
		 get { } //Length: 4
	}

	public override 丐与丘世一一不丁丕 丐与丘世一一不丁丕
	{
		 get { } //Length: 5
	}

	protected FortItemSceneViewBase() { }

	public override 丐与丘世一一不丁丕 get_FortItem() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	public override bool get_IsSelected() { }

	public 丏一七丁丞丈丈丞业 get_Slot() { }

	public override void Hide() { }

	public override void Kill() { }

	public override void Kill(bool 丛且丁丆丟丞上与丟) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丞丟丙丅下万丒丙七) { }

	public override void set_IsSelected(bool 丞丟丙丅下万丒丙七) { }

	public override void Setup(Transform 下丑丆丘专丙丌与丆, FortCraftController 丘丘丂世丄万丛丏世, 丐与丘世一一不丁丕 万丙且丕丑丛丕下下, 丏一七丁丞丈丈丞业 丒丞三丘且丗丕丂七 = 0) { }

	public override void UpdateView() { }

	protected override void 丁丒上丙专丐丘七丌() { }

	[CompilerGenerated]
	private void 下三下丏丛上丗东上(Nullable<Boolean> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(不丈丞丄且与且丈世))]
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
