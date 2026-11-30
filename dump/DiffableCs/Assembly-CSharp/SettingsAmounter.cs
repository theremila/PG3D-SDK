//Type is in global namespace

internal sealed class SettingsAmounter : PGBehaviour, 与丒丝三丕下丕丏与
{
	[CompilerGenerated]
	private sealed class 丌丁万丑三丑世丏专 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌丁万丑三丑世丏专(int <>1__state) { }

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
	private IEnumerator 七上不业丄三丛丗丆; //Field offset: 0x68

	public SettingsAmounter() { }

	public void AddToValue(int 一丞下三丏丅下丑丘) { }

	public void CheckValue() { }

	public override object Get() { }

	public override bool IsDefault() { }

	public override void Set(object 丌东丐丄丄世下世万) { }

	public override void SetDefault() { }

	public override void SetReadonly(bool 丈丞丗丞丞丂世丆丒) { }

	public void SetValue(int 一丞下三丏丅下丑丘) { }

	private void Start() { }

	public void StartAdding() { }

	public void StartSubtracting() { }

	public void StopChanging() { }

	private void Update() { }

	public int Value() { }

	private void 丁业丘不万丘丁东与() { }

	[IteratorStateMachine(typeof(丌丁万丑三丑世丏专))]
	private IEnumerator 丌丒业丛上丄七丒不(int 丟丑东不丟万丒三下) { }

	private void 丘万下丈丆丙丒丂丗(int 丟丑东不丟万丒三下) { }

}
