//Type is in global namespace

internal sealed class BulletForBot : MonoBehaviour
{
	internal sealed class 丑丑丂丗且专万丈丄 : MulticastDelegate
	{

		public 丑丑丂丗且专万丈丄(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(GameObject 丛丅丂不丁七下不丆, Vector3 丒丘丘丘丕丌丐丁丛, bool 丏且东丂业专丝丁与, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(GameObject 丛丅丂不丁七下不丆, Vector3 丒丘丘丘丕丌丐丁丛, bool 丏且东丂业专丝丁与) { }

	}

	[CompilerGenerated]
	private sealed class 且丟丁丈丘且丟下不 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丟丁丈丘且丟下不(int <>1__state) { }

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

	private float 丌丟丆丂丈一丝专丑; //Field offset: 0x20
	private Vector3 且上丕丝上丄东上丙; //Field offset: 0x24
	private bool 丆七丒丆不丙不丂七; //Field offset: 0x30
	public string explosionName; //Field offset: 0x38
	private bool 丅丈丞丅专丞三丁一; //Field offset: 0x40
	private float 丑丄七世东丏丅丆丑; //Field offset: 0x44
	private Vector3 不七与丆七丟丂丒丄; //Field offset: 0x48
	private bool 丏且东丂业专丝丁与; //Field offset: 0x54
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
	private Transform 一丞且下七三丄丑丒; //Field offset: 0x78
	[CompilerGenerated]
	private bool <丕业一丞丞丘七一丆>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丞东丂丛丙丐与且万>k__BackingField; //Field offset: 0x81
	[SerializeField]
	private bool isCollisionWithSameTypeOfBulletEnabled; //Field offset: 0x82
	[CompilerGenerated]
	private 丑丑丂丗且专万丈丄 上一丘丐丌世与业丗; //Field offset: 0x88
	private Rigidbody 七丌丛丅与下丙丒不; //Field offset: 0x90
	private BaseBot 丂丕下丝丁丐丒东丐; //Field offset: 0x98

	public event 丑丑丂丗且专万丈丄 上一丘丐丌世与业丗
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public private bool 丅一丙不七丟不专与
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Transform 丅世世丐三万世三三
	{
		private get { } //Length: 124
	}

	public bool 丞丈丆业丌下万丈丗
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public BulletForBot() { }

	[CompilerGenerated]
	public void add_OnBulletDamage(丑丑丂丗且专万丈丄 丞丟丙丅下万丒丙七) { }

	public void ApplyForceFroBullet(Vector3 世东丌与丕丕三下万, Vector3 三业东丕丙一丛丂丙, bool 七丆且丟三丂七与丗, float 丕下丄丄丘丝丗上丗, Vector3 丞与丞下与丌丝丛丘, bool 丏且东丂业专丝丁与) { }

	[CompilerGenerated]
	public bool get_IsUse() { }

	[CompilerGenerated]
	public bool get_needDestroyByStop() { }

	private void OnCollisionEnter(Collision 丛不丌丐丕丕东丌丘) { }

	private void OnTriggerEnter(Collider 丛不丌丐丕丕东丌丘) { }

	[CompilerGenerated]
	public void remove_OnBulletDamage(丑丑丂丗且专万丈丄 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_needDestroyByStop(bool 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	public void StartBullet(Vector3 世东丌与丕丕三下万, Vector3 三业东丕丙一丛丂丙, float 丘世丅丞不丟不丁丘, bool 七丆且丟三丂七与丗, bool 丏且东丂业专丝丁与) { }

	private void Update() { }

	[CompilerGenerated]
	private void 一丕世丌丂丐上丞世(bool 丞丟丙丅下万丒丙七) { }

	private void 丂丌不丌丑丅丌丄万() { }

	internal void 丄丈且丆丝丐东丑七(BaseBot 丗三丌世一丑丒七三) { }

	private static string 丆丄下丑七丙丝丗业(string 丞七专万丞丐一三丒) { }

	private void 丈丁丝丗丌丅丁丕丕(bool 丂东丛丂上业一丘丛) { }

	private void 下上丒一丕上丁上丟(bool 丂东丛丂上业一丘丛) { }

	private void 与丈丛丑不且丘东丆(GameObject 上世业且丁丝且丆丘) { }

	private Transform 与丕世且丞丄丝七丗() { }

	[IteratorStateMachine(typeof(且丟丁丈丘且丟下不))]
	private IEnumerator 丑丅丙丌丞业专万丘(Vector3 丛丝丄丄丅万一不与) { }

	private void 丙丕丒且业丄万下丅() { }

	private void 丝且且丛丅丛丆下与(GameObject 丛不丌丐丕丕东丌丘) { }

}
