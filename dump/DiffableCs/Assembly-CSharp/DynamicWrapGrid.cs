//Type is in global namespace

[RequireComponent(typeof(UIWrapContent))]
public class DynamicWrapGrid : MonoBehaviour, 不丕与且丙上且丞丟
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynamicWrapGridItem, Object> <>9__55_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object 丂下不与丙丟不上丒(DynamicWrapGridItem x) { }

	}

	[CompilerGenerated]
	private sealed class 丕下丘丗业丛丂万丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float value; //Field offset: 0x20
		public DynamicWrapGrid <>4__this; //Field offset: 0x28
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
		public 丕下丘丗业丛丂万丅(int <>1__state) { }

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
	private List<Object> 丟七丅丞丈丘丂丟丙; //Field offset: 0x30
	private float 万三丞丆丌丝丘丈丏; //Field offset: 0x38
	private bool 丛三不专丈丌不丐下; //Field offset: 0x3C
	[Header("Scroll Debug")]
	public int itemIndexToCenterFromContextMenu; //Field offset: 0x40
	public float scrollByValueFromTop; //Field offset: 0x44
	[SerializeField]
	[Space(10)]
	private int itemsCount; //Field offset: 0x48
	private bool 下东丝丈丗丁丕与丝; //Field offset: 0x4C
	[HideInInspector]
	public bool allowNegativeIndices; //Field offset: 0x4D
	private float 下业世丂丏丁七丛丗; //Field offset: 0x50
	private int 一丒七丝丗三丅丙丂; //Field offset: 0x54
	[Header("Scaling")]
	[SerializeField]
	internal bool scaleWidth; //Field offset: 0x58
	[SerializeField]
	private float scalingWidthValue; //Field offset: 0x5C
	[Space(10)]
	public bool disableDragIfFits; //Field offset: 0x60
	public bool unlimitedContent; //Field offset: 0x61
	[Space(10)]
	private float 丁七且七丅丅丄一万; //Field offset: 0x64
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x68
	[CompilerGenerated]
	private List<DynamicWrapGridItem> <三下丙丟丐丟丗丑东>k__BackingField; //Field offset: 0x70
	private Coroutine 一丄丝丟且丕丒一丏; //Field offset: 0x78
	public float smoothScrollSpeed; //Field offset: 0x80
	private bool 丙丙东丞上丟业且不; //Field offset: 0x84
	[CompilerGenerated]
	private UIWrapContent <丛丝上丞丄丕丟丝万>k__BackingField; //Field offset: 0x88
	private bool 不七丁丛丄丛丂三丄; //Field offset: 0x90

	public int 一丞丒世与专业丌丘
	{
		 get { } //Length: 61
	}

	public bool 丁下丛万一丞丌丘且
	{
		 get { } //Length: 9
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

	public private List<DynamicWrapGridItem> 丒丌东三东且丟丌丏
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<Object> 世丙丏丝丐丘不丞丛
	{
		 get { } //Length: 5
	}

	public DynamicWrapGrid() { }

	private void Awake() { }

	[ContextMenu("Center on item")]
	public void CenterOnItemContext() { }

	[ContextMenu("Center on item smooth relative")]
	public void CenterOnItemSmoothRelativeContext() { }

	public int get_ContentCount() { }

	public List<Object> get_ContentList() { }

	[CompilerGenerated]
	public List<DynamicWrapGridItem> get_GridItems() { }

	public bool get_isScrollingSmoothNow() { }

	public int get_ScaledItemWidth() { }

	public UIScrollView get_ScrollView() { }

	[CompilerGenerated]
	public UIWrapContent get_wrapContent() { }

	public override List<Object> GetContentsViews() { }

	public int GetItemContentIndex(object 丏丈且丗丛丒东业丈) { }

	private void LateUpdate() { }

	[ContextMenu("Scroll by value from top")]
	public void ScrollByValue() { }

	public void ScrollFromStart(float 丞丟丟上七丗不下丐, bool 下丈丘丂不丝丑丏丐) { }

	public void ScrollToCenterOnItem(object 世丑丆世丁丌七与专) { }

	public void ScrollToCenterOnItem(int 丛丕丌丟丕丙丅丂丟) { }

	public void ScrollToCenterOnItemSmoothBySpeed(int 丛丕丌丟丕丙丅丂丟, float 七丛世上世丄丘且丗) { }

	public void ScrollToCenterOnItemSmoothByTime(int 丛丕丌丟丕丙丅丂丟, float 丝七丈丕丙业一丑一) { }

	public void SetContent(List<Object> 且丒丒且丛丐丈丘不, bool 丁丙万丅业丄业不丛 = false) { }

	public override void UpdateContent(List<Object> 且丒丒且丛丐丈丘不) { }

	public void UpdateViewItem(DynamicWrapGridItem 丏丑丐丟丂世万丑三) { }

	[IteratorStateMachine(typeof(丕下丘丗业丛丂万丅))]
	private IEnumerator 不丑丅上上丒丝丈丛(float 丞丟丟上七丗不下丐, float 七丛世上世丄丘且丗) { }

	[CompilerGenerated]
	private void 不丟丞丒丙丁丆丆丝(UIWrapContent 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丐丌业丙丄丂丑丂丅(List<DynamicWrapGridItem> 丞丟丟上七丗不下丐) { }

	private void 且丄丈上丏丑世丆三(GameObject 上且不丌万丒丛一丆, int 丁三丗丆丄业丏丅丗, int 下丑丈丄丒丈丁丌三) { }

	private void 东不丞东丂不丄不丕() { }

	private float 丝丐世业丑丕丐丆丁(float 丛丂丑丈丁世丁万丒, int 丛丕丌丟丕丙丅丂丟) { }

}
