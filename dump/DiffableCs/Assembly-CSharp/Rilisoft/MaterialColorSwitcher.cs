namespace Rilisoft;

[RequireComponent(typeof(Renderer))]
public class MaterialColorSwitcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁丛上丁三丈丐七丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MaterialColorSwitcher <>4__this; //Field offset: 0x20
		public int toIdx; //Field offset: 0x28
		public float time; //Field offset: 0x2C
		private Color <startColor>5__2; //Field offset: 0x30
		private Color <color>5__3; //Field offset: 0x40
		private float <elapsed>5__4; //Field offset: 0x50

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
		public 丁丛上丁三丈丐七丛(int <>1__state) { }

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

	private bool 丗丈丆丄丙且专丝丑; //Field offset: 0x20
	private int 丈丆下业丙世丝丏世; //Field offset: 0x24
	private Material 丐丂丅三丑万世且丈; //Field offset: 0x28
	public List<Color> Colors; //Field offset: 0x30
	public float ToColorTime; //Field offset: 0x38

	public MaterialColorSwitcher() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丁丛上丁三丈丐七丛))]
	private IEnumerator 下丗丞丌丘丏丌不与(int 上丑丒丑丁一且一专, float 丏一丒上丛丝丏三丌) { }

}
