//Type is in global namespace

internal sealed class PixelPassTaskListView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丐丞丛丞丈且与丐万> <>9__27_0; //Field offset: 0x8
		public static Func<丐丝丐丂一不丌丐丏, Boolean> <>9__28_0; //Field offset: 0x10
		public static Func<丐丞丛丞丈且与丐万, Boolean> <>9__41_0; //Field offset: 0x18
		public static Func<丐丞丛丞丈且与丐万, Boolean> <>9__49_0; //Field offset: 0x20
		public static Func<丐丝丐丂一不丌丐丏, Boolean> <>9__49_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool 丁丞丁丈丛与丁丛下(丐丞丛丞丈且与丐万 x) { }

		internal bool 丆不业丗业上丞一丄(丐丞丛丞丈且与丐万 t) { }

		internal bool 专丘一丕一且专丕丑(丐丞丛丞丈且与丐万 x) { }

		internal bool 丕丄丆丂与丄丗业三(丐丝丐丂一不丌丐丏 t) { }

		internal bool 世丗丐丘丂丐东丙丒(丐丝丐丂一不丌丐丏 task) { }

	}

	[CompilerGenerated]
	private sealed class 丙丆不丘东丞不丒丅
	{
		public int taskIndex; //Field offset: 0x10
		public Predicate<丐丝丐丂一不丌丐丏> <>9__2; //Field offset: 0x18

		public 丙丆不丘东丞不丒丅() { }

		internal bool 丂丂世上丗且丅世上(丐丝丐丂一不丌丐丏 y) { }

		internal bool 世丐丘一七一丌丛丟(丐丞丛丞丈且与丐万 x) { }

	}

	[SerializeField]
	private EndlessScrollDynamic _pageScroll; //Field offset: 0x50
	[SerializeField]
	internal ScrollViewHelper scrollHelper; //Field offset: 0x58
	[SerializeField]
	private List<UIRect> _rectsToUpdate; //Field offset: 0x60
	[SerializeField]
	private StoreCharacterHelper character; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> enableIfNotPremium; //Field offset: 0x78
	[SerializeField]
	private List<UILabel> updatesLeftCountLabels; //Field offset: 0x80
	[SerializeField]
	private GameObject updatesLeftCountStateActive; //Field offset: 0x88
	[SerializeField]
	private GameObject updatesLeftCountStateInactive; //Field offset: 0x90
	[SerializeField]
	private GameObject updatesLeftCountStateTimer; //Field offset: 0x98
	[SerializeField]
	private TimerUI updatesLeftTimer; //Field offset: 0xA0
	[Header("Header settings")]
	[SerializeField]
	private GameObject headerHolder; //Field offset: 0xA8
	[SerializeField]
	private UILabel headerLabel; //Field offset: 0xB0
	[SerializeField]
	private UIBasicSprite headertexture; //Field offset: 0xB8
	[SerializeField]
	private TimerUI headerTimer; //Field offset: 0xC0
	[SerializeField]
	private bool hideEliteCell; //Field offset: 0xC8
	private 丒丏专下一丅丆上丐 丗丄丅丛与下丑丛丆; //Field offset: 0xD0
	private List<丐丞丛丞丈且与丐万> 丏上丈丌丅丏丒专业; //Field offset: 0xD8
	private 丕三丘丞丑丌丐业丏 丑丟丏东专七丈丝一; //Field offset: 0xE0
	private 丐丞丛丞丈且与丐万 丆丒丆丝一丑丌丌业; //Field offset: 0xE8
	private int 专专丟下三一七丄丘; //Field offset: 0xF0
	private EndlessScrollCellDynamic 丐丝七丗且且一丘七; //Field offset: 0xF8
	private GameObject 丘丂丂丐丘丛与丟下; //Field offset: 0x100
	[SerializeField]
	private GameObject headerTargetRight; //Field offset: 0x108
	[SerializeField]
	private GameObject headerTargetLeft; //Field offset: 0x110
	public int firstCellsIndex; //Field offset: 0x118
	public int firstCellsPosition; //Field offset: 0x11C
	public float additionalOffset; //Field offset: 0x120

	private 丕三丘丞丑丌丐业丏 丛丞丂丂丅七丘专丛
	{
		private get { } //Length: 273
	}

	internal 丒丏专下一丅丆上丐 丝业一丁丗丆丘丌下
	{
		internal get { } //Length: 8
	}

	public PixelPassTaskListView() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_UpdateDailyTasks() { }

	internal void 丁丗丘丛三且丁丟丅(PixelPassTaskCellView 丁万丙丕丘丛且丑丐) { }

	private 丕三丘丞丑丌丐业丏 丆不与丐三丞丑东丅() { }

	private void 丈与与三东业丒丂丏(丐丝丐丂一不丌丐丏 丏丙下下万世丒丏七) { }

	internal void 三丄丕丟丕三业丞丝() { }

	private float 丌三丏丒丕东七不丗() { }

	private void 丌上东丝丅丅丑丑丒() { }

	private void 与七东丟丒丑丕丂专() { }

	private void 与世丈万丑专世与丙() { }

	private void 丏丌丞三丏上七丝万(int 丏丛七专三丕丆世一) { }

	[CompilerGenerated]
	private bool 丏丙丅下丌不一七丂(EndlessScrollCellDynamic 丈丞丗丞丞丂世丆丒) { }

	private void 丗东丟与三丙丁丒丘(EndlessScrollCellDynamic 丐下丝丁丁丏丆万丁) { }

	private void 且丐万且丌七一丄与() { }

	internal 丒丏专下一丅丆上丐 丕丒专丄且七丁丞丛() { }

	private void 世丅专丒万丑与丌万() { }

	internal void 丘丂丏丒丗丕丘丕丁() { }

	internal void 丙一丈丞上万丑业丝(丒丏专下一丅丆上丐 丞东万业且业丙丂丒, int 丌丘七七不丒业丝丆) { }

	[CompilerGenerated]
	private void 丞丁不下丆丟丈丈七(Task 丏丙下下万世丒丏七) { }

}
