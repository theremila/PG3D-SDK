namespace Rilisoft;

[RequireComponent(typeof(UIButton))]
internal class LobbyCraftButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丁下丝丕丞丈不丘与, Boolean> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丐业丛一丑万丈丞丌(丁下丝丕丞丈不丘与 i) { }

	}

	[CompilerGenerated]
	private sealed class 七且丛丂丟丞不丟丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyCraftButton <>4__this; //Field offset: 0x20
		private UIButton <button>5__2; //Field offset: 0x28
		private WaitForSeconds <waitForSeconds>5__3; //Field offset: 0x30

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
		public 七且丛丂丟丞不丟丟(int <>1__state) { }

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
	private sealed class 丘丑丑上丑上且丂上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyCraftButton <>4__this; //Field offset: 0x20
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
		public 丘丑丑上丑上且丂上(int <>1__state) { }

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

	internal static LobbyCraftButton 丑一三丏不丞上丅万; //Field offset: 0x0
	[SerializeField]
	private GameObject holder; //Field offset: 0x20
	[SerializeField]
	private bool notForOurPlayer; //Field offset: 0x28
	[SerializeField]
	private GameObject _craftedItemExists; //Field offset: 0x30
	[SerializeField]
	private UILabel _newItemsCountLabel; //Field offset: 0x38
	[SerializeField]
	private UILabel _craftTimeLeftLabel; //Field offset: 0x40

	public LobbyCraftButton() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void 丄丁丄丆丑七丛丅丗() { }

	[IteratorStateMachine(typeof(七且丛丂丟丞不丟丟))]
	private IEnumerator 丌丛丈丏丗世丘业丝() { }

	[IteratorStateMachine(typeof(丘丑丑上丑上且丂上))]
	private IEnumerator 丕专万丂世下丝丄世() { }

}
