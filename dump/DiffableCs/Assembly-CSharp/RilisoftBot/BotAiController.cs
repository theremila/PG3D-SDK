namespace RilisoftBot;

public class BotAiController : MonoBehaviour
{
	private enum 丁丄丁丆专丟上下一 : int
	{
		Melee = 0,
		Shooting = 1,
		ShootAndMelee = 2,
		Kamikadze = 3,
		Stalker = 4,
		None = 5,
	}

	internal enum 丈东丁三与丕丘三丅 : int
	{
		Patrol = 0,
		MoveToTarget = 1,
		Damage = 2,
		Waiting = 3,
		Teleportation = 4,
		WaitDelayBeforeAttack = 5,
		Stalking = 6,
		None = 7,
	}

	[CompilerGenerated]
	private sealed class 三丞一丂丑丞丌丌丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20
		private bool <isWarpComplete>5__2; //Field offset: 0x28
		private WaitForSeconds <waitTeleportFromRandomPoint>5__3; //Field offset: 0x30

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
		public 三丞一丂丑丞丌丌丂(int <>1__state) { }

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

	private enum 丌三丗世丞三丆丒丘 : int
	{
		Player = 0,
		Turret = 1,
		Bot = 2,
		None = 3,
		Pet = 4,
		Altar = 5,
		DamageableObject = 6,
	}

