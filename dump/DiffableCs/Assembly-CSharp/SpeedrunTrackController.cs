//Type is in global namespace

public class SpeedrunTrackController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 且丌丐丏丕东丐丛上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float yPos; //Field offset: 0x20
		public Vector3 point; //Field offset: 0x24
		public SpeedrunTrackController <>4__this; //Field offset: 0x30
		private Player_move_c <player>5__2; //Field offset: 0x38
		private bool <moveToPoint>5__3; //Field offset: 0x40
		private bool <reachedHigh>5__4; //Field offset: 0x41
		private Vector3 <velocity>5__5; //Field offset: 0x44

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
		public 且丌丐丏丕东丐丛上(int <>1__state) { }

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

	internal static SpeedrunTrackController 上业三三专丝世业世; //Field offset: 0x0
	internal const int 丐丗丈下业丞丘丝世; //Field offset: 0x0
	public int visiblePartsCount; //Field offset: 0x20
	public int visibleCenter; //Field offset: 0x24
	public int partsBeforeHard; //Field offset: 0x28
	public int partsBeforeFullHard; //Field offset: 0x2C
	public int chanceToSpawnHard; //Field offset: 0x30
	public int safeZoneDistance; //Field offset: 0x34
	public float distanceToGetCoin; //Field offset: 0x38
	public SpeedrunTrackPart[] allParts; //Field offset: 0x40
	public SpeedrunTrackPart[] tutorialParts; //Field offset: 0x48
	public Transform startTrackPoint; //Field offset: 0x50
	public GameObject followPlayerGO; //Field offset: 0x58
	private List<List`1<List`1<SpeedrunTrackPart>>>[] 业不东万丂丗上丕丟; //Field offset: 0x60
	private List<SpeedrunTrackPart> 丄丅一丞一世与丝上; //Field offset: 0x68
	private int 丄不世丌七丄东上专; //Field offset: 0x70
	private int 世且丈丑世与丞丒丟; //Field offset: 0x74
	private int 丁业丒一丅丁丂上万; //Field offset: 0x78
	private 不世下丈一丅不丐一 上一丞业业丆丐丛世; //Field offset: 0x80
	private float 丒世丘不丟世丄丙与; //Field offset: 0x88
	private float 丆丈丛三万丁丈丂丝; //Field offset: 0x8C
	public float startPlayerSpeed; //Field offset: 0x90
	public float distanceToAddSpeed; //Field offset: 0x94
	public float playerAddSpeed; //Field offset: 0x98
	public AudioClip shieldBreakSound; //Field offset: 0xA0
	[HideInInspector]
	public float currentPlayerSpeed; //Field offset: 0xA8
	[HideInInspector]
	public bool runStarted; //Field offset: 0xAC
	private bool 且丘丌丅业与丅丞七; //Field offset: 0xAD
	private bool 不业世东业业七一丙; //Field offset: 0xAE
	private bool 专丁丅专东丄丆丆专; //Field offset: 0xAF
	public float goTimer; //Field offset: 0xB0
	private float 丌丈丗丁世一丁丆丆; //Field offset: 0xB4
	private float 丞丌上丝下丆丈且专; //Field offset: 0xB8
	[HideInInspector]
	public bool isShowGo; //Field offset: 0xBC
	private bool 丆丂丑丈丅丑万世下; //Field offset: 0xBD

	public bool 丄一丌丆万三三丞东
	{
		 get { } //Length: 208
	}

	public bool 丆三上丅丟不世且丛
	{
		 get { } //Length: 53
	}

	public bool 与丐世不不丅与丌业
	{
		 get { } //Length: 23
	}

	public bool 丗丂万万丆丕丁丝上
	{
		 get { } //Length: 79
	}

	private float 丞下丕世丏三丕丘丅
	{
		private get { } //Length: 32
		private set { } //Length: 33
	}

	public SpeedrunTrackController() { }

	public void ApplyDeathColliderShield() { }

	private void Awake() { }

	public void ChangeControlScheme(bool 丛丘丑丅与丞丏三丙) { }

	public bool get_canBuyShield() { }

	public bool get_canRespawn() { }

	public bool get_canUseJoystick() { }

	public bool get_showSafeZone() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetRun() { }

	public void TryBuyShield() { }

	private void Update() { }

	private void 一丑丑三丏丁丌世丙() { }

	private SpeedrunTrackPart 丁万丑丙下丁丙专不(丄丈业丝丁世丟丈东 丐丄丈业丆七丆不丕, int 丄七丟丐丏丄丄且业, int 丞上下上丕丏且世丝) { }

	private void 丄丟丆丑一丞丂业且(float 丞丟丙丅下万丒丙七) { }

	private SpeedrunTrackPart 万丄丁下丞专三丆七() { }

	private float 丈丞丙丘丒业七丝丌() { }

	private void 上丈丙三业下丒丗丑() { }

	private void 下七专丅丆丝丌下丒() { }

	[CompilerGenerated]
	private void 专丏一上上东丏丒丛() { }

	private SpeedrunTrackPart 世业丒丑丒丙丈丘东() { }

	private void 业不丐丗专东丂丆丙(SpeedrunTrackPart 丟丑丙丅丂七丕丛万) { }

	[IteratorStateMachine(typeof(且丌丐丏丕东丐丛上))]
	private IEnumerator 东丅丏丁丟丝业上丂(float 丝丁丙丞三世丑万丙, Vector3 上丅丟丂丌东丛下丝) { }

	private void 东丒丌丙丒丞上一丛(Vector3 上丁丄东专丅丂丏下) { }

	private SpeedrunTrackPart 丝万世一且丏七七一() { }

	private void 丝丑上丝业下七丗且(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

}
