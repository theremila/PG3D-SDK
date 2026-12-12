//Type is in global namespace

internal sealed class SettingsController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static EventHandler<丏不丒丒丕业丝业丟> <>9__105_7; //Field offset: 0x8
		public static Action<BtnCategory> <>9__122_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丄丈丕三一业丘一下(object sender, 丏不丒丒丕业丝业丟 e) { }

		internal void 专不丘万丞丙丂丂丞(BtnCategory x) { }

	}

	internal class MusicItem
	{
		public string localizationKey; //Field offset: 0x10
		public string musicName; //Field offset: 0x18

		public MusicItem() { }

	}

	[CompilerGenerated]
	private sealed class 丏丏与万丈一丑丒万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丏丏与万丈一丑丒万(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 东丑下且丐专东东不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private 丟丕丘一丈丟世丈东 <>8__1; //Field offset: 0x20
		public SettingsController <>4__this; //Field offset: 0x28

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
		public 东丑下且丐专东东不(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丟丕丘一丈丟世丈东
	{
		public bool authenticationCompleted; //Field offset: 0x10
		public bool authenticationSuccessful; //Field offset: 0x11

		public 丟丕丘一丈丟世丈东() { }

		internal void 丞下丒丈丕丁万丒丌(bool success) { }

	}

	private const int 丐专专丙丁丗丁丌丄; //Field offset: 0x0
	private const string 丙丏下丂丞与下丘且; //Field offset: 0x0
	private const string 且丒丏丈业一一丅不; //Field offset: 0x0
	private const string 丏与下丙与丅丙丅丁; //Field offset: 0x0
	internal const string 丙且上丂丒丐不丕与; //Field offset: 0x0
	internal const string 万三东七丄丌且丒丗; //Field offset: 0x0
	private const string 丑丏丞上丟丈丟丞丌; //Field offset: 0x0
	private const string 世丅丙上不七与不丘; //Field offset: 0x0
	internal const int 丆丌丄丐丏丌世丄不; //Field offset: 0x0
	internal const int 丞世丏丏丑且丅万丗; //Field offset: 0x0
	internal const int 下业业专丒丆上丟东; //Field offset: 0x0
	internal const int 上丁丁业丌丌不与丟; //Field offset: 0x0
	internal const float 丑东丛丈丕丞丝丙下; //Field offset: 0x0
	internal const float 丑世丘上丌不业丕专; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丐丆业三丞与丗上丆; //Field offset: 0x0
	internal static bool 七世丌丒丟专不丁一; //Field offset: 0x8
	private bool 不且丄丙东丘业东世; //Field offset: 0x20
	[SerializeField]
	private CategoryButtonsController _tabButtonsController; //Field offset: 0x28
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x30
	private float 丐上丁丌丙丑上丕丌; //Field offset: 0x38
	private float 丞且万下丙不丐丂丂; //Field offset: 0x3C
	private float 与丒丝丌上丝丂丗一; //Field offset: 0x40
	private float 与三丗三丈丙下东丂; //Field offset: 0x44
	private float 丘丟丏丂丗丝不丞世; //Field offset: 0x48
	public UIButton backButton; //Field offset: 0x50
	public SettingsToggleButtons chatToggleButtons; //Field offset: 0x58
	public UIButton controlsButtonBR; //Field offset: 0x60
	public UIButton controlsButtonFPS; //Field offset: 0x68
	public UIButton controlsButtonFP; //Field offset: 0x70
	public GameObject controlsSettings; //Field offset: 0x78
	public UITable controlsTable; //Field offset: 0x80
	public int currentAudioIndex; //Field offset: 0x88
	public SettingsToggleButtons fps60ToggleButtons; //Field offset: 0x90
	public SettingsToggleButtons battleEmojiButtons; //Field offset: 0x98
	public Texture googlePlayServicesTexture; //Field offset: 0xA0
	public SettingsToggleButtons hideJumpAndShootButtons; //Field offset: 0xA8
	public SettingsToggleButtons invertCameraToggleButtons; //Field offset: 0xB0
	public SettingsToggleButtons inviteLocalToggleButton; //Field offset: 0xB8
	public SettingsToggleButtons inviteRemoteToogleButton; //Field offset: 0xC0
	public SettingsToggleButtons jump3dTouchToggleButtons; //Field offset: 0xC8
	public SettingsToggleButtons leftHandedToggleButtons; //Field offset: 0xD0
	public GameObject mainPanel; //Field offset: 0xD8
	[SerializeField]
	private List<MusicItem> musicList; //Field offset: 0xE0
	public UILabel musicName; //Field offset: 0xE8
	public SettingsToggleButtons musicToggleButtons; //Field offset: 0xF0
	public UISlider musicVolumeSlider; //Field offset: 0xF8
	public UIButton gamepadSettingsBtn; //Field offset: 0x100
	public UIButton nextAudio; //Field offset: 0x108
	public UISlider pressureSensitivitySlider; //Field offset: 0x110
	public UIButton prevAudio; //Field offset: 0x118
	public MainMenuHeroCamera rotateCamera; //Field offset: 0x120
	public GameObject secondsFireButtons; //Field offset: 0x128
	public UISlider sensitivitySliderBR; //Field offset: 0x130
	public UILabel sensitivitySliderBRLabel; //Field offset: 0x138
	public UISlider sensitivitySliderFPS; //Field offset: 0x140
	public UILabel sensitivitySliderFPSLabel; //Field offset: 0x148
	public SettingsToggleButtons tapticFeedbackToggleButtons; //Field offset: 0x150
	public SettingsToggleButtons shoot3dTouchToggleButtons; //Field offset: 0x158
	public UIButton signOutButton; //Field offset: 0x160
	public SettingsToggleButtons soundToggleButtons; //Field offset: 0x168
	public SettingsToggleButtons switchingWeaponsToggleButtons; //Field offset: 0x170
	public UIButton syncButton; //Field offset: 0x178
	public GameObject tapPanel; //Field offset: 0x180
	public GameObject swipePanel; //Field offset: 0x188
	public SettingsToggleButtons autoTargettingButton; //Field offset: 0x190
	public SettingsToggleButtons autoFireButton; //Field offset: 0x198
	public SettingsToggleButtons autoPickUpToggleButtons; //Field offset: 0x1A0
	public ButtonHandler socialButton; //Field offset: 0x1A8
	private Vector3 丞万丞丝丆丘不东丒; //Field offset: 0x1B0
	[SerializeField]
	private Vector3 jumpAndShootButtonsWithoutAutofirePosOffset; //Field offset: 0x1BC
	public GameObject useAutoShootButtons; //Field offset: 0x1C8
	public SettingsToggleButtons vehiclePedalsToggleButtons; //Field offset: 0x1D0
	public GameObject facebookConnectedSettings; //Field offset: 0x1D8
	public GameObject facebookDisconnectedSettings; //Field offset: 0x1E0
	public GameObject facebookConnectSettings; //Field offset: 0x1E8
	public GameObject facebookConnectSettingsLabel; //Field offset: 0x1F0
	public GameObject twitterConnectedSettings; //Field offset: 0x1F8
	public GameObject twitterDisconnectedSettings; //Field offset: 0x200
	public GameObject twitterConnectSettings; //Field offset: 0x208
	public GameObject twitterConnectSettingsLabel; //Field offset: 0x210
	public MainMenuFreePanel freePanel; //Field offset: 0x218
	private UIButton 一丂丕丟丛与与丟丁; //Field offset: 0x220

	internal static event Action 丐丆业三丞与丗上丆
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	private UIButton 一世丈丒业丝丆丗丑
	{
		private get { } //Length: 178
	}

	private static bool 丄世丒不与丆丂三一
	{
		private get { } //Length: 64
	}

	public bool 丙丘丛与丝东三业专
	{
		 get { } //Length: 132
	}

	public SettingsController() { }

	private void Awake() { }

	public bool get_BoomBoxExistFlag() { }

	public void NextAudio() { }

	public void OnClickAutoShoot() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void PrevAudio() { }

	private void Start() { }

	public void U_OpenUserCharacters() { }

	public void U_ShowPrivatePolicy() { }

	public void U_ShowTermsOfUse() { }

	private void Update() { }

	internal static void 一丆丞丆丛丈丐下丁(bool 丞丄丌世丛世世丒一, Action 万丒下丒且丌业万七 = null) { }

	private void 丁丙丒丘丏丆丂丈丕() { }

	internal void 丂丕七丞世三上万丂() { }

	[CompilerGenerated]
	private void 丂业丒丛世丞下不丑(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 丄万三丌七世下一丆(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	private void 丄丈丗丕丈丑丐丗与(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal static void 丄下丂三世专七七丈() { }

	[CompilerGenerated]
	private void 丄世丌丈丅与与丞丗(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 丅三丞丅万丙丕且丐(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	private void 丅世丛一丌丆丄三丁(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal static void 丆丂丆丂丈丈丙丕丈(bool 丞丄丌世丛世世丒一, Action 万丒下丒且丌业万七 = null) { }

	private void 万丆丙丗七世丅世丟(string 丕丆与丙丐丑丄丁且, string 丞丟丙丅下万丒丙七) { }

	internal static void 三三丅丄丘业丝丛东(bool 丞丄丌世丛世世丒一, Action 万丒下丒且丌业万七 = null) { }

	[CompilerGenerated]
	private void 上万丆业丟世专丝万(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	private static bool 下世丝丘与丞丁丐丄() { }

	internal static void 丌丞丅七不七丙且丒(bool 下丂上丂三一万下与, Action 丗丕与业丌三丕专丈 = null) { }

	private void 与丕丁且丏丕丄万丞() { }

	internal static void 丏丈业东上丛丛丂丙() { }

	[CompilerGenerated]
	private void 丏丑丏丝不丙不丟丁(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	internal void 丏丟丘丞与与丑丞丞() { }

	[CompilerGenerated]
	private void 丐丁丈丏丑丞业丘七(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	internal static void 丐且三丝丙丈丟世丘(bool 丞丄丌世丛世世丒一, Action 万丒下丒且丌业万七 = null) { }

	[CompilerGenerated]
	internal static void 丑丅丟丁与且丟东丂(Action 丞丟丙丅下万丒丙七) { }

	private void 丑丈专丂丗丛丏与世(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丑丕丗丐下丒与丝丒(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[IteratorStateMachine(typeof(丏丏与万丈一丑丒万))]
	private static IEnumerator 丒七丙丅丈丁丞丏一() { }

	private UIButton 专丘上丄下业一丗万() { }

	private void 丗丐丟丛丂万丄专丟(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 且丁丝世丗丏丗丙一() { }

	internal static void 且丄东专丄丅丆东七() { }

	[CompilerGenerated]
	private void 且万丞丏丕东丁东丒(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[IteratorStateMachine(typeof(东丑下且丐专东东不))]
	private IEnumerator 且丛丌业丝一丕丂万() { }

	[CompilerGenerated]
	private void 世丂丂且与丅丌与下() { }

	[CompilerGenerated]
	private void 世丂丟丒三丑东三世(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	internal static void 世丞丌一丒丐丈丆丗(Action 丞丟丙丅下万丒丙七) { }

	internal static void 丘三丈一东丌下丝丅(bool 丞丄丌世丛世世丒一, Action 万丒下丒且丌业万七 = null) { }

	[CompilerGenerated]
	private void 丘丌丂丂丁丄七丁丌(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 丘丙且丕世丈丘丞丅(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	private void 丙丄上丗丗丅丄丁丑(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丙丑上上且业且丌一() { }

	[CompilerGenerated]
	private void 丙丕丅不不专丙与丆(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 业丘七上下丁上与丁(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 业丟业丈世七丄丄丛(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 丛丁与丁丞丝万丗丁(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 丝七丕丄丙丑丙万丗(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丝一丒丙丕丄一丙丙) { }

	private void 丝丑丗丅丅丏七下东(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal static void 丝丘丏丕丗一丅专万(bool 丞丄丌世丛世世丒一, Action 万丒下丒且丌业万七 = null) { }

}
