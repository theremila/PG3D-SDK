//Type is in global namespace

internal class ChestBatleRoyale : MonoBehaviour, 世一世丝三丅丗东丏
{
	internal enum 一丘丘上丈丗上丅丙 : int
	{
		Off = 0,
		Chest = 1,
		End = 2,
	}

	[CompilerGenerated]
	private sealed class 且丄丈丆丈与世丗上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丄丈丆丈与世丗上(int <>1__state) { }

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

	internal enum 丕丅万万丕上世三一 : int
	{
		None = 0,
		Weapon = 1,
		Gadget = 2,
		Consumable = 3,
		Portalium = 4,
	}

	internal enum 丙与丟下丏丈丈丕七 : int
	{
		Small = 0,
		Big = 1,
		Royale = 2,
		AirDrop = 3,
		Gadget = 4,
	}

	[CompilerGenerated]
	private sealed class 业丌丏且丙丟三丝东 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丌丏且丙丟三丝东(int <>1__state) { }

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

	public 丙与丟下丏丈丈丕七 typeChest; //Field offset: 0x20
	private 丄丝丟丏丛一丙丗丂 与万丒东东丗丕下丑; //Field offset: 0x28
	public float sqrDistanceMin; //Field offset: 0x30
	public short index; //Field offset: 0x34
	public AudioClip brokenAudio; //Field offset: 0x38
	public Transform chest; //Field offset: 0x40
	private Vector3 丗七丅下不丆丙丈专; //Field offset: 0x48
	public GameObject chestSmoke; //Field offset: 0x58
	[HideInInspector]
	public 一丘丘上丈丗上丅丙 state; //Field offset: 0x60
	private bool 丞丟丄丙不丌丈丟丝; //Field offset: 0x64
	public bool isBonusUsed; //Field offset: 0x65
	private Coroutine 丛丛丞三丈丂丏不丈; //Field offset: 0x68
	[CompilerGenerated]
	private Transform <丙丄不下万丈丐丆丄>k__BackingField; //Field offset: 0x70
	private Animation 丛且丒丒丄世丈万世; //Field offset: 0x78
	private bool 业丆七丆业丒丗丐万; //Field offset: 0x80
	private 丛三且丞世丁丈丈丈 丐与七丛丝与与丝上; //Field offset: 0x88
	private AudioSource 三上丑丐丝丝丝丁丘; //Field offset: 0x90
	private SkinnedMeshRenderer 一丝与三丏丄丄丝三; //Field offset: 0x98
	[SerializeField]
	private GameObject royaleChest; //Field offset: 0xA0
	[SerializeField]
	private GameObject royaleChestLow; //Field offset: 0xA8
	[SerializeField]
	private GameObject marker; //Field offset: 0xB0
	private Coroutine 丕丗丄丁一三丈业丕; //Field offset: 0xB8
	private float 一下丘丞丗且丅丈下; //Field offset: 0xC0
	public float progressLockMineBonus; //Field offset: 0xC4
	private float 专丟七丘上丁专东丙; //Field offset: 0xC8
	private float 丆丝且丞且丗丘万丑; //Field offset: 0xCC
	private float 丒上东不万丒丅东丙; //Field offset: 0xD0
	private bool 丆下丞丁丝丁丏丒世; //Field offset: 0xD4
	private float 丝且丗三丛丑丛丕丄; //Field offset: 0xD8
	private bool 下丙丂业丆下东东丑; //Field offset: 0xDC
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0xE0

	public bool 丂丞丟业业丂专丗丅
	{
		 get { } //Length: 17
		 set { } //Length: 4
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal Transform 丐世上丕万丝上丐世
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 9
	}

	public ChestBatleRoyale() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	private void Awake() { }

	public bool get_IsActiveChest() { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public float GetGamePlayForBaseGamePlay(int 丅世丝下丐世丘上东, int 丑万专丟专东不业丈) { }

	public void HideForce() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	private void OnDestroy() { }

	private void OnDrawGizmos() { }

	public void set_IsActiveChest(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	public void SetBonusState() { }

	public void UpdateChest(bool 丕世丌丄丘丝丏下丌, bool 东七万上丒且丑东丞, float 不东专丗一丛丒下与, bool 丞丌东下丗丏业丘丘, Vector3 丑丝丆丅东丙丙丂丗, bool 丐丑且丒且丒丕丈丛) { }

	internal void 丂丙丌世且丕专上一(bool 丗与七丏丝丄丙上丅) { }

	internal byte 丈丞丑丝丛专东丕一() { }

	[IteratorStateMachine(typeof(且丄丈丆丈与世丗上))]
	private IEnumerator 上丈一与下丆丞丈丅() { }

	internal void 不丆丆丟不七且丟专(丄丝丟丏丛一丙丗丂 与万丒东东丗丕下丑) { }

	internal 世与丟东三与丙丝丄 丑七丆丒下三丞丅丘(int 不丐世丄上丗七与丄) { }

	private override Transform 丒丅下丒丛丅丗丐丛() { }

	[CompilerGenerated]
	internal Transform 丒丈丈万一丁丁且丞() { }

	[CompilerGenerated]
	private void 专丆丑丈业专且丅丞(Transform 丞丟丙丅下万丒丙七) { }

	internal void 业丗丘丗世下丏上万(byte 上丗丝万七丅丏万且) { }

	internal int 东丞丆丟专丝下且丞() { }

	[IteratorStateMachine(typeof(业丌丏且丙丟三丝东))]
	private IEnumerator 丝丆丞丝丐丅丗东丒() { }

}
