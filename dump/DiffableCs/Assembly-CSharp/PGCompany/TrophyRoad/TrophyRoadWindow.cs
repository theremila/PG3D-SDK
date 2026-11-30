namespace PGCompany.TrophyRoad;

internal sealed class TrophyRoadWindow : PGBehaviour
{
	[CompilerGenerated]
	private static Action 丞丘一丂下丆丆丐丞; //Field offset: 0x0
	private const string 丆丌丌丅专丄万七丒; //Field offset: 0x0
	private const string 下丕丑丐业丛丝东丝; //Field offset: 0x0
	[CompilerGenerated]
	private Action 专业专上万世丏丂丘; //Field offset: 0x50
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
	private Dictionary<Int32, 丒丐丄三丘丅不三七> 丘丁万丞三丕且丕一; //Field offset: 0xB8
	private int 丈丟不丞万且丝丒丅; //Field offset: 0xC0
	private List<TrophyRoadCell> 业丄东丈世丄丈专下; //Field offset: 0xC8
	private TrophyRoadEndedSeasonWindow 丈丝三三丌专丟七一; //Field offset: 0xD0
	private bool 下丂丁丈丞专东丆不; //Field offset: 0xD8
	[SerializeField]
	private float _delayTickAnimation; //Field offset: 0xDC
	private Coroutine 丌丟七业丛业丐东世; //Field offset: 0xE0
	private Coroutine 东丙丌东丐三且丌丂; //Field offset: 0xE8
	private Coroutine 丐丅丝丕业丏世与丐; //Field offset: 0xF0
	[SerializeField]
	private bool _isMoveScrollOffsetComplete; //Field offset: 0xF8

	internal event Action 专业专上万世丏丂丘
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action 丞丘一丂下丆丆丐丞
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	internal int 丅万丙且丅上丗且丆
	{
		internal get { } //Length: 178
		internal set { } //Length: 206
	}

	internal int 丆丆丕且丅丛丏专不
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

	private void 一丁丁与东丗丙东丂() { }

	private void 一万业丑丑丘丗丑丕(int 万业丝不丈且丒三与, int 丅与下丈丘丈丅东丙) { }

	private void 一世丕丁七丈丈丂丗() { }

	private void 丁丈上丌丑上丟丝丘(int 专丗丘一丏丈丌东丌) { }

	private void 丂上丆三且丛丕三万() { }

	private void 丂丌业丞与一丅丙上(int 专丗丘一丏丈丌东丌) { }

	[CompilerGenerated]
	internal void 丂丝丟七丄丅丂丐丙(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 七七丏上丐且丏丈丐(Action 丞丟丟上七丗不下丐) { }

	private void 七东丄上丙一东三丙() { }

	[CompilerGenerated]
	internal static void 丄七丈东丄丌东丘丞(Action 丞丟丟上七丗不下丐) { }

	private void 丅丞业上且丆专与丗() { }

	[CompilerGenerated]
	internal void 丆丂丙丌七丆丙丟丄(Action 丞丟丟上七丗不下丐) { }

	private void 丆下业一与丞三丈丟() { }

	private void 万丐世下一专丕东丈() { }

	private void 万丙丗丗丐业七与丏(int 丏丛七专三丕丆世一) { }

	private void 三丘一丏专专丆丅丞() { }

	internal void 上业万丘丆业丑丝丝(Action 世丙不专丙业丙上丁 = null) { }

	internal void 上丞丂丛丗丙丛世万(int 丞丟丟上七丗不下丐) { }

	private void 下七专丞丅丌三下丅(int 专丗丘一丏丈丌东丌) { }

	internal void 丌丙丑丟丌七丙七七(int 丞丟丟上七丗不下丐) { }

	private void 与上丁丂丏下丟一丅(string 丞东丙丄丑丈专丝丆) { }

	internal int 丏丅丈丕且世丄七下() { }

	internal int 丐丑丑丞与丞丛丑丙() { }

	private void 丑三丂丄且三丕丆丆() { }

	private void 丑且丂丆万世世丄丅() { }

	private void 丒不丝世不丞丄专丐(三丏丟丏丄丗下七万 丐丄丗丑丗丁丆万丁) { }

	internal void 专与丙东丆丛丈一丄(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	private int 丗丒丌丁丆丘丂丘丟(int 丏丛七专三丕丆世一) { }

	private void 且丄丙丑上丒丗专丐(int 专丗丘一丏丈丌东丌) { }

	private void 且下丑业丅丆丄丂丝() { }

	private bool 且丛丙万东与丆丅上(int 丅上丁丞丘丑丄上丛) { }

	private void 且丟上上丞一一丌专() { }

	private 丒丐丄三丘丅不三七 世七且一世不丝丒丒(int 丏丛七专三丕丆世一) { }

	private void 丙丁丅丏丕与东业丛() { }

	private void 业丐丗丄业且丛七丒(EndlessScrollCellDynamic 丐下丝丁丁丏丆万丁) { }

	private void 业丐丗丄业且丛七丒(int 专上不丞丕丝丄丄不, bool 丄丁丝丂世丅丗上下 = false) { }

	private void 丛且丂丏丙丂一万丘(int 专丗丘一丏丈丌东丌) { }

	private void 东不丞东丂不丄不丕() { }

	private void 丟丁丌一丁东丆且专() { }

}
