//Type is in global namespace

internal sealed class ZombiUpravlenie : MonoBehaviour, 丌三业丗丞与丕下丅
{
	internal sealed class 丅丒丝丑丂丈丂丈丑 : MulticastDelegate
	{

		public 丅丒丝丑丂丈丂丈丑(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	[CompilerGenerated]
	private sealed class 丌丙七上丒下丟业丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float tm; //Field offset: 0x20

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
		public 丌丙七上丒下丟业丌(int <>1__state) { }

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
	private sealed class 丐七丗丑丌丙丐丗丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ZombiUpravlenie <>4__this; //Field offset: 0x20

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
		public 丐七丗丑丌丙丐丗丝(int <>1__state) { }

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
	private sealed class 业丞丝且丗业丗丘上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float time; //Field offset: 0x20
		public 丅丒丝丑丂丈丂丈丑 callback; //Field offset: 0x28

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
		public 业丞丝且丗业丗丘上(int <>1__state) { }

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

	internal static bool 东丈丄下一丂不丟东; //Field offset: 0x0
	private static SkinsManagerPixlGun 丈上丄丆业丏丐业丕; //Field offset: 0x8
	private bool 三丌丗丈与丛丒世万; //Field offset: 0x20
	private ZombiManager 丗丞业丐丗丗专丛业; //Field offset: 0x28
	private GameObject 丂丄专丈丗丆丘丒上; //Field offset: 0x30
	private BoxCollider 丙丌丙丁丈东丆业丑; //Field offset: 0x38
	private NavMeshAgent 丑丟丏七丂丄东专丟; //Field offset: 0x40
	private Texture 三丙三与下丄丐丐下; //Field offset: 0x48
	private Sounds 丅世丟丟丘丕万丑下; //Field offset: 0x50
	private float 东丝上丁丘丒三世丅; //Field offset: 0x58
	public bool deaded; //Field offset: 0x5C
	private bool 丘丟丈业丐万丞丘万; //Field offset: 0x5D
	public float health; //Field offset: 0x60
	private Player_move_c 丄业一丛东丞丆丗丆; //Field offset: 0x68
	public Texture hitTexture; //Field offset: 0x70
	private string 丂丁上三丈丙丂丞丙; //Field offset: 0x78
	private string 丞丈丞三丟丘丕丘丗; //Field offset: 0x80
	private string 丄丟丁且万不丆丟丏; //Field offset: 0x88
	private string 世三丅丛丂万世丏丘; //Field offset: 0x90
	private string 丞丄不丑万东丄丂一; //Field offset: 0x98
	private string 专业丄丐丝丑丟上丝; //Field offset: 0xA0
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0xA8
	private GameObject 一丐丈世丐世丙丙一; //Field offset: 0xB0
	public GameObject playerKill; //Field offset: 0xB8
	public Transform target; //Field offset: 0xC0
	public int tekAnim; //Field offset: 0xC8
	private float 丈丟丅丈世丒丕下丙; //Field offset: 0xCC
	private float 世丞丅丟丙丝丂丙一; //Field offset: 0xD0
	private float 丅丘丟与丁丘与三与; //Field offset: 0xD4
	public int typeZombInMas; //Field offset: 0xD8
	private Transform 一丞且下七三丄丑丒; //Field offset: 0xE0

	private Transform 丅世世丐三万世三三
	{
		private get { } //Length: 136
	}

	public ZombiUpravlenie() { }

	private void Awake() { }

	public void CodeAfterDelay(float 丘丗丙上且三丒丏丛, 丅丒丝丑丂丈丂丈丑 东七下丆且丗东丏丞) { }

	private void Death() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void PlayZombieAttack() { }

	public void PlayZombieRun() { }

	public bool RequestPlayDeath(float 丏一且世不丟三丒东) { }

	public void setHealth(float 丂丄丌丄丌丁业丟丒, bool 丂万世丘且丈不丕世) { }

	public void setId(int 下丕丆三丅丁丝丄丘) { }

	private void Start() { }

	private void Update() { }

	private void Walk() { }

	private void 一七世下专且专丕丝() { }

	[IteratorStateMachine(typeof(丐七丗丑丌丙丐丗丝))]
	private IEnumerator 丄东三七丕专丏七丝() { }

	private void 丅丄丕与世丈丒丗东() { }

	private void 丆下上七丘丏丛丒丄(float 丂丄丌丄丌丁业丟丒) { }

	private void 上丆丐且丒专丆丌丒() { }

	private void 上丕丞不丄丟丗与不(float 万丟丟世东专丑丐丘) { }

	[IteratorStateMachine(typeof(丌丙七上丒下丟业丌))]
	private IEnumerator 上丝一丘丗业丐丂丆(float 丏一且世不丟三丒东) { }

	private void 不丏丟下专丗世丒丂(int 下丕丆三丅丁丝丄丘) { }

	private Transform 与丕世且丞丄丝七丗() { }

	internal static Texture 丐丅丁丆丄丂丁世丗(GameObject 丂丄丝丂业一丝丆丟) { }

	private void 丗一与丂丂一丏且丗() { }

	[IteratorStateMachine(typeof(业丞丝且丗业丗丘上))]
	private IEnumerator 丕丙丐丒万丐万丁三(float 丏一丒上丛丝丏三丌, 丅丒丝丑丂丈丂丈丑 东七下丆且丗东丏丞) { }

	internal static string 东丈丙丟丛与丙一下(string 万丆且丛业丙丈丛丙) { }

	private void 东不丗丘不专丌一丆() { }

}
