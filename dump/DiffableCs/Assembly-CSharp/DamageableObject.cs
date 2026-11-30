//Type is in global namespace

internal class DamageableObject : MonoBehaviour, 东与一丈丄丅丒丟丁, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class 丝丏丗专丟丁丟丂丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丝丏丗专丟丁丟丂丈(int <>1__state) { }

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
	private Action<DamageableObject> 丈丌丕丝丄丑丒三不; //Field offset: 0x20
	[CompilerGenerated]
	private Action<DamageableObject> 三专万丙世丛丂丅三; //Field offset: 0x28
	[CompilerGenerated]
	private Action 丈一上丟三丕东丂丞; //Field offset: 0x30
	[CompilerGenerated]
	private Action 东丞丗专丐七丞东丂; //Field offset: 0x38
	[CompilerGenerated]
	private Action 七丞丐丘丆东不丒丏; //Field offset: 0x40
	[SerializeField]
	private DamageableObjectResist _resist; //Field offset: 0x48
	public bool isEnemyToMe; //Field offset: 0x50
	[SerializeField]
	private float _health; //Field offset: 0x54
	public bool isImmortal; //Field offset: 0x58
	public bool disableOnKill; //Field offset: 0x59
	[CompilerGenerated]
	private float <东丄东丑专丄下上世>k__BackingField; //Field offset: 0x5C
	private float 七丞丞丞业东七丞丂; //Field offset: 0x60
	private bool 下上丞丐七丅业丟丒; //Field offset: 0x64
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x68
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x70
	[SerializeField]
	private List<BotChangeDamageMaterial> _listBotChangerMaterials; //Field offset: 0x78
	[SerializeField]
	private bool _useMultipler; //Field offset: 0x80
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0x84

	internal event Action 七丞丐丘丆东不丒丏
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丈一上丟三丕东丂丞
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<DamageableObject> 丈丌丕丝丄丑丒三不
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action<DamageableObject> 三专万丙世丛丂丅三
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event Action 东丞丗专丐七丞东丂
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 6
	}

	internal float 丄丙丗丅丟三丛丏丄
	{
		internal get { } //Length: 6
	}

	public private float 不一丛丏专一丏七丂
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override Transform 丑丛万专丌丙丘世丂
	{
		 get { } //Length: 35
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

	public DamageableObject() { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

	private void Awake() { }

	public override bool get_isLivingTarget() { }

	[CompilerGenerated]
	public float get_LastDamage() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 丒东东丙丈且不专丐, int 丛三丏一丙丗东且丆) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	private void Start() { }

	private void 丂丌丈万世世丄业丅() { }

	[CompilerGenerated]
	internal void 七东丞下丏丘丒丁万(Action 丞丟丟上七丗不下丐) { }

	private void 丄与丐丞丐丈丗丑万(bool 丒丝上丌丌东丞万万) { }

	[CompilerGenerated]
	internal void 丅丈三丆丗业下丛丌(Action<DamageableObject> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 上丑丛丒丙七丙丈万(Action<DamageableObject> 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丝丏丗专丟丁丟丂丈))]
	private IEnumerator 丌丁万不丘东上丅业() { }

	internal void 与丌丑业上丆专丘不() { }

	internal float 丑上丝专不丑丑七丙() { }

	internal void 且上且丂丄七丑东丗(PhotonView 丞万下且丄与上且丙) { }

	[CompilerGenerated]
	internal void 世丙丗丆丐丂业丁万(Action 丞丟丟上七丗不下丐) { }

	internal void 丘世丝丝丁丗丘世七(BotChangeDamageMaterial 万与丐丆业丟专丑丈, List<BotChangeDamageMaterial> 专丞丈丞专丅且上且) { }

	[CompilerGenerated]
	internal void 丙上丒且丈丙丗专丛(Action<DamageableObject> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丙下丌三丌丙丕一不(Action 丞丟丟上七丗不下丐) { }

	internal void 丙丒东丌丗与业丛一(float 丄丞七世不一丘专丐) { }

	internal void 业丘丛丌专丈丌不不(float 丄丞七世不一丘专丐) { }

	[CompilerGenerated]
	internal void 丛业丛丞丅丁丁七与(Action<DamageableObject> 丞丟丟上七丗不下丐) { }

	private void 东丂东丗丟丝丈与专(float 丒东东丙丈且不专丐) { }

	[CompilerGenerated]
	internal void 东七丆丝与丏东丑丄(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丝万丝上丁丁丏丈三(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丝丑丌丁丏与丑丂上(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丝丞三万一东专业世(float 丞丟丟上七丗不下丐) { }

}
