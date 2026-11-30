namespace Rilisoft;

[RequireComponent(typeof(Renderer))]
public class MaterialColorSwitcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丛丏丏七丐丒万下丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛丏丏七丐丒万下丛(int <>1__state) { }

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

	private bool 业丄丁与丝丁丅下丘; //Field offset: 0x20
	private int 下专丝丝丂丕丘一三; //Field offset: 0x24
	private Material 三丏丆且丒丅丛丆且; //Field offset: 0x28
	public List<Color> Colors; //Field offset: 0x30
	public float ToColorTime; //Field offset: 0x38

	public MaterialColorSwitcher() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丛丏丏七丐丒万下丛))]
	private IEnumerator 丛与丝不丕丗一不丆(int 丘三丒丄丑丑丈上丁, float 与丒丘一丌不万万丘) { }

}
