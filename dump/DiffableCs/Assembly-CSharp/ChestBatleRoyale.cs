//Type is in global namespace

internal class ChestBatleRoyale : MonoBehaviour, 东与一丈丄丅丒丟丁
{
	internal enum 一丏丛丛丕与丅东丗 : int
	{
		Off = 0,
		Chest = 1,
		End = 2,
	}

	[CompilerGenerated]
	private sealed class 丆丏丕丙丁丝七东业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ChestBatleRoyale <>4__this; //Field offset: 0x20
		private float <timer>5__2; //Field offset: 0x28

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
		public 丆丏丕丙丁丝七东业(int <>1__state) { }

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

	internal enum 丆丝世一丈丐万丏丗 : int
	{
		Small = 0,
		Big = 1,
		Royale = 2,
		AirDrop = 3,
		Gadget = 4,
	}

	[CompilerGenerated]
	private sealed class 丏三丄世丆丄丅上丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ChestBatleRoyale <>4__this; //Field offset: 0x20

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
		public 丏三丄世丆丄丅上丞(int <>1__state) { }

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

	internal enum 业且业丕世丅丟丆与 : int
	{
		None = 0,
		Weapon = 1,
		Gadget = 2,
		Consumable = 3,
		Portalium = 4,
	}

	public 丆丝世一丈丐万丏丗 typeChest; //Field offset: 0x20
	private 且世不丟丗丄丆七三 丌丆东丒万丝业丛丘; //Field offset: 0x28
	public float sqrDistanceMin; //Field offset: 0x30
	public short index; //Field offset: 0x34
	public AudioClip brokenAudio; //Field offset: 0x38
	public Transform chest; //Field offset: 0x40
	private Vector3 与三专业丛丘丅丟丌; //Field offset: 0x48
	public GameObject chestSmoke; //Field offset: 0x58
	[HideInInspector]
	public 一丏丛丛丕与丅东丗 state; //Field offset: 0x60
	private bool 丙丗与世丐且一丌丕; //Field offset: 0x64
	public bool isBonusUsed; //Field offset: 0x65
	private Coroutine 三丝丞丂丗上下丙丟; //Field offset: 0x68
	[CompilerGenerated]
	private Transform <丌丌万丌且七万下丅>k__BackingField; //Field offset: 0x70
	private Animation 丒且丆丙丛丙丂专丂; //Field offset: 0x78
	private bool 丈丞丑三丘业与丗丌; //Field offset: 0x80
	private 东丐丏丛与丆与丁不 丐七一与丈丁丗丌丙; //Field offset: 0x88
	private AudioSource 业丗东丂丁丂丙一丂; //Field offset: 0x90
	private SkinnedMeshRenderer 丏且下丐丌万丐世东; //Field offset: 0x98
	[SerializeField]
	private GameObject royaleChest; //Field offset: 0xA0
	[SerializeField]
	private GameObject royaleChestLow; //Field offset: 0xA8
	[SerializeField]
	private GameObject marker; //Field offset: 0xB0
	private Coroutine 丟丕三丈东丄下丟下; //Field offset: 0xB8
	private float 世丌专丈丁丄丕与丁; //Field offset: 0xC0
	public float progressLockMineBonus; //Field offset: 0xC4
	private float 上丝丈丞丞三且丗丌; //Field offset: 0xC8
	private float 丅不业丅丁丒丕丌一; //Field offset: 0xCC
	private float 下业七丏丌丈专丗丒; //Field offset: 0xD0
	private bool 丅一丙三丞丅丕下丌; //Field offset: 0xD4
	private float 丕丘下且丕丂丛业丛; //Field offset: 0xD8
	private bool 与三且丁不专丞丟丁; //Field offset: 0xDC
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0xE0

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 9
	}

	internal Transform 三上丁丗丒上七丏丗
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool 业下丏丛丅业丌上丝
	{
		 get { } //Length: 17
		 set { } //Length: 4
	}

	public override int 业丑东东丌业丅丅丒
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool 东世丈丙且上丝丂丞
	{
		 get { } //Length: 3
	}

	public ChestBatleRoyale() { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

	private void Awake() { }

	public bool get_IsActiveChest() { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public float GetGamePlayForBaseGamePlay(int 丄丙丟丄丝丞专丁丕, int 丝下丙丁丒下丛下丁) { }

	public void HideForce() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void OnDestroy() { }

	private void OnDrawGizmos() { }

	public void set_IsActiveChest(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	public void SetBonusState() { }

	public void UpdateChest(bool 一丂丝丌与丅与丒丙, bool 丈丗下丗世丐丒丛丘, float 上丁专且丙丕丑专丘, bool 且专丒下丒丙世丞丙, Vector3 丛丕业不丙丅丗丒丄, bool 丒丁且下丁下专三万) { }

	[CompilerGenerated]
	private void 七丞下三丁丒丏丄丅(Transform 丞丟丟上七丗不下丐) { }

	internal byte 七丞东七丈丙丛三丌() { }

	private override Transform 上万丐丄世丞丈丁东() { }

	internal 丘丘丑业丐三丅丒丁 与丂与丒上丄丈丐东(int 与万世丙丄丏丂丑与) { }

	[CompilerGenerated]
	internal Transform 丐丑丂丂丕丂丟三丝() { }

	internal void 丐丑不丆上专丂丒丄(且世不丟丗丄丆七三 丌丆东丒万丝业丛丘) { }

	[IteratorStateMachine(typeof(丆丏丕丙丁丝七东业))]
	private IEnumerator 丑七一丌丝不一世丄() { }

	internal void 专一丐丟下七丞丁且(byte 丗不专下丒丗丞丝丄) { }

	internal int 业七丕丄丆丝丑丏世() { }

	internal void 业万丅丝丗东丌东丅(bool 三东上业专丆丑三丟) { }

	[IteratorStateMachine(typeof(丏三丄世丆丄丅上丞))]
	private IEnumerator 丞丂一万且且一丐丈() { }

}
