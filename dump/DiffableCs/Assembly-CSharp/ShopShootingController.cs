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

		internal void 丆丁丝丒丗丙万丌专() { }

		internal CharacterInterfaceV2 世丙上丁丁且三丄东() { }

		internal GameObject 世丛七丟世丈丐下专() { }

		internal void 丘丄业专丁专丗丛业(Transform t) { }

	}

	private class 三丏丌丁丙业一丗丞
	{
		public GameObject 东丞丞丛世丞不丑丌; //Field offset: 0x10
		public float 下上与世业丕万且丗; //Field offset: 0x18
		public float 丕丛丙下丄丌丙丂一; //Field offset: 0x1C

		public 三丏丌丁丙业一丗丞() { }

	}

	[CompilerGenerated]
	private sealed class 丏下丁世东丐万丗东
	{
		public ShopShootingController <>4__this; //Field offset: 0x10
		public Animation weaponAnimation; //Field offset: 0x18

		public 丏下丁世东丐万丗东() { }

		internal void 丅丘丗丁丁丆丞七三(AnimationClip profileClip) { }

	}

	[CompilerGenerated]
	private sealed class 丏丑世业且与万丁丐 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丑世业且与万丁丐(int <>1__state) { }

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
	private sealed class 丐丙不不三丟且丁丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐丙不不三丟且丁丑(int <>1__state) { }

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
	private sealed class 丒丂丏七世不业丗业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丒丂丏七世不业丗业(int <>1__state) { }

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

	internal enum 且丄万丕丁东万丐丛 : int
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
	private sealed class 丛七下专丟专丑丈丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛七下专丟专丑丈丑(int <>1__state) { }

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

	private const string 万丑丑与丆上丈上三; //Field offset: 0x0
	public static ShopShootingController shopInstance; //Field offset: 0x0
	public static ShopShootingController eventInstance; //Field offset: 0x8
	[SerializeField]
	private string Layer; //Field offset: 0x20
	[SerializeField]
	private float shotStubSpeed; //Field offset: 0x28
	private bool 丄丌丕丐丈丅世丘丑; //Field offset: 0x2C
	private AudioSource 业丗东丂丁丂丙一丂; //Field offset: 0x30
	private int 三上万丕不丛丈丛丏; //Field offset: 0x38
	private float 三丅丌丂丙丟丑不世; //Field offset: 0x3C
	internal Func<CharacterInterfaceV2> 丕三下丞丆与与且专; //Field offset: 0x40
	private float 丝不丂丘不一丏丏丘; //Field offset: 0x48
	public int currentWeaponAmmo; //Field offset: 0x4C
	private Animation 上丅丝丁丝专与丒与; //Field offset: 0x50
	private float 丗丝丆丁七不丂万三; //Field offset: 0x58
	private FlashFire[] 丄丈一丕且丘丘不丒; //Field offset: 0x60
	public Func<GameObject> CurrentWeaponObjectGetter; //Field offset: 0x68
	internal Action 丟不丄七丗丅一丑丙; //Field offset: 0x70
	private Vector3[] 与丙三丅不上世万丑; //Field offset: 0x78
	public WeaponSounds currentWeaponSounds; //Field offset: 0x80
	[SerializeField]
	private float endIdleCrossFadeTimeout; //Field offset: 0x88
	private int 东三且丘丑不一东专; //Field offset: 0x8C
	private float 丐业业世三上业丐上; //Field offset: 0x90
	public 且丄万丕丁东万丐丛 imitatingState; //Field offset: 0x94
	[SerializeField]
	private GameObject invisibleParticle; //Field offset: 0x98
	private float 丌世丘且世丄丏丂上; //Field offset: 0xA0
	private string 专丐丏丄丛丅丂不丂; //Field offset: 0xA8
	private int 丙丏业且丄丏丌三世; //Field offset: 0xB0
	[SerializeField]
	private Transform onGroundEffectPoint; //Field offset: 0xB8
	private Coroutine 丑丅专丞丆丕七上一; //Field offset: 0xC0
	private GameObject 与丅丐专丘丞不七三; //Field offset: 0xC8
	public bool PlayIdleSound; //Field offset: 0xD0
	private 三丏丌丁丙业一丗丞[] 丘东丒下与世上丈丌; //Field offset: 0xD8
	[SerializeField]
	private float rocketLifeTime; //Field offset: 0xE0
	private Coroutine 丒丈丗专丌丈丝与丈; //Field offset: 0xE8
	private Coroutine 丞丈一七东下专丈世; //Field offset: 0xF0
	[SerializeField]
	private ShopShootButtonController shootButton; //Field offset: 0xF8
	[SerializeField]
	private bool noProfileAnim; //Field offset: 0x100
	[SerializeField]
	private float startIdleCrossFadeTimeout; //Field offset: 0x104
	private int 丒丏世下丆丗丞丈且; //Field offset: 0x108
	private int 丆丅丒不丅丘东上丏; //Field offset: 0x10C
	private Animation 丑三丄丑且丆上不丕; //Field offset: 0x110

	private bool 七丝上七三三丈丕丕
	{
		private get { } //Length: 5
		private set { } //Length: 433
	}

	public static ShopShootingController 三万丒三东丕万丒丈
	{
		 get { } //Length: 135
	}

	internal ShopShootButtonController 与下丌丝上丗丏丐丆
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal bool 丏丂与丒丘丒丆丐东
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	public int 丒丐丛下专丗丑丏东
	{
		 get { } //Length: 185
	}

	internal Transform 业与丌万东丐丆丗丒
	{
		internal get { } //Length: 8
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

	private float 丂丆丕丈东丑丒不不() { }

	[IteratorStateMachine(typeof(丛七下专丟专丑丈丑))]
	private IEnumerator 丂丈丂世上不丁丑七(int 业丕丂丑丆丘与一且, float 丄专丄世与与丆丏丙, int 丒丁东不丗丘丙丅丑, float 丞丄丌世下七丑丆七, float 丁丄上丏丂三与丙丟, float 不三丘丅丁三丆丘万) { }

	private bool 丂丒万丌丅上下丕业() { }

	private void 丂专世且丞专丆世丐(float 丄专丄世与与丆丏丙, string 丟丐东丅三丂业不丏) { }

	private void 七丘丛丟丐丛上上且() { }

	internal bool 七丞丂丆丟一东丏丏() { }

	private void 丄丁丙丁丅丆业不且(string 丒业一丛丒丘丑丌丑, int 丌七丂丏丁丑丈丄业, Vector3 丌东下丆丞下丅丞丟, Quaternion 丁丗东万丕且丑与丐) { }

	private Vector3 丄不与丏丅丄业不丟(int 丆且丕丗丝丛丘丂三) { }

	private bool 丅丑丐东丑丈丟丝与() { }

	private void 丆下丙下丒下丏丞业(int 业丕丂丑丆丘与一且, bool 东丏丒丝丙丆丈专丙 = false) { }

	private void 上与丄丕丘丙丛丈丌() { }

	private void 下三三丌专丞丗丂丕() { }

	internal Transform 下三丘丐专万丈与丅() { }

	private void 下丏丕业专专专丁七(AudioClip 丛丝专丘且丞丒丝丅, bool 丟丈丟丗三东丕丝丌 = false, float 丒丌七且丂丝不不丗 = 1) { }

	[IteratorStateMachine(typeof(丐丙不不三丟且丁丑))]
	private IEnumerator 与丂上一上三业东七(int 业丕丂丑丆丘与一且, int 丒丁东不丗丘丙丅丑, float 丞丄丌世下七丑丆七) { }

	private void 与下丈一丐丝丕丅丛() { }

	[IteratorStateMachine(typeof(丏丑世业且与万丁丐))]
	private IEnumerator 丑丁下丏下上丏丞丑(int 业丕丂丑丆丘与一且, float 丁丄上丏丂三与丙丟, float 不三丘丅丁三丆丘万 = 0) { }

	internal ShopShootButtonController 丑不丛世丗丞三东丞() { }

	private void 专丆丐丐三下业丄下() { }

	private void 专丑不且且丟与丈七(GameObject 丕且丕丞丝上丙丘丅) { }

	private void 丗丒东丑一丁丁丛丅() { }

	internal void 丕丏与丟丐丏上上丁(ShopShootButtonController 丞丟丟上七丗不下丐) { }

	internal void 世丁丝且丙世与不丁(bool 丞丟丟上七丗不下丐) { }

	private void 丙业业丂丈上一专丞(bool 丞丟丟上七丗不下丐) { }

	private void 业与丐七丗上世丘丟(且丄万丕丁东万丐丛 丗丁丈丒丕三丗东丅) { }

	[IteratorStateMachine(typeof(丒丂丏七世不业丗业))]
	private IEnumerator 丛与丑丌下且世丌丑(float 丄专丄世与与丆丏丙, string 丟丐东丅三丂业不丏) { }

	private GameObject 东丅丈丁丅三丐丞丑(string 丐下丄丆丏世丁一一) { }

	private void 丞丆业一丕丂丌丌下() { }

	private bool 丞丑世丒丁与丄业上(string 丐下丄丆丏世丁一一) { }

	private void 丞丞万一丙下丗丂专(int 与下七丁丅丞万丈丗) { }

}
