namespace PGCompany;

[RequireComponent(typeof(UIWrapContent))]
public class DynamicStringWrapGrid : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丏丗丑丐丄与三丁七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float value; //Field offset: 0x20
		public DynamicStringWrapGrid <>4__this; //Field offset: 0x28
		public float speedItemsPerSec; //Field offset: 0x30
		private float <remainedScrollValue>5__2; //Field offset: 0x34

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
		public 丏丗丑丐丄与三丁七(int <>1__state) { }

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

	[SerializeField]
	private GameObject baseViewItem; //Field offset: 0x20
	private bool 丙下丒丑业一下世七; //Field offset: 0x28
	private IList<String> 丟七丅丞丈丘丂丟丙; //Field offset: 0x30
	private float 万三丞丆丌丝丘丈丏; //Field offset: 0x38
	private bool 丛三不专丈丌不丐下; //Field offset: 0x3C
	[Header("Scroll Debug")]
	public int itemIndexToCenterFromContextMenu; //Field offset: 0x40
	[SerializeField]
	[Space(10)]
	private int itemsCount; //Field offset: 0x44
	[SerializeField]
	internal DynamicWrapScrollBar scrollBar; //Field offset: 0x48
	private bool 下东丝丈丗丁丕与丝; //Field offset: 0x50
	private float 下业世丂丏丁七丛丗; //Field offset: 0x54
	private int 一丒七丝丗三丅丙丂; //Field offset: 0x58
	[Header("Scaling")]
	[SerializeField]
	internal bool scaleWidth; //Field offset: 0x5C
	[SerializeField]
	private float scalingWidthValue; //Field offset: 0x60
	[Space(10)]
	public bool disableDragIfFits; //Field offset: 0x64
	public bool unlimitedContent; //Field offset: 0x65
	[Space(10)]
	private float 丁七且七丅丅丄一万; //Field offset: 0x68
	[SerializeField]
	internal UIScrollView scrollView; //Field offset: 0x70
	[CompilerGenerated]
	private List<DynamicStringWrapGridItem> <三下丙丟丐丟丗丑东>k__BackingField; //Field offset: 0x78
	private Coroutine 一丄丝丟且丕丒一丏; //Field offset: 0x80
	public float smoothScrollSpeed; //Field offset: 0x88
	private bool 丙丙东丞上丟业且不; //Field offset: 0x8C
	[CompilerGenerated]
	private UIWrapContent <丛丝上丞丄丕丟丝万>k__BackingField; //Field offset: 0x90
	private bool 不七丁丛丄丛丂三丄; //Field offset: 0x98
	internal bool 一丈丛丞丙东丂丒业; //Field offset: 0x99

	internal int 一丞丒世与专业丌丘
	{
		internal get { } //Length: 75
	}

	public bool 丁下丛万一丞丌丘且
	{
		 get { } //Length: 12
	}

	public UIScrollView 丅三上丏丛丛万不丁
	{
		 get { } //Length: 5
	}

	public private UIWrapContent 丏丘专三丘上丆丄上
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public int 丒一丗丐丗丟丝且丆
	{
		 get { } //Length: 4
	}

	public private List<DynamicStringWrapGridItem> 丒丌东三东且丟丌丏
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DynamicStringWrapGrid() { }

	public void AddContentInner(string 世丅丐丆丘业丂丒丂) { }

	public void AddContentItem(string 世丅丐丆丘业丂丒丂) { }

	private void Awake() { }

	[ContextMenu("Center on item")]
	public void CenterOnItemContext() { }

	[ContextMenu("Center on item smooth relative")]
	public void CenterOnItemSmoothRelativeContext() { }

	[CompilerGenerated]
	public List<DynamicStringWrapGridItem> get_GridItems() { }

	public bool get_isScrollingSmoothNow() { }

	public int get_ScaledItemWidth() { }

	public UIScrollView get_ScrollView() { }

	[CompilerGenerated]
	public UIWrapContent get_wrapContent() { }

	public int GetItemContentIndex(string 丏丈且丗丛丒东业丈) { }

	private void LateUpdate() { }

	public void ScrollFromStart(float 丞丟丟上七丗不下丐, bool 下丈丘丂不丝丑丏丐) { }

	public void ScrollToCenterOnItem(string 世丑丆世丁丌七与专) { }

	public void ScrollToCenterOnItem(int 丛丕丌丟丕丙丅丂丟) { }

	public void ScrollToCenterOnItemSmoothBySpeed(int 丛丕丌丟丕丙丅丂丟, float 七丛世上世丄丘且丗) { }

	public void ScrollToCenterOnItemSmoothByTime(int 丛丕丌丟丕丙丅丂丟, float 丝七丈丕丙业一丑一) { }

	public void ScrollToEndOnItem(int 丛丕丌丟丕丙丅丂丟) { }

	public void SetContent(IList<String> 且丒丒且丛丐丈丘不, bool 丁丙万丅业丄业不丛 = false) { }

	public void UpdateContent(IList<String> 且丒丒且丛丐丈丘不) { }

	public void UpdateViewItem(DynamicStringWrapGridItem 丏丑丐丟丂世万丑三) { }

	private bool 万丄下丙万与三丁丘() { }

	private float 丈与丈丅丈业丞东世(float 丛丂丑丈丁世丁万丒, int 丛丕丌丟丕丙丅丂丟) { }

	internal int 丈丘丅丟丕丈丛丕七() { }

	[IteratorStateMachine(typeof(丏丗丑丐丄与三丁七))]
	private IEnumerator 不丑丅上上丒丝丈丛(float 丞丟丟上七丗不下丐, float 七丛世上世丄丘且丗) { }

	[CompilerGenerated]
	private void 不丟丞丒丙丁丆丆丝(UIWrapContent 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丐丌业丙丄丂丑丂丅(List<DynamicStringWrapGridItem> 丞丟丟上七丗不下丐) { }

	private int 专丛丗专丒丟世丏三() { }

	private void 且丄丈上丏丑世丆三(GameObject 上且不丌万丒丛一丆, int 丁三丗丆丄业丏丅丗, int 下丑丈丄丒丈丁丌三) { }

	[CompilerGenerated]
	private bool 丛上且丁丘不丅丛东() { }

	private void 东不丞东丂不丄不丕() { }

	private float 丝丐世业丑丕丐丆丁(float 丛丂丑丈丁世丁万丒, int 丛丕丌丟丕丙丅丂丟) { }

}
