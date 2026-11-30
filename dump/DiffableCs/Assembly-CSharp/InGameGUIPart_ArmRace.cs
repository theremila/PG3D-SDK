//Type is in global namespace

public class InGameGUIPart_ArmRace : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 丒丆业丞丁丛丌与丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丒丆业丞丁丛丌与丏(int <>1__state) { }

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
	private Vector3 丑七世世丝丅丟万丂; //Field offset: 0x100
	[SerializeField]
	private SimpleTweenePlayer myPlayerFinal; //Field offset: 0x110
	private bool 七七不世世东丅丘世; //Field offset: 0x118
	[SerializeField]
	private SimpleTweenePlayer enemyPlayerFinal; //Field offset: 0x120
	private bool 上丑丕三丌丑丐七世; //Field offset: 0x128
	private AudioSource 下上且与世下丙万丘; //Field offset: 0x130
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

	private bool 七丑且丌丐丙丝三与
	{
		private get { } //Length: 451
	}

	public InGameGUIPart_ArmRace() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 丆丞不丕且丞业不丌() { }

	private void 与丄丄丞丕丒丒丞下(int 世与丘丛丛丐万丑与) { }

	private void 丘七不万三丌丕丟与(int 丁丒丞七下专丅且业) { }

	private void 业丅丈七丟丁东丝丏() { }

	private void 东丅丌七且一丂丏丌() { }

	private bool 东下丞丑丈业丒万上() { }

	[IteratorStateMachine(typeof(丒丆业丞丁丛丌与丏))]
	private IEnumerator 丝丈下不丁丟丞丟上() { }

}
