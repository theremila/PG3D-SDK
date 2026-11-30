//Type is in global namespace

public class PrivateGamesPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 东与丁且丏丝丈丄丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateGamesPanel <>4__this; //Field offset: 0x20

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
		public 东与丁且丏丝丈丄丌(int <>1__state) { }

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

	private static PrivateGamesPanel 丑丝丈下下下丁丗丒; //Field offset: 0x0
	[Header("Custom panel")]
	public GameObject customPanel; //Field offset: 0x20
	public SetHeadLabelText headCustomPanel; //Field offset: 0x28
	public UIScrollView scrollGames; //Field offset: 0x30
	public UIGrid gridGames; //Field offset: 0x38
	public UISprite fonGames; //Field offset: 0x40
	public Transform gridGamesTransform; //Field offset: 0x48
	public DisableObjectFromTimer gameIsfullLabel; //Field offset: 0x50
	public DisableObjectFromTimer incorrectPasswordLabel; //Field offset: 0x58
	public GameObject gameInfoItemPrefab; //Field offset: 0x60
	public GameObject showSearchPanelBtn; //Field offset: 0x68
	public GameObject chooseMapLabelSmall; //Field offset: 0x70
	public GameObject connectToWiFIInCustomLabel; //Field offset: 0x78
	public GameObject createRoomBtn; //Field offset: 0x80
	public UIButton createRoomUIBtn; //Field offset: 0x88
	public GameObject customizeBtn; //Field offset: 0x90
	public UIButton customizeUIBtn; //Field offset: 0x98
	public GameObject createCustomRoomBtn; //Field offset: 0xA0
	public UIButton createCustomRoomUIBtn; //Field offset: 0xA8
	public GameObject sharedBackButton; //Field offset: 0xB0
	[Header("Create panel")]
	public GameObject createPanel; //Field offset: 0xB8
	public UIInput nameServerInput; //Field offset: 0xC0
	public UIInput setPasswordInput; //Field offset: 0xC8
	public DisableObjectFromTimer nameAlreadyUsedLabel; //Field offset: 0xD0
	public GameObject goToCreateRoomBtn; //Field offset: 0xD8
	public GameObject connectToWiFIInCreateLabel; //Field offset: 0xE0
	public GameObject tryCreateRoomAgain; //Field offset: 0xE8
	[Header("Search panel")]
	public GameObject searchPanel; //Field offset: 0xF0
	public UIInput searchInput; //Field offset: 0xF8
	public GameObject searchBtn; //Field offset: 0x100
	[Header("Enter password")]
	public GameObject enterPasswordPanel; //Field offset: 0x108
	public UIInput enterPasswordInput; //Field offset: 0x110
	public GameObject joinRoomFromEnterPasswordBtn; //Field offset: 0x118
	[Header("Enter password custom room")]
	public GameObject enterPasswordCustomPanel; //Field offset: 0x120
	public UIInput enterPasswordCustomInput; //Field offset: 0x128
	public GameObject joinCustomRoomFromEnterPasswordBtn; //Field offset: 0x130
	[Header("Customize panel")]
	public GameObject customizePanel; //Field offset: 0x138
	private bool 丈丒丏七丈丅丏世七; //Field offset: 0x140
	private Vector3 丙丗万丛丛丙丐丑且; //Field offset: 0x144
	private string 一下丟丝丂下上丐丞; //Field offset: 0x150
	private string 丂丕丟丅业丐丛丒不; //Field offset: 0x158
	private 丏丑世丄东丘丌丙丙 丕丕丌丌丁丙丟世丌; //Field offset: 0x160
	private readonly List<丏丑世丄东丘丌丙丙> 且世丐丆丂东且万丘; //Field offset: 0x168
	public List<GameObject> gamesInfo; //Field offset: 0x170
	private string 下丌丕丌万上丒业业; //Field offset: 0x178
	private MapPreviewController 下丌上丐三万丆下丒; //Field offset: 0x180
	private IDisposable 丏丗丅三丌丏丏七丑; //Field offset: 0x188
	[SerializeField]
	private GameObject btnJoin; //Field offset: 0x190
	[SerializeField]
	private GameObject btnDownload; //Field offset: 0x198
	private int 丄丛丅丁丘三三丌丌; //Field offset: 0x1A0
	private int 丂丌丘丘丌专业丞丒; //Field offset: 0x1A4
	private float 丟下丂业专且丂丐三; //Field offset: 0x1A8
	private float 不丟丕丂丕丗七丂业; //Field offset: 0x1AC
	private float 与世东万丂丒丏东丒; //Field offset: 0x1B0
	private bool 丑丂丑与丙一丅一且; //Field offset: 0x1B4
	private float 丑丁世丙丏三丟东专; //Field offset: 0x1B8
	private Vector3 业业三丄丆丝丘丒丕; //Field offset: 0x1BC

	private ConnectSceneSelectMap 丐一一丌丐丘丂丐丏
	{
		private get { } //Length: 7
	}

	internal static PrivateGamesPanel 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 1168
	}

	public PrivateGamesPanel() { }

	public void BackButton() { }

	public void CopyRoomNameAndPassword() { }

	private void EnterPassInput() { }

	public void HandleCreateRoomBtnClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleDownloadBtn() { }

	public void HandleJoinRoomFromEnterPasswordBtnClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleSearchBtnClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void JoinToRoomPhoton(丏丑世丄东丘丌丙丙 丆丟丏丝下丐七业三) { }

	public void JoinToRoomPhotonAfterCheck() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnReceivedRoomListUpdate() { }

	public void SetRandomRoomName() { }

	private void Update() { }

	internal void UpdateFilteredRoomListInvoke() { }

	[CompilerGenerated]
	private void 一万丏丕专万丞丟丘() { }

	internal void 一不丝一与丁丐丛专() { }

	private void 万丂丕一丝万三丌丄(业与东丞七丛万且丝 下丂丟丛不丅丆三丏, int 丐下丝丁丁丏丆万丁, SceneInfo 丝丂丌丆丟七七丈三, bool 一丕丕丝丗不万三世, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null) { }

	internal void 丈丄丗上丘丏丑丘丘() { }

	private void 上丅丛一一一丝丕丟() { }

	private void 上业万丘丆业丑丝丝() { }

	private bool 下七丏丄丗丅丙七丆(int 世丈丝丝丗不专世丁, bool 丛世丑东丞一丟且丐 = false, bool 丐世丒丟丙且不不且 = false) { }

	private void 下与业上与丄丏丕上() { }

	private void 丌七丏上专丄下丒业() { }

	internal void 丌三丏与东一丒丟丘(MapPreviewController 东丂三丑不东一丛丙) { }

	[IteratorStateMachine(typeof(东与丁且丏丝丈丄丌))]
	private IEnumerator 丌东丗丟万丄丙世丟() { }

	private void 不丄丅丌不丌丞丙丅() { }

	private void 不丌下丆丄东丅丒丌(GameInfo 业丈下丈下丘丛七丟, int 丏丛七专三丕丆世一) { }

	internal void 不丒下且丌三丕下丕() { }

	internal static PrivateGamesPanel 丑下与丕一丈丅丁丛() { }

	private void 丑且丂丆万世世丄丅() { }

	private void 专丟与且丘业世万丘(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal void 丕一且三丒丒丙七万(bool 丞丟丟上七丗不下丐) { }

	private void 世丝丟不丅万三丄东(string 三丆与万丟业丐丝不) { }

	internal static bool 丙丑上丅丛不丐专丂(丏丑世丄东丘丌丙丙 丂丞丈丁业丐下三丕) { }

	private void 业东丒丁东丙世丟专(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丛万丁丟与业丁丂丑(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private ConnectSceneSelectMap 丛丐业丁不丑丛丕丅() { }

	private void 丝上万丝万丄下一世() { }

	private bool 丝东丅东专万专与丁() { }

	private void 丞三世专七丁丒丝丆() { }

	private void 丟世丅且不丗丅丕丁(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

}
