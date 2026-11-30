namespace Rilisoft;

[RequireComponent(typeof(UIButton))]
internal class LobbyCraftButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上丝与丘丅丕丄丝一, Boolean> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 专东且一丏丐丁下丑(上丝与丘丅丕丄丝一 i) { }

	}

	[CompilerGenerated]
	private sealed class 七丂丅世业且丈东与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七丂丅世业且丈东与(int <>1__state) { }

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
	private sealed class 丄丙丄丒丒丞丈丐丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丄丙丄丒丒丞丈丐丟(int <>1__state) { }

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

	internal static LobbyCraftButton 丒丘丆丒丟丕万东东; //Field offset: 0x0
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

	[IteratorStateMachine(typeof(七丂丅世业且丈东与))]
	private IEnumerator 丅业丈丛丂丄丄下七() { }

	private void 丕上世丏不不丄世丏() { }

	[IteratorStateMachine(typeof(丄丙丄丒丒丞丈丐丟))]
	private IEnumerator 丘万丌丈万丒三丄不() { }

}
