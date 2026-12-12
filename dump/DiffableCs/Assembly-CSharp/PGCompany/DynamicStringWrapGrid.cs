namespace PGCompany;

[RequireComponent(typeof(UIWrapContent))]
public class DynamicStringWrapGrid : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁丕上丄丟丛一丌且 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁丕上丄丟丛一丌且(int <>1__state) { }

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
	private IList<String> 且专且丘丂丆专业丗; //Field offset: 0x30
	private float 丝七世丛七丌三丟丁; //Field offset: 0x38
	private bool 丂丁七专下丗丈不三; //Field offset: 0x3C
	[Header("Scroll Debug")]
	public int itemIndexToCenterFromContextMenu; //Field offset: 0x40
	[SerializeField]
	[Space(10)]
	private int itemsCount; //Field offset: 0x44
	[SerializeField]
	internal DynamicWrapScrollBar scrollBar; //Field offset: 0x48
	private bool 与丙万丒丕世下丞专; //Field offset: 0x50
	private float 丕丏丟上业上丈七万; //Field offset: 0x54
	private int 丘丅丆丂丌丘世且丑; //Field offset: 0x58
	[Header("Scaling")]
	[SerializeField]
	internal bool scaleWidth; //Field offset: 0x5C
	[SerializeField]
	private float scalingWidthValue; //Field offset: 0x60
	[Space(10)]
	public bool disableDragIfFits; //Field offset: 0x64
	public bool unlimitedContent; //Field offset: 0x65
	[Space(10)]
	private float 万东七丌三下丏一丘; //Field offset: 0x68
	[SerializeField]
	internal UIScrollView scrollView; //Field offset: 0x70
	[CompilerGenerated]
	private List<DynamicStringWrapGridItem> <丑丌丝世丏丐丁业丆>k__BackingField; //Field offset: 0x78
	private Coroutine 三丑且世世下丗丌丌; //Field offset: 0x80
	public float smoothScrollSpeed; //Field offset: 0x88
	private bool 丈世丘丟丁不丗丌丈; //Field offset: 0x8C
	[CompilerGenerated]
	private UIWrapContent <丙与东七万上丟丁丌>k__BackingField; //Field offset: 0x90
	private bool 丒下丒丂七一丅且丛; //Field offset: 0x98
	internal bool 丆丞丒丒丛丟丟丒丘; //Field offset: 0x99

	public bool 丄丙且上且丌丌丛丑
	{
		 get { } //Length: 12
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

	public private List<DynamicStringWrapGridItem> 丐不丕丝丌丗丏一不
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal int 丕丘丌丘丌上上丄专
	{
		internal get { } //Length: 75
	}

	public DynamicStringWrapGrid() { }

	public void AddContentInner(string 万丙且丕丑丛丕下下) { }

	public void AddContentItem(string 万丙且丕丑丛丕下下) { }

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

	public int GetItemContentIndex(string 丌下世丈丏且丘丕丕) { }

	private void LateUpdate() { }

	public void ScrollFromStart(float 丞丟丙丅下万丒丙七, bool 不丌丄丈丈丞且丕世) { }

	public void ScrollToCenterOnItem(string 丞一专下丝业丐下丒) { }

	public void ScrollToCenterOnItem(int 专上世丏丏丛丒专丌) { }

	public void ScrollToCenterOnItemSmoothBySpeed(int 专上世丏丏丛丒专丌, float 丟丛丕丟业丏七丒丆) { }

	public void ScrollToCenterOnItemSmoothByTime(int 专上世丏丏丛丒专丌, float 业丂丕一丛丏万丆丁) { }

	public void ScrollToEndOnItem(int 专上世丏丏丛丒专丌) { }

	public void SetContent(IList<String> 丙万七丅与丄一丝丞, bool 万一业且丁专丐丙丑 = false) { }

	public void UpdateContent(IList<String> 丙万七丅与丄一丝丞) { }

	public void UpdateViewItem(DynamicStringWrapGridItem 丒丕丆丑丘三上丐丘) { }

	private bool 丂丏丙七三一且丑丌() { }

	private int 七丒丙东丘丏丒世丘() { }

	[CompilerGenerated]
	private void 三丄丏丝丕与丈丄丛(UIWrapContent 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丁丕上丄丟丛一丌且))]
	private IEnumerator 丐丕七丟丝丈丈丈丈(float 丞丟丙丅下万丒丙七, float 丟丛丕丟业丏七丒丆) { }

	private float 丐业丈丘丐不业下丐(float 业七丝丌与丄丝专与, int 专上世丏丏丛丒专丌) { }

	private float 丐丟丒上丟且三丂丗(float 业七丝丌与丄丝专与, int 专上世丏丏丛丒专丌) { }

	[CompilerGenerated]
	private bool 世丂丌丄丛丕丁丅丙() { }

	private void 业丑丟业业万且七一(GameObject 丂丄丝丂业一丝丆丟, int 丗一一丙丁丏万不七, int 七丑丁不一丂丑丒东) { }

	[CompilerGenerated]
	private void 丝丑丄丏三丘丏万丈(List<DynamicStringWrapGridItem> 丞丟丙丅下万丒丙七) { }

	private void 丝丞丄下丝且丞丙丒() { }

	internal int 丞丑且丏不丞丗一丅() { }

}
