//Type is in global namespace

internal sealed class SettingsAmounter : PGBehaviour, 丅丘万万丂丗丟丞且
{
	[CompilerGenerated]
	private sealed class 东七丗丐丒丗万丒业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SettingsAmounter <>4__this; //Field offset: 0x20
		public int i; //Field offset: 0x28
		private float <waitTime>5__2; //Field offset: 0x2C
		private int <repeatsLeftToSpeedUp>5__3; //Field offset: 0x30
		private List<Int32> <speedAddingPoints>5__4; //Field offset: 0x38
		private int <speedAddingIndex>5__5; //Field offset: 0x40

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
		public 东七丗丐丒丗万丒业(int <>1__state) { }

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

	[SerializeField]
	private UILabel amountLabel; //Field offset: 0x50
	[SerializeField]
	private int minValue; //Field offset: 0x58
	[SerializeField]
	private int maxValue; //Field offset: 0x5C
	[SerializeField]
	private int _value; //Field offset: 0x60
	[SerializeField]
	private int defaultValue; //Field offset: 0x64
	private IEnumerator 丟丙丏一三东丙专一; //Field offset: 0x68

	public SettingsAmounter() { }

	public void AddToValue(int 丁丌不上丏丆东万东) { }

	public void CheckValue() { }

	public override object Get() { }

	public override bool IsDefault() { }

	public override void Set(object 丈业丑丏丟丝丞世丕) { }

	public override void SetDefault() { }

	public override void SetReadonly(bool 丛丟丆丅丆丞丟丗丁) { }

	public void SetValue(int 丁丌不上丏丆东万东) { }

	private void Start() { }

	public void StartAdding() { }

	public void StartSubtracting() { }

	public void StopChanging() { }

	private void Update() { }

	public int Value() { }

	private void 丄东丑丙丙丆丂下丅(int 丐丅丙丗与业丌上丅) { }

	private void 丈丟万丝丑丗上业丗() { }

	[IteratorStateMachine(typeof(东七丗丐丒丗万丒业))]
	private IEnumerator 不且丝丐丐上三丙丗(int 丐丅丙丗与业丌上丅) { }

}
