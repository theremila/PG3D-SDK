namespace PGCompany.GameModeHub;

internal sealed class GMHMapSelector : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<不丕丏丞世七东丁丘> <>9__19_4; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丌且丘丅丆世丂下三(不丕丏丞世七东丁丘 m) { }

	}

	[CompilerGenerated]
	private sealed class 丆丈且丞丁不丄丟丌
	{
		public 不丕丏丞世七东丁丘 mapToSelect; //Field offset: 0x10
		public 且丟不丝丐业东丘不 mode; //Field offset: 0x18

		public 丆丈且丞丁不丄丟丌() { }

		internal bool 一丂丐丝业丛业丄丁(GMHMapTab x) { }

		internal bool 丂丂世上丗且丅世上(GMHMapTab x) { }

		internal bool 丅丄不丝下丌丝业丌(GMHMapTab x) { }

		internal bool 世丐丘一七一丌丛丟(GMHMapTab x) { }

	}

	[CompilerGenerated]
	private sealed class 丐丆下且七丞丗丆七
	{
		public int mapIndex; //Field offset: 0x10

		public 丐丆下且七丞丗丆七() { }

		internal bool 丌且丌专丐下不丛不(GMHMapTab x) { }

	}

	internal Action 东且且丄丁丈专丅丗; //Field offset: 0x68
	internal Action<丝丈丑丑丈三丗上三> 丕万丌下万丑不丒丏; //Field offset: 0x70
	[SerializeField]
	private MiniPoolMonoBehaviour tabsPool; //Field offset: 0x78
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x80
	[SerializeField]
	private ScrollViewHelper scrollHelper2; //Field offset: 0x88
	[SerializeField]
	private UIWidget container; //Field offset: 0x90
	[SerializeField]
	private GridScrollHelper gridScrollHelper; //Field offset: 0x98
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xA0
	[SerializeField]
	private GMHModeView selectedModeView; //Field offset: 0xA8
	[SerializeField]
	private int defaultMapViewWidth; //Field offset: 0xB0
	[SerializeField]
	private Transform mapViewsContainer; //Field offset: 0xB8
	private List<GMHMapTab> 丄丏业丅丘世丘与下; //Field offset: 0xC0
	private List<不丕丏丞世七东丁丘> 丁不丁三七丂丗丞且; //Field offset: 0xC8
	private 且丟不丝丐业东丘不 一丕丂丞世丑丄丁丏; //Field offset: 0xD0
	private IDisposable 丗丟丐七下不丆丅丕; //Field offset: 0xD8
	[SerializeField]
	private float offset; //Field offset: 0xE0
	[SerializeField]
	private ScrollHelper scrollHelperIvan; //Field offset: 0xE8
	[SerializeField]
	private Transform rightPoint; //Field offset: 0xF0
	[SerializeField]
	private Transform lefttPoint; //Field offset: 0xF8

	internal 不丕丏丞世七东丁丘 下丌上丐三万丆下丒
	{
		internal get { } //Length: 169
	}

	public GMHMapSelector() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void ScrollToSelected(Transform 丕丄丟丐三一丑丂丗) { }

	public void SelectMap(int 且丌丝丄万且丂万且) { }

	private void Update() { }

	private void 七不丂七丐丂丕丑业() { }

	internal void 丈丐且一丑七业丌与() { }

	internal 不丕丏丞世七东丁丘 丏丟丙丅不丁丙丅丗() { }

	internal void 丒丄丂丅丗丝下丏丂() { }

	private void 专世业丈丟丝丐丆丛() { }

	internal void 专丛与丝七东丛不一() { }

	internal void 丙一丈丞上万丑业丝(且丟不丝丐业东丘不 丝丁业丂与丏丅丙丝, 不丕丏丞世七东丁丘 丝万丗丝丑丞专丈且) { }

}
