//Type is in global namespace

internal sealed class PlayerAnimationWrapper : MonoBehaviour
{
	internal enum 丅东专一丗丝丄丈丐 : int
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

	[CompilerGenerated]
	private sealed class 丆丙世丕丞一丘世丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆丙世丕丞一丘世丌(int <>1__state) { }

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

	private struct 丏业丞丕一丄业七丂
	{
		internal const string 一东三七业丕丐丌丏; //Field offset: 0x0
		internal const string 丙业丘丗丌丗上万万; //Field offset: 0x0
		internal const string 丒丏三丈丒丂丞七七; //Field offset: 0x0
		internal const string 丟世上丘东丟丂世丁; //Field offset: 0x0
		internal const string 丐丝丙丘丗丙东丄丄; //Field offset: 0x0
		internal const string 丁三丑丝丌丘业丌七; //Field offset: 0x0
		internal const string 业东丄丝上且丙丙丂; //Field offset: 0x0
		internal const string 万丆丆丐丞万丝三上; //Field offset: 0x0
		internal const string 世三丛万七一丒万丏; //Field offset: 0x0
		internal const string 专丟丁丟丛丈丝丙丈; //Field offset: 0x0
		internal const string 世业丌丝丅丑丙丏丑; //Field offset: 0x0

	}

