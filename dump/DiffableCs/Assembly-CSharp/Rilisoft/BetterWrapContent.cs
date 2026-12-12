namespace Rilisoft;

[ExecuteInEditMode]
public class BetterWrapContent : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁丞业丅丘丕与丘丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BetterWrapContent <>4__this; //Field offset: 0x20
		public float to; //Field offset: 0x28
		public float scrollTime; //Field offset: 0x2C
		private UIPanel <scrollPanel>5__2; //Field offset: 0x30
		private bool <scrolling>5__3; //Field offset: 0x38
		private float <scrollFrom>5__4; //Field offset: 0x3C
		private float <scrollElapsedPercent>5__5; //Field offset: 0x40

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
		public 丁丞业丅丘丕与丘丙(int <>1__state) { }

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

	private GameObject 一丁丆丁丄七且丝丟; //Field offset: 0x20
	private int 专三丒上丕丅专丐丆; //Field offset: 0x28
	[SerializeField]
	private int _index; //Field offset: 0x2C
	[SerializeField]
	private int _itemSize; //Field offset: 0x30
	private Func<Int32> 丌不丄丝东万三丞东; //Field offset: 0x38
	private UIPanel 丂丈丛丌东东万丑丈; //Field offset: 0x40
	private UIScrollView 丑丗三业丄丄丂丑上; //Field offset: 0x48
	private Coroutine 丞一专丄丑丄丏业丄; //Field offset: 0x50
	[SerializeField]
	private bool _setCellsOnAwake; //Field offset: 0x58
	[SerializeField]
	public int ExtendCellsCount; //Field offset: 0x5C
	[SerializeField]
	public float ScrollTime; //Field offset: 0x60
	[SerializeField]
	public bool ToCenterIfPossible; //Field offset: 0x64
	[CompilerGenerated]
	private Action<GameObject, Int32> 丗丛丁与丙丁不上且; //Field offset: 0x68
	[CompilerGenerated]
	private bool <丁一万丗万丅丗上不>k__BackingField; //Field offset: 0x70

	public event Action<GameObject, Int32> 丗丛丁与丙丁不上且
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private bool 丁丘且丟不七丝丐丑
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal UIPanel 上丑东丏专丐七丄丗
	{
		internal get { } //Length: 5
	}

	internal int 丌丂上业万丂不七一
	{
		internal get { } //Length: 4
	}

	internal UIScrollView 与丈丛丌丒世丒丏不
	{
		internal get { } //Length: 5
	}

	public int 丏丂丑丟丟丞丂丐业
	{
		 get { } //Length: 74
	}

	private int 世丟与丞一与东且丏
	{
		private get { } //Length: 111
	}

	private int 丛丈且丑丅丆万丏丘
	{
		private get { } //Length: 79
	}

	private int 丟丟丏七丒丌丒丗七
	{
		private get { } //Length: 29
	}

	public BetterWrapContent() { }

	[CompilerGenerated]
	public void add_OnUpdateCell(Action<GameObject, Int32> 丞丟丙丅下万丒丙七) { }

	[ContextMenu("AligmentToCenterIfPossible")]
	public void AligmentToCenterIfPossible() { }

	private void Awake() { }

	[CompilerGenerated]
	public bool get_IsInitialized() { }

	public int get_VisibleCellsCount() { }

	public List<GameObject> GetAllCellsObjects() { }

	public void Initialize(Func<Int32> 丂专丒丅丈丄丌丒丈, Action<GameObject, Int32> 丞一丏丒世一七丕丑) { }

	[ContextMenu("Initialize")]
	public void Initialize() { }

	[CompilerGenerated]
	public void remove_OnUpdateCell(Action<GameObject, Int32> 丞丟丙丅下万丒丙七) { }

	[ContextMenu("ResetCells")]
	public void ResetCells() { }

	public void ScrollTo(int 丏下与丆七丄丛丂丏, bool 与丗三丘丏且丈且七 = false) { }

	public void UpdateVisibleCells() { }

	[IteratorStateMachine(typeof(丁丞业丅丘丕与丘丙))]
	private IEnumerator 丂东专丌上专丛且专(float 丌丆丆丘丞丁一丘且, float 业丂丕一丛丏万丆丁) { }

	internal UIPanel 万三丌丙丟丄丅世丑() { }

	[CompilerGenerated]
	private void 万丏万丂且下万丁丑(bool 丞丟丙丅下万丒丙七) { }

	private int 三不丗丝下东丁丂丏() { }

	private void 下下业丒丙不丂世七() { }

	private int 下丝丝丆且丂丗不丂() { }

	internal UIScrollView 与丟丏丙一东三丕世() { }

	private void 丏丘丞丗与七七下丟(UIPanel 与丛丆丌与丞丂丗丐) { }

	internal int 丐丗丙丌东丞一丄丘() { }

	private int 丗世丆下不丗丌丝东() { }

	private void 世丆丗丈丌丂丗丑丞() { }

	private Vector3 丘丝丌丙丟三专丈丁(int 东丕且万丗丌丒且丑) { }

	private void 丝丂丘专丆一丘不丗() { }

}
