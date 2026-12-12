namespace Boosters;

internal sealed class BoostersPanel : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<不丝丐三丙丛不专丁, Int32> <>9__19_0; //Field offset: 0x8
		public static Func<Int32, String> <>9__27_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 丈世丅业且丏业丛丂(不丝丐三丙丛不专丁 x) { }

		internal string 丌丝丝万三丈丗专万(int seconds) { }

	}

	[SerializeField]
	private UILabel _activateLabel; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Int32> 下丙丗丘专丑世上世; //Field offset: 0x58
	[SerializeField]
	private BoosterCell _boosterCellPrefab; //Field offset: 0x60
	[SerializeField]
	private GameModeCell _gameModeCellPrefab; //Field offset: 0x68
	[SerializeField]
	private WidgetLayout _boosterWidgetLayout; //Field offset: 0x70
	[SerializeField]
	private WidgetLayout _gameModeWidgetLayout; //Field offset: 0x78
	[SerializeField]
	private GameObject _enableServerTimeContainer; //Field offset: 0x80
	[SerializeField]
	private GameObject _disableServerTimeContainer; //Field offset: 0x88
	private List<BoosterCell> 丘世专丙丌且丞丆三; //Field offset: 0x90
	private List<GameModeCell> 丏三丄丅丐七丑下丅; //Field offset: 0x98
	private BoosterCell 丆下丈丁丒世专丕下; //Field offset: 0xA0
	private Func<Int32, String> 一丐丈丄丅丈丞丏丅; //Field offset: 0xA8
	private List<不丝丐三丙丛不专丁> 与丝万业丕丘丄七一; //Field offset: 0xB0

	internal event Action<Int32> 下丙丗丘专丑世上世
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public BoostersPanel() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ActivateBooster() { }

	private void 丐上丛三下专丟丁丘() { }

	private void 丐丘三丅三与世丝丑(List<与丁东一丛丕不丄丞> 与万丒东东丗丕下丑) { }

	private void 丐丘三丅三与世丝丑(List<不丝丐三丙丛不专丁> 与万丒东东丗丕下丑) { }

	[CompilerGenerated]
	internal void 专东七丈与丂七丟丝(Action<Int32> 丞丟丙丅下万丒丙七) { }

	private void 世丅专与且万丌丗七() { }

	internal void 世丅专与且万丌丗七(List<不丝丐三丙丛不专丁> 与万丒东东丗丕下丑) { }

	internal void 世丈不丐丟万专且下(List<与丁东一丛丕不丄丞> 丒丅丗与上丟丌丅丗) { }

	private void 世丘丈丛且不丙丟业(BoosterCell 丏丑丘丛丝世丏丙丒) { }

	[CompilerGenerated]
	internal void 丙下上丟丕丗丅丌丐(Action<Int32> 丞丟丙丅下万丒丙七) { }

}
