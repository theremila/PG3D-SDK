//Type is in global namespace

public class CategoryButtonsController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 一下一三世丞东丘丁
	{
		public string btnName; //Field offset: 0x10

		public 一下一三世丞东丘丁() { }

		internal void 世东丒丗丕丄丂丟业(BtnCategory b) { }

	}

	[CompilerGenerated]
	private sealed class 丞与丄业丕业丛丁一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丞与丄业丕业丛丁一(int <>1__state) { }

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

	public bool isConnectScene; //Field offset: 0x20
	public BtnCategory[] buttons; //Field offset: 0x28
	public float scaleMultypler; //Field offset: 0x30
	public float animTime; //Field offset: 0x34
	public UITable buttonsTable; //Field offset: 0x38
	public UITable buttonsTableSecond; //Field offset: 0x40
	public string currentBtnName; //Field offset: 0x48
	internal Action 丟专东不丏丕丞一丙; //Field offset: 0x50
	private List<Action`1<BtnCategory>> 不丞丌三丘一丞丐丟; //Field offset: 0x58

	public List<Action`1<BtnCategory>> 上丕上丒丌丘丞丏丌
	{
		 get { } //Length: 122
	}

	public CategoryButtonsController() { }

	public void BtnClicked(string 丞丏丁世丑专东上一, bool 丒丝上丌丌东丞万万 = false) { }

	public List<Action`1<BtnCategory>> get_actions() { }

	private void Start() { }

	[IteratorStateMachine(typeof(丞与丄业丕业丛丁一))]
	private IEnumerator 丆上专万丗丒七与丕() { }

	internal void 丌丆丂七且丕丌上丑(string 丞丏丁世丑专东上一) { }

	[CompilerGenerated]
	private bool 丑丌专丂与丆丙下丛(BtnCategory 七一世且丘三专一丒) { }

}
