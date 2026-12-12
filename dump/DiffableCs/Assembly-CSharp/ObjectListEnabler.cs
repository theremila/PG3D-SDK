//Type is in global namespace

public class ObjectListEnabler : PGBehaviour
{
	internal class ObjectListEntry
	{
		public float delay; //Field offset: 0x10
		public GameObject gameObject; //Field offset: 0x18

		public ObjectListEntry(float 丘丗丙上且三丒丏丛, GameObject 业丘下丅一一丞丄丆) { }

	}

	[CompilerGenerated]
	private sealed class 丌且丑丝丄业丙丞丘 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌且丑丝丄业丙丞丘(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	[CompilerGenerated]
	private sealed class 专丌七与下丛丘丘丌
	{
		public GameObject gameObject; //Field offset: 0x10

		public 专丌七与下丛丘丘丌() { }

		internal bool 一丌七丗上一丕万三(ObjectListEntry x) { }

	}

	[CompilerGenerated]
	private Action 不丝丈丑丅丞七丑丂; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丝丏丈丗丌丅丈丙丟; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丞与丟丕丆丑万丆丆; //Field offset: 0x60
	public bool looped; //Field offset: 0x68
	public float loopDelay; //Field offset: 0x6C
	public bool executeOnStart; //Field offset: 0x70
	public bool executeOnEnable; //Field offset: 0x71
	public List<ObjectListEntry> objectList; //Field offset: 0x78
	private Coroutine 丒丄七丁东万丑丆世; //Field offset: 0x80

	public event Action 不丝丈丑丅丞七丑丂
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丝丏丈丗丌丅丈丙丟
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丞与丟丕丆丑万丆丆
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ObjectListEnabler() { }

	[CompilerGenerated]
	public void add_onBegin(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_onEnable(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_onFinish(Action 丞丟丙丅下万丒丙七) { }

	public void AddObject(float 丘丗丙上且三丒丏丛, GameObject 业丘下丅一一丞丄丆) { }

	public void Begin() { }

	public void ClearList() { }

	public void DisableAll() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_onBegin(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onEnable(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onFinish(Action 丞丟丙丅下万丒丙七) { }

	public void Removebject(GameObject 业丘下丅一一丞丄丆) { }

	private void Start() { }

	private void 丁与下上东丛丑东丐() { }

	[IteratorStateMachine(typeof(丌且丑丝丄业丙丞丘))]
	private IEnumerator 世丞下丑三丞丌三丂() { }

	private void 丙丅丑业上丛下与下(ObjectListEntry 且下丗丟丅丐丘丐万) { }

	private void 业丕丙丞专三世丄丞(ObjectListEntry 且下丗丟丅丐丘丐万) { }

}
