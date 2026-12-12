//Type is in global namespace

public class FortEquipObject : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丏丝世业丂七丆业丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortEquipObject <>4__this; //Field offset: 0x20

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
		public 丏丝世业丂七丆业丐(int <>1__state) { }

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

	protected const float 七三丘丞下丂且丛三; //Field offset: 0x0
	private bool 三一万丟丕业丞丐丟; //Field offset: 0x50
	internal 一七丝业丈一丟丆丁 丌丑丛与不丙丟不与; //Field offset: 0x58
	internal int 丞万丅丕丛丆丏万丘; //Field offset: 0x60
	[HideInInspector]
	public byte fortObjectID; //Field offset: 0x64
	protected string 丁七与不七丆丞丂且; //Field offset: 0x68
	internal string 丈丗与专丘业丏丌下; //Field offset: 0x70
	[Header("Offline mode")]
	public bool offlineMode; //Field offset: 0x78
	public Transform offlineTarget; //Field offset: 0x80
	public float offlineDamage; //Field offset: 0x88
	public float offlineMaxHealthFortObject; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<Single> 丆丅下一丞丕一万丘; //Field offset: 0x90
	[Space(15)]
	public float health; //Field offset: 0x98
	protected float 丗七丂一丅丑丕东丄; //Field offset: 0x9C
	[HideInInspector]
	public double respawnTimer; //Field offset: 0xA0
	protected Transform 上世业且丁丝且丆丘; //Field offset: 0xA8
	internal PlayerDamageable 丛丛一三丗丕丌丑丞; //Field offset: 0xB0
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0xB8
	internal BaseEquipmentController 上丕丑丕丞丈丅丛丌; //Field offset: 0xC0
	internal bool 丅丙三万万丏丆丞上; //Field offset: 0xC8
	private ObjectOnDamagePoisonParams 东七丁丘丂东丅丒丐; //Field offset: 0xD0

	public event Action<Single> 丆丅下一丞丕一万丘
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public bool 丅丐丛丛丞丟万丆丕
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal string 三丌七丛丝丏丝丕丂
	{
		internal get { } //Length: 5
	}

	internal float 丌丘丆三丈丂丒下丟
	{
		internal get { } //Length: 39
	}

	internal float 世丌七不且丈不丕丐
	{
		internal get { } //Length: 469
	}

	internal ObjectOnDamagePoisonParams 丙丑丟且丗丕丞业丟
	{
		internal get { } //Length: 173
	}

	internal float 丛七丙专丗丂丙与丁
	{
		internal get { } //Length: 168
	}

	internal float 丛东丁业丅一东七丐
	{
		internal get { } //Length: 406
	}

	public FortEquipObject() { }

	public override void Activate() { }

	[CompilerGenerated]
	public void add_OnDamageApplied(Action<Single> 丞丟丙丅下万丒丙七) { }

	public override void AttackTargetRPC(bool 丗丏丂万世丈丏丕一 = false) { }

	public override void AttackTargetsRPC(double 丌七丂丟丝丑丕上不) { }

	public override void AttackTargetsRPC(Int32[] 丐与丙丒丑业丏且丝, Byte[] 丂丗丅不万世丏丄且) { }

	public override void Deactivate() { }

	public bool get_isActive() { }

	[CompilerGenerated]
	public void remove_OnDamageApplied(Action<Single> 丞丟丙丅下万丒丙七) { }

	public void RemoveTargetRPC(int 七丛丆且丙丟丈丁东, byte 丒丟丂世万丅与一丑) { }

	public void set_isActive(bool 丞丟丙丅下万丒丙七) { }

	public override void SetDestinationRPC(Vector3 丁丆丞丒世一丂丐丄, float 丛丞丌一丒且丑丛丈) { }

	public void SetTargetRPC(int 七丛丆且丙丟丈丁东, byte 丒丟丂世万丅与一丑) { }

	public override void ShotArtillery(Vector2[] 专万丈丑下上且一丈) { }

	public override void ShotArtillery(Vector2[] 专万丈丑下上且一丈, float 专且下业丞丟丝且丛) { }

	public override void SyncronizeRPC(float 丝下丅丄东丞不丌七, double 不丒丝世万专丑东与) { }

	internal PhotonView 七丕丑丈丁一丁下一(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

	internal float 丄丆一丐三丂丗丐丟() { }

	internal void 丅丌上丒丘丛与丂丏(Transform 丆丕丞万丁丗东且丝) { }

	internal void 丅丗下不不丑东下丈(float 且丄丂不丐三丙一丆) { }

	internal float 万三世业且与丗丒丝() { }

	internal override void 上上与丛专丏丒丆业(byte 三丄丛丛丌丂三丂丏, BaseEquipmentController 丘丘丂世丄万丛丏世) { }

	[IteratorStateMachine(typeof(丏丝世业丂七丆业丐))]
	private IEnumerator 上丝丈丌丑丝丁与丛() { }

	internal override void 丌与丒丑丌丐不丟丁(float 丛东丁业丅一东七丐, int 且丝下丈丕丁丌丆丙 = 0, 丆七丂不万万丆与下 丌丞万与丕东万丁丂 = 0) { }

	internal string 不丐丈专丄丛下七业() { }

	protected void 丑丆东三丘不三丆东() { }

	protected Transform 丑丒丒丝一业丁丆丌(int 七丛丆且丙丟丈丁东, byte 丒丟丂世万丅与一丑) { }

	internal float 丒上丒丞丛丌一东丒() { }

	internal float 专丌丆丟世三三不丈() { }

	internal ObjectOnDamagePoisonParams 且丒丅丗丑与丘丟丘() { }

	internal void 丕丝万丙丈丘丞丏丈(float 丒三丏下丕丆七丙万, int 且丝下丈丕丁丌丆丙 = 0, 丆七丂不万万丆与下 丌丞万与丕东万丁丂 = 0) { }

	internal void 世上丛上丛丅丘丈与(float 丌一下且丘丗下丙世) { }

	internal bool 丝与下丑丗三丞丐三(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

	internal 丒丟且丕业七丌丆丂 丞丒丌七丒不丞丕三(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

}
