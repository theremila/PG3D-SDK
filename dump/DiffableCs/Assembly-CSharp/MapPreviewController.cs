//Type is in global namespace

public sealed class MapPreviewController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HashSet`1<业与东丞七丛万且丝>> <>9__85_0; //Field offset: 0x8
		public static Func<UILabel, GameObject> <>9__90_0; //Field offset: 0x10
		public static Func<HintObject, HintItem> <>9__95_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal HintItem 丄丁丅七丌丂丏丒丁(HintObject x) { }

		internal GameObject 丏下丅不丒专丘且丝(UILabel x) { }

		internal HashSet<业与东丞七丛万且丝> 业世东业丆丌丝下世() { }

	}

	[CompilerGenerated]
	private sealed class 万与丅丄丗世与上丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万与丅丄丗世与上丏(int <>1__state) { }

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

	private readonly String[] 丕丁丐七业丏且丈与; //Field offset: 0x20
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
	internal int 东丗与丅丞丞丑七专; //Field offset: 0x188
	private MyCenterOnChild 丘丕上丅丙丟与东丈; //Field offset: 0x190
	public bool squadMode; //Field offset: 0x198
	internal 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏; //Field offset: 0x1A0
	public LockerSquadButton Locker; //Field offset: 0x1A8
	internal bool 丝业丒不且丄一丁丐; //Field offset: 0x1B0
	private bool 世丝丐丏丗三下丐万; //Field offset: 0x1B1
	internal 业与东丞七丛万且丝 丘一丑丙丙丗一一丙; //Field offset: 0x1B4
	internal 业与东丞七丛万且丝 下丂丟丛不丅丆三丏; //Field offset: 0x1B8
	[SerializeField]
	private GameObject sizeMapContainer; //Field offset: 0x1C0
	[SerializeField]
	[七世与丄专丌丁七东]
	private int _ratingVal; //Field offset: 0x1C8
	internal 丂丟丟一七丄丌且丘 丌世下丁丄丟丄一丕; //Field offset: 0x1D0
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
	private bool 丄丏丒丁丂丘丆丅丗; //Field offset: 0x208
	private 专丟丝且丅东丈一丂 上与丁丗世专七丒世; //Field offset: 0x210
	private bool 丌上上且万丌丆丗且; //Field offset: 0x218

	private int 丕丆丆丝丝万丟三丕
	{
		private get { } //Length: 7
		private set { } //Length: 366
	}

	public MapPreviewController() { }

	[IteratorStateMachine(typeof(万与丅丄丗世与上丏))]
	public IEnumerator MyWaitForSeconds(float 业丑丈丑专万万丛丕) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetLockerObjects() { }

	public void SetMapPreviewTitle() { }

	private void Start() { }

	public void ToggleValueChange(bool 丞丟丟上七丗不下丐) { }

	public void TurnOffLabels() { }

	public void Update() { }

	private int 一丑丅与不下世上丟() { }

	private void 丁丙一丄丙一丟万三() { }

	private void 丈下世丁下业一一丗(int 丞丟丟上七丗不下丐) { }

	internal void 丈丝七七且世一丘七() { }

	internal void 上世且丘丘丟丌世丄() { }

	internal void 上东丑丗丆丁不万世() { }

	private void 下丞丞丞丞丒且丟丏(bool 丆专丆七丛丁丆万丂) { }

	internal void 丏与且丁且丌丂丅丝(SceneInfo 丏丞丞丑与与七丂不) { }

	internal void 丐三丟丘丏不丙丛七(业与东丞七丛万且丝 下丂丟丛不丅丆三丏, SceneInfo 丝丂丌丆丟七七丈三) { }

	internal void 丒下万丌丝丒丅东丐() { }

	private void 且不七世丅丛且万与() { }

	internal void 丘丙下丄丌业专上丗(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal void 业丁丞上丅丕专三丄(业与东丞七丛万且丝 下丂丟丛不丅丆三丏, SceneInfo 丝丂丌丆丟七七丈三, bool 一丕丕丝丗不万三世, 丂丐丒专丗不丛不不 丂丂不丁丙世丕丏丞 = null) { }

	internal void 丛丏丙七丝丛丆丙丌(业与东丞七丛万且丝 下丂丟丛不丅丆三丏, Texture 丐不丗丂东与业丁与) { }

	private void 东与丌丘丗丙丁丙丈() { }

	internal void 丝专丞下专丕丆丑丒(string 东一丄丕丞丘七丝与) { }

	internal void 丝丞丙世不上丆丕与() { }

	internal void 丞丘丐丘下丕世丂丏() { }

	internal void 丟丘东丞丏三三丄丗(业与东丞七丛万且丝 下丂丟丛不丅丆三丏, Texture 丟一且丛丁丘世丛丈) { }

	private void 丟丞丁丆上丑丌世世() { }

}
