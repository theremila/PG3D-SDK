//Type is in global namespace

internal class DamageableObjectWithoutDeath : MonoBehaviour, 世一世丝三丅丗东丏, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 丞不三丄业下下丁丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DamageableObjectWithoutDeath <>4__this; //Field offset: 0x20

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
		public 丞不三丄业下下丁丞(int <>1__state) { }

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
	private Action<Single> 东业丆丈丗万丈一东; //Field offset: 0x20
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x28
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x30
	[SerializeField]
	private bool enemyForMyPlayerToo; //Field offset: 0x38
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x3C

	internal event Action<Single> 东业丆丈丗万丈一东
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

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
		 get { } //Length: 4
	}

	public DamageableObjectWithoutDeath() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 七丆丞专东丙丁丁东) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	[IteratorStateMachine(typeof(丞不三丄业下下丁丞))]
	private IEnumerator 上丝丈丌丑丝丁与丛() { }

	private void 丕丝万丙丈丘丞丏丈(float 七丆丞专东丙丁丁东) { }

	[CompilerGenerated]
	internal void 丛丈丑丞专丁七丟丗(Action<Single> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丝一世丈丈与东下丕(Action<Single> 丞丟丙丅下万丒丙七) { }

}
