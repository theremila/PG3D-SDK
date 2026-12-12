namespace PGCompany.GameModeHub;

internal sealed class GMHMapSelector : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丒下一世丗丕与丅万> <>9__19_4; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丞且丌东且七丌一与(丒下一世丗丕与丅万 m) { }

	}

	[CompilerGenerated]
	private sealed class 丘且万上丂丘万丐丛
	{
		public 丒下一世丗丕与丅万 mapToSelect; //Field offset: 0x10
		public 三丅丈业丁专丟丟丄 mode; //Field offset: 0x18

		public 丘且万上丂丘万丐丛() { }

		internal bool 丁专七上丛不上丌万(GMHMapTab x) { }

		internal bool 丄上丕丁且丛丞不不(GMHMapTab x) { }

		internal bool 下专且业丝丏丁丕丛(GMHMapTab x) { }

		internal bool 与丗且丆东丈丏下三(GMHMapTab x) { }

	}

	[CompilerGenerated]
	private sealed class 丙上七丏丞丛下丙丌
	{
		public int mapIndex; //Field offset: 0x10

		public 丙上七丏丞丛下丙丌() { }

		internal bool 万丌丕丛七丘丈七三(GMHMapTab x) { }

	}

	internal Action 丘丅丅且业与且业万; //Field offset: 0x68
	internal Action<万丌丘丂三与丒不丂> 一丆上不一东上世丆; //Field offset: 0x70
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
	private List<GMHMapTab> 不丛世丆不丑丐万丂; //Field offset: 0xC0
	private List<丒下一世丗丕与丅万> 丈丏丄东丄丆丗丙不; //Field offset: 0xC8
	private 三丅丈业丁专丟丟丄 丏丁丑丄丞与丕一丂; //Field offset: 0xD0
	private IDisposable 下丞专一业丙世丝丂; //Field offset: 0xD8
	[SerializeField]
	private float offset; //Field offset: 0xE0
	[SerializeField]
	private ScrollHelper scrollHelperIvan; //Field offset: 0xE8
	[SerializeField]
	private Transform rightPoint; //Field offset: 0xF0
	[SerializeField]
	private Transform lefttPoint; //Field offset: 0xF8

	internal 丒下一世丗丕与丅万 世丄一丒丑丌世丕丕
	{
		internal get { } //Length: 169
	}

	public GMHMapSelector() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void ScrollToSelected(Transform 丏且丟丘丈丈丒丙丛) { }

	public void SelectMap(int 丗业丙三专三丘丐丁) { }

	private void Update() { }

	private void 万丆丞丁丝丂丘上丄() { }

	private void 专丈丝专丑丄上丞丁() { }

	internal void 专丞丁东与专不丄丏() { }

	internal void 世丅专与且万丌丗七(三丅丈业丁专丟丟丄 丞东三丈丏不与丟丛, 丒下一世丗丕与丅万 且东丗不丌与丕丏世) { }

	internal 丒下一世丗丕与丅万 丛一七丆丑丝三丘丘() { }

	internal void 丛丈丘丐丘一业专丗() { }

	internal void 丝丆丛丞丘世业下丕() { }

}
