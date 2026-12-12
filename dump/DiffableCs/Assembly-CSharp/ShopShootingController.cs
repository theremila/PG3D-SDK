//Type is in global namespace

public class ShopShootingController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CharacterInterfaceV2> <>9__52_0; //Field offset: 0x8
		public static Action<Transform> <>9__64_0; //Field offset: 0x10
		public static Func<GameObject> <>9__78_0; //Field offset: 0x18
		public static Action <>9__78_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal GameObject 丅丑丏丂下丘丄丝丕() { }

		internal CharacterInterfaceV2 上丞上丁东三丆与丘() { }

		internal void 丐丅丟且丙丄上且丒() { }

		internal void 丕世丒丄丒万丏与丙(Transform t) { }

	}

	[CompilerGenerated]
	private sealed class 丅丛七丞丁万丑与不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShopShootingController <>4__this; //Field offset: 0x20
		public int gunIndex; //Field offset: 0x28
		public float fangAngle; //Field offset: 0x2C
		public float chargeScale; //Field offset: 0x30
		private GameObject <_rocket>5__2; //Field offset: 0x38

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
		public 丅丛七丞丁万丑与不(int <>1__state) { }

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

	private class 丑三专丑丑业丗丆丌
	{
		public GameObject 业丘下丅一一丞丄丆; //Field offset: 0x10
		public float 丘丕丏丂丂丝业三丕; //Field offset: 0x18
		public float 丝丆三丑丘一专一丝; //Field offset: 0x1C

		public 丑三专丑丑业丗丆丌() { }

	}

	internal enum 丒世不丞丕丟丘丏丄 : int
	{
		none = 0,
		startIdle = 1,
		charging = 2,
		startShooting = 3,
		shooting = 4,
		waitShotEnd = 5,
		lastShell = 6,
		reloadind = 7,
		endIdle = 8,
	}

	[CompilerGenerated]
	private sealed class 专丐丛上丂丐丞丅下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public ShopShootingController <>4__this; //Field offset: 0x28
		public string effectName; //Field offset: 0x30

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
		public 专丐丛上丂丐丞丅下(int <>1__state) { }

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
	private sealed class 世丂上丂东且世一丁
	{
		public ShopShootingController <>4__this; //Field offset: 0x10
		public Animation weaponAnimation; //Field offset: 0x18

		public 世丂上丂东且世一丁() { }

		internal void 丂丂丂七且业丂三丂(AnimationClip profileClip) { }

	}

	[CompilerGenerated]
	private sealed class 东上丝丈丒丆三一丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShopShootingController <>4__this; //Field offset: 0x20
		public int gunIndex; //Field offset: 0x28
		public int shotsCount; //Field offset: 0x2C
		public float delayPerShots; //Field offset: 0x30
		private WaitForSeconds <wait>5__2; //Field offset: 0x38
		private int <i>5__3; //Field offset: 0x40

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
		public 东上丝丈丒丆三一丏(int <>1__state) { }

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
	private sealed class 丞丆一不丅丑七世万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShopShootingController <>4__this; //Field offset: 0x20
		public int gunIndex; //Field offset: 0x28
		public float delay; //Field offset: 0x2C
		public float chargeScale; //Field offset: 0x30
		public float fangAngle; //Field offset: 0x34
		public int shotsCount; //Field offset: 0x38
		public float delayPerShots; //Field offset: 0x3C
		private WaitForSeconds <delayWait>5__2; //Field offset: 0x40
		private WaitForSeconds <wait>5__3; //Field offset: 0x48
		private int <i>5__4; //Field offset: 0x50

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
		public 丞丆一不丅丑七世万(int <>1__state) { }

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

	private const string 丐一丁丛丗上万不一; //Field offset: 0x0
	public static ShopShootingController shopInstance; //Field offset: 0x0
	public static ShopShootingController eventInstance; //Field offset: 0x8
	[SerializeField]
	private string Layer; //Field offset: 0x20
	[SerializeField]
	private float shotStubSpeed; //Field offset: 0x28
	private bool 万丌丝丟丐业丆专丗; //Field offset: 0x2C
	private AudioSource 三上丑丐丝丝丝丁丘; //Field offset: 0x30
	private int 七三丛丘业丅丏丑七; //Field offset: 0x38
	private float 三三丅丄专丒丞丅一; //Field offset: 0x3C
	internal Func<CharacterInterfaceV2> 丙世不专丐丟丝东丐; //Field offset: 0x40
	private float 丛业不丛丄丙丗业丟; //Field offset: 0x48
	public int currentWeaponAmmo; //Field offset: 0x4C
	private Animation 东七丁丛东一丞丗上; //Field offset: 0x50
	private float 丈丝丌业专丏万丑丄; //Field offset: 0x58
	private FlashFire[] 丂丏丁丟丂丏世东专; //Field offset: 0x60
	public Func<GameObject> CurrentWeaponObjectGetter; //Field offset: 0x68
	internal Action 丑业丑丈丗丈与丝七; //Field offset: 0x70
	private Vector3[] 丆丅专丒业一丑东丐; //Field offset: 0x78
	public WeaponSounds currentWeaponSounds; //Field offset: 0x80
	[SerializeField]
	private float endIdleCrossFadeTimeout; //Field offset: 0x88
	private int 丛一丙东丙专丐丙丏; //Field offset: 0x8C
	private float 丟丂丄丛丛丛丏与丒; //Field offset: 0x90
	public 丒世不丞丕丟丘丏丄 imitatingState; //Field offset: 0x94
	[SerializeField]
	private GameObject invisibleParticle; //Field offset: 0x98
	private float 丝丆三丛丙丞丆丌世; //Field offset: 0xA0
	private string 丏丗丏丝丗丁丘丗世; //Field offset: 0xA8
	private int 专丅专上业丅丙丌丏; //Field offset: 0xB0
	[SerializeField]
	private Transform onGroundEffectPoint; //Field offset: 0xB8
	private Coroutine 丈丑万万丕且万丏丕; //Field offset: 0xC0
	private GameObject 丞丂丝丟丙七丁下丘; //Field offset: 0xC8
	public bool PlayIdleSound; //Field offset: 0xD0
	private 丑三专丑丑业丗丆丌[] 业与专丞丝丁丟七丆; //Field offset: 0xD8
	[SerializeField]
	private float rocketLifeTime; //Field offset: 0xE0
	private Coroutine 丙丐万丘丑不丁专上; //Field offset: 0xE8
	private Coroutine 世丝丗东丏与丂丑业; //Field offset: 0xF0
	[SerializeField]
	private ShopShootButtonController shootButton; //Field offset: 0xF8
	[SerializeField]
	private bool noProfileAnim; //Field offset: 0x100
	[SerializeField]
	private float startIdleCrossFadeTimeout; //Field offset: 0x104
	private int 上不丄下丘丑丂丕丄; //Field offset: 0x108
	private int 丂丁丄下业丑丘丒丑; //Field offset: 0x10C
	private Animation 丄下丕七丕万三不三; //Field offset: 0x110

	internal Transform 七丐且丙丘丁丘丞丈
	{
		internal get { } //Length: 8
	}

	public int 丄丗世丕丌丐丁东丂
	{
		 get { } //Length: 185
	}

	internal bool 万丁丌世丁丆丒丗七
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	public static ShopShootingController 万业丛七东丆丄专三
	{
		 get { } //Length: 135
	}

	private bool 与丞丂丑丛不与与丂
	{
		private get { } //Length: 5
		private set { } //Length: 433
	}

	internal ShopShootButtonController 丒专丌丟丕业且丟三
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	public ShopShootingController() { }

	private void Awake() { }

	public int get_ammoToReload() { }

	public static ShopShootingController get_MainInstance() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	internal void Reset() { }

	private void Start() { }

	private void Update() { }

	private void 一丒丙丘不丄不丆丐(int 丏下与丆七丄丛丂丏) { }

	private void 丁丛不不丆丝丝下丘() { }

	private void 万丏丟万丗不丛丄丈(string 不丞丕世东丝丗丆丒, int 一下丄丈专丛一专东, Vector3 丙丂丏且世丏丁丂一, Quaternion 七丆下丄丌丑业业三) { }

	private bool 万丟丛上丁丄丙丙七() { }

	private void 丈不丁丞与万丅丘丄(bool 丞丟丙丅下万丒丙七) { }

	internal bool 丈不丞业三丝丕丗丅() { }

	private bool 丈丙三下与丌七丙一(string 丞七专万丞丐一三丒) { }

	private void 丈丟丗丞丒丕七丅丅(float 丘丗丙上且三丒丏丛, string 业丆丙丘与丛丅丘丆) { }

	private Vector3 三丂不丝丄丌丂丙与(int 东丂丅东丕丁上丕下) { }

	private void 不丆上丟一世丞丐丑() { }

	private void 与丘与与丗不丒丛专() { }

	private float 丏丈七丝丒丞丐丛丏() { }

	[IteratorStateMachine(typeof(丞丆一不丅丑七世万))]
	private IEnumerator 丏丈专丗东丆丞与万(int 丁丞七上下丐东丄丘, float 丘丗丙上且三丒丏丛, int 丑丑丑与丐丛丘与丕, float 不丐丒世万七丄丗丌, float 业世丛丘丄万丘丞丟, float 与一丛丏丌丈丁丈丙) { }

	[IteratorStateMachine(typeof(东上丝丈丒丆三一丏))]
	private IEnumerator 丏且与丛专丌一丐万(int 丁丞七上下丐东丄丘, int 丑丑丑与丐丛丘与丕, float 不丐丒世万七丄丗丌) { }

	private void 丑丈丗丆丌丐丈业丁() { }

	private void 丒七丅东业丙丝东丂() { }

	private bool 丒丅丌丏不东上丘丌() { }

	internal ShopShootButtonController 丒业下丞丏上丑丞三() { }

	private GameObject 专且丛业丏世丝丁丅(string 丞七专万丞丐一三丒) { }

	private void 丗与丛三丈与东不上() { }

	internal Transform 且丛丂丕万丙与万三() { }

	private void 丕专一一丞丈丕三万(GameObject 丐丒不上东丁丈上丁) { }

	private void 丘三三东丞丞丕丟丗(AudioClip 一丏七下丈万丟丅业, bool 三七丞与丗丕丅丑丂 = false, float 上丌世丄东丕丂丆专 = 1) { }

	internal void 丘不丙专专丛上世丆(bool 丞丟丙丅下万丒丙七) { }

	internal void 丙下丄世丟东丕与丂(ShopShootButtonController 丞丟丙丅下万丒丙七) { }

	private void 丛丝丂丌三丁丌东丞(int 丁丞七上下丐东丄丘, bool 专下丁一丏丗丞丐业 = false) { }

	private void 东丛丌丐丏与下丁专() { }

	[IteratorStateMachine(typeof(丅丛七丞丁万丑与不))]
	private IEnumerator 丝丑且丏丆丑三丞丁(int 丁丞七上下丐东丄丘, float 业世丛丘丄万丘丞丟, float 与一丛丏丌丈丁丈丙 = 0) { }

	[IteratorStateMachine(typeof(专丐丛上丂丐丞丅下))]
	private IEnumerator 丝且东与丆七丂东丙(float 丘丗丙上且三丒丏丛, string 业丆丙丘与丛丅丘丆) { }

	private void 丟丄三丆丄丂专且丗(丒世不丞丕丟丘丏丄 丒丕三丗七且丑丄且) { }

}
