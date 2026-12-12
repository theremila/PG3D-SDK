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

		internal void 万丅丂丗丕丈丘业丂(SlideDot x) { }

		internal <>f__AnonymousType8<Int32, Boolean> 丐丕万与世东丕丏丑(Transform x, int index) { }

		internal bool 丑世丆世业丆丅丑丌(<>f__AnonymousType8<Int32, Boolean> x) { }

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
	private sealed class 丞一丙丁丟丐丁一七
	{
		public SlidesScrollController <>4__this; //Field offset: 0x10
		public int currentSlideIndex; //Field offset: 0x18

		public 丞一丙丁丟丐丁一七() { }

		internal void 丅与丑丞三丆万三东() { }

		internal void 丅丘丞且丟东丙且三() { }

		internal void 专丙丁丑与万丟丆丑() { }

		internal void 丞丙且丕丐万东三丛() { }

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
	private bool 丏丒不丞专丒上丅三; //Field offset: 0x89
	[SerializeField]
	private UIDragScrollView _dragScrollView; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> _buttonsForEachSlide; //Field offset: 0x98
	[SerializeField]
	private List<ActivateSlideParams> _activateSlideParams; //Field offset: 0xA0
	internal int 不世丛一丛丟丝丟世; //Field offset: 0xA8
	[CompilerGenerated]
	private 三世丌丌丛不丄专丅 三世丌丌丛不丄专丅; //Field offset: 0xB0
	[CompilerGenerated]
	private Action<Int32> 东丁上丄丒丒东不丐; //Field offset: 0xB8
	private List<SlideDot> 丅丂丒丆东七丞与三; //Field offset: 0xC0
	private List<GameObject> 丘丕万丌丘丗专不与; //Field offset: 0xC8
	private List<GameObject> 丙丌与丅丐丑丁七丅; //Field offset: 0xD0
	private bool 丁丙与丛丑专丌业下; //Field offset: 0xD8
	private Coroutine 下不且且丆丌专丁丈; //Field offset: 0xE0
	private Coroutine 丂丒下丌东丄丘一丘; //Field offset: 0xE8
	public float maxDistance; //Field offset: 0xF0
	public bool useAlpha; //Field offset: 0xF4

	internal event 三世丌丌丛不丄专丅 三世丌丌丛不丄专丅
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action<Int32> 东丁上丄丒丒东不丐
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal int 丆丐丗丅丙丌且丁丝
	{
		internal get { } //Length: 63
	}

	public SlidesScrollController() { }

	public void CenterOnByIndex(int 东三丑丗丟丟丑丘与, bool 丐丆丗下丙世东业丅 = false) { }

	public void NextSlide() { }

	private void OnEnable() { }

	public void PrevSlide() { }

	private void Start() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 一万丐万丛不上丆丑(Action<Int32> 丞丟丙丅下万丒丙七) { }

	private void 丁丝丆丄三七专丞丄() { }

	private void 七丌丒丈丕丑且丆丏() { }

	private int 丄丛丟东丅丝丛丆丕() { }

	private void 丅丑世丞下七丂丏东(GameObject 七丝下上丟丟丂万丐) { }

	private void 丅丑世丞下七丂丏东() { }

	private void 上七不丙且不丕丝丄() { }

	[CompilerGenerated]
	internal void 下业丟业世丏一丞与(三世丌丌丛不丄专丅 丞丟丙丅下万丒丙七) { }

	internal int 不丛丒丟丕丟丑丙丁() { }

	private void 与不上丘丘三丞丌丏(int 丌丁丂丐丙丌丄世且) { }

	[CompilerGenerated]
	internal void 与丘丛丘业与三业且(三世丌丌丛不丄专丅 丞丟丙丅下万丒丙七) { }

	internal void 丘丗丒专一丐丕世丙() { }

	[CompilerGenerated]
	internal void 业丑三丄丞三丝世东(Action<Int32> 丞丟丙丅下万丒丙七) { }

	internal void 丝丞丄下丝且丞丙丒() { }

	private void 丟丆世丘不上三丈丄() { }

}