	internal static readonly float 丟丈七三一下世丟丆; //Field offset: 0x0
	internal static readonly float 丒专丐丞世丒丏丕丙; //Field offset: 0x4
	public Animator animator; //Field offset: 0x20
	[HideInInspector]
	public float lastShootingTime; //Field offset: 0x28
	[SerializeField]
	internal Transform[] spineBones; //Field offset: 0x30
	private bool 业东丛七丙丗丆丒丐; //Field offset: 0x38
	[SerializeField]
	private float agressiveRotationCooldown; //Field offset: 0x3C
	private float 丛丁三丙不丞丒万丏; //Field offset: 0x40
	[SerializeField]
	private 丅东专一丗丝丄丈丐 currentState; //Field offset: 0x44
	private Quaternion 丂丅丒东丌不专丛丑; //Field offset: 0x48
	[SerializeField]
	private float freeRotationReturnSpeed; //Field offset: 0x58
	[SerializeField]
	private Transform headBone; //Field offset: 0x60
	private float 七丒丛丒丏丂丅丞丈; //Field offset: 0x68
	[SerializeField]
	private float landingHeadMoveSpeed; //Field offset: 0x6C
	private float 下丈世不丛与下丞丞; //Field offset: 0x70
	private Vector2 丝丑丒下东丕丙丘丈; //Field offset: 0x74
	private float 丙三丐丁丌丒东丌不; //Field offset: 0x7C
	private float 专丑下丝丗丝下专上; //Field offset: 0x80
	private float 丒丟丘与万丛丅业且; //Field offset: 0x84
	private bool 丐丄丒丏丟丌专丈丑; //Field offset: 0x88
	private Vector3 丝丝丆丟与丆丞下七; //Field offset: 0x8C
	private Vector3 丏丁世丈且东专丗丒; //Field offset: 0x98
	private float 七丞丏不七丘专丐七; //Field offset: 0xA4
	private float 丆与丆丁丑丝丗且三; //Field offset: 0xA8
	[SerializeField]
	private float maxFreeRotation; //Field offset: 0xAC
	[SerializeField]
	private float maxHeadRotationDown; //Field offset: 0xB0
	[SerializeField]
	private float maxHeadRotationUp; //Field offset: 0xB4
	[SerializeField]
	private float maxLandingHeadMove; //Field offset: 0xB8
	private Coroutine 丗与业三不丙万丛三; //Field offset: 0xC0
	[SerializeField]
	private PlayerMovementsSoundsController movementsSounds; //Field offset: 0xC8
	private bool 且丏丅丟东丟丟丂丗; //Field offset: 0xD0
	[SerializeField]
	private float movingAnimationsLerpSpeed; //Field offset: 0xD4
	private float 丟丂丙七丕丄一丌业; //Field offset: 0xD8
	[SerializeField]
	private float networkAnimationsLerpSpeed; //Field offset: 0xDC
	private bool 丘与丑丟不丏丅业丄; //Field offset: 0xE0
	[SerializeField]
	private float onRealeseJoystickAnimationsLerpSpeed; //Field offset: 0xE4
	private int 丘丝丂专丏上上东丙; //Field offset: 0xE8
	private int 丗且世丏丕上丈丟丏; //Field offset: 0xEC
	private int 七业丞丟丙丝丝丌丟; //Field offset: 0xF0
	private int 丈丙丆丌丈业丛与万; //Field offset: 0xF4
	private int 丕丅丕世丈丒三上丛; //Field offset: 0xF8
	private int 丈丌丒丂与一三丗世; //Field offset: 0xFC
	private int 丗专丟丗丌东丒丐丐; //Field offset: 0x100
	private int 丁丐下业丄不且丈丐; //Field offset: 0x104
	private int 丟丅丝丌丏丏丅三丛; //Field offset: 0x108
	private int 丏丏丏丝业万三丈一; //Field offset: 0x10C
	[SerializeField]
	private FirstPersonControlSharp playerControl; //Field offset: 0x110
	private 丅东专一丗丝丄丈丐 丌三丅丝丕丟丁与丘; //Field offset: 0x118
	private bool 七丟丙丑世不丛丒丁; //Field offset: 0x11C
	[SerializeField]
	private Transform rootBone; //Field offset: 0x120
	[SerializeField]
	private float rotationAnimationsLerpSpeed; //Field offset: 0x128
	[SerializeField]
	private float rotationMoveSpeedModifier; //Field offset: 0x12C
	[SerializeField]
	private float spineRotationDifK; //Field offset: 0x130
	private float 专丙东东丛丅丂一下; //Field offset: 0x134
	private 丛三且丞世丁丈丈丈 丐丗丈丏丟丝丄一丙; //Field offset: 0x138
	[SerializeField]
	private float torsoRotationMultiplier; //Field offset: 0x140
	private int 丟且上丈丑一东丈丑; //Field offset: 0x144
	private int 专丑丂丆丟丛丅丗丆; //Field offset: 0x148
	private int 丕丑三丅东丕丘丝与; //Field offset: 0x14C
	private int 下丗丏不一丘一丝世; //Field offset: 0x150
	private int 丏与丙且七丛丒丌七; //Field offset: 0x154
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
	private float 丐丐丙丌丂丄丗丛三; //Field offset: 0x180
	[Header("Weapon walk Animation")]
	[SerializeField]
	private float weaponWalkAnimationDuration; //Field offset: 0x184
	[SerializeField]
	private float weaponLerpToIdleSpeed; //Field offset: 0x188
	[SerializeField]
	private CurveAnimationEntry[] weaponWalkAnimationEntries; //Field offset: 0x190
	private float 丐七丗丑专上业丈不; //Field offset: 0x198
	private Vector3 丂与丕不业丄丛不下; //Field offset: 0x19C
	private Vector3 丝丈丌上万世七丅丅; //Field offset: 0x1A8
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
	private float 丛三丘丌丁丂丝丗万; //Field offset: 0x1CC
	private float 丄丅丟万且丄丗丆七; //Field offset: 0x1D0
	private float 丆与丈丟且丑专丈丅; //Field offset: 0x1D4
	private float 与丁下丈丛丆业丐丕; //Field offset: 0x1D8
	[Header("Weapon direction animation")]
	[SerializeField]
	private Transform GameObjectContainer; //Field offset: 0x1E0
	[SerializeField]
	private float weaponDirectionAnimationInertion; //Field offset: 0x1E8
	[SerializeField]
	private float weaponDirectionAnimationLerpSpeed; //Field offset: 0x1EC
	[SerializeField]
	private float weaponDirectionAnimatioMaxAngle; //Field offset: 0x1F0
	private Vector2 专丂丆不丗世丕丏东; //Field offset: 0x1F4
	public float currentWeaponDirectionRotationZ; //Field offset: 0x1FC
	internal float 丌丙东丐与万丘上丐; //Field offset: 0x200
	[CompilerGenerated]
	private Vector3 <专专丑丗丆丝丈万丄>k__BackingField; //Field offset: 0x204
	private bool 世万丏丆丁丝丑丅丅; //Field offset: 0x210
	private int 丗丝丞丈丌三丐丒三; //Field offset: 0x214
	[CompilerGenerated]
	private float <丂丛丏丟且丛丆丅丘>k__BackingField; //Field offset: 0x218
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x220

