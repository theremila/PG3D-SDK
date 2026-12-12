//Type is in global namespace

public class PrivateGamesPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆下丕且一丕丙丄丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆下丕且一丕丙丄丄(int <>1__state) { }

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

	private static PrivateGamesPanel 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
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
	private bool 七丅丂下丌与丑三一; //Field offset: 0x140
	private Vector3 丞万上丙丆世丞下丞; //Field offset: 0x144
	private string 专丝丆丁丈不丁丝三; //Field offset: 0x150
	private string 丁丛丑丏业东丌丄七; //Field offset: 0x158
	private 丙东丐不丘丝丂丞上 丕丅丘丙丕丘丄东不; //Field offset: 0x160
	private readonly List<丙东丐不丘丝丂丞上> 不丏业丄丟丛丘丕丐; //Field offset: 0x168
	public List<GameObject> gamesInfo; //Field offset: 0x170
	private string 丑丝丌丄丂丁三业七; //Field offset: 0x178
	private MapPreviewController 世丄一丒丑丌世丕丕; //Field offset: 0x180
	private IDisposable 丐丅丟一七丅一丄七; //Field offset: 0x188
	[SerializeField]
	private GameObject btnJoin; //Field offset: 0x190
	[SerializeField]
	private GameObject btnDownload; //Field offset: 0x198
	private int 丗丝丆丝丝七与丈丁; //Field offset: 0x1A0
	private int 东丌专丛下东丌三丏; //Field offset: 0x1A4
	private float 丈不丄三七丑不丁丌; //Field offset: 0x1A8
	private float 丛丝丕世丅一丟万万; //Field offset: 0x1AC
	private float 丗万丙世丞业丝不且; //Field offset: 0x1B0
	private bool 专七三丝丑丕丏专丌; //Field offset: 0x1B4
	private float 东丗且与丟丁万丆丐; //Field offset: 0x1B8
	private Vector3 丁丂三上丏专丞世丛; //Field offset: 0x1BC

	private ConnectSceneSelectMap 丆丛与不万三七丏丕
	{
		private get { } //Length: 7
	}

	internal static PrivateGamesPanel 丑一三丏不丞上丅万
	{
		internal get { } //Length: 1168
	}

	public PrivateGamesPanel() { }

	public void BackButton() { }

	public void CopyRoomNameAndPassword() { }

	private void EnterPassInput() { }

	public void HandleCreateRoomBtnClicked(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	public void HandleDownloadBtn() { }

	public void HandleJoinRoomFromEnterPasswordBtnClicked(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	public void HandleSearchBtnClicked(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	public void JoinToRoomPhoton(丙东丐不丘丝丂丞上 丁下专丐丘七丗丛三) { }

	public void JoinToRoomPhotonAfterCheck() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnReceivedRoomListUpdate() { }

	public void SetRandomRoomName() { }

	private void Update() { }

	internal void UpdateFilteredRoomListInvoke() { }

	private void 一三七一丆丛丟上丟(string 不丁世丝丏专丈丕丘) { }

	private void 丁上丙七不丈丁七丗() { }

	private void 丂三丁丗丘丛与下丁() { }

	private void 丅三丏丂且丘丒丁丘() { }

	private void 丅丏一丕丗丟世七丄(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 万丝丟丕丑业业世丙(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal void 丈世丈丌丈一丄一丙() { }

	internal void 三丂丈上且丛丟东丏(bool 丞丟丙丅下万丒丙七) { }

	private void 下世丕丌三万下丒丈() { }

	internal static PrivateGamesPanel 丌丗丆丌不丑丝世下() { }

	[IteratorStateMachine(typeof(丆下丕且一丕丙丄丄))]
	private IEnumerator 不上丁上丈与且上丞() { }

	private void 不丗丗丅三丝丄世专(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal void 与丝专丄丄丐丈丙下(MapPreviewController 丐且丈丑丏丌专丂不) { }

	private bool 丏丆丞不且丄不丝丏() { }

	[CompilerGenerated]
	private void 丐丌丘丏丗丝且丞丏() { }

	internal void 专世且三丟世丑丕七() { }

	private void 专丟丟丙丁丑丏下专() { }

	private void 丕丒与丏丑丌丄世丆(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丕丘东丑丌丄丅丟丐() { }

	private bool 丕丞上东丌万东丏万(int 丝丐丟丄不丏丛下丞, bool 东丕丝下丄下丞七万 = false, bool 三丅丗三丂且丑丄丅 = false) { }

	private void 世与下专丟丒丑东丙() { }

	private ConnectSceneSelectMap 丘丆业丘丏丝丂世丟() { }

	private void 丙业下丂不丗专丆万(与丁东一丛丕不丄丞 丛丑丄丑丞丆丕丛丂, int 丗丞丏与万业丘专业, SceneInfo 东世丄业专丟下丘丕, bool 万丅丈业丟丞丐丏三, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七 = null) { }

	private void 丛丏丙与丕业丙丅丈(GameInfo 丁丆不业丙丄丞丏万, int 东三丑丗丟丟丑丘与) { }

	internal void 东丐丐且三丆丅丄万() { }

	private void 丞丌不下丈丑七丘丑() { }

	internal static bool 丟丏世丅七一七东丅(丙东丐不丘丝丂丞上 丌不丈丑七丁丘三丅) { }

}