	[CompilerGenerated]
	private sealed class 丌丑丝万专丏七下丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20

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
		public 丌丑丝万专丏七下丒(int <>1__state) { }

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
	private sealed class 不丑丕丏七万不丗丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20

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
		public 不丑丕丏七万不丗丅(int <>1__state) { }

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
	private sealed class 丐一三丑丞丙丘丄不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20
		public Transform attacker; //Field offset: 0x28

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
		public 丐一三丑丞丙丘丄不(int <>1__state) { }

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
	private sealed class 丘丂丁专丄丘丝丂丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20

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
		public 丘丂丁专丄丘丝丂丟(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[CompilerGenerated]
	private sealed class 丘丘不下丙专丝丟丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20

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
		public 丘丘不下丙专丝丟丝(int <>1__state) { }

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
	private sealed class 丙丒丛丛丟丏丆丘丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20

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
		public 丙丒丛丛丟丏丆丘丏(int <>1__state) { }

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
	private sealed class 丞丑不丏不丏丛丛下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BotAiController <>4__this; //Field offset: 0x20
		public float seconds; //Field offset: 0x28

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
		public 丞丑不丏不丏丛丛下(int <>1__state) { }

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

	private enum 丞丕丄专且丕丈丕丑 : int
	{
		AwayFromTarget = 0,
		TowardTarget = 1,
	}

	private const float 丕丟丄丒丞丅与丈东; //Field offset: 0x0
	private const float 与丗世东万且且丗上; //Field offset: 0x0
	private const float 下东业丏下上丕丆万; //Field offset: 0x0
	private const int 专不且三丌专丏丒丛; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<BotAiController> 丌丁世下丒丂丈业下; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<BotAiController> 丗丈丏上丒丌丈丂一; //Field offset: 0x8
	internal static bool 丘专丆不七专丘丏世; //Field offset: 0x10
	private BaseBot 万丘丄丙丙不万下丒; //Field offset: 0x20
	private 丈东丁三与丕丘三丅 丈不专丝专丈丕丅三; //Field offset: 0x28
	private bool 丁东丕丗一丆一丁丄; //Field offset: 0x2C
	private bool 东上丒专丝丌丑丅不; //Field offset: 0x2D
	private PhotonView 丅丄丑东丏丝丛业丘; //Field offset: 0x30
	private 丁丄丁丆专丟上下一 万一丛丂丈丌三丈丝; //Field offset: 0x38
	internal int 万丂丐丅业一上丐世; //Field offset: 0x3C
	internal int 丌且东丞下三丗丑丟; //Field offset: 0x40
	public bool isBoss; //Field offset: 0x44
	private Vector3 丙丒丄丟丒万不丆丄; //Field offset: 0x48
	private float 专丒丁三丛丈与丂七; //Field offset: 0x54
	private float 丁丛丈七丕丑丑丆丕; //Field offset: 0x58
	private float 业不下七丌丞丁丈丙; //Field offset: 0x5C
	private float 上丂七三丈丒丒丞丟; //Field offset: 0x60
	private float 七丆丑丘丕丗丒丌三; //Field offset: 0x64
	internal PatrolModifierController 丟丟下丁丆下丘不丂; //Field offset: 0x68
	internal ChasingAreaModifierController 丂与丑与丑丝丐丝丛; //Field offset: 0x70
	internal MoveMobToTarget 丈丏丌丆七丆丅丐丌; //Field offset: 0x78
	internal CurrentAiState 七丟丗且下丛丆丗丅; //Field offset: 0x80
	internal AlternativeMobAttackController 东丆丆丞丑丏业丏丈; //Field offset: 0x88
	internal MobChooseNewTarget 丐七丄与丏丄丗丐且; //Field offset: 0x90
	internal IgnorIDamageable 丅丟丄丁丒万丈丅丐; //Field offset: 0x98
	internal DelayAttackBotComponent 丅与丕丕丏下丄丌丞; //Field offset: 0xA0
	[Header("Settings for ModifierControll")]
	[SerializeField]
	private float deltaTimeForHealthPatrol; //Field offset: 0xA8
	public float healthRegen; //Field offset: 0xAC
	private float 丁丕丘世丐专世丁三; //Field offset: 0xB0
	[SerializeField]
	private float speedReturToPatrolPoint; //Field offset: 0xB4
	private bool 世丝且丑丁丕丒丅不; //Field offset: 0xB8
	private bool 专丙上丑丟丌专丄与; //Field offset: 0xB9
	private Vector3 与丆丙丆不丁丄丛七; //Field offset: 0xBC
	private float 丒上业丑丘丒丛下丂; //Field offset: 0xC8
	private bool 丐丞业丞丟七丂丄业; //Field offset: 0xCC
	private WaitForSeconds 丘丏三丝丁丗丁与丆; //Field offset: 0xD0
	[Header("Patrol module settings")]
	public float minLenghtMove; //Field offset: 0xD8
	private bool 丘丝七丆业丒丌一丝; //Field offset: 0xDC
	private float 专且上丂七丐一一下; //Field offset: 0xE0
	private Vector3 丌丒丂丟丅丝业业丅; //Field offset: 0xE4
	private NavMeshAgent 一上东丘丘丒业丆丂; //Field offset: 0xF0
	[Header("Movement module settings")]
	public bool isStationary; //Field offset: 0xF8
	public bool isTeleportationMove; //Field offset: 0xF9
	[Header("Teleport on damage")]
	public bool isTeleportOnReceivingDamage; //Field offset: 0xFA
	public float teleportBackDelay; //Field offset: 0xFC
	public float distanceToTargetTeleport; //Field offset: 0x100
	private bool 丞丕一丝丂与丅且与; //Field offset: 0x104
	private Coroutine 丘上专丅上丅七三三; //Field offset: 0x108
	private 丞丕丄专且丕丈丕丑 丞丁与业丝与丕丘丕; //Field offset: 0x110
	private Coroutine 丁丂丝且世且丅丂丛; //Field offset: 0x118
	private bool 丘丟世丁不丞丙世不; //Field offset: 0x120
	private Transform 业且丐上不丛丗万世; //Field offset: 0x128
	private float 七上一丒七与丁丞业; //Field offset: 0x130
	private BoxCollider 丐一丛丛上丕丘七丞; //Field offset: 0x138
	[SerializeField]
	private Transform onlyPossibleTarget; //Field offset: 0x140
	private float 丞不丕下世上丑丝专; //Field offset: 0x148
	private bool 丞丞不东业丙不且专; //Field offset: 0x14C
	[Header("Teleport movement setting")]
	public float timeToNextTeleport; //Field offset: 0x150
	public Single[] DeltaTeleportAttackDistance; //Field offset: 0x158
	public GameObject effectTeleport; //Field offset: 0x160
	public float angleByPlayerLook; //Field offset: 0x168
	public AudioClip teleportStart; //Field offset: 0x170
	public AudioClip teleportEnd; //Field offset: 0x178
	private float 丑一丆专丏且丙丅丞; //Field offset: 0x180
	private GameObject 丁上丟上丑丑丕丁丞; //Field offset: 0x188
	[SerializeField]
	private ParticleSystem _activateBossEffectObject; //Field offset: 0x190
	private bool 丆丄一不丈丒与世丏; //Field offset: 0x198
	private Vector3 上丑丄不丌不丌丒丞; //Field offset: 0x19C
	[SerializeField]
	private float _distanceForStopMoving; //Field offset: 0x1A8
	private bool 三丑丛东与不东丙丁; //Field offset: 0x1AC
	public bool isDetectPlayer; //Field offset: 0x1AD
	private bool 不丏专不三丂丗丙业; //Field offset: 0x1AE
	private float 上丆丄丌东丕丅七丌; //Field offset: 0x1B0
	private float 下丑且业丐专丈丝世; //Field offset: 0x1B4
	public bool checkCampaignBase; //Field offset: 0x1B8
	private bool 七世七业丌上专业下; //Field offset: 0x1B9
	private Transform 专丆与一丒丄丞丘丕; //Field offset: 0x1C0
	private bool 东丄东丙丂丈丙丟丌; //Field offset: 0x1C8

	internal static event Action<BotAiController> 丌丁世下丒丂丈业下
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<BotAiController> 丗丈丏上丒丌丈丂一
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	private bool 七不丘丆丑丑且七丟
	{
		private get { } //Length: 8
		private set { } //Length: 52
	}

	internal bool 丄与丄与东丑丝世世
	{
		internal get { } //Length: 8
	}

	internal PhotonView 丄东丑三业丗丏业丑
	{
		internal get { } //Length: 188
	}

	internal NavMeshAgent 丄丞丈丅丆三丆七丈
	{
		internal get { } //Length: 200
	}

	public bool 丈丕世丟丑世丆丁丕
	{
		 get { } //Length: 8
		 set { } //Length: 62
	}

	internal bool 下七丑丁丂丈一专下
	{
		internal get { } //Length: 8
	}

	public private Transform 丘专丕上七丘丄一一
	{
		 get { } //Length: 122
		private set { } //Length: 19
	}

	internal BaseBot 丙万一丕丅丆与不一
	{
		internal get { } //Length: 188
	}

	private Transform 丝丕专丆丁且丆丛万
	{
		private get { } //Length: 136
	}

	public BotAiController() { }

	private void Awake() { }

	public Transform get_currentTarget() { }

	public bool get_IsCanMove() { }

	private void OnDestroy() { }

	public void OnReceiveDamage(Transform 专上丟丗丐丞专一丟) { }

	public void set_IsCanMove(bool 丞丟丟上七丗不下丐) { }

	public void SetBossAttackState() { }

	public void SetCurrentTarget(Transform 下丑丞丛丛丏世丐丆) { }

	public void SetDeadBoss() { }

	public void SetIdleBoss() { }

	public void SetTargetForced(Transform 下丑丞丛丛丏世丐丆) { }

	public void SetTargetToMove(Transform 下丑丞丛丛丏世丐丆) { }

	private void Start() { }

	private void Update() { }

	public void UpdateStalkingState() { }

	private 丁丄丁丆专丟上下一 丁下七专丝丄丒专业() { }

	private 丌三丗世丞三丆丒丘 丁丐世丄丐丂丝万丈(Transform 下丑丞丛丛丏世丐丆) { }

	internal void 丁丞丆丈丅东万且丛() { }

	private void 七丈不东丘上丈不三() { }

	private void 七世下丈不丗丂世七() { }

	private void 丄丁丝东七业下丌下(float 与丐丂不万世丌丅丌) { }

	internal bool 丄三丐丟万丐丑丙丘() { }

	internal void 丄下丐不丌丕丛丂一(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	[IteratorStateMachine(typeof(丞丑不丏不丏丛丛下))]
	private IEnumerator 丅丌与丁万上上一丕(float 丘三丘万丐与丐丂丗) { }

	private bool 丅丝丒丞一不东丗丄(Transform 下丑丞丛丛丏世丐丆) { }

	internal void 丆丅三丅丂东丂上丏() { }

	private string 丆且且丐丟业丒世三(out Vector3 丌一丆世丈丝丌丆丈) { }

	[IteratorStateMachine(typeof(丙丒丛丛丟丏丆丘丏))]
	private IEnumerator 丆业业与丙不丛不丞() { }

	private void 万万丄丘三丟丒下丙(Transform 丞丟丟上七丗不下丐) { }

	private bool 万丝三世万丑丗丑下() { }

	private 丈东丁三与丕丘三丅 丈丈丕下丄业七三丒() { }

	[IteratorStateMachine(typeof(丌丑丝万专丏七下丒))]
	private IEnumerator 丈三丝与丝与一丄丕() { }

	[CompilerGenerated]
	internal static void 丈丞丘丂丅不丏七丞(Action<BotAiController> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 三下与与上一丕丂丐(Action<BotAiController> 丞丟丟上七丗不下丐) { }

	internal bool 三且业丅丑专丏下丞() { }

	[IteratorStateMachine(typeof(三丞一丂丑丞丌丌丂))]
	private IEnumerator 三丛业七丞下丞世丝() { }

	internal void 上丒丈丅丑且丅丄丗(bool 丞丟丟上七丗不下丐) { }

	private void 上丝丄且丞丝七丁一() { }

	private void 下丞丂丅丌上七下丛() { }

	[IteratorStateMachine(typeof(丘丘不下丙专丝丟丝))]
	private IEnumerator 丌上一不丐不丛丐不() { }

	internal bool 丌丗三丞一丘三三七() { }

	private void 丌丛丝丆与丑且丆下() { }

	internal void 丌丞丆一丐丕丒丗丈(bool 丞丟丟上七丗不下丐) { }

	internal void 不丆七一丅世丆万丛(Object[] 丆丗丂丈丝丗丟丕且) { }

	private void 不丞世业丄专业丟丒() { }

	internal void 与专丝丅丑丗丐丈丙(bool 丘丄丌丂丒与丟万下) { }

	[CompilerGenerated]
	internal static void 丑丆七丈丕万丂丗上(Action<BotAiController> 丞丟丟上七丗不下丐) { }

	internal PhotonView 丒丄丆下与丐丈丁专() { }

	private Vector3 丒丈不丏丆三丛丕专() { }

	internal BaseBot 丒世丆一专丞丝且丗() { }

	private GameObject 丒丘世丌丞丞丒丐丁(out bool 丙丈丗丂丆与丛丕万) { }

	private bool 丒业万一业丑丕丛丛() { }

	[CompilerGenerated]
	internal static void 丒业丞丌三下一下不(Action<BotAiController> 丞丟丟上七丗不下丐) { }

	private float 专丅丄丆丞丘丘丅不() { }

	internal NavMeshAgent 专万丌丏与丛丝七丆() { }

	[IteratorStateMachine(typeof(丐一三丑丞丙丘丄不))]
	private IEnumerator 专丛丐丌丅丑丕一丕(Transform 专上丟丗丐丞专一丟) { }

	private void 丗七丝不丞丗丄丄七() { }

	private void 丗丌丐三业不丒丝丁() { }

	private bool 丗不丆七丂丟丛且世() { }

	[IteratorStateMachine(typeof(不丑丕丏七万不丗丅))]
	private IEnumerator 丗世丆丄丕丞专丅丆() { }

	private bool 且三丞丟丘三丘丒下() { }

	private void 且丏丝丘丙丌一下丝() { }

	private float 丕丒且丈丑丟七丆丕(GameObject 下丈七丝丐且东丈丅) { }

	private void 丘丂东丝世丘万丆丘(bool 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丘丂丁专丄丘丝丂丟))]
	private IEnumerator 丘丆上丄丁丘丁丘丙() { }

	private Transform 丘丐且丈丈丅上丌七() { }

	private void 丘丐丟丁三丝东丁上() { }

	internal void 丘且丆丅业三七丛丈(bool 丘丄丌丂丒与丟万下) { }

	internal bool 丘丝与七与万丏丌且() { }

	private bool 丘丞丁丏下丗丛东专(Transform 下丑丞丛丛丏世丐丆, 丌三丗世丞三丆丒丘 东丘丏且丙丙丟丞丏) { }

	private bool 丘丞丁丏下丗丛东专(Player_move_c 下丑丞丛丛丏世丐丆) { }

	internal void 业丏七丟丄丈丝业丛(Transform 丑世万丝与上七丗丗) { }

	private void 丛丌丒丄下丏丆丘丞() { }

	private float 丛世上一三下七三丁(GameObject 下丑上丐丟丒丘七丈) { }

	internal void 东七专万丕业丌丁一(BaseBot 丈丝七三业丄丑丁丙) { }

	private void 东与丟三丁丒丒丙万() { }

	private bool 丝丆丕丒业丕丐专七() { }

	private bool 丝丈丅专丌丐下丕丑() { }

	private void 丟丗丄丅丐世业丏下() { }

}
