//Type is in global namespace

internal sealed class CompetitionConnectWindow : MonoBehaviour
{
	private enum 丌三丞世丂丈不丌专 : int
	{
		Undefined = 0,
		ConnectingToServer = 1,
		ConnectingToRoom = 2,
		ServerUnavailable = 3,
		JoinRoomFailed = 4,
		Searching = 5,
		GameIsReady = 6,
		LateMessage = 7,
		TimeOutMessage = 8,
		LeaveConfirm = 9,
		SearchLastMatch = 10,
		Reconnect = 11,
		MatchEnded = 12,
		ConfirmPenalty = 13,
	}

	private enum 与丅一丁丛丄三丁且 : byte
	{
		completed = 0,
		dialog = 1,
		waiting = 2,
	}

	private static bool 丐专且不丌且专丏丂; //Field offset: 0x0
	private static 与丅一丁丛丄三丁且 丐丆丝丙丏丌丙丆丅; //Field offset: 0x1
	private static string 专丅丐丘三丏丁丗丌; //Field offset: 0x8
	[SerializeField]
	private GameObject sharedBackground; //Field offset: 0x20
	[SerializeField]
	private GameObject clicksBlocker; //Field offset: 0x28
	[Header("Connection")]
	[SerializeField]
	private GameObject connectionStateView; //Field offset: 0x30
	[SerializeField]
	private UILabel connectionTitleLabel; //Field offset: 0x38
	[SerializeField]
	private UILabel connectionDescription; //Field offset: 0x40
	[Header("Searching")]
	[SerializeField]
	private GameObject searchingStateView; //Field offset: 0x48
	[SerializeField]
	private MatchMakingMember[] membersIcons; //Field offset: 0x50
	[SerializeField]
	private WidgetLayout membersLayout; //Field offset: 0x58
	[SerializeField]
	private ButtonHandler SearchingCancelButton; //Field offset: 0x60
	[Header("GameIsReady")]
	[SerializeField]
	private GameObject gameIsReadyStateView; //Field offset: 0x68
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x70
	[SerializeField]
	private ButtonHandler acceptButton; //Field offset: 0x78
	[SerializeField]
	private AudioClip alarmAudio; //Field offset: 0x80
	[Header("Late")]
	[SerializeField]
	private GameObject lateStateView; //Field offset: 0x88
	[SerializeField]
	private UILabel lateMessageLabel; //Field offset: 0x90
	[SerializeField]
	private ButtonHandler lateOkButton; //Field offset: 0x98
	[Header("ServerUnavailable")]
	[SerializeField]
	private GameObject serverUnavailableView; //Field offset: 0xA0
	[Header("Interrupting action")]
	[SerializeField]
	private GameObject leaveConfirmView; //Field offset: 0xA8
	[SerializeField]
	private ButtonHandler leaveYesButton; //Field offset: 0xB0
	[SerializeField]
	private ButtonHandler leaveNoButton; //Field offset: 0xB8
	[Header("Search Last Match")]
	[SerializeField]
	private GameObject searchLastMatchView; //Field offset: 0xC0
	[Header("Reconnect Last Match")]
	[SerializeField]
	private GameObject reconnectView; //Field offset: 0xC8
	[SerializeField]
	private ButtonHandler reconnectYesButton; //Field offset: 0xD0
	[SerializeField]
	private ButtonHandler reconnectNoButton; //Field offset: 0xD8
	[Header("Last Match Ended")]
	[SerializeField]
	private GameObject matchEndView; //Field offset: 0xE0
	[SerializeField]
	private ButtonHandler matchEndOkButton; //Field offset: 0xE8
	[Header("Penalty Confirmation")]
	[SerializeField]
	private PenaltyConfirmDialog confirmDialog; //Field offset: 0xF0
	private 丌三丞世丂丈不丌专 丑上万东业丐丅三丏; //Field offset: 0xF8
	private 丌三丞世丂丈不丌专 丁丙三丁丑三七丆且; //Field offset: 0xFC
	private 丌三丞世丂丈不丌专 丑丗东丑丑下万丆专; //Field offset: 0x100
	private float 与与丏丟不丞专丁专; //Field offset: 0x104
	private bool 丌丅下一丏不丈丗丞; //Field offset: 0x108
	private int 丟丟不上丑丐丙丂专; //Field offset: 0x10C
	private Action 上丕专丞上上万万且; //Field offset: 0x110
	private bool 万与丌业丁东丌丐七; //Field offset: 0x118
	private bool 丂丏丙丂东业丂万丕; //Field offset: 0x119
	private IDisposable 一丏丑丛且丙丄丒丝; //Field offset: 0x120
	private 不世且丛与丕丏与七 丙丘东世丙丛不一东; //Field offset: 0x128
	private 丌丝七不业业丈万七 业丄丆丌丝且下丂丌; //Field offset: 0x130
	private 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏; //Field offset: 0x138
	private int 丗七丄丈丌丁万丒七; //Field offset: 0x140
	private 业与东丞七丛万且丝 与下丝专丒上丅业丙; //Field offset: 0x144

