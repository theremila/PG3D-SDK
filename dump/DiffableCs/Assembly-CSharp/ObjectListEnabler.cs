//Type is in global namespace

public class ObjectListEnabler : PGBehaviour
{
	internal class ObjectListEntry
	{
		public float delay; //Field offset: 0x10
		public GameObject gameObject; //Field offset: 0x18

		public ObjectListEntry(float 丄专丄世与与丆丏丙, GameObject 东丞丞丛世丞不丑丌) { }

	}

	[CompilerGenerated]
	private sealed class 丏丙一丄下业丈东丘
	{
		public GameObject gameObject; //Field offset: 0x10

		public 丏丙一丄下业丈东丘() { }

		internal bool 三丗下三丙丁丑丄三(ObjectListEntry x) { }

	}

	[CompilerGenerated]
	private sealed class 丑东丘丒丑丙丅专丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectListEnabler <>4__this; //Field offset: 0x20
		private Enumerator<ObjectListEntry> <>7__wrap1; //Field offset: 0x28
		private ObjectListEntry <entry>5__3; //Field offset: 0x40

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
		public 丑东丘丒丑丙丅专丅(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[CompilerGenerated]
	private Action 丞且业丘丆与丌丙且; //Field offset: 0x50
	[CompilerGenerated]
	private Action 七丕丁丅丑丝且世下; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丒不三丟丅与不丟丌; //Field offset: 0x60
	public bool looped; //Field offset: 0x68
	public float loopDelay; //Field offset: 0x6C
	public bool executeOnStart; //Field offset: 0x70
	public bool executeOnEnable; //Field offset: 0x71
	public List<ObjectListEntry> objectList; //Field offset: 0x78
	private Coroutine 丈上丒丞丞丕专丝与; //Field offset: 0x80

	public event Action 七丕丁丅丑丝且世下
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丒不三丟丅与不丟丌
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丞且业丘丆与丌丙且
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ObjectListEnabler() { }

	[CompilerGenerated]
	public void add_onBegin(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_onEnable(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_onFinish(Action 丞丟丟上七丗不下丐) { }

	public void AddObject(float 丄专丄世与与丆丏丙, GameObject 东丞丞丛世丞不丑丌) { }

	public void Begin() { }

	public void ClearList() { }

	public void DisableAll() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_onBegin(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onEnable(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onFinish(Action 丞丟丟上七丗不下丐) { }

	public void Removebject(GameObject 东丞丞丛世丞不丑丌) { }

	private void Start() { }

	private void 三丛与丗丕丏丅丑丂(ObjectListEntry 丅丐不丛丂丟丐一下) { }

	private void 上七下丕万丟丂丂丐(ObjectListEntry 丅丐不丛丂丟丐一下) { }

	[IteratorStateMachine(typeof(丑东丘丒丑丙丅专丅))]
	private IEnumerator 丏丌业丐丐丅世丄万() { }

	private void 丏丛一丘三专丅丙东() { }

}
