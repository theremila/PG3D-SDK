//Type is in global namespace

public class EggIncubatorController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 七丙丞丕东丞业与且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 七丙丞丕东丞业与且(int <>1__state) { }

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

	internal enum 丏七丈与丐一丗不丕 : int
	{
		empty = 0,
		needTimeStart = 1,
		needTimePause = 2,
		ready = 3,
		noConnectionToServer = 4,
	}

	protected const string 且丌万丏专丑不业丞; //Field offset: 0x0
	[SerializeField]
	private GameObject eggTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject readyParticles; //Field offset: 0x28
	[SerializeField]
	private GameObject startParticles; //Field offset: 0x30
	[SerializeField]
	private GameObject emptyTexture; //Field offset: 0x38
	[SerializeField]
	private GameObject startTexture; //Field offset: 0x40
	[SerializeField]
	private GameObject startTexture2; //Field offset: 0x48
	[SerializeField]
	private GameObject pauseTexture; //Field offset: 0x50
	[SerializeField]
	private GameObject pauseTexture2; //Field offset: 0x58
	[SerializeField]
	private UILabel labelTimer; //Field offset: 0x60
	[SerializeField]
	private UISprite panelColor; //Field offset: 0x68
	[SerializeField]
	private UIToggle selectedToggle; //Field offset: 0x70
	[SerializeField]
	private GameObject createEffect; //Field offset: 0x78
	[SerializeField]
	private GameObject connectingWaiting; //Field offset: 0x80
	[SerializeField]
	private AudioClip eggSound; //Field offset: 0x88
	private 丏七丈与丐一丗不丕 丑上万东业丐丅三丏; //Field offset: 0x90
	private 丏七丈与丐一丗不丕 丁丝丆丝丝丘丅丈丝; //Field offset: 0x94
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x98

	public UIBasicSprite 丆下丐丗不丑丂丆丆
	{
		 get { } //Length: 119
	}

	public EggIncubatorController() { }

	public void ActiveStartParticles() { }

	public UIBasicSprite get_Icon() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	public void OnIncubatorClick() { }

	public void ShowCreate() { }

	public void UpdateState(丏七丈与丐一丗不丕 丗丁丈丒丕三丗东丅) { }

	public void UpdateState() { }

	[IteratorStateMachine(typeof(七丙丞丕东丞业与且))]
	private IEnumerator 上专世丕丄专且丌丄() { }

}