	internal static bool 与丞丂丑东丛一三丈
	{
		internal get { } //Length: 82
	}

	internal static bool 丘丈丑丂丄且丛世丅
	{
		internal get { } //Length: 78
	}

	private static CompetitionConnectWindow() { }

	public CompetitionConnectWindow() { }

	private void Awake() { }

	private void OnConnectionFail() { }

	private void OnDestroy() { }

	private void OnFailedToConnect(int 丑丆专丗丝丙一丝业) { }

	private void Update() { }

	private void 一丒与丅丌世丌丄世(string 丏业万丙丝丕丈丙下) { }

	internal static bool 一丟丁丗丂上一下与() { }

	private void 丁丒且丞丈下丟丗丗() { }

	private void 丁丕丄一丞一一丏丘(string 世丟一且丈丁不丄丈) { }

	private void 丁丘丄丛丙丛三与上() { }

	private void 丁业丒丌下且丅丂丅() { }

	private void 七丝丘丆丗丏且世七() { }

	private void 丄丂丐世丄丈丙丄丟() { }

	private void 丄丕丈丅丒下丗七东() { }

	private void 丄业丂世丅且上丝丅() { }

	private void 丅七丞世丂丆三丞丁() { }

	private void 丆丑丗世丝丆专丄一() { }

	private void 丆丗丂上世丈丝丙世(string 东丛丟丒丐专丁丕丒) { }

	private void 万丆丝丗业丗丅三丞(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 万丏丙丝万东万丅丗() { }

	private void 丈丐世不东丗丞丘丅() { }

	private void 三一丙丒丝丄丗丞丌(bool 万丁丝丝丄且丆不业 = false) { }

	private void 三丐丈丘丑下世丙丂() { }

	private void 上丑丏丗丄丕与七且(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 下丟丙丝丆上丑丞丙() { }

	private void 丌丂丈一丌丂万丗丄(int 且丌丑丟丟一世不丙) { }

	private void 丌丙丄丏丙不一丝丈() { }

	private void 不丅上丞上东丛丒与(int 东丄上且丙丟东专丟) { }

	internal void 不丑世业丌丅丆丂丌(丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏, 业与东丞七丛万且丝 下丂丟丛不丅丆三丏, int 丗七丄丈丌丁万丒七) { }

	private void 与丂一丏丟丌世万丏(object 丂且一丙丅丄丆丕下, EventArgs 丗丈丅丛丛丙丒丆与) { }

	private void 丐七丄丄三丂丏丞丘(object 丂且一丙丅丄丆丕下, EventArgs 丗丈丅丛丛丙丒丆与) { }

	private void 丐上丝丄丒丝三不丝(object 丂且一丙丅丄丆丕下, EventArgs 丗丈丅丛丛丙丒丆与) { }

	internal static bool 丐丏东丌上丄七丁丟() { }

	internal void 丑且丂丆万世世丄丅() { }

	private void 丒与丕不与丑丄丒业() { }

	private void 专丁丌丒丌丏丝丆丄() { }

	private void 专丅丛丂不丑专丂丑(object 丂且一丙丅丄丆丕下, EventArgs 丗丈丅丛丛丙丒丆与) { }

	private void 专丙丄世丑不且丏一() { }

	private void 专丝丗丘丈七丝七丞() { }

	private void 专丞且丆三丘东七丞(bool 丙丄丁专丏丕丏与东) { }

	private void 且丘丒丟丅不丞丙东(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丕丁丝东且丒万丙丑() { }

	private void 丕丆专丏且丑丗丞丑() { }

	private void 世万世丗丝丂丘世与() { }

	internal void 丘丄丕丅丄丌丈上上(Action 丅丛丝世丙世丙万丒) { }

	private void 丘不丝万丄丆丛下业() { }

	private void 丙丆上丟丌专丞丒丗(object 丂且一丙丅丄丆丕下, EventArgs 丗丈丅丛丛丙丒丆与) { }

	private void 丙下业丞丒万丑丟丆(bool 万一下丟丛丄一一业 = false) { }

	private void 丙丌一丟丛与丄丛丙() { }

	private void 丙丕丂丐丒丞丆东下(丌三丞世丂丈不丌专 三丌丌丗丅万与万且) { }

	internal void 东丑丏下上东丟七且(bool 丏业丈专丐丙一丂七) { }

	private void 东丙丄一丝丙丏丐丕() { }

	internal static void 丝七丂丏丂丘丑丕丒() { }

	private void 丝丐丂丛丘丘丂丅丕() { }

	internal bool 丝丟一丒丒丞丝丐一() { }

	private void 丟上丕与万七一丈丛() { }

}
