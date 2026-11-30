//Type is in global namespace

public class SpeedrunTrackController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丙丐丘不三专丄丁丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙丐丘不三专丄丁丑(int <>1__state) { }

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

	internal static SpeedrunTrackController 下万丝丛业丁一丕丁; //Field offset: 0x0
	internal const int 丄丆三丐丅丙丂且丂; //Field offset: 0x0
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
	private List<List`1<List`1<SpeedrunTrackPart>>>[] 不业丗万上下丟东不; //Field offset: 0x60
	private List<SpeedrunTrackPart> 丗下丙丙专业丐丗一; //Field offset: 0x68
	private int 丝丗三丆丌丅丛丐丅; //Field offset: 0x70
	private int 丒丌丝丁丐东东丗业; //Field offset: 0x74
	private int 丅丑丞且丗丑丄东上; //Field offset: 0x78
	private 丈丄世东丕丞七丐丝 丂专丄丙丌丕丅丑丏; //Field offset: 0x80
	private float 且丌下东丛丞一不丈; //Field offset: 0x88
	private float 丒业丄东丘丛丙与且; //Field offset: 0x8C
	public float startPlayerSpeed; //Field offset: 0x90
	public float distanceToAddSpeed; //Field offset: 0x94
	public float playerAddSpeed; //Field offset: 0x98
	public AudioClip shieldBreakSound; //Field offset: 0xA0
	[HideInInspector]
	public float currentPlayerSpeed; //Field offset: 0xA8
	[HideInInspector]
	public bool runStarted; //Field offset: 0xAC
	private bool 且丙丘丆丕一丆丙丛; //Field offset: 0xAD
	private bool 且东丁丒下万丕业丞; //Field offset: 0xAE
	private bool 丈世丗不三世不丛丅; //Field offset: 0xAF
	public float goTimer; //Field offset: 0xB0
	private float 丑丆丐丙丝上丐世丐; //Field offset: 0xB4
	private float 上丏丐丟一不丞业业; //Field offset: 0xB8
	[HideInInspector]
	public bool isShowGo; //Field offset: 0xBC
	private bool 与丕丐丐与与丟丑丟; //Field offset: 0xBD

	public bool 丈丏丕丛丘丄世一业
	{
		 get { } //Length: 53
	}

	public bool 下万丁东丐丁丕丞世
	{
		 get { } //Length: 79
	}

	public bool 丏丏与三丈七不丌世
	{
		 get { } //Length: 208
	}

	private float 丐丂专丞丅丘东丑丑
	{
		private get { } //Length: 32
		private set { } //Length: 33
	}

	public bool 丟丆丞上东丗丐不且
	{
		 get { } //Length: 23
	}

	public SpeedrunTrackController() { }

	public void ApplyDeathColliderShield() { }

	private void Awake() { }

	public void ChangeControlScheme(bool 丄丝丆丟丟业丆丟丟) { }

	public bool get_canBuyShield() { }

	public bool get_canRespawn() { }

	public bool get_canUseJoystick() { }

	public bool get_showSafeZone() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetRun() { }

	public void TryBuyShield() { }

	private void Update() { }

	private SpeedrunTrackPart 一丏不丑丁七丕万丏(专丑丘丕万丒丟丐丗 专万丁丌且丌万丟丘, int 丒丝七丂丄与下丕丛, int 丌世世七丛丛丂七丙) { }

	[CompilerGenerated]
	private void 丅三丂丙下丆丏丅丄() { }

	private void 丈七下丗且丐丗丒丝(float 丞丟丟上七丗不下丐) { }

	private SpeedrunTrackPart 上三丑丅丂下丆丂七() { }

	private SpeedrunTrackPart 丏丅业专丞三下丅万() { }

	[IteratorStateMachine(typeof(丙丐丘不三专丄丁丑))]
	private IEnumerator 丏丗丄三专丟丂丕万(float 丕丈丒丙万万丝下丌, Vector3 丟不丐三且丒且丙丕) { }

	private float 丏世丛丄三东丁专丆() { }

	private void 丐丂丛丐下丒丒丆且() { }

	private void 丒丙一丝丘丝专专业(Vector3 三三丟丝丕丝上丕专) { }

	private void 专丝丙万万业七丞丒(SpeedrunTrackPart 丒丂丟丗一丟三专七) { }

	private void 丘与丙丈丙且且不丁() { }

	private void 业丂下丛丏丁且专三() { }

	private SpeedrunTrackPart 丟三丆丛三专七专七() { }

	private void 丟丕丆丑与专七丌丝(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

}
