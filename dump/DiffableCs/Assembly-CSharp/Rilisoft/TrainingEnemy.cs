namespace Rilisoft;

internal sealed class TrainingEnemy : MonoBehaviour, 世一世丝三丅丗东丏, 七业丅业丅丞丘丂丈
{
	[CompilerGenerated]
	private sealed class 与丏丝世丈不丈丗丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delaySeconds; //Field offset: 0x20
		public TrainingEnemy <>4__this; //Field offset: 0x28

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
		public 与丏丝世丈不丈丗丆(int <>1__state) { }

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

	private enum 丏丏丁不下专且丆东 : int
	{
		None = 0,
		Awakened = 1,
		Dead = 2,
	}

	[CompilerGenerated]
	private sealed class 丒丛与丐丕万丅与一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TrainingEnemy <>4__this; //Field offset: 0x20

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
		public 丒丛与丐丕万丅与一(int <>1__state) { }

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
	private sealed class 专丞七专丗丈丕上丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TrainingEnemy <>4__this; //Field offset: 0x20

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
		public 专丞七专丗丈丕上丛(int <>1__state) { }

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

	public Collider _bodyCollider; //Field offset: 0x20
	internal 七业丅业丅丞丘丂丈 丙丘丝丙丟丒丛与且; //Field offset: 0x28
	private Animation 且丟业不丌万丕丈一; //Field offset: 0x30
	private AudioSource 丏丁且下三丗丏七丕; //Field offset: 0x38
	private 丏丏丁不下专且丆东 业丑专丛三世丈丞丟; //Field offset: 0x40
	private Collider 丁丌丒丐东三丌专丛; //Field offset: 0x48
	public GameObject DamageZone; //Field offset: 0x50
	[丐丂丅东东丂丂丄丆]
	public int baseHitPoints; //Field offset: 0x58
	public AudioClip dieAudioClip; //Field offset: 0x60
	public float heightFlyOutHitEffect; //Field offset: 0x68
	public int hitPoints; //Field offset: 0x6C
	public Texture hitTexture; //Field offset: 0x70
	private SkinnedMeshRenderer 东丗丁七丅三丕丒丆; //Field offset: 0x78
	private Texture 丑丘丐丁丑丗丘世丐; //Field offset: 0x80
	public AudioClip wakeUpAudioClip; //Field offset: 0x88
	private Transform 一丞且下七三丄丑丒; //Field offset: 0x90
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x98

	public override bool 七专业丈丗丏丈三丘
	{
		 get { } //Length: 3
	}

	public override Vector3 丄三丏与与丛丏丁丑
	{
		 get { } //Length: 74
	}

	private Transform 丅世世丐三万世三三
	{
		private get { } //Length: 136
	}

	public override Transform 丆丕丞万丁丗东且丝
	{
		 get { } //Length: 7
	}

	public override bool 丆业丁一丌下且丒专
	{
		 get { } //Length: 102
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private Collider 专丘丈下且丏丌一下
	{
		private get { } //Length: 259
	}

	public override Collider 丕丛丟丑丞七丙东丟
	{
		 get { } //Length: 7
	}

	public override Collider 丙丗丆丐丂专丐丟且
	{
		 get { } //Length: 7
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 9
	}

	public override Collider 丟专专丂三万丛与丏
	{
		 get { } //Length: 7
	}

	public TrainingEnemy() { }

	public void ApplyDamage(float 丛东丁业丅一东七丐, bool 且丟丁丈万上不七丈) { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	private void Awake() { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public override bool get_IsAiming() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_targetTransform() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	public void SetTexture(Texture 丛专丗下丕专丆丗丌) { }

	private void Start() { }

	public void WakeUp(float 与东丆且万丞丁丁丌 = 0) { }

	private Collider 丅三下丁且丟丒七丗() { }

	private void 万一丈三一丒丛东三() { }

	[IteratorStateMachine(typeof(丒丛与丐丕万丅与一))]
	private IEnumerator 丈丙丛专丄丑七丑丈() { }

	private Transform 与丕世且丞丄丝七丗() { }

	private void 丑丙丝与丆丕专丛丌() { }

	private override Transform 丒丅下丒丛丅丗丐丛() { }

	[IteratorStateMachine(typeof(专丞七专丗丈丕上丛))]
	private IEnumerator 世丏东丝且丟专东丑() { }

	[IteratorStateMachine(typeof(与丏丝世丈不丈丗丆))]
	private IEnumerator 丙三且业丐丞丑世丁(float 与东丆且万丞丁丁丌 = 0) { }

}
