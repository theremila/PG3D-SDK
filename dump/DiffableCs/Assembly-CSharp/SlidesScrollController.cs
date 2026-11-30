//Type is in global namespace

internal class SlidesScrollController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Transform, Int32, <>f__AnonymousType8`2<Int32, Boolean>> <>9__37_1; //Field offset: 0x8
		public static Func<<>f__AnonymousType8`2<Int32, Boolean>, Boolean> <>9__37_2; //Field offset: 0x10
		public static Action<SlideDot> <>9__37_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void 丄丗丗丄丕丝丂丐丑(SlideDot x) { }

		internal <>f__AnonymousType8<Int32, Boolean> 三丗丈丆世且丝七业(Transform x, int index) { }

		internal bool 下东丈丌三丌丟丟与(<>f__AnonymousType8<Int32, Boolean> x) { }

	}

	public class ActivateSlideParams
	{
		[SerializeField]
		internal int IndexSlide; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> Objects; //Field offset: 0x18

		public ActivateSlideParams() { }

	}

	[CompilerGenerated]
	private sealed class 丑世业且世丘东万三
	{
		public SlidesScrollController <>4__this; //Field offset: 0x10
		public int currentSlideIndex; //Field offset: 0x18

		public 丑世业且世丘东万三() { }

		internal void 丌丄一万七丛丟与业() { }

		internal void 丑丅丏东东丄一业丒() { }

		internal void 丘丐上不丕丂与上上() { }

		internal void 丟丅丗与且丁丟与丛() { }

	}

	[SerializeField]
	private UIPanel _scrollViewPanel; //Field offset: 0x20
	[SerializeField]
	private UIScrollView _scrollView; //Field offset: 0x28
	[SerializeField]
	private UICenterOnChild _centerOnChild; //Field offset: 0x30
	[SerializeField]
	private SlideDot _slideDotExample; //Field offset: 0x38
	[SerializeField]
	private WidgetLayout _slideLayout; //Field offset: 0x40
	[SerializeField]
	private bool _needReturnFirstSlide; //Field offset: 0x48
	[SerializeField]
	private bool _blockSlideDots; //Field offset: 0x49
	[SerializeField]
	private GameObject _nextButtonGo; //Field offset: 0x50
	[SerializeField]
	private UIButton _nextButton; //Field offset: 0x58
	[SerializeField]
	private GameObject _prevButtonGo; //Field offset: 0x60
	[SerializeField]
	private UIButton _prevButton; //Field offset: 0x68
	[SerializeField]
	private GameObject _okButtonGo; //Field offset: 0x70
	[SerializeField]
	private UIButton _okButton; //Field offset: 0x78
	[SerializeField]
	private float _offsetTimeNextButton; //Field offset: 0x80
	[SerializeField]
	private float _offsetTimeOkButton; //Field offset: 0x84
	[SerializeField]
	private bool _isPresentation; //Field offset: 0x88
	private bool 丟丏上丗丒丒丘丙七; //Field offset: 0x89
	[SerializeField]
	private UIDragScrollView _dragScrollView; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> _buttonsForEachSlide; //Field offset: 0x98
	[SerializeField]
	private List<ActivateSlideParams> _activateSlideParams; //Field offset: 0xA0
	internal int 三丝上丗丗丄不丑不; //Field offset: 0xA8
	[CompilerGenerated]
	private 丟丄三世且丅丏且万 丟丄三世且丅丏且万; //Field offset: 0xB0
	[CompilerGenerated]
	private Action<Int32> 丝丏丞丌专丂丞丈丛; //Field offset: 0xB8
	private List<SlideDot> 丝东与专一丌万世丝; //Field offset: 0xC0
	private List<GameObject> 东丑三专且丁一丝丌; //Field offset: 0xC8
	private List<GameObject> 万丘丙丝下丝丛丌丈; //Field offset: 0xD0
	private bool 丈下丌三丅丘丈丄七; //Field offset: 0xD8
	private Coroutine 下丘丂上业丛与丅万; //Field offset: 0xE0
	private Coroutine 丙丙丕上三上一丝丘; //Field offset: 0xE8
	public float maxDistance; //Field offset: 0xF0
	public bool useAlpha; //Field offset: 0xF4

	internal event Action<Int32> 丝丏丞丌专丂丞丈丛
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal event 丟丄三世且丅丏且万 丟丄三世且丅丏且万
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal int 下专专专丁丒东七专
	{
		internal get { } //Length: 63
	}

	public SlidesScrollController() { }

	public void CenterOnByIndex(int 丏丛七专三丕丆世一, bool 丒丝上丌丌东丞万万 = false) { }

	public void NextSlide() { }

	private void OnEnable() { }

	public void PrevSlide() { }

	private void Start() { }

	private void Update() { }

	internal int 一丅丐丛且东丝丏上() { }

	[CompilerGenerated]
	internal void 丆丆丅上丏丏丘丆丆(Action<Int32> 丞丟丟上七丗不下丐) { }

	internal void 上丐丌丛丁丐一丂丐() { }

	private void 丌世一七丄丙业且丒() { }

	[CompilerGenerated]
	internal void 与丝丌三世丑丙一丈(丟丄三世且丅丏且万 丞丟丟上七丗不下丐) { }

	private void 丐丟丞七丛丈丘七丅() { }

	private void 丑与下丈丆丗丂不丂() { }

	private void 丒丆丛三丒专丕丅丒() { }

	[CompilerGenerated]
	internal void 丕一下丅丑万丕丆万(丟丄三世且丅丏且万 丞丟丟上七丗不下丐) { }

	private void 丕丘东丂丟丝丗专丞(GameObject 丅丐上上东业丏丒丞) { }

	private void 丕丘东丂丟丝丗专丞() { }

	private int 业丟丘丗丞丈丏丝丁() { }

	[CompilerGenerated]
	internal void 丛丕一七三丟丐世不(Action<Int32> 丞丟丟上七丗不下丐) { }

	private void 东丈上丆丐丁不丏业(int 丂丅不丅丝丈丒专丅) { }

	internal void 东不丞东丂不丄不丕() { }

}
