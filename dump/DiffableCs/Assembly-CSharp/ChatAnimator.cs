//Type is in global namespace

public class ChatAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丞东丒专丁东专七丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ChatAnimator <>4__this; //Field offset: 0x20
		private Vector3 <leftEndPos>5__2; //Field offset: 0x28
		private Vector3 <rightStartPos>5__3; //Field offset: 0x34
		private Vector3 <rightEndPos>5__4; //Field offset: 0x40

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
		public 丞东丒专丁东专七丈(int <>1__state) { }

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

	private const int 丁丄且丝丟丏丐三丘; //Field offset: 0x0
	public GameObject SendButton; //Field offset: 0x20
	public UIPanel StickersPanel; //Field offset: 0x28
	public bool isKeyboardShow; //Field offset: 0x30
	public bool isStickersShow; //Field offset: 0x31
	public UIWidget ButtonSmiles; //Field offset: 0x38
	public UIWidget ChatInput; //Field offset: 0x40
	public UIWidget ChatText; //Field offset: 0x48
	public Transform LeftContainer; //Field offset: 0x50
	public Transform RightContainer; //Field offset: 0x58
	public Transform Stickers; //Field offset: 0x60
	public int KeyBoardHeight; //Field offset: 0x68
	public float animTime; //Field offset: 0x6C
	public float animTimer; //Field offset: 0x70
	private bool 丅三丂丛与丅丞与丅; //Field offset: 0x74
	private Vector3[] 万丕万丘不丄丏丙丞; //Field offset: 0x78

	private Vector3[] 万东七丛下丆一不专
	{
		private get { } //Length: 229
	}

	public ChatAnimator() { }

	[ContextMenu("hide keyboard")]
	public void HideKeyboard() { }

	[ContextMenu("hide stickers")]
	public void HideStickers() { }

	[ContextMenu("show keyboard")]
	public void ShowKeyboard() { }

	[ContextMenu("show stickers")]
	public void ShowStickers() { }

	private Vector3[] 丒三七七丝七丅丕三() { }

	[IteratorStateMachine(typeof(丞东丒专丁东专七丈))]
	private IEnumerator 丗七丕万丌丁一丛丏() { }

}
