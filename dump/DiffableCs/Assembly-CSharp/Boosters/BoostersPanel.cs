namespace Boosters;

internal sealed class BoostersPanel : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<万上丁丆且丐丂丞万, Int32> <>9__19_0; //Field offset: 0x8
		public static Func<Int32, String> <>9__27_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 丌丒丞丒业丁且与丒(万上丁丆且丐丂丞万 x) { }

		internal string 丝丏不三且丒三丒东(int seconds) { }

	}

	[SerializeField]
	private UILabel _activateLabel; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Int32> 丑上丏与丟丄世东七; //Field offset: 0x58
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
	private List<BoosterCell> 丙丗丕丅下丗丈且丕; //Field offset: 0x90
	private List<GameModeCell> 上丝丑下丟世与万丑; //Field offset: 0x98
	private BoosterCell 业业专万丕丈七丙丏; //Field offset: 0xA0
	private Func<Int32, String> 上一下业与丛专丁丗; //Field offset: 0xA8
	private List<万上丁丆且丐丂丞万> 不丙丑丆七丐丁丏丂; //Field offset: 0xB0

	internal event Action<Int32> 丑上丏与丟丄世东七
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

	internal void 七三丕丒丏丁丅丁丄(List<业与东丞七丛万且丝> 世下三丏不丟丅丐丆) { }

	private void 丆七丘丘丛丒下丗下() { }

	private void 丆三丒丙业丒丌丛丁(List<业与东丞七丛万且丝> 丌丆东丒万丝业丛丘) { }

	private void 丆三丒丙业丒丌丛丁(List<万上丁丆且丐丂丞万> 丌丆东丒万丝业丛丘) { }

	private void 三丛三丈不丁丏丈丕(BoosterCell 丂与七丈丘丄万东上) { }

	[CompilerGenerated]
	internal void 且丗业东丂上专丞丅(Action<Int32> 丞丟丟上七丗不下丐) { }

	private void 丙一丈丞上万丑业丝() { }

	internal void 丙一丈丞上万丑业丝(List<万上丁丆且丐丂丞万> 丌丆东丒万丝业丛丘) { }

	[CompilerGenerated]
	internal void 东丈一一丝不丛丗万(Action<Int32> 丞丟丟上七丗不下丐) { }

}
