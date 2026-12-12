//Type is in global namespace

public class ScrollViewHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丕与东世丒丆丑一丄
	{
		public Transform child; //Field offset: 0x10

		public 丕与东世丒丆丑一丄() { }

		internal bool 一丟丆丑丑丕一七丞(UIWidget x) { }

	}

	public UIScrollView scrollView; //Field offset: 0x20
	public WidgetLayout widgetLayout; //Field offset: 0x28
	public bool stopScrollOnDisable; //Field offset: 0x30
	public float scrollDelta; //Field offset: 0x34
	public List<Int32> scrollToStartForIndexes; //Field offset: 0x38
	public bool canScrollOnLast; //Field offset: 0x40
	[SerializeField]
	private bool revertVerticalScrollDirection; //Field offset: 0x41
	[SerializeField]
	private int lastCellAdditionalOffset; //Field offset: 0x44
	[CompilerGenerated]
	private Action 丙东下丕且丌丒丆丙; //Field offset: 0x48
	private UIPanel 丂丈丛丌东东万丑丈; //Field offset: 0x50
	private Vector3 业不世三业丈且丙丝; //Field offset: 0x58
	private Vector3 丆丏丁丗下专丙丛下; //Field offset: 0x64
	private Vector2 三三丈一不丝丕丗丐; //Field offset: 0x70
	private Vector2 不与且丌下不不下丄; //Field offset: 0x78
	private bool 三丐七且丛丗丞世世; //Field offset: 0x80
	public float smoothScrollParam; //Field offset: 0x84
	public float smoothScrollEpsilon; //Field offset: 0x88
	public bool useNewScrolling; //Field offset: 0x8C
	public bool useMoveTowards; //Field offset: 0x8D
	private float 丕丝丟丕丑三业东丛; //Field offset: 0x90
	[SerializeField]
	private int devIndex; //Field offset: 0x94

	internal event Action 丙东下丕且丌丒丆丙
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public UIPanel 上丑东丏专丐七丄丗
	{
		 get { } //Length: 321
	}

	public ScrollViewHelper() { }

	public UIPanel get_Panel() { }

	private void OnDisable() { }

	public void ScrollTo(Transform 业万下与丐丂丏丂丟, bool 七且丞丂丁丑丙丝丘 = false) { }

	public void ScrollTo(Vector3 丌丅与丙丈三丟不三, float 万丄不且一一下三丑 = 0, bool 七且丞丂丁丑丙丝丘 = false) { }

	[ContextMenu("Scroll To DevIndex")]
	public void ScrollTo4DEV() { }

	public void ScrollToEnd(bool 七且丞丂丁丑丙丝丘 = false) { }

	[ContextMenu("Scroll To End")]
	public void ScrollToEndDEV() { }

	public void ScrollToEndSmooth() { }

	public void ScrollToStart(bool 七且丞丂丁丑丙丝丘 = false) { }

	[ContextMenu("Scroll To Start")]
	public void ScrollToStartDEV() { }

	public void ScrollToStartSmooth() { }

	public void StopScroll() { }

	public void StopSmoothScroll() { }

	private void Update() { }

	private float 丁丗丂三丈上下丕丗(float 丝丟丟下七丟三且丞) { }

	private float 上丟丞丛丆丗丙且丄(float 丝丟丟下七丟三且丞) { }

	[CompilerGenerated]
	internal void 世丝丟丐上下丒丑丞(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丝一丞丆丛丙丌丛丏(Action 丞丟丙丅下万丒丙七) { }

	private int 丞丟丞丒丐丁丝三且() { }

}
