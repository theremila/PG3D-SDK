//Type is in global namespace

public class DuelUIController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆七东丐丗丙一东丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆七东丐丗丙一东丄(int <>1__state) { }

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

	private struct 世专丄丅与丙丙丞不
	{
		internal float 丗丗丟丞丗丗丝丒与; //Field offset: 0x0
		internal string 三上上丒东丘丝一丅; //Field offset: 0x8
		internal int 与丝丞丅东丆专丅丏; //Field offset: 0x10

		internal 世专丄丅与丙丙丞不(float 丗丗丟丞丗丗丝丒与, string 三上上丒东丘丝一丅, int 与丝丞丅东丆专丅丏) { }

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
	private string 下专丁世下三丝上丌; //Field offset: 0x1D0
	private UIButton 且丑丟丙丝与丝丛丕; //Field offset: 0x1D8
	private bool 丌与丞丐与专上丏丈; //Field offset: 0x1E0
	private bool 且丂丁下丐丒丘丐丞; //Field offset: 0x1E1
	private float 丂三丟丂丐且丘且三; //Field offset: 0x1E4
	private bool 丁丈丕丞丏丌丈上且; //Field offset: 0x1E8
	private bool 东丅业丟丛一万丁一; //Field offset: 0x1E9
	public UILabel[] searchForOpponentLabels; //Field offset: 0x1F0
	public string competitionSearchOpponentsKey; //Field offset: 0x1F8
	private GameEventExtendedEventInfoView 业万且三万丈丈下丑; //Field offset: 0x200
	private GameEventRewardView 丒不下业丘丙丄丕丝; //Field offset: 0x208
	private bool 丐丟东丅丆丑丒与一; //Field offset: 0x210
	private string 丙丂丂一丐上且丑东; //Field offset: 0x218
	private List<世专丄丅与丙丙丞不> 丞丏丛丅东丒专丞丐; //Field offset: 0x220
	public bool makeBetScrollResetOnEnable; //Field offset: 0x228
	public bool resetScrollNow; //Field offset: 0x229
	private Color 丈丁且丏丌丌丘丛与; //Field offset: 0x22C

	private GameEventExtendedEventInfoView 三上丌三万丟三丁丗
	{
		private get { } //Length: 375
	}

	internal DuelController 丒丄不丏丒丆一丏丄
	{
		internal get { } //Length: 79
	}

	private GameEventRewardView 东一丂丅丛丁丐丞丛
	{
		private get { } //Length: 497
	}

	public DuelUIController() { }

	private void Awake() { }

	private void FixedUpdate() { }

	private void OnDestroy() { }

	public void ShowStartInterface() { }

	private void Update() { }

	private void 一丟与丟万丛七丞丛(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丁丄下上丞丕业丞丙(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞) { }

	internal void 丅专丕丘丒丄七丈丆() { }

	internal void 丅东丑丝丑业一与东() { }

	private GameEventExtendedEventInfoView 丆一丈丟不业丅丞与() { }

	private void 丆丄下万丆丛且三下() { }

	internal void 丆东丈丂丄一丑丄且(bool 万东东丐丌丁业丅丕, int 不且上与七三丝丑上, int 丛丘丌丙丈不丄丗丙, int 丕业丐丐且丆丌三丌, bool 丌丞万丘万业一专不, bool 丐丏丙丂丗世丕东万) { }

	private void 万丁丐丙七东丗下丞() { }

	private void 上丆万下丈丐业不上() { }

	private void 下丂丟一丞丅不丈丝() { }

	internal void 丌丄丙世世七丌丑丞(int 三丅与丘丞丒万丄专, bool 下丕一丌丟不三丙且, bool 丑丝丑上丌丄不与一) { }

	private void 丌东专与丕丟万丒专(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal void 不世丘丆丆丟专丘丒() { }

	private void 丏丆上丈丙丛一丄不() { }

	internal void 丏世丘丁丗不且万业(bool 下丛万丄丈一丗丘丕, int 三丅与丘丞丒万丄专) { }

	internal void 丐专七丝下万丟丒下(string 七不丕丏丈丟丑丅丘) { }

	private void 丐丟三丂且丛与下丌() { }

	private void 丒万七专丘丕丆丙上(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丒且与下七业一下丟(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal void 丒丙丘丐丄丝东丄业(object 世丑丆世丁丌七与专) { }

	private void 丒东丅上且世东丑丆() { }

	private void 丗丑丄丘业丏丅上丆() { }

	internal void 丗东丞且丒丞丏下三(bool 丒不丘丅丕上丝丂丅, bool 丘业下丄丘世业丗丟) { }

	internal void 且且丝丝专丁丞不万(bool 丘业下丄丘世业丗丟 = false) { }

	private void 且丟一世一丐丈丟世() { }

	private void 丘丆丂丁业与且丁丟(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal DuelController 丘丗一丞丅业上丘一() { }

	private void 丘丟世不不丗丌上丌(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 业丑七丅且丑万东丆() { }

	private void 丛七不丁丟丝专丞东() { }

	private GameEventRewardView 东万丄丆与丕丘丝丅() { }

	private void 丝丐丛丒七丛世且丏(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal void 丟与丁丈丆丏万丌一(bool 世丟丘丅不丒丒丌七, bool 丁且丘一下专丐上上) { }

	[IteratorStateMachine(typeof(丆七东丐丗丙一东丄))]
	private IEnumerator 丟丙世丑丌丟丌丑丗() { }

}
