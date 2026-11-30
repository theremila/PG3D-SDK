//Type is in global namespace

internal sealed class PlayerAnimationWrapper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆世丌七丂丆丛丂且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerAnimationWrapper <>4__this; //Field offset: 0x20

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
		public 丆世丌七丂丆丛丂且(int <>1__state) { }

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

	private struct 三丄丗丙三专丛不业
	{
		internal const string 七丝专丆一下丄且且; //Field offset: 0x0
		internal const string 丝不东世丗丘丂丞世; //Field offset: 0x0
		internal const string 下丆专丘丕丘且丙丁; //Field offset: 0x0
		internal const string 丒丝万丘与与一丐丝; //Field offset: 0x0
		internal const string 丝丝丁丙且丘上丕丛; //Field offset: 0x0
		internal const string 世丅丁丛丒丙丙万七; //Field offset: 0x0
		internal const string 丂不下丏东丈丄与上; //Field offset: 0x0
		internal const string 丙且专丅与与丗丂丒; //Field offset: 0x0
		internal const string 丙丐三专丞七且丘三; //Field offset: 0x0
		internal const string 丈业三世丗上丂丌丌; //Field offset: 0x0
		internal const string 丂世丙丈丒丌业一三; //Field offset: 0x0

	}

	internal enum 丕丕丙丛丕不丈世丐 : int
	{
		Walk = 0,
		Crouch = 1,
		Injured = 2,
		InAir = 3,
		Glider = 4,
		FreeFly = 5,
		DineFly = 6,
		Standing_Idle = 7,
		Ladder = 8,
		InVehicleDriver = 9,
		InVehicleNotDriver = 10,
		HitByVehicle = 11,
	}

	internal static readonly float 丝丗七业丂上丐与丁; //Field offset: 0x0
	internal static readonly float 丐丁一丞丕丕丑不不; //Field offset: 0x4
	public Animator animator; //Field offset: 0x20
	[HideInInspector]
	public float lastShootingTime; //Field offset: 0x28
	[SerializeField]
	internal Transform[] spineBones; //Field offset: 0x30
	private bool 下丐丙下丐丁丝丑专; //Field offset: 0x38
	[SerializeField]
	private float agressiveRotationCooldown; //Field offset: 0x3C
	private float 专丂丅世业丂丗丏业; //Field offset: 0x40
	[SerializeField]
	private 丕丕丙丛丕不丈世丐 currentState; //Field offset: 0x44
	private Quaternion 丁丏东丞丙与丁世丗; //Field offset: 0x48
	[SerializeField]
	private float freeRotationReturnSpeed; //Field offset: 0x58
	[SerializeField]
	private Transform headBone; //Field offset: 0x60
	private float 丌丂丞丙丆一丟丑丛; //Field offset: 0x68
	[SerializeField]
	private float landingHeadMoveSpeed; //Field offset: 0x6C
	private float 东东丝丈七丑丑丛丈; //Field offset: 0x70
	private Vector2 业三业丕丟三丗丑丏; //Field offset: 0x74
	private float 三丙与且丝丈不世一; //Field offset: 0x7C
	private float 世丏丁三七丆不专丈; //Field offset: 0x80
	private float 丈三上丂丂万一上丗; //Field offset: 0x84
	private bool 丕丌万丞业丞三丄丅; //Field offset: 0x88
	private Vector3 丟丗丄丆丁丏丈丆三; //Field offset: 0x8C
	private Vector3 丅丏丛丄丕七丏且东; //Field offset: 0x98
	private float 一上且丏丅丆丘七三; //Field offset: 0xA4
	private float 丂丄丆丂丞丘丟丛不; //Field offset: 0xA8
	[SerializeField]
	private float maxFreeRotation; //Field offset: 0xAC
	[SerializeField]
	private float maxHeadRotationDown; //Field offset: 0xB0
	[SerializeField]
	private float maxHeadRotationUp; //Field offset: 0xB4
	[SerializeField]
	private float maxLandingHeadMove; //Field offset: 0xB8
	private Coroutine 丆业丐业七上丆丗丈; //Field offset: 0xC0
	[SerializeField]
	private PlayerMovementsSoundsController movementsSounds; //Field offset: 0xC8
	private bool 业世丕丂丅世丂一丗; //Field offset: 0xD0
	[SerializeField]
	private float movingAnimationsLerpSpeed; //Field offset: 0xD4
	private float 丁且丝丙一与三丁三; //Field offset: 0xD8
	[SerializeField]
	private float networkAnimationsLerpSpeed; //Field offset: 0xDC
	private bool 业丄一丈丕丌丏七东; //Field offset: 0xE0
	[SerializeField]
	private float onRealeseJoystickAnimationsLerpSpeed; //Field offset: 0xE4
	private int 丞丒丝七丈丆丘不丙; //Field offset: 0xE8
	private int 丏丈丑丞丛丞丙丐丙; //Field offset: 0xEC
	private int 丑业丝专三丛丂七三; //Field offset: 0xF0
	private int 丞业丐丌与万丞丗下; //Field offset: 0xF4
	private int 世与丙丒丌丗丛丂不; //Field offset: 0xF8
	private int 丐丙丞丝丛一丆专不; //Field offset: 0xFC
	private int 下丌万三业丈且丂丝; //Field offset: 0x100
	private int 业丌丟不丞丛东丐丛; //Field offset: 0x104
	private int 且丌丛丛丌丌丝丞丅; //Field offset: 0x108
	private int 万丘丒丑丝丛丝丝丏; //Field offset: 0x10C
	[SerializeField]
	private FirstPersonControlSharp playerControl; //Field offset: 0x110
	private 丕丕丙丛丕不丈世丐 上丌专丅丑丏丅丘业; //Field offset: 0x118
	private bool 世丕丟丙丂丄丟与丕; //Field offset: 0x11C
	[SerializeField]
	private Transform rootBone; //Field offset: 0x120
	[SerializeField]
	private float rotationAnimationsLerpSpeed; //Field offset: 0x128
	[SerializeField]
	private float rotationMoveSpeedModifier; //Field offset: 0x12C
	[SerializeField]
	private float spineRotationDifK; //Field offset: 0x130
	private float 三丑三丄丑丗一不丘; //Field offset: 0x134
	private 东丐丏丛与丆与丁不 丞丕上三丏下一丏丙; //Field offset: 0x138
	[SerializeField]
	private float torsoRotationMultiplier; //Field offset: 0x140
	private int 丅世丆丑丅丕丙丘丁; //Field offset: 0x144
	private int 丌不丙丗且不丂丝一; //Field offset: 0x148
	private int 万丅万下丟不丅丂一; //Field offset: 0x14C
	private int 丄丙丁下丌丅丂下七; //Field offset: 0x150
	private int 丛业丌下丝丗不丕丑; //Field offset: 0x154
	[SerializeField]
	private Transform weaponPoint; //Field offset: 0x158
	[SerializeField]
	private Transform weaponPointNotMine; //Field offset: 0x160
	[SerializeField]
	private Transform FPSPlayerGameObjectContainer; //Field offset: 0x168
	[SerializeField]
	private Transform FPSCamContainer; //Field offset: 0x170
	[SerializeField]
	private Transform FPSGameObjectPosContainer; //Field offset: 0x178
	private float 三东世上三丘丗丄丙; //Field offset: 0x180
	[Header("Weapon walk Animation")]
	[SerializeField]
	private float weaponWalkAnimationDuration; //Field offset: 0x184
	[SerializeField]
	private float weaponLerpToIdleSpeed; //Field offset: 0x188
	[SerializeField]
	private CurveAnimationEntry[] weaponWalkAnimationEntries; //Field offset: 0x190
	private float 七东丂丞且丝丘丄不; //Field offset: 0x198
	private Vector3 丂一丛丙万丘上丂丘; //Field offset: 0x19C
	private Vector3 丛三丞万与七丒丝丝; //Field offset: 0x1A8
	[Header("Weapon Idle Animation")]
	[SerializeField]
	private float weaponIdleAnimationMinMoving; //Field offset: 0x1B4
	[SerializeField]
	private float weaponIdleAnimationMaxMoving; //Field offset: 0x1B8
	[SerializeField]
	private float weaponIdleAnimationMinRotation; //Field offset: 0x1BC
	[SerializeField]
	private float weaponIdleAnimationMaxRotation; //Field offset: 0x1C0
	[SerializeField]
	private float weaponIdleAnimationRotateSpeed; //Field offset: 0x1C4
	[SerializeField]
	private float weaponIdleAnimationMoveSpeed; //Field offset: 0x1C8
	private float 三丞丅丌丙丕上与专; //Field offset: 0x1CC
	private float 丏丞丛一丛上丑丆丄; //Field offset: 0x1D0
	private float 丆七丄业丘与丐专丛; //Field offset: 0x1D4
	private float 丛丂东业丙丁丟且七; //Field offset: 0x1D8
	[Header("Weapon direction animation")]
	[SerializeField]
	private Transform GameObjectContainer; //Field offset: 0x1E0
	[SerializeField]
	private float weaponDirectionAnimationInertion; //Field offset: 0x1E8
	[SerializeField]
	private float weaponDirectionAnimationLerpSpeed; //Field offset: 0x1EC
	[SerializeField]
	private float weaponDirectionAnimatioMaxAngle; //Field offset: 0x1F0
	private Vector2 万一丌丑丞丆丑丝东; //Field offset: 0x1F4
	public float currentWeaponDirectionRotationZ; //Field offset: 0x1FC
	internal float 与丞丞丆七万下下七; //Field offset: 0x200
	[CompilerGenerated]
	private Vector3 <上上上且丐东丌丞丙>k__BackingField; //Field offset: 0x204
	private bool 万上丁世丘业下丘一; //Field offset: 0x210
	private int 万东丐一世七一丙上; //Field offset: 0x214
	[CompilerGenerated]
	private float <丗丛专丕丘七专丂丁>k__BackingField; //Field offset: 0x218
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x220

	private Animation 七东丌丂丆丛丟丑丞
	{
		private get { } //Length: 266
	}

	internal bool 丄丅上专丕丆丄业专
	{
		internal get { } //Length: 8
	}

	internal bool 三与下丁业丐与一丅
	{
		internal get { } //Length: 5
		internal set { } //Length: 225
	}

	internal 丕丕丙丛丕不丈世丐 丌三丞世丂丈不丌专
	{
		internal get { } //Length: 4
		internal set { } //Length: 1343
	}

	internal bool 专丕且下丅丟且丐万
	{
		internal get { } //Length: 225
	}

	internal float 丗下不丅业不不丑丘
	{
		internal get { } //Length: 34
	}

	internal Vector3 丘下丏万丙丘不丗丒
	{
		[CompilerGenerated]
		internal get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	internal float 丙丂丈丑丂万丛万世
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	private static PlayerAnimationWrapper() { }

	public PlayerAnimationWrapper() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public void OnLanding() { }

	public void PlayGetHit() { }

	public void ResetCurrentLadderDelta() { }

	public void ResetFreeRotation() { }

	public void SetLastOnLadder() { }

	private void Start() { }

	private void 一丒七丌业丙丕丟专(Vector2 丗丁丅丞一丅丟丙丌) { }

	internal void 一丝丌且丅丕上且丗() { }

	internal float 丁上丕三东丕丌东专(丕丕丙丛丕不丈世丐 东丏丝丘与丆七与丌) { }

	[IteratorStateMachine(typeof(丆世丌七丂丆丛丂且))]
	private IEnumerator 丄上丅丕业且丟丂丅() { }

	private void 丆丗丌世丐专丅七东() { }

	internal void 丈一丌一三丑丐丏七(bool 一丆万丟丒丕丄且下, int 与下七丁丅丞万丈丗) { }

	private void 下丆丄不丕丁丙万与() { }

	internal 丕丕丙丛丕不丈世丐 下丟下上上上丂丆一() { }

	private void 丌世丝丄业丕丌丑丝() { }

	internal bool 不三三丁且世丌丗丛() { }

	internal void 与东丂丝丁丏丗丗世(Quaternion 丗世业丝丄丏与专一, bool 丄丟丈业与东丏丄丘 = false) { }

	private void 丑丅一业丘与丅丙东(bool 丟丁丆丈上业业丆上) { }

	internal void 专丈丘丄与丄万丐业() { }

	internal void 专世业丟世丄丙丁专() { }

	internal float 丗万丅丟丙丅丘丒不() { }

	[CompilerGenerated]
	private void 且上万三丈丗万与一(Vector3 丞丟丟上七丗不下丐) { }

	private Animation 且丗丙丟业丁丅万丆() { }

	internal 丕丕丙丛丕不丈世丐 丕丂丒丌丅专丅东业() { }

	internal bool 丕丟丝丌丘丙丈丌万() { }

	internal void 世丏丞不万下三世丄(丕丕丙丛丕不丈世丐 丞丟丟上七丗不下丐) { }

	private void 丛与不世七丐丈上业() { }

	private void 丛丐丏且丑万丆丗丒() { }

	[CompilerGenerated]
	private void 东丒丆丆世不万丌丂(float 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal Vector3 丞一东丅与丕丈世东() { }

	[CompilerGenerated]
	internal float 丞丁丞一下丛丏丆不() { }

	internal void 丞丏一七丏上丏丞三(bool 丞丟丟上七丗不下丐) { }

	internal bool 丟丁丟丗丂七丆一专() { }

}
