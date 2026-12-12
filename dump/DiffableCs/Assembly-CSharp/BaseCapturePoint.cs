//Type is in global namespace

internal sealed class BaseCapturePoint : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__42_0; //Field offset: 0x8
		public static Predicate<Int32> <>9__52_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 下丙丄三丈丄丌丏丟(int players) { }

		internal bool 丞丗丒丑专丈与丝丅(int x) { }

	}

	[CompilerGenerated]
	private sealed class 丄丂丏业丑丞七上丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseCapturePoint <>4__this; //Field offset: 0x20
		public int previousCommand; //Field offset: 0x28
		public int ownerCommand; //Field offset: 0x2C
		public int lastCaptureCommand; //Field offset: 0x30
		public float captureCounter; //Field offset: 0x34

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
		public 丄丂丏业丑丞七上丗(int <>1__state) { }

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

	private const float 丈丞上丙业丏丅不丕; //Field offset: 0x0
	private const float 丙丘丗七专业丒丐东; //Field offset: 0x0
	public string nameBasePoint; //Field offset: 0x50
	[SerializeField]
	internal bool isBasePointActive; //Field offset: 0x58
	[SerializeField]
	internal LineRenderer rayPoint; //Field offset: 0x60
	private bool 丅丏且丘丘丁丞丕万; //Field offset: 0x68
	[SerializeField]
	internal float captureCounter; //Field offset: 0x6C
	private float 不丄上丁三丁且世三; //Field offset: 0x70
	[SerializeField]
	internal GameObject basePointRender; //Field offset: 0x78
	[SerializeField]
	internal int ownerCommand; //Field offset: 0x80
	[SerializeField]
	internal int previousCommand; //Field offset: 0x84
	[SerializeField]
	private int captureCommand; //Field offset: 0x88
	[SerializeField]
	internal int lastCaptureCommand; //Field offset: 0x8C
	[SerializeField]
	private int myCommand; //Field offset: 0x90
	private bool 丟且丂下丟东丝丙丒; //Field offset: 0x94
	private Color 丛丒丟三专丄丐七丗; //Field offset: 0x98
	private Color 丈上丞丆丁丄不丗丝; //Field offset: 0xA8
	private Color 丐丟丝专丏丕丟万丝; //Field offset: 0xB8
	private Color 七专丆业丒上丂丟东; //Field offset: 0xC8
	private readonly int 丝下丅丂万丛丅丄东; //Field offset: 0xD8
	private List<Int32> 丗东丄丟丛丟丞三丕; //Field offset: 0xE0
	public List<Player_move_c> capturePlayers; //Field offset: 0xE8
	private int 且丏丛丟丛且专丈丁; //Field offset: 0xF0
	private bool 业七七万丐丛丟丆专; //Field offset: 0xF4
	private HoldPositionsPointVisual 业且丝三丘七丐专与; //Field offset: 0xF8
	private WorldPosIndicatonItem_Filling 丈丟丏丆与上丈东不; //Field offset: 0x100

	private WorldPosIndicatonItem_Filling 丂丂丐丞不世丐丝业
	{
		private get { } //Length: 470
	}

	private bool 丂上丒丝丘万丛与三
	{
		private get { } //Length: 11
	}

	private bool 丂丑东丂丗丞业业一
	{
		private get { } //Length: 32
	}

	private bool 丆三丟丈世丙世上且
	{
		private get { } //Length: 37
	}

	private bool 万丐一丈丝丁丞丏下
	{
		private get { } //Length: 28
	}

	internal bool 专不丟丕与下丁丘丙
	{
		internal get { } //Length: 283
	}

	internal bool 丛丗丞丏一专上业与
	{
		internal get { } //Length: 16
	}

	public BaseCapturePoint() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	private void OnTriggerExit(Collider 丙丁不下下丅东丄三) { }

	internal void Reset() { }

	private void Update() { }

	private void 一上丗丌七一与丝下() { }

	private void 丁丈丙专丒丆丆丘丐(int 丂丞上丌专丏丏世丈) { }

	private WorldPosIndicatonItem_Filling 丁丏丅丆丁丑丗丝丗() { }

	internal void 七丝丄丁一丆丝丙丅(Player_move_c 丏三丘丌丙一丐丑丕) { }

	private bool 丄三丏丒丆丐丛丕不() { }

	private void 丄丏丑七七东万丆万(Color 丘东专丑七丗丌业世) { }

	private void 丆上丗不丕不丕丗丅() { }

	internal bool 三丗丕一丆丆东专与() { }

	private bool 上世业丛与丐上丟丟() { }

	internal void 下三丄丅一丞丗东丄(float 丝上丙专专丞丏丘业, int 丂不丘丙丞丟丝丛丕, int 专丂丟丑上与丐丒丛, int 丐丅万丞丏业上七业, bool 丆一丈东丟丛丘丘丆) { }

	internal float 下丐七丑丙东一丕丝() { }

	private void 与丏东丁不上丙上丆(int 丂丞上丌专丏丏世丈) { }

	internal bool 与丒不丈丕业丈丒丕() { }

	private int 丐丟丁丆丄丙下且丂() { }

	private void 丒丆一丄业世且丕丘(int 下专丐上丑丑业丒丝) { }

	private void 丒丒丙丑七丟丈丈与() { }

	internal void 专丈丞丑世一丛丄不() { }

	private void 专丛三东丑业丁丒一() { }

	private bool 丗丈万一丈丂七世丁() { }

	internal void 丗且丅三丑丙丆丐且(Player_move_c 七丘丐丆丐三业世丏) { }

	private void 且丂丁丝上且丗上七() { }

	[IteratorStateMachine(typeof(丄丂丏业丑丞七上丗))]
	private IEnumerator 丕丂东万丘业丝丈丑(float 丝上丙专专丞丏丘业, int 丂不丘丙丞丟丝丛丕, int 专丂丟丑上与丐丒丛, int 丐丅万丞丏业上七业) { }

	private void 丕七丝丕丆业丑且下() { }

	private void 丕上丁丑丅三丄不东() { }

	private void 世丕七丆上不且丆一(GameObject 丆丁丅丕业丄丝丆丛) { }

	private void 世丛不三业丅一业丐(int 丂丞上丌专丏丏世丈) { }

	internal void 丘丙丟丕丈丈丆万不(float 丝上丙专专丞丏丘业) { }

	private void 丘业丄上丅世丞丁丂() { }

	private void 业丄丗三且东专丌不() { }

	private void 业丄世丌丏且丞且丒(GameObject 丆丁丅丕业丄丝丆丛) { }

	internal void 丝丞丄下丝且丞丙丒(int 且丏丛丟丛且专丈丁) { }

	private void 丞丟丁丙业东丛丛丂() { }

	private bool 丟与三丏丆丗业丂丅() { }

}
