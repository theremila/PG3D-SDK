//Type is in global namespace

public sealed class MapPreviewController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HashSet`1<与丁东一丛丕不丄丞>> <>9__85_0; //Field offset: 0x8
		public static Func<UILabel, GameObject> <>9__90_0; //Field offset: 0x10
		public static Func<HintObject, HintItem> <>9__95_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal HintItem 三下丝丘世丌丆丁不(HintObject x) { }

		internal HashSet<与丁东一丛丕不丄丞> 丏世丏丁丄上且丄世() { }

		internal GameObject 丟丂丞万丆丒三不且(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丆下丆丌业上不且且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float tm; //Field offset: 0x20
		private float <startTime>5__2; //Field offset: 0x24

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
		public 丆下丆丌业上不且且(int <>1__state) { }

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

	private readonly String[] 与不丐丐上丑与万下; //Field offset: 0x20
	public SceneInfo curSceneInfo; //Field offset: 0x28
	public UILabel NameMapLbl; //Field offset: 0x30
	public UILabel GameModeLabel; //Field offset: 0x38
	public UILabel DescriptionLabel; //Field offset: 0x40
	public UILabel SizeMapLabel; //Field offset: 0x48
	public UILabel popularityLabel; //Field offset: 0x50
	public UISprite popularitySprite; //Field offset: 0x58
	public GameObject premium; //Field offset: 0x60
	public GameObject milee; //Field offset: 0x68
	public GameObject dater; //Field offset: 0x70
	public GameObject arcade; //Field offset: 0x78
	public GameObject single; //Field offset: 0x80
	public GameObject team; //Field offset: 0x88
	public GameObject newMap; //Field offset: 0x90
	public int mapID; //Field offset: 0x98
	public string sceneMapName; //Field offset: 0xA0
	public UITexture mapPreviewTexture; //Field offset: 0xA8
	public GameObject bottomPanel; //Field offset: 0xB0
	[Header("Brawl event container")]
	public GameObject eventContainerDefault; //Field offset: 0xB8
	public GameObject eventContainerRating; //Field offset: 0xC0
	public UILabel eventTime; //Field offset: 0xC8
	public UITable eventTimeTable; //Field offset: 0xD0
	public UILabel eventTimeForRating; //Field offset: 0xD8
	public GameObject eventDarkMask; //Field offset: 0xE0
	[Header("Tourment event container")]
	[SerializeField]
	internal GameObject eventContainerTournament; //Field offset: 0xE8
	[SerializeField]
	internal UILabel tournamentEventTime; //Field offset: 0xF0
	[SerializeField]
	internal GameObject eventTournamentDarkMask; //Field offset: 0xF8
	public GameObject topTimerContainer; //Field offset: 0x100
	public UILabel topTimer; //Field offset: 0x108
	public GameObject minigamesContainer; //Field offset: 0x110
	public UITexture[] minigamesRatingStars; //Field offset: 0x118
	public GameObject flagCaptureIcon; //Field offset: 0x120
	public GameObject capturePointsIcon; //Field offset: 0x128
	public GameObject teamDuelIcon; //Field offset: 0x130
	public GameObject duelIcon; //Field offset: 0x138
	public GameObject deathmatchIcon; //Field offset: 0x140
	public GameObject teamFightIcon; //Field offset: 0x148
	public GameObject siegeIcon; //Field offset: 0x150
	public Transform captureIconEventPosition; //Field offset: 0x158
	public Transform captureIconNormalPosition; //Field offset: 0x160
	public GameObject clanWarIconObject; //Field offset: 0x168
	public Transform hintPointLeft; //Field offset: 0x170
	public Transform hintPointCenter; //Field offset: 0x178
	public Transform hintPointRight; //Field offset: 0x180
	internal int 丕三上丞丕万丆一丝; //Field offset: 0x188
	private MyCenterOnChild 七一丟不丑上丟丙丟; //Field offset: 0x190
	public bool squadMode; //Field offset: 0x198
	internal 世不上丒丈丅三丄丛 丝下丕丕上丌上七七; //Field offset: 0x1A0
	public LockerSquadButton Locker; //Field offset: 0x1A8
	internal bool 不丛七下与丁丂下下; //Field offset: 0x1B0
	private bool 丁丑专丙专丞业丕丛; //Field offset: 0x1B1
	internal 与丁东一丛丕不丄丞 丝丄丈丒丏与与丈丌; //Field offset: 0x1B4
	internal 与丁东一丛丕不丄丞 丛丑丄丑丞丆丕丛丂; //Field offset: 0x1B8
	[SerializeField]
	private GameObject sizeMapContainer; //Field offset: 0x1C0
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private int _ratingVal; //Field offset: 0x1C8
	internal 丄丌丈丄丘与业丕丄 丑丘丈丞丈丒上丏丗; //Field offset: 0x1D0
	public SetHeadLabelText timeLeftLabel; //Field offset: 0x1D8
	[SerializeField]
	internal GameObject rotationGameModeContainer; //Field offset: 0x1E0
	[SerializeField]
	internal GameObject rotationGameModeNotAvalible; //Field offset: 0x1E8
	[SerializeField]
	internal UITable rotationGameModeNowNotAvalible; //Field offset: 0x1F0
	[SerializeField]
	internal TimerUI rotationGameModeTimer; //Field offset: 0x1F8
	public AssetBundlesStateMonitorView monitorView; //Field offset: 0x200
	private bool 丂三丈丘万丕丗业丕; //Field offset: 0x208
	private 丝丁丐世上丟下丁丙 下专丅东丛不丞丝丝; //Field offset: 0x210
	private bool 业与丘丗与丑丑丛丞; //Field offset: 0x218

	private int 丄且下与丏不丆丈丁
	{
		private get { } //Length: 7
		private set { } //Length: 366
	}

	public MapPreviewController() { }

	[IteratorStateMachine(typeof(丆下丆丌业上不且且))]
	public IEnumerator MyWaitForSeconds(float 丏一且世不丟三丒东) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetLockerObjects() { }

	public void SetMapPreviewTitle() { }

	private void Start() { }

	public void ToggleValueChange(bool 丞丟丙丅下万丒丙七) { }

	public void TurnOffLabels() { }

	public void Update() { }

	internal void 七专不业丗丝三丂且(string 丂与丙丂丐丒七三一) { }

	private void 丄丕丁丑丁不世丑丟() { }

	private int 丅三与丏万三丆与上() { }

	private void 丈万丞东丒上万东丅(int 丞丟丙丅下万丒丙七) { }

	internal void 不丙且丌丝丝丑丂丗(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	private void 丐万丅下下丗丒世丝() { }

	internal void 丐且世万丏世丘一丌(与丁东一丛丕不丄丞 丛丑丄丑丞丆丕丛丂, SceneInfo 东世丄业专丟下丘丕, bool 万丅丈业丟丞丐丏三, 世不上丒丈丅三丄丛 不七丕不丄丒丟业丆 = null) { }

	internal void 丐东三上丙丄不丑丅(与丁东一丛丕不丄丞 丛丑丄丑丞丆丕丛丂, Texture 丛不丙不丌丂丗丗丕) { }

	internal void 专东丈丕丑丑丒下丐(SceneInfo 丗东丏丟丕丗丛丛丒) { }

	internal void 专丟东七世世一七丄() { }

	internal void 丗三三丝丈丛丛丑丑(与丁东一丛丕不丄丞 丛丑丄丑丞丆丕丛丂, Texture 丂三丈丅丂万上丏丏) { }

	private void 丘丑丟世丛丐丁世丕(bool 且丗丑丁万不不丐上) { }

	internal void 丙与且丁丘丟丅丙丒() { }

	private void 业丑世丆下丝丒丄丁() { }

	internal void 丛丁丈丂丝丛上丙丒() { }

	internal void 丛丑万七上丟丆专丆() { }

	internal void 东丂与丙丌丆丙专与(与丁东一丛丕不丄丞 丛丑丄丑丞丆丕丛丂, SceneInfo 东世丄业专丟下丘丕) { }

	internal void 东丒丁丂不丕东与丂() { }

	private void 丞丄与丕丄东丛丞七() { }

	internal void 丟丒丂丅丘丘一丞丂() { }

}
