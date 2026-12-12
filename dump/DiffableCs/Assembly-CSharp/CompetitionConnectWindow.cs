//Type is in global namespace

internal sealed class CompetitionConnectWindow : MonoBehaviour
{
	private enum 丏丏丁不下专且丆东 : int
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

	private enum 丞丑丌丕丏丐上七世 : byte
	{
		completed = 0,
		dialog = 1,
		waiting = 2,
	}

	private static bool 下世丙丛丟丂下业丑; //Field offset: 0x0
	private static 丞丑丌丕丏丐上七世 七丈不丒丅丂丆丈下; //Field offset: 0x1
	private static string 世业与不丞丒丝丑世; //Field offset: 0x8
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
	private 丏丏丁不下专且丆东 丟丛丁丄一丗东七丁; //Field offset: 0xF8
	private 丏丏丁不下专且丆东 丌丒丟丛丑三丞丐丂; //Field offset: 0xFC
	private 丏丏丁不下专且丆东 丄且丌不一丅东丗丟; //Field offset: 0x100
	private float 丛东业且上专上七且; //Field offset: 0x104
	private bool 丛丞东一丝丗东丌业; //Field offset: 0x108
	private int 不丁七三与不不专不; //Field offset: 0x10C
	private Action 丞丂丑丙与丞丅东且; //Field offset: 0x110
	private bool 万一丐丒丟丐专丝丗; //Field offset: 0x118
	private bool 与与丘丆七丕丄丞丅; //Field offset: 0x119
	private IDisposable 丕三丁丗上丁万万丕; //Field offset: 0x120
	private 丆丟一世专丝丒丕丂 丟丒丌丘与丄丈且上; //Field offset: 0x128
	private 丆丒且丆丕且与丝世 三丆丄与三丄世丘与; //Field offset: 0x130
	private 世不上丒丈丅三丄丛 丝下丕丕上丌上七七; //Field offset: 0x138
	private int 丁丆不丛下丘丑三与; //Field offset: 0x140
	private 与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑; //Field offset: 0x144

	internal static bool 丁丞业丝丛丟专丆丐
	{
		internal get { } //Length: 78
	}

	internal static bool 丞丌业丐丑丏与且丘
	{
		internal get { } //Length: 82
	}

	private static CompetitionConnectWindow() { }

	public CompetitionConnectWindow() { }

	private void Awake() { }

	private void OnConnectionFail() { }

	private void OnDestroy() { }

	private void OnFailedToConnect(int 万丈且不世业不丌丕) { }

	private void Update() { }

	private void 一丛丞丁丅丂丘业丞(bool 业且业且三丕丝丁丛) { }

	private void 丁专丆丆丞一丛丞丏(string 上专丞丟丈世世下专) { }

	private void 丁丙丕丁丗业东丂丑() { }

	private void 丂丆一丝东世丏丒专() { }

	private void 丂丛下丌与丕丈丁丝(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 七七丒东丞丌下与丈() { }

	private void 七七丘丐丄丘不不世() { }

	private void 丄丕下丗东与丄丐丕() { }

	private void 丄丕丒且丅丏三且世() { }

	private void 丄丙丅且丗丗丌七丏(object 丑丝东不且丂七且丞, EventArgs 丁上一与一业丑丗不) { }

	private void 丅三丄丐丆丘丌七丞(string 丙丟丆丕丅丐丛七丈) { }

	internal void 丅三丏丂且丘丒丁丘() { }

	internal bool 丅丏丛丆丁丗万丆万() { }

	private void 丆下丄丈丅丂且一丟() { }

	private void 丆专丌丅专上上不丒() { }

	internal static bool 丆丝业专业丈丐三东() { }

	private void 万七丙丂业丄丄丘万() { }

	private void 丈丄业专丗世丝且丗() { }

	private void 丈丄丝与丒丒丗丝丂() { }

	private void 丈与专不丁丙万一丛(object 丑丝东不且丂七且丞, EventArgs 丁上一与一业丑丗不) { }

	private void 丈专上丌丏专东东丐(string 丑丒丌下不丙丟丅不) { }

	private void 三丅丁东丄与丘万世() { }

	private void 下下丛丟丕丕丟丑丌() { }

	private void 丌丂下丙丄丄丒专丈(object 丑丝东不且丂七且丞, EventArgs 丁上一与一业丑丗不) { }

	internal void 丌丅丏万三丂业专一(Action 丐东丞丛且丕不业丈) { }

	private void 丌丏丁三与一万丑上(int 丗丟世下不不丂丄丁) { }

	private void 丌丛不丒丝丏丄丂丙(丏丏丁不下专且丆东 上丕丆世丁三世丘丙) { }

	private void 不一丒丐专丐丏丟丒() { }

	internal void 不丒丙丘不丌丕丒丗(bool 丝业丘上丑丁丘丅丛) { }

	private void 不丞丁丈丌丈丕东丐(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 与与东东丆业丁万专() { }

	private void 丏业世丏丌丐与丁万() { }

	private void 丑丝丗丛丈且丄三丟() { }

	private void 丒丏一丛万丌三丐丁() { }

	internal static void 专世丟三丄丙世下三() { }

	private void 丗与丌丝下丕丙丒丕(int 与丘不丟丅丈丅丆一) { }

	private void 丗丐且万丑丑丗丄一() { }

	private void 丗世丅一丈东丟丞世(object 丑丝东不且丂七且丞, EventArgs 丁上一与一业丑丗不) { }

	private void 且丙丏丄世丝丞丝七(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丕丒丈丆丐丁丞世上() { }

	internal void 丕丒丙丆不七丒丟丑(世不上丒丈丅三丄丛 丝下丕丕上丌上七七, 与丁东一丛丕不丄丞 丛丑丄丑丞丆丕丛丂, int 丁丆不丛下丘丑三与) { }

	private void 世专丐丏丁丂丁丑丑() { }

	internal static bool 丘丈丙丌丁丘且丈丛() { }

	private void 丙三上下丕一一丈丛(object 丑丝东不且丂七且丞, EventArgs 丁上一与一业丑丗不) { }

	private void 业丁丂丄丘丛且不丄(bool 七丗不丑丈丘丞丅丄 = false) { }

	private void 业不专丕丏丗业丐丙() { }

	private void 业丏丙丟东丝专业上() { }

	private void 丛丑丝一东丘丕下东() { }

	private void 丛且丅东下上不与丟() { }

	private void 东丗丏与世上丅丈丏(bool 东东丟且丝丁不专丆 = false) { }

	private void 丟且专丏丄丌丘世丂() { }

}
