//Type is in global namespace

public class DuelUIController : MonoBehaviour
{
	private struct 不丈下丅下丗丞不业
	{
		internal float 丑丆丐丟丁专业丕一; //Field offset: 0x0
		internal string 丘业丑丕丕丅丙与不; //Field offset: 0x8
		internal int 万下丗不专丒东丛丛; //Field offset: 0x10

		internal 不丈下丅下丗丞不业(float 丑丆丐丟丁专业丕一, string 丘业丑丕丕丅丙与不, int 万下丗不专丒东丛丛) { }

	}

	[CompilerGenerated]
	private sealed class 专且不丗丅丐丌七丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DuelUIController <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 专且不丗丅丐丌七丞(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public GameObject waitForOpponent; //Field offset: 0x20
	public GameObject versusInterface; //Field offset: 0x28
	public GameObject endInterface; //Field offset: 0x30
	public GameObject changeArea; //Field offset: 0x38
	public GameObject rewardPanel; //Field offset: 0x40
	public GameObject betPanel; //Field offset: 0x48
	public GameObject betContainer; //Field offset: 0x50
	public GameObject betPrizeContainer; //Field offset: 0x58
	public GameObject betNoPrizeContainer; //Field offset: 0x60
	public GameObject emojiPanel; //Field offset: 0x68
	public GameObject btnAddFriendChek; //Field offset: 0x70
	public ButtonHandler btnMakeBet; //Field offset: 0x78
	public ButtonHandler btnAcceptBet; //Field offset: 0x80
	public ButtonHandler backBtnInBet; //Field offset: 0x88
	public ButtonHandler btnAddFriend; //Field offset: 0x90
	public ButtonHandler btnStickers; //Field offset: 0x98
	public ButtonHandler btnChooseBet; //Field offset: 0xA0
	public CrateInfoButton btnShowBetInfo; //Field offset: 0xA8
	public UIGrid betGrid; //Field offset: 0xB0
	public GameObject opponentLeftLabel; //Field offset: 0xB8
	public LikeButtonHandler myLikeButton; //Field offset: 0xC0
	public LikeButtonHandler enemyLikeButton; //Field offset: 0xC8
	public UILabel myWinLabel; //Field offset: 0xD0
	public UILabel myLooseLabel; //Field offset: 0xD8
	public UILabel myDHLabel; //Field offset: 0xE0
	public UILabel enemyWinLabel; //Field offset: 0xE8
	public UILabel enemyLooseLabel; //Field offset: 0xF0
	public UILabel enemyDHLabel; //Field offset: 0xF8
	public UILabel expReward; //Field offset: 0x100
	public UILabel coinReward; //Field offset: 0x108
	public UILabel gemsReward; //Field offset: 0x110
	public UILabel myPoints; //Field offset: 0x118
	public UILabel myKills; //Field offset: 0x120
	public UILabel enemyPoints; //Field offset: 0x128
	public UILabel enemyKills; //Field offset: 0x130
	public UILabel versusTimer; //Field offset: 0x138
	public UILabel versusTimerInBet; //Field offset: 0x140
	public UILabel winnerPrize; //Field offset: 0x148
	public UILabel winnerChest; //Field offset: 0x150
	public UILabel opponentBetLabel; //Field offset: 0x158
	public ButtonHandler nextButton; //Field offset: 0x160
	public ButtonHandler nextEnemyButton; //Field offset: 0x168
	public ButtonHandler revengeButton; //Field offset: 0x170
	public ButtonHandler competitionButton; //Field offset: 0x178
	public GameObject endBackButton; //Field offset: 0x180
	public UIScrollView betScrollView; //Field offset: 0x188
	public CaseAnimationWrapper caseAnimationWrapper; //Field offset: 0x190
	[HideInInspector]
	public bool showCharacters; //Field offset: 0x198
	public GameObject revengePanel; //Field offset: 0x1A0
	public UILabel revengeLabel; //Field offset: 0x1A8
	public string revengeButtonSpriteBlink; //Field offset: 0x1B0
	public DuelBetItem[] betItems; //Field offset: 0x1B8
	public GameObject versionConflictLabel; //Field offset: 0x1C0
	public GameObject defaultBetLabels; //Field offset: 0x1C8
	private string 不丆丞一七丁丑丆丌; //Field offset: 0x1D0
	private UIButton 丒万丏丄且丗丝专丝; //Field offset: 0x1D8
	private bool 丏一丆专与丆下专世; //Field offset: 0x1E0
	private bool 与丙世丄专一丕上一; //Field offset: 0x1E1
	private float 丆一上上世专业丗丛; //Field offset: 0x1E4
	private bool 丟丈丒专一丙丙且丗; //Field offset: 0x1E8
	private bool 七一丐丟丈丙丈丑上; //Field offset: 0x1E9
	public UILabel[] searchForOpponentLabels; //Field offset: 0x1F0
	public string competitionSearchOpponentsKey; //Field offset: 0x1F8
	private GameEventExtendedEventInfoView 丑不丏专丒专丛万不; //Field offset: 0x200
	private GameEventRewardView 业万三丈丕不与丈三; //Field offset: 0x208
	private bool 业丛丙丛下上丌丑丗; //Field offset: 0x210
	private string 丛丅丅丁七丒不丈世; //Field offset: 0x218
	private List<不丈下丅下丗丞不业> 七丐丅丛一丒丞业丂; //Field offset: 0x220
	public bool makeBetScrollResetOnEnable; //Field offset: 0x228
	public bool resetScrollNow; //Field offset: 0x229
	private Color 丄上丙七丞七丏且业; //Field offset: 0x22C

	private GameEventExtendedEventInfoView 万丐三七一业丌一上
	{
		private get { } //Length: 375
	}

	private GameEventRewardView 下世且丞丁不世丘丞
	{
		private get { } //Length: 497
	}

	internal DuelController 与丄丗三丌丝丏丙三
	{
		internal get { } //Length: 79
	}

	public DuelUIController() { }

	private void Awake() { }

	private void FixedUpdate() { }

	private void OnDestroy() { }

	public void ShowStartInterface() { }

	private void Update() { }

	private void 一七丐业与专与丛丟() { }

	private void 一三专丒专丁上东丁(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private GameEventRewardView 一丌丑下下丏下丆丞() { }

	private void 丁丌世与丛丈丑丅丌(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丁专丗丞丟丐丘专东() { }

	internal void 丂专丐丁丒丗丆丁世() { }

	internal void 丂丟上丙下丝七丛丝() { }

	internal void 丄丂丘专七专丑丂丝() { }

	private void 丄与三丂丛七丛丑丙(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丄丑丞上丑丏且不丙() { }

	internal void 丅丝丏丘丗业丐丐丐(bool 专丛三一丘七丅丛且, int 丏下丝丄丏丗东世丛, int 丑丌丒丏丘丐丅不东, int 丙丈丝丌丒丄世丝与, bool 下七三七与七业丕丘, bool 专丌专丗丟丁七丄下) { }

	private void 万三丐丆三丕上丅丟() { }

	internal void 上丏七一丄丆与世七(string 丙丂丝上丅且丈丒丙) { }

	[IteratorStateMachine(typeof(专且不丗丅丐丌七丞))]
	private IEnumerator 下七丏丐丌丙丄丂丌() { }

	private void 丌丗专丟丕三丄下丈() { }

	internal void 与丐丟丑东丝丏丕与(bool 七七丗世丏七东与丗, bool 丙丘东丕东与丈上丌) { }

	private void 丏丛丅丌上丛丈上丈(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丏丟丙专不丌且专丏(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal void 丐丄万丘丅丘丒世丗(int 丕丈三丝丂上万专丅, bool 丛丌丒丏丏丟丙下且, bool 东且东业丆七丏丆一) { }

	internal DuelController 专丂丁丝丑丏三上丝() { }

	private GameEventExtendedEventInfoView 专丟丘不业专丁万丅() { }

	private void 丗丆丕丏丁丘丕丅丁() { }

	private void 丗万丗丒且丂丆丅不(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 世丏世丙丕丐丞一专() { }

	private void 世东专丆丙丂东专丅(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal void 丘丕丁丄下丌丛丟丂(bool 丙丘东丕东与丈上丌 = false) { }

	private void 丙万七丈不丄丏丁丝() { }

	private void 丙下丑丞丕上七丙丛() { }

	internal void 业丛丒丂东万东丈丏(object 丞一专下丝业丐下丒) { }

	private void 丛万丈万下三上与丝() { }

	private void 丛丙丝丟丏东丘丄三(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	private void 丝万丏三专丄丁丄业() { }

	internal void 丞丟与下丏丞丙东下(bool 世丅丘不丟丟丅丁东, bool 三丑与丏业万业丞丅) { }

	internal void 丟丌世丈丒与丅丈专(bool 一丕丝且丌业丕不业, int 丕丈三丝丂上万专丅) { }

}
