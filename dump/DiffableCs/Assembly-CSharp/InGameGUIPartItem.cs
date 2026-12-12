//Type is in global namespace

public class InGameGUIPartItem : MonoBehaviour
{
	public enum 不丂丕七丁一丐丘丘 : int
	{
		Root = 0,
		Interface = 1,
		Scope = 2,
		Notification = 3,
		InGameNotification = 4,
		ScoreContainer = 5,
		TopLeftAnchor = 6,
	}

	[CompilerGenerated]
	private sealed class 丑下下丕与丒丘丁丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameGUIPartItem <>4__this; //Field offset: 0x20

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
		public 丑下下丕与丒丘丁丄(int <>1__state) { }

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
	internal 不丂丕七丁一丐丘丘 itemType; //Field offset: 0x20
	private UIPanel 与丛丆丌与丞丂丗丐; //Field offset: 0x28
	private Coroutine 上丏丞下万丄七丌万; //Field offset: 0x30

	public InGameGUIPartItem() { }

	private void Awake() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丑下下丕与丒丘丁丄))]
	private IEnumerator 世丅丘丟丄专丅丁丗() { }

}
