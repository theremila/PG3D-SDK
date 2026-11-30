//Type is in global namespace

public class LobbyDayNightController : MonoBehaviour
{
	internal class MaterialToChange
	{
		public string description; //Field offset: 0x10
		public Color[] cicleColors; //Field offset: 0x18
		public Material[] materials; //Field offset: 0x20
		public Single[] cicleLerp; //Field offset: 0x28
		public bool changecolor; //Field offset: 0x30
		public bool changeLM; //Field offset: 0x31
		[HideInInspector]
		public Color currentColor; //Field offset: 0x34
		[HideInInspector]
		public float currentLerp; //Field offset: 0x44
		public GameObject[] objectsToOnAtNight; //Field offset: 0x48
		[HideInInspector]
		public bool objectsIsActive; //Field offset: 0x50

		public MaterialToChange() { }

	}

	[CompilerGenerated]
	private sealed class 一业不丟丙三丅丞东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyDayNightController <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 一业不丟丙三丅丞东(int <>1__state) { }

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

	public MaterialToChange[] matToChange; //Field offset: 0x20
	private float 丗下东丌丅丏丌丘丄; //Field offset: 0x28
	private float 丄丈世丕东下丑丐丁; //Field offset: 0x2C
	private float 丄丗丝专丌丟七丂丞; //Field offset: 0x30

	public LobbyDayNightController() { }

	private void Start() { }

	private void Update() { }

	private void 丄丝一丞东且丑三丛(GameObject[] 上且不丌万丒丛一丆, bool 下丛万丄丈一丗丘丕) { }

	[IteratorStateMachine(typeof(一业不丟丙三丅丞东))]
	private IEnumerator 东丈丒丏丞丅丒丘世() { }

}