	internal Vector3 一丂丄丝丄丂丟下丙
	{
		[CompilerGenerated]
		internal get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	private Animation 丁丕丈业且丝与七三
	{
		private get { } //Length: 266
	}

	internal float 丈上丑丂丑业世上丞
	{
		internal get { } //Length: 34
	}

	internal float 与丆不丄世丁专丄且
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal bool 与丟丄丛丒七丈丗东
	{
		internal get { } //Length: 225
	}

	internal 丅东专一丗丝丄丈丐 丏丏丁不下专且丆东
	{
		internal get { } //Length: 4
		internal set { } //Length: 1343
	}

	internal bool 丐丗世丈专丄丛丗不
	{
		internal get { } //Length: 5
		internal set { } //Length: 225
	}

	internal bool 丙世上万业丂丄丂七
	{
		internal get { } //Length: 8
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

	internal bool 丂丒丌丂丏丐丘东东() { }

	internal void 七东丁专丘丌丗丛下() { }

	private void 丆丟丗丞丑丁七东下() { }

	internal bool 万专业丘丟一丆丈丌() { }

	private void 万丗丛丐丂且一丟丝() { }

	internal void 万丛丗丒一丘下丂下() { }

	internal bool 与七不丒七丅丕丄上() { }

	private void 丏丛丘下丟下丗丆业(bool 东专业专一丕不丕万) { }

	[CompilerGenerated]
	internal Vector3 丐丏丁丛丟丟下丐丘() { }

	[IteratorStateMachine(typeof(丆丙世丕丞一丘世丌))]
	private IEnumerator 丑丗丗丕一丝丄丆专() { }

	private void 丒七丗丌丂世东丘丆() { }

	internal void 丒三三丈业丙且丌丝(丅东专一丗丝丄丈丐 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丒丛丐丒丘丒且丛三(Vector3 丞丟丙丅下万丒丙七) { }

	internal float 丒东丛丏与与且丝业(丅东专一丗丝丄丈丐 丏且三丆丘丗丙专与) { }

	private void 专丅世丌世丘万三丛(Vector2 东丝丛不不不万丙且) { }

	internal 丅东专一丗丝丄丈丐 专业一丄丅丌丑丄丏() { }

	private void 且七丁丄丛不丛东丞() { }

	internal 丅东专一丗丝丄丈丐 且世七丁丆七万与丗() { }

	internal void 且丝丟业业下丟丒业(Quaternion 丝三丅一丁丁一七丞, bool 丂与业下丟丙丕丏三 = false) { }

	internal void 世丈丂世下上七且专(bool 下丂上丂三一万下与, int 丏下与丆七丄丛丂丏) { }

	internal float 丘丛丑丑丘三丂丘丘() { }

	internal void 丙丝丛世七丘七丞世(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 东业丁下丅丄丝东丙(float 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal float 丝一业丗丛丈世丆丟() { }

	private void 丝丟丑丈专丂七丕丂() { }

	private Animation 丞不业不丙丑世不丈() { }

	internal void 丞丛不与丅丈一丝丐() { }

}
