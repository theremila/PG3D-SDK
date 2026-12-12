//Type is in global namespace

[RequireComponent(typeof(UIWrapContent))]
public class DynamicWrapGrid : MonoBehaviour, 丕丈丕丘专七丌丒万
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynamicWrapGridItem, Object> <>9__55_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object 七不世且且万万丞丛(DynamicWrapGridItem x) { }

	}

	[CompilerGenerated]
	private sealed class 丏丁丞一与丙丛丏业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丁丞一与丙丛丏业(int <>1__state) { }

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
	private bool 一丆不丏丄世与且世; //Field offset: 0x28
	private List<Object> 且专且丘丂丆专业丗; //Field offset: 0x30
	private float 丝七世丛七丌三丟丁; //Field offset: 0x38
	private bool 丂丁七专下丗丈不三; //Field offset: 0x3C
	[Header("Scroll Debug")]
	public int itemIndexToCenterFromContextMenu; //Field offset: 0x40
	public float scrollByValueFromTop; //Field offset: 0x44
	[SerializeField]
	[Space(10)]
	private int itemsCount; //Field offset: 0x48
	private bool 与丙万丒丕世下丞专; //Field offset: 0x4C
	[HideInInspector]
	public bool allowNegativeIndices; //Field offset: 0x4D
	private float 丕丏丟上业上丈七万; //Field offset: 0x50
	private int 丘丅丆丂丌丘世且丑; //Field offset: 0x54
	[Header("Scaling")]
	[SerializeField]
	internal bool scaleWidth; //Field offset: 0x58
	[SerializeField]
	private float scalingWidthValue; //Field offset: 0x5C
	[Space(10)]
	public bool disableDragIfFits; //Field offset: 0x60
	public bool unlimitedContent; //Field offset: 0x61
	[Space(10)]
	private float 万东七丌三下丏一丘; //Field offset: 0x64
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x68
	[CompilerGenerated]
	private List<DynamicWrapGridItem> <丑丌丝世丏丐丁业丆>k__BackingField; //Field offset: 0x70
	private Coroutine 三丑且世世下丗丌丌; //Field offset: 0x78
	public float smoothScrollSpeed; //Field offset: 0x80
	private bool 丈世丘丟丁不丗丌丈; //Field offset: 0x84
	[CompilerGenerated]
	private UIWrapContent <丙与东七万上丟丁丌>k__BackingField; //Field offset: 0x88
	private bool 丒下丒丂七一丅且丛; //Field offset: 0x90

	public bool 丄丙且上且丌丌丛丑
	{
		 get { } //Length: 9
	}

	public int 丆丛丌丘丕一丘丄七
	{
		 get { } //Length: 4
	}

	public private UIWrapContent 下七丆丘且丑业丝丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public UIScrollView 与丈丛丌丒世丒丏不
	{
		 get { } //Length: 5
	}

	public List<Object> 丏丛丞业丙丆丕丝丑
	{
		 get { } //Length: 5
	}

	public private List<DynamicWrapGridItem> 丐不丕丝丌丗丏一不
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int 丕丘丌丘丌上上丄专
	{
		 get { } //Length: 61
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

	public int GetItemContentIndex(object 丌下世丈丏且丘丕丕) { }

	private void LateUpdate() { }

	[ContextMenu("Scroll by value from top")]
	public void ScrollByValue() { }

	public void ScrollFromStart(float 丞丟丙丅下万丒丙七, bool 不丌丄丈丈丞且丕世) { }

	public void ScrollToCenterOnItem(object 丞一专下丝业丐下丒) { }

	public void ScrollToCenterOnItem(int 专上世丏丏丛丒专丌) { }

	public void ScrollToCenterOnItemSmoothBySpeed(int 专上世丏丏丛丒专丌, float 丟丛丕丟业丏七丒丆) { }

	public void ScrollToCenterOnItemSmoothByTime(int 专上世丏丏丛丒专丌, float 业丂丕一丛丏万丆丁) { }

	public void SetContent(List<Object> 丙万七丅与丄一丝丞, bool 万一业且丁专丐丙丑 = false) { }

	public override void UpdateContent(List<Object> 丙万七丅与丄一丝丞) { }

	public void UpdateViewItem(DynamicWrapGridItem 丒丕丆丑丘三上丐丘) { }

	[CompilerGenerated]
	private void 三丄丏丝丕与丈丄丛(UIWrapContent 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丏丁丞一与丙丛丏业))]
	private IEnumerator 丐丕七丟丝丈丈丈丈(float 丞丟丙丅下万丒丙七, float 丟丛丕丟业丏七丒丆) { }

	private float 丐丟丒上丟且三丂丗(float 业七丝丌与丄丝专与, int 专上世丏丏丛丒专丌) { }

	private void 业丑丟业业万且七一(GameObject 丂丄丝丂业一丝丆丟, int 丗一一丙丁丏万不七, int 七丑丁不一丂丑丒东) { }

	[CompilerGenerated]
	private void 丝丑丄丏三丘丏万丈(List<DynamicWrapGridItem> 丞丟丙丅下万丒丙七) { }

	private void 丝丞丄下丝且丞丙丒() { }

}
