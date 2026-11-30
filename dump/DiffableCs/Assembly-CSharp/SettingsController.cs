//Type is in global namespace

internal sealed class SettingsController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static EventHandler<丏一下丙三专东上上> <>9__105_7; //Field offset: 0x8
		public static Action<BtnCategory> <>9__122_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 下丂丆丁丈丟丁丐丗(object sender, 丏一下丙三专东上上 e) { }

		internal void 丛丕上丏七丛丕丛丐(BtnCategory x) { }

	}

	internal class MusicItem
	{
		public string localizationKey; //Field offset: 0x10
		public string musicName; //Field offset: 0x18

		public MusicItem() { }

	}

	[CompilerGenerated]
	private sealed class 丂丁东丗且丁丅丝丅
	{
		public bool authenticationCompleted; //Field offset: 0x10
		public bool authenticationSuccessful; //Field offset: 0x11

		public 丂丁东丗且丁丅丝丅() { }

		internal void 上专丕丘丂上丟丛丁(bool success) { }

	}

	[CompilerGenerated]
	private sealed class 不丌丄丈万上丙丕丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 不丌丄丈万上丙丕丈(int <>1__state) { }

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
	private sealed class 丘丅且万丙东丂丆丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private 丂丁东丗且丁丅丝丅 <>8__1; //Field offset: 0x20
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
		public 丘丅且万丙东丂丆丂(int <>1__state) { }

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

	private const int 万且七专上不丞丌丌; //Field offset: 0x0
	private const string 上东丄东且丁一世一; //Field offset: 0x0
	private const string 七上世业与三七丟丒; //Field offset: 0x0
	private const string 不丟上下丝七下东不; //Field offset: 0x0
	internal const string 丌丟丛丈丒且不专不; //Field offset: 0x0
	internal const string 七世不专万不万丂丗; //Field offset: 0x0
	private const string 丁丙东一不下丛万世; //Field offset: 0x0
	private const string 丐丟丅上丌丛丑丌丗; //Field offset: 0x0
	internal const int 丆丆丌丞丁丆丒与东; //Field offset: 0x0
	internal const int 丙业丑丑丟丗丅丑上; //Field offset: 0x0
	internal const int 丂丕一丘丂丌三丁一; //Field offset: 0x0
	internal const int 丌且丐丟与丛丈丅丒; //Field offset: 0x0
	internal const float 专丅丒丁丒不不丛三; //Field offset: 0x0
	internal const float 丅专丐丂业丙丁下七; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丝业丌丅丒丒丝丈丄; //Field offset: 0x0
	internal static bool 与丒不下专专丂东丛; //Field offset: 0x8
	private bool 丙丅丘东不丆丐且丈; //Field offset: 0x20
	[SerializeField]
	private CategoryButtonsController _tabButtonsController; //Field offset: 0x28
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x30
	private float 丏丅丆丈丏丘丅丆丅; //Field offset: 0x38
	private float 丄丆世丌与业下丗丝; //Field offset: 0x3C
	private float 不丗丘丛丏丟丏丞丒; //Field offset: 0x40
	private float 东丕丐丁万丁万专丑; //Field offset: 0x44
	private float 丙丐丁丆与丁丞上丒; //Field offset: 0x48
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
	private Vector3 且丞丞且不丞丑三一; //Field offset: 0x1B0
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
	private UIButton 丂专丆上丘且上专专; //Field offset: 0x220

	internal static event Action 丝业丌丅丒丒丝丈丄
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	private UIButton 丁丞丅不丒丆丕丏丑
	{
		private get { } //Length: 178
	}

	private static bool 丕丄丌丟丘丙丞上丂
	{
		private get { } //Length: 64
	}

	public bool 丝万上下且丙丟下且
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

	[CompilerGenerated]
	private void 一与业丑丟丑万一丐(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 七丌万丝丈三丞丕丗(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	private void 七丝丈丘丄专丟丐丆(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal static void 丄世丂万丘丟丝东丛(bool 且且丏丈丟专不丝下, Action 丅丒万丁专丁丑世丂 = null) { }

	[CompilerGenerated]
	private void 丄世七丙丕三业丂一(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	private void 丄丝丂丝丂丙丟一丌() { }

	internal static void 丅上世丁下专丙丝丐() { }

	[CompilerGenerated]
	internal static void 丅丘一下三业业一丕(Action 丞丟丟上七丗不下丐) { }

	internal void 万与丙丘丛丘世丈丏() { }

	private void 万丕丕丕七丗丂业一(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal static void 万丝丑丌丗丞一丅丄() { }

	internal static void 丈下一丟专丒上丆丕(bool 且且丏丈丟专不丝下, Action 丅丒万丁专丁丑世丂 = null) { }

	private void 丈丏丆丘世丁丘丘丟(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 三丝与丛且丘丁丗丘() { }

	internal static void 上丝丙丌丏世丌丝丕(bool 且且丏丈丟专不丝下, Action 丅丒万丁专丁丑世丂 = null) { }

	internal static void 下丅丝上丆不下丝不(bool 且且丏丈丟专不丝下, Action 丅丒万丁专丁丑世丂 = null) { }

	internal static void 下丏丘下丑丂丙丑万() { }

	[CompilerGenerated]
	private void 丌丆七下丁专丌丗丛(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	[IteratorStateMachine(typeof(不丌丄丈万上丙丕丈))]
	private static IEnumerator 不丈丞一丘丕不七丌() { }

	[CompilerGenerated]
	private void 不上与丙上丄与且世(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	private static bool 不丌世丘丂丅丕丙专() { }

	[CompilerGenerated]
	internal static void 与丆世丅丗一丟万丏(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 与下下世丈丕业东丌(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	private void 丏丆丝世丑专丙丁丟(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 丏且丐一丟丑不丘丐(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 丏丕丞业业三万丆丐(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	private void 丏丝东丈丙业且丐丝(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private UIButton 丐丒业丒上三丕丟丏() { }

	[CompilerGenerated]
	private void 丑七业丈丄丛丐丛丗(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	internal static void 丑丆丈丙不东万万下(bool 且且丏丈丟专不丝下, Action 丅丒万丁专丁丑世丂 = null) { }

	[CompilerGenerated]
	private void 丒丝世七三七七丁不(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	private void 丗丁丞丟且三不丕丝(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 且丁与三丏三丅上丘() { }

	[CompilerGenerated]
	private void 且丄丅丅与丙且专丟(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 且东七专一丞业丅不(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	internal static void 丘丌专丏不丛万丛东(bool 一丆万丟丒丕丄且下, Action 丘上丅丐丌丐专丝丟 = null) { }

	private void 丙上与丈丞丕丈与丒(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 业三丆丌不业不东丗() { }

	[IteratorStateMachine(typeof(丘丅且万丙东丂丆丂))]
	private IEnumerator 业丑丂丑业且下丅一() { }

	internal void 业丙七丛东丆丞专丁() { }

	[CompilerGenerated]
	private void 业丞丐且丅一丅丞与(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 丛丁丛丒丌丌丞三万(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	private void 丛丕丙丅丅丈丘东专(string 丗丌世与丁丈与丛专, string 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 东丏一丌丞且世丟丗(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

	internal static void 丝丂七世丆丞丅下七(bool 且且丏丈丟专不丝下, Action 丅丒万丁专丁丑世丂 = null) { }

	private void 丞丂丗且东丈上丑丘() { }

	[CompilerGenerated]
	private void 丞世丟且丘丌丝与丂(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 三丆专丒丆丙丗丕上) { }

}
