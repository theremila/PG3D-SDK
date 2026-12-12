//Type is in global namespace

public class InGameGUIPart_ArmRace : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 与丅丐丟丆丕丑丌丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameGUIPart_ArmRace <>4__this; //Field offset: 0x20
		private float <moveBack>5__2; //Field offset: 0x28
		private float <timeBetweenLoadouts>5__3; //Field offset: 0x2C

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
		public 与丅丐丟丆丕丑丌丝(int <>1__state) { }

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

	[SerializeField]
	private UILabel playerLevelLabel; //Field offset: 0x28
	[SerializeField]
	private UILabel bestEnemyPlaceLabel; //Field offset: 0x30
	[SerializeField]
	private UILabel bestEnemyLevelLabel; //Field offset: 0x38
	[SerializeField]
	private GameObject crownPlayer; //Field offset: 0x40
	[SerializeField]
	private GameObject crownEnemy; //Field offset: 0x48
	[SerializeField]
	private GameObject leaderObj; //Field offset: 0x50
	[SerializeField]
	private GameObject secondPlaceObj; //Field offset: 0x58
	[SerializeField]
	private UITextureMasked prevWeaponIcon; //Field offset: 0x60
	[SerializeField]
	private GameObject prevWeaponSlot; //Field offset: 0x68
	[SerializeField]
	private UILabel prevWeaponLevelLabel; //Field offset: 0x70
	[SerializeField]
	private UITextureMasked curWeaponIcon; //Field offset: 0x78
	[SerializeField]
	private GameObject curWeaponSlot; //Field offset: 0x80
	[SerializeField]
	private UILabel curWeaponLevelLabel; //Field offset: 0x88
	[SerializeField]
	private UITextureMasked nextWeaponIcon; //Field offset: 0x90
	[SerializeField]
	private GameObject nextWeaponSlot; //Field offset: 0x98
	[SerializeField]
	private UILabel nextWeaponLevelLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel curWeaponAmmo; //Field offset: 0xA8
	[SerializeField]
	private GameObject eventGunPlash; //Field offset: 0xB0
	[SerializeField]
	private UILabel curWeaponNameLabel; //Field offset: 0xB8
	public List<ArmRaceGunCell> cells; //Field offset: 0xC0
	[SerializeField]
	private GameObject gunsScroll; //Field offset: 0xC8
	[SerializeField]
	private GameObject gunCellStock; //Field offset: 0xD0
	[SerializeField]
	private WidgetLayout nameWidgetLayout; //Field offset: 0xD8
	public Vector3 startLocalMainGunPos; //Field offset: 0xE0
	public float gunCellXstep; //Field offset: 0xEC
	public float gunCellDistToDelete; //Field offset: 0xF0
	[SerializeField]
	private GameObject gunsPanel; //Field offset: 0xF8
	private Vector3 一东丐丌丞七且上业; //Field offset: 0x100
	[SerializeField]
	private SimpleTweenePlayer myPlayerFinal; //Field offset: 0x110
	private bool 丞丈业丘丛丂业丏丝; //Field offset: 0x118
	[SerializeField]
	private SimpleTweenePlayer enemyPlayerFinal; //Field offset: 0x120
	private bool 丒万东丞丒丘丕东七; //Field offset: 0x128
	private AudioSource 且东丝且丁上丗丄上; //Field offset: 0x130
	[SerializeField]
	private AudioClip soundKill; //Field offset: 0x138
	[SerializeField]
	private AudioClip soundChangeWeapon; //Field offset: 0x140
	[SerializeField]
	private GameObject sampleTween; //Field offset: 0x148
	[SerializeField]
	private List<ArmRaceKillTweener> tweens; //Field offset: 0x150
	[SerializeField]
	private UIGrid tweensGrid; //Field offset: 0x158

	private bool 丟七丞丞专丂丂丂丄
	{
		private get { } //Length: 451
	}

	public InGameGUIPart_ArmRace() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(与丅丐丟丆丕丑丌丝))]
	private IEnumerator 一丘丐丑万与丁丕丈() { }

	private void 丁丛丛丂丅丑三丒世(int 丆丙专丝丞丂丁丆丗) { }

	private void 丄丑下丂丘丞不丌业() { }

	private bool 不丄丄东一丘丁丕业() { }

	private void 丐丅万丞丕丛丄丘丏() { }

	private void 业丁下专丒万业丅专(int 上业丕丞世专三丌丌) { }

	private void 丝丅七三三丐下丝丅() { }

}
