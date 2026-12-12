namespace Rilisoft;

[RequireComponent(typeof(UIWidget))]
public class DirectionPointer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 不丛丏东上丟不丂丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DirectionPointer <>4__this; //Field offset: 0x20
		private float <elapsed>5__2; //Field offset: 0x28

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
		public 不丛丏东上丟不丂丙(int <>1__state) { }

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
	private 丆三丄三丌下丑世丏 _forPointerType; //Field offset: 0x20
	[Range(0, 3)]
	[SerializeField]
	private float _hideTime; //Field offset: 0x24
	private UIWidget 七丒一不丒丒丙丘业; //Field offset: 0x28
	public bool OutOfRange; //Field offset: 0x30
	[CompilerGenerated]
	private DirectionViewerTarget <丒丙丏丛丂丘丌万业>k__BackingField; //Field offset: 0x38

	public 丆三丄三丌下丑世丏 丆丄东丞丑业丝专东
	{
		 get { } //Length: 4
	}

	public bool 且业丆丂丁上不七下
	{
		 get { } //Length: 80
	}

	public private DirectionViewerTarget 丙丒丒丗与万且万丌
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private UIWidget 丛且丞七丈丑七东业
	{
		private get { } //Length: 141
	}

	public DirectionPointer() { }

	public 丆三丄三丌下丑世丏 get_ForPointerType() { }

	public bool get_IsInited() { }

	[CompilerGenerated]
	public DirectionViewerTarget get_Target() { }

	public void Hide() { }

	public void TurnOff() { }

	public void TurnOn(DirectionViewerTarget 丏丁丒下业丕丑丒丈) { }

	private UIWidget 丁专丅专丌专业与丛() { }

	[IteratorStateMachine(typeof(不丛丏东上丟不丂丙))]
	private IEnumerator 丁专世丐丑丟丛丞世() { }

	[CompilerGenerated]
	private void 丕东丅世丏丒万丌东(DirectionViewerTarget 丞丟丙丅下万丒丙七) { }

}
