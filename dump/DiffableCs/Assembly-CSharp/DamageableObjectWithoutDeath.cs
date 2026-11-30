//Type is in global namespace

internal class DamageableObjectWithoutDeath : MonoBehaviour, 东与一丈丄丅丒丟丁, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class 丙丏东丟丛丅丏一一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙丏东丟丛丅丏一一(int <>1__state) { }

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
	private Action<Single> 丈一上丟三丕东丂丞; //Field offset: 0x20
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x28
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x30
	[SerializeField]
	private bool enemyForMyPlayerToo; //Field offset: 0x38
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0x3C

	internal event Action<Single> 丈一上丟三丕东丂丞
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 4
	}

	public override Transform 丑丛万专丌丙丘世丂
	{
		 get { } //Length: 35
	}

	public override int 业丑东东丌业丅丅丒
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool 东世丈丙且上丝丂丞
	{
		 get { } //Length: 3
	}

	public DamageableObjectWithoutDeath() { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 丒东东丙丈且不专丐) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	private void Start() { }

	[IteratorStateMachine(typeof(丙丏东丟丛丅丏一一))]
	private IEnumerator 丌丁万不丘东上丅业() { }

	[CompilerGenerated]
	internal void 丙下丌三丌丙丕一不(Action<Single> 丞丟丟上七丗不下丐) { }

	private void 东丂东丗丟丝丈与专(float 丒东东丙丈且不专丐) { }

	[CompilerGenerated]
	internal void 东七丆丝与丏东丑丄(Action<Single> 丞丟丟上七丗不下丐) { }

}
