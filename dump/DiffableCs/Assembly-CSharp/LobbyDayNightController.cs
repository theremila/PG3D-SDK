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
	private sealed class 丏丒丛不一丌丂丝东 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丒丛不一丌丂丝东(int <>1__state) { }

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
	private float 丁七丐丛丙丄业丆七; //Field offset: 0x28
	private float 丛丒一丞丂丂丟丑下; //Field offset: 0x2C
	private float 不万丁世业丐丝丈丒; //Field offset: 0x30

	public LobbyDayNightController() { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丏丒丛不一丌丂丝东))]
	private IEnumerator 下万丗丐丑业丘丞丞() { }

	private void 丐丌一丘丅一三丂丒(GameObject[] 丂丄丝丂业一丝丆丟, bool 一丕丝且丌业丕不业) { }

}
