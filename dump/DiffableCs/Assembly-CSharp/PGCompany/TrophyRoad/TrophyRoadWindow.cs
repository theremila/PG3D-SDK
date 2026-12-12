namespace PGCompany.TrophyRoad;

internal sealed class TrophyRoadWindow : PGBehaviour
{
	[CompilerGenerated]
	private static Action 丒专丗且丗丕丐丗世; //Field offset: 0x0
	private const string 丕丕七丌丑且下三一; //Field offset: 0x0
	private const string 七丞与丞上丂下丆业; //Field offset: 0x0
	[CompilerGenerated]
	private Action 丝世丑丝不丝且一丏; //Field offset: 0x50
	[SerializeField]
	private EndlessScrollDynamic _roadScroll; //Field offset: 0x58
	[SerializeField]
	private UIPanel _scrollPanel; //Field offset: 0x60
	[SerializeField]
	private TrophyRoadCell _cellExample; //Field offset: 0x68
	[SerializeField]
	private GameObject _endTimerContainer; //Field offset: 0x70
	[SerializeField]
	private TimerUI _endTimer; //Field offset: 0x78
	[SerializeField]
	private GameObject _updateDataContainer; //Field offset: 0x80
	[SerializeField]
	private GameObject _leftRewardsButton; //Field offset: 0x88
	[SerializeField]
	private GameObject _rightRewardsButton; //Field offset: 0x90
	[SerializeField]
	private BankBannersHolder _bannersHolder; //Field offset: 0x98
	[SerializeField]
	private GameObject _commonHolder; //Field offset: 0xA0
	[SerializeField]
	private UIButton _backButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject _lockAnimationContainer; //Field offset: 0xB0
	private Dictionary<Int32, 丑丑丛丒专丑不丗且> 丕丄丑下七丕丒丅不; //Field offset: 0xB8
	private int 专丒下三丆丅一丒丕; //Field offset: 0xC0
	private List<TrophyRoadCell> 丘一丐与业丌一不专; //Field offset: 0xC8
	private TrophyRoadEndedSeasonWindow 丄且三丛一丏丞业且; //Field offset: 0xD0
	private bool 业世丒三三丁丘业丁; //Field offset: 0xD8
	[SerializeField]
	private float _delayTickAnimation; //Field offset: 0xDC
	private Coroutine 业丅万万丑丌丈丐丏; //Field offset: 0xE0
	private Coroutine 专丕丆万丂丙丅专业; //Field offset: 0xE8
	private Coroutine 丈不丂万丟丝丞丂东; //Field offset: 0xF0
	[SerializeField]
	private bool _isMoveScrollOffsetComplete; //Field offset: 0xF8

	internal static event Action 丒专丗且丗丕丐丗世
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	internal event Action 丝世丑丝不丝且一丏
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal int 丅下丗丑万与丄丆丁
	{
		internal get { } //Length: 178
		internal set { } //Length: 206
	}

	internal int 万丒丏不丂且丈上且
	{
		internal get { } //Length: 178
		internal set { } //Length: 206
	}

	public TrophyRoadWindow() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoReward() { }

	public void U_GoToBank() { }

	public void U_Hide() { }

	public void U_SkipAnimation() { }

	private void 丁业丙丛丆三丈业丞() { }

	private void 丂万不丅丈丕丛上丈() { }

	internal void 丂三丁丗丘丛与下丁(Action 丞七丆丂下丁丟下丂 = null) { }

	private void 丂东丈且丙丑丈丒丏() { }

	private void 七丌丒丕一世丐丁一(int 丝下丏丕丆丂万丑上) { }

	private void 丄一丝丆丛丒不丆丒() { }

	private int 丄丗丒丈与万丐丆七(int 东三丑丗丟丟丑丘与) { }

	private void 丅三丏丂且丘丒丁丘() { }

	private void 丆万丌丛丝丑丛一丁(int 丝下丏丕丆丂万丑上) { }

	[CompilerGenerated]
	internal void 丆下世丐不丅丒丘丗(Action 丞丟丙丅下万丒丙七) { }

	internal void 丆丛丄丏丄且三丕业(int 丞丟丙丅下万丒丙七) { }

	private bool 丈丟丆丆丅丏丒东丕(int 丈下下万不丌世万不) { }

	[CompilerGenerated]
	internal static void 三下专丘丅丑丘丘七(Action 丞丟丙丅下万丒丙七) { }

	private void 三世丘与下丏丆丄丅(丗丏丗且丝世丕丁东 与丟丒下上世丒丗上) { }

	private void 下丂丝丛专丁东丂丏() { }

	private void 下丒世七丛丞万丌业(int 丝下丏丕丆丂万丑上) { }

	private void 丌丈万丂丁丙七丆丑() { }

	private 丑丑丛丒专丑不丗且 丌丗丗丙世与与世丐(int 东三丑丗丟丟丑丘与) { }

	private void 与三丑丗丂不且丆丘(int 丕东丙丑丅业丄且不, int 丙世万丏丙丟万丛丛) { }

	private void 与丌且丒与东且专七() { }

	private void 丐与丄七业万万丄丞(int 丌与下丁丛三丒业一, bool 一上世丗世丌万三丕 = false) { }

	private void 丐与丄七业万万丄丞(EndlessScrollCellDynamic 丗丞丏与万业丘专业) { }

	private void 丒与一丒与丆丛专丌(string 丕丑丂丛业丅东丐丙) { }

	internal int 丗丆丈丑丈丈丅丒丄() { }

	private void 丗上丁丅专丘三丏丂() { }

	private void 且万且丐丏业丈丗一(int 东三丑丗丟丟丑丘与) { }

	internal void 丕三丐丗专且丙丌万(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	private void 丕下丙丌丐丑与丐七(int 丝下丏丕丆丂万丑上) { }

	private void 世丑丕丂世丌丙丗丁() { }

	internal int 丘专丐丒丐丑丘丐一() { }

	private void 丘专丟丈丂一丏丐万() { }

	[CompilerGenerated]
	internal static void 丘业万与丕丑丑丄丂(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丘业丈丆丐丐与丂上(Action 丞丟丙丅下万丒丙七) { }

	private void 丙与与上丐与三丗且() { }

	private void 丛丆专丘下丘业丝丙() { }

	private void 丛下且丗丛万三丂丒() { }

	private void 丝上丆东三不丙且丞(int 丝下丏丕丆丂万丑上) { }

	private void 丝丞丄下丝且丞丙丒() { }

	internal void 丞丆不丛三业一业丒(int 丞丟丙丅下万丒丙七) { }

}
