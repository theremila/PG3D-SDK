//Type is in global namespace

[RequireComponent(typeof(AudioSource))]
internal class SpleefBlockItem : MonoBehaviour, 世一世丝三丅丗东丏
{
	[CompilerGenerated]
	private sealed class 丏丑丆业丂且丂丏丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SpleefBlockItem <>4__this; //Field offset: 0x20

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
		public 丏丑丆业丂且丂丏丈(int <>1__state) { }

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
	private sealed class 丏丘丁丏业丟丈丐与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SpleefBlockItem <>4__this; //Field offset: 0x20
		private float <alfa>5__2; //Field offset: 0x28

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
		public 丏丘丁丏业丟丈丐与(int <>1__state) { }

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

	public Single[] liveFromTiers; //Field offset: 0x20
	public float live; //Field offset: 0x28
	public short index; //Field offset: 0x2C
	public Material disolveMaterial; //Field offset: 0x30
	public bool isDamageble; //Field offset: 0x38
	public bool isKilled; //Field offset: 0x39
	private Material 下丙丛丈丈丆丄丅丒; //Field offset: 0x40
	private AudioSource 不万七丞上丝东丅丟; //Field offset: 0x48
	private Renderer 东万丄丐与下丈丅丁; //Field offset: 0x50
	private float 丙丞专业丗丗丙丕丞; //Field offset: 0x58
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x5C
	private bool 丂东丛业丞万丞丑丙; //Field offset: 0x60
	private bool 业世且丆丄业丝丆丌; //Field offset: 0x61

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 35
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 9
	}

	public SpleefBlockItem() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public void GetDamage(float 丛东丁业丅一东七丐) { }

	public void GetDamageRPC(float 丞丘丒丕专业丅丒丅) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	public void KilledChest() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	private void Update() { }

	private Material 丂专丆丘东一世丄丛(int 丆不丂丂不三丙丅一) { }

	private int 下丄丗丗不丁且丛丆() { }

	[IteratorStateMachine(typeof(丏丑丆业丂且丂丏丈))]
	private IEnumerator 丌丈丝不丐丛上丝丞() { }

	[IteratorStateMachine(typeof(丏丘丁丏业丟丈丐与))]
	private IEnumerator 丙丏丁丞不丆丁与七() { }

	private void 丝丛万丐东三与丌与() { }

}
