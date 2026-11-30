//Type is in global namespace

public class FortEquipObject : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丏丞一丄丌丘丟丑上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丞一丄丌丘丟丑上(int <>1__state) { }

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

	protected const float 丆不丟不丈且丐万丅; //Field offset: 0x0
	private bool 丆丕丅丑丏丈丁丘丌; //Field offset: 0x50
	internal 万不丞业丙丙业丛且 丟丘丂丝丐万一丛丗; //Field offset: 0x58
	internal int 丑不七丟七丝且丕东; //Field offset: 0x60
	[HideInInspector]
	public byte fortObjectID; //Field offset: 0x64
	protected string 丘丕丒三丌不丘丟丛; //Field offset: 0x68
	internal string 世专七业丄三丆丌丑; //Field offset: 0x70
	[Header("Offline mode")]
	public bool offlineMode; //Field offset: 0x78
	public Transform offlineTarget; //Field offset: 0x80
	public float offlineDamage; //Field offset: 0x88
	public float offlineMaxHealthFortObject; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<Single> 东丞丕三丒丄业世丒; //Field offset: 0x90
	[Space(15)]
	public float health; //Field offset: 0x98
	protected float 丙与丌丞丕丆七丐丅; //Field offset: 0x9C
	[HideInInspector]
	public double respawnTimer; //Field offset: 0xA0
	protected Transform 下丑丞丛丛丏世丐丆; //Field offset: 0xA8
	internal PlayerDamageable 不上三丘丄不丝丘下; //Field offset: 0xB0
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0xB8
	internal BaseEquipmentController 丑东丙七丕丙丑丅与; //Field offset: 0xC0
	internal bool 丂丗丝专丏世东丙丒; //Field offset: 0xC8
	private ObjectOnDamagePoisonParams 万业业且丙丏丈与丝; //Field offset: 0xD0

	public event Action<Single> 东丞丕三丒丄业世丒
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal string 七丏下丂上东丛丒不
	{
		internal get { } //Length: 5
	}

	internal float 丆丌丒丏与丞丙与丅
	{
		internal get { } //Length: 469
	}

	internal ObjectOnDamagePoisonParams 三一与万专且丌专丌
	{
		internal get { } //Length: 173
	}

	internal float 不丟东丁丄与丘一丌
	{
		internal get { } //Length: 168
	}

	internal float 丗丏不丝且三丟丟七
	{
		internal get { } //Length: 39
	}

	internal float 丙世上丂业万丅丝丛
	{
		internal get { } //Length: 406
	}

	public bool 东丂下丁丕丆丄一丒
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public FortEquipObject() { }

	public override void Activate() { }

	[CompilerGenerated]
	public void add_OnDamageApplied(Action<Single> 丞丟丟上七丗不下丐) { }

	public override void AttackTargetRPC(bool 东不丄丁丗世丅下丙 = false) { }

	public override void AttackTargetsRPC(double 丘丏不专专丁丘一丝) { }

	public override void AttackTargetsRPC(Int32[] 专丏丄万丂七丈万丝, Byte[] 丞丏丛丈丕业丏丒丈) { }

	public override void Deactivate() { }

	public bool get_isActive() { }

	[CompilerGenerated]
	public void remove_OnDamageApplied(Action<Single> 丞丟丟上七丗不下丐) { }

	public void RemoveTargetRPC(int 丈万丞世丏丝东丅业, byte 且与丂业丁丂丑且丂) { }

	public void set_isActive(bool 丞丟丟上七丗不下丐) { }

	public override void SetDestinationRPC(Vector3 丛七丘丕三三下丐东, float 丛丌万不丌东丗专世) { }

	public void SetTargetRPC(int 丈万丞世丏丝东丅业, byte 且与丂业丁丂丑且丂) { }

	public override void ShotArtillery(Vector2[] 丛丄与且丞丗一丁丐) { }

	public override void ShotArtillery(Vector2[] 丛丄与且丞丗一丁丐, float 丈丞世业三丕丒丘三) { }

	public override void SyncronizeRPC(float 丙丈上世丁下丐上丘, double 丆七业丁丙世丐丙丒) { }

	internal override void 一丑业丗丆专丁上丝(float 丙世上丂业万丅丝丛, int 丝世上丁与丕不专丘 = 0, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌 = 0) { }

	internal 一丆丝丞与丟丞七丙 一丒且丙丑一丗丛七(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	internal float 七丂丑丐专丏丂丏丆() { }

	internal override void 丈丂丗丙丆丘万下三(byte 丟丝万丏丟丑丈丗业, BaseEquipmentController 丌丏与丂不丘专不丛) { }

	internal PhotonView 上丘下丗丈与丟且丐(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	[IteratorStateMachine(typeof(丏丞一丄丌丘丟丑上))]
	private IEnumerator 丌丁万不丘东上丅业() { }

	internal void 丏且丝丗丏与丕丗上(float 与丒万丆丘丘下丌上) { }

	protected Transform 专三丛七丈一丒一万(int 丈万丞世丏丝东丅业, byte 且与丂业丁丂丑且丂) { }

	internal float 丗不丟丑丘丟上丕丟() { }

	internal float 且专丙丆丟丈丄丗丗() { }

	internal void 丕七丞丆丛丐不丙专(Transform 丄下丐丆下下丗三丗) { }

	internal void 世一专下丝业丗丝七(float 丏丂丛丄专丕丒三世) { }

	internal float 丙业东与且丏万丗丆() { }

	internal ObjectOnDamagePoisonParams 业丅丐东且上丂丁丅() { }

	protected void 业三丛丄丒丅丏丛丅() { }

	internal void 东丂东丗丟丝丈与专(float 丌丒下一丐丙丛七丄, int 丝世上丁与丕不专丘 = 0, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌 = 0) { }

	internal string 丟与不且丕不丑专与() { }

	internal bool 丟丐与东丘东不丘世(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

}
