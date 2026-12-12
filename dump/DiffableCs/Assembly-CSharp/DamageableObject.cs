//Type is in global namespace

internal class DamageableObject : MonoBehaviour, 世一世丝三丅丗东丏, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 东丏丁丒七与丐专上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DamageableObject <>4__this; //Field offset: 0x20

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
		public 东丏丁丒七与丐专上(int <>1__state) { }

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
	private Action<DamageableObject> 丐丝丑下不丌丌丟丆; //Field offset: 0x20
	[CompilerGenerated]
	private Action<DamageableObject> 丛万且下与三一世丁; //Field offset: 0x28
	[CompilerGenerated]
	private Action 东业丆丈丗万丈一东; //Field offset: 0x30
	[CompilerGenerated]
	private Action 丛丂丆专业丐下且专; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丂丟且上三丕一且世; //Field offset: 0x40
	[SerializeField]
	private DamageableObjectResist _resist; //Field offset: 0x48
	public bool isEnemyToMe; //Field offset: 0x50
	[SerializeField]
	private float _health; //Field offset: 0x54
	public bool isImmortal; //Field offset: 0x58
	public bool disableOnKill; //Field offset: 0x59
	[CompilerGenerated]
	private float <万下丂下丂丞万丟丝>k__BackingField; //Field offset: 0x5C
	private float 下丌一丕三丐业丈丂; //Field offset: 0x60
	private bool 不丘三丟丏丘丒丏万; //Field offset: 0x64
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x68
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x70
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0x78
	[SerializeField]
	private bool _useMultipler; //Field offset: 0x80
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x84

	internal event Action 丂丟且上三丕一且世
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<DamageableObject> 丐丝丑下不丌丌丟丆
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action 丛丂丆专业丐下且专
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<DamageableObject> 丛万且下与三一世丁
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action 东业丆丈丗万丈一东
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 35
	}

	internal float 下丛丐万三丏丑丏丝
	{
		internal get { } //Length: 6
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	public private float 丞丌三丞下丅万东七
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 6
	}

	public DamageableObject() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	private void Awake() { }

	public override bool get_isLivingTarget() { }

	[CompilerGenerated]
	public float get_LastDamage() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 七丆丞专东丙丁丁东, int 丁三丒丆不业丒丁业) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	[CompilerGenerated]
	internal void 丁且丙丘丅三丅丑七(Action<DamageableObject> 丞丟丙丅下万丒丙七) { }

	private void 七与丑下一丘丘世与() { }

	[CompilerGenerated]
	internal void 丄丝丄丕专丛丁丟丈(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 三丅丏专丗丌丟丙丝(float 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 三业丂丅一丕下丟三(Action<DamageableObject> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(东丏丁丒七与丐专上))]
	private IEnumerator 上丝丈丌丑丝丁与丛() { }

	internal void 下且丟丕丏丆万专丞() { }

	[CompilerGenerated]
	internal void 不丟专丙与七与丐下(Action 丞丟丙丅下万丒丙七) { }

	private void 丕丝万丙丈丘丞丏丈(float 七丆丞专东丙丁丁东) { }

	[CompilerGenerated]
	internal void 丘七不丅东一丄七世(Action<DamageableObject> 丞丟丙丅下万丒丙七) { }

	private void 丘万业丝丐丝丄丆丝(bool 丐丆丗下丙世东业丅) { }

	internal void 丘丞丅三丌东丂上且(float 万丏丌业东丈丏丅丗) { }

	internal void 丙丂丟东丘与丙丙专(PhotonView 世丄与丛丌丑且世业) { }

	[CompilerGenerated]
	internal void 业业与丏丟丘丕丒丁(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丛七丒丏丄上下丞丐(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丛丈丑丞专丁七丟丗(Action 丞丟丙丅下万丒丙七) { }

	internal void 丛丈东下丛与丅丈丘(float 万丏丌业东丈丏丅丗) { }

	internal void 丛丛一丈丛专与丁丟(BotChangeDamageMaterial 丅丐丅丌一七不与一, List<BotChangeDamageMaterial> 丌丐专且丛与业与不) { }

	[CompilerGenerated]
	internal void 东七丘七丒丞不丁东(Action<DamageableObject> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丝一世丈丈与东下丕(Action 丞丟丙丅下万丒丙七) { }

	internal float 丟丒丕世不丏业丘丗() { }

}
