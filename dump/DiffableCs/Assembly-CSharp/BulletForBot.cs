//Type is in global namespace

internal sealed class BulletForBot : MonoBehaviour
{
	internal sealed class 丄丆丘丄下一一丅专 : MulticastDelegate
	{

		public 丄丆丘丄下一一丅专(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 丂专丏丅丗丐丒下丑, Vector3 丂丟与丝丁丛丈不丏, bool 与丁丄丑丘不丗一丏, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 丂专丏丅丗丐丒下丑, Vector3 丂丟与丝丁丛丈不丏, bool 与丁丄丑丘不丗一丏) { }

	}

	[CompilerGenerated]
	private sealed class 万丆丘丂丄与丗世丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BulletForBot <>4__this; //Field offset: 0x20
		public Vector3 force; //Field offset: 0x28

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
		public 万丆丘丂丄与丗世丟(int <>1__state) { }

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

	private float 丟丗丄丛丟丕上专丟; //Field offset: 0x20
	private Vector3 万丒与专丒丝与丂丌; //Field offset: 0x24
	private bool 世万丑丏丆三丁不丆; //Field offset: 0x30
	public string explosionName; //Field offset: 0x38
	private bool 丁东万丒丝丑丈不丕; //Field offset: 0x40
	private float 丗丟丞三丗丁丛丂世; //Field offset: 0x44
	private Vector3 丐丝丌不丙丌丑下丈; //Field offset: 0x48
	private bool 与丁丄丑丘不丗一丏; //Field offset: 0x54
	[Header("Impulse")]
	public float radius; //Field offset: 0x58
	public float forceImpulse; //Field offset: 0x5C
	[Range(0, 1)]
	public float minForcePercent; //Field offset: 0x60
	[Range(0, 1)]
	public float maxForcePercent; //Field offset: 0x64
	public float lifeTime; //Field offset: 0x68
	public float gravitrapDps; //Field offset: 0x6C
	public float gravitrapRadius; //Field offset: 0x70
	public float gravitrapDuration; //Field offset: 0x74
	private Transform 专丆与一丒丄丞丘丕; //Field offset: 0x78
	[CompilerGenerated]
	private bool <丁丞丕丄业丄丐丒且>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丐丆丏不专丘下丕世>k__BackingField; //Field offset: 0x81
	[SerializeField]
	private bool isCollisionWithSameTypeOfBulletEnabled; //Field offset: 0x82
	[CompilerGenerated]
	private 丄丆丘丄下一一丅专 丒丄丙且丙下上业丕; //Field offset: 0x88
	private Rigidbody 丄上丂三丟丒东不丑; //Field offset: 0x90
	private BaseBot 专丏丗下丈与上丑丕; //Field offset: 0x98

	public event 丄丆丘丄下一一丅专 丒丄丙且丙下上业丕
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public bool 下丒丂丒丄业世丁丄
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public private bool 丕丅丗丂丟丄丈丗丂
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Transform 丝丕专丆丁且丆丛万
	{
		private get { } //Length: 124
	}

	public BulletForBot() { }

	[CompilerGenerated]
	public void add_OnBulletDamage(丄丆丘丄下一一丅专 丞丟丟上七丗不下丐) { }

	public void ApplyForceFroBullet(Vector3 万丐三丑丁东业七不, Vector3 丗丘丟丝丛丑三不丙, bool 丂专丑丗万七上东上, float 万丐丝丛丂丞丌东且, Vector3 丂一丒不世丛丟丅丒, bool 与丁丄丑丘不丗一丏) { }

	[CompilerGenerated]
	public bool get_IsUse() { }

	[CompilerGenerated]
	public bool get_needDestroyByStop() { }

	private void OnCollisionEnter(Collision 丌世丏丗丒业丙丘丙) { }

	private void OnTriggerEnter(Collider 丌世丏丗丒业丙丘丙) { }

	[CompilerGenerated]
	public void remove_OnBulletDamage(丄丆丘丄下一一丅专 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_needDestroyByStop(bool 丞丟丟上七丗不下丐) { }

	private void Start() { }

	public void StartBullet(Vector3 万丐三丑丁东业七不, Vector3 丗丘丟丝丛丑三不丙, float 专丛丕丙万丕丗丌业, bool 丂专丑丗万七上东上, bool 与丁丄丑丘不丗一丏) { }

	private void Update() { }

	private void 丂丈丈上下下与下一(GameObject 下丑丞丛丛丏世丐丆) { }

	internal void 丅丈丄丒丕丄东丁丞(BaseBot 丈丝七三业丄丑丁丙) { }

	private void 丈丗一丘丆丗不丘丈(bool 丈丅丘丈丏且东下丑) { }

	private void 丈丘丏丂东下丕丘一(GameObject 丌世丏丗丒业丙丘丙) { }

	private static string 上一三丈三丙与一专(string 丐下丄丆丏世丁一一) { }

	private void 上三丒丒丗东丌丅丁() { }

	private void 下不丛丌丗丐丙丞丘(bool 丈丅丘丈丏且东下丑) { }

	private void 丐七七丏三丏丌丂丑() { }

	[IteratorStateMachine(typeof(万丆丘丂丄与丗世丟))]
	private IEnumerator 专三不丄丂丝上丘丝(Vector3 丈丌丞丂上不丌丐下) { }

	private Transform 丘丐且丈丈丅上丌七() { }

	[CompilerGenerated]
	private void 东与东与丛万丑丅丑(bool 丞丟丟上七丗不下丐) { }

}
