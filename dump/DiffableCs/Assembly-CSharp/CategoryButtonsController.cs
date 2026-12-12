//Type is in global namespace

public class CategoryButtonsController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 一丑丙丘下下丝业丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CategoryButtonsController <>4__this; //Field offset: 0x20
		private float <animationTimer>5__2; //Field offset: 0x28
		private BtnCategory <currentButton>5__3; //Field offset: 0x30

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
		public 一丑丙丘下下丝业丐(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丕丞丛丙世丝丁丈丑
	{
		public string btnName; //Field offset: 0x10

		public 丕丞丛丙世丝丁丈丑() { }

		internal void 业三不业一丌丈丟与(BtnCategory b) { }

	}

	public bool isConnectScene; //Field offset: 0x20
	public BtnCategory[] buttons; //Field offset: 0x28
	public float scaleMultypler; //Field offset: 0x30
	public float animTime; //Field offset: 0x34
	public UITable buttonsTable; //Field offset: 0x38
	public UITable buttonsTableSecond; //Field offset: 0x40
	public string currentBtnName; //Field offset: 0x48
	internal Action 丝上不且丘上丅丑丗; //Field offset: 0x50
	private List<Action`1<BtnCategory>> 丐丆丁东丂丕丙万丟; //Field offset: 0x58

	public List<Action`1<BtnCategory>> 丐丐丝且丅不丐丒且
	{
		 get { } //Length: 122
	}

	public CategoryButtonsController() { }

	public void BtnClicked(string 丑丙丕三七下三丛下, bool 丐丆丗下丙世东业丅 = false) { }

	public List<Action`1<BtnCategory>> get_actions() { }

	private void Start() { }

	[IteratorStateMachine(typeof(一丑丙丘下下丝业丐))]
	private IEnumerator 一丒不世丗丘东丟万() { }

	internal void 且丌丐丞丌丆丒丄业(string 丑丙丕三七下三丛下) { }

	[CompilerGenerated]
	private bool 丛丗丂下丒丘丏丗丙(BtnCategory 下下丝丐丘丛一且万) { }

}
