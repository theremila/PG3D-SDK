//Type is in global namespace

public class ScrollViewHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 业丁万一丏下丐丛丈
	{
		public Transform child; //Field offset: 0x10

		public 业丁万一丏下丐丛丈() { }

		internal bool 丈专专上丕与三丂世(UIWidget x) { }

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
	private Action 专上丌丙丗丗上专丁; //Field offset: 0x48
	private UIPanel 世与三丛丅业丄丕下; //Field offset: 0x50
	private Vector3 丑丄丐业丘一丌不丑; //Field offset: 0x58
	private Vector3 丞丅丅丟且丗丏丒丂; //Field offset: 0x64
	private Vector2 三东丝丐丟七丁丅丆; //Field offset: 0x70
	private Vector2 上上丄且丂三下丕丛; //Field offset: 0x78
	private bool 丐丗丞丒万专丙丏丏; //Field offset: 0x80
	public float smoothScrollParam; //Field offset: 0x84
	public float smoothScrollEpsilon; //Field offset: 0x88
	public bool useNewScrolling; //Field offset: 0x8C
	public bool useMoveTowards; //Field offset: 0x8D
	private float 丁一万丑丗丗丙与丘; //Field offset: 0x90
	[SerializeField]
	private int devIndex; //Field offset: 0x94

	internal event Action 专上丌丙丗丗上专丁
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public UIPanel 丞丑丏丒专丄丞且丕
	{
		 get { } //Length: 321
	}

	public ScrollViewHelper() { }

	public UIPanel get_Panel() { }

	private void OnDisable() { }

	public void ScrollTo(Transform 业下专丅丟丌丝七丛, bool 万丑丘丂与丄丝丐丛 = false) { }

	public void ScrollTo(Vector3 丝不丗丙丏丌万丌丂, float 七丅丁丌丁专丅丅且 = 0, bool 万丑丘丂与丄丝丐丛 = false) { }

	[ContextMenu("Scroll To DevIndex")]
	public void ScrollTo4DEV() { }

	public void ScrollToEnd(bool 万丑丘丂与丄丝丐丛 = false) { }

	[ContextMenu("Scroll To End")]
	public void ScrollToEndDEV() { }

	public void ScrollToEndSmooth() { }

	public void ScrollToStart(bool 万丑丘丂与丄丝丐丛 = false) { }

	[ContextMenu("Scroll To Start")]
	public void ScrollToStartDEV() { }

	public void ScrollToStartSmooth() { }

	public void StopScroll() { }

	public void StopSmoothScroll() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 丆丗丙丗专丝丙丄业(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三万丕丑丈丗丄丞丛(Action 丞丟丟上七丗不下丐) { }

	private float 下业丐专三不丘与丒(float 丑世万丝与上七丗丗) { }

	private float 丟丂下丙丘世丈丗丌(float 丑世万丝与上七丗丗) { }

	private int 丟丏丟丈丌下丛丗丛() { }

}
