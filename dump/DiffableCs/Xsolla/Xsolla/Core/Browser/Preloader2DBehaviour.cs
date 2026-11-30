namespace Xsolla.Core.Browser;

internal class Preloader2DBehaviour : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <PreloaderCoroutine>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Preloader2DBehaviour <>4__this; //Field offset: 0x20
		public int progress; //Field offset: 0x28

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
		public <PreloaderCoroutine>d__9(int <>1__state) { }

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
	private sealed class <PreloaderInstantiateCoroutine>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Preloader2DBehaviour <>4__this; //Field offset: 0x20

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
		public <PreloaderInstantiateCoroutine>d__10(int <>1__state) { }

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

	private int lastProgress; //Field offset: 0x20
	private object progressLocker; //Field offset: 0x28
	private GameObject preloaderObject; //Field offset: 0x30
	private XsollaBrowser xsollaBrowser; //Field offset: 0x38
	private GameObject prefab; //Field offset: 0x40

	public Preloader2DBehaviour() { }

	[CompilerGenerated]
	private bool <PreloaderInstantiateCoroutine>b__10_0() { }

	private void Awake() { }

	private void OnBrowserFetchingEvent(int progress) { }

	private void OnDestroy() { }

	[IteratorStateMachine(typeof(<PreloaderCoroutine>d__9))]
	private IEnumerator PreloaderCoroutine(int progress) { }

	[IteratorStateMachine(typeof(<PreloaderInstantiateCoroutine>d__10))]
	private IEnumerator PreloaderInstantiateCoroutine() { }

	public void SetPrefab(GameObject obj) { }

}
