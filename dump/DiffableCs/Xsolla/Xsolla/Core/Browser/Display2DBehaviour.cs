namespace Xsolla.Core.Browser;

internal class Display2DBehaviour : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public Display2DBehaviour <>4__this; //Field offset: 0x10
		public XsollaBrowser xsollaBrowser; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal bool <Start>b__0() { }

		internal bool <Start>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <RedrawCoroutine>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Display2DBehaviour <>4__this; //Field offset: 0x20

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
		public <RedrawCoroutine>d__18(int <>1__state) { }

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
	private sealed class <Start>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Display2DBehaviour <>4__this; //Field offset: 0x20
		private <>c__DisplayClass12_0 <>8__1; //Field offset: 0x28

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
		public <Start>d__12(int <>1__state) { }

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

	private IXsollaBrowserRender xsollaRender; //Field offset: 0x20
	private RawImage renderImage; //Field offset: 0x28
	[CompilerGenerated]
	private Vector2Int <CurrentRenderSize>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Action<Int32, Int32> ViewportChangedEvent; //Field offset: 0x38
	[CompilerGenerated]
	private Action RedrawFrameCompleteEvent; //Field offset: 0x40

	public event Action RedrawFrameCompleteEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<Int32, Int32> ViewportChangedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private Vector2Int CurrentRenderSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public Display2DBehaviour() { }

	[CompilerGenerated]
	private void <RedrawCoroutine>b__18_0(Texture2D texture) { }

	[CompilerGenerated]
	public void add_RedrawFrameCompleteEvent(Action value) { }

	[CompilerGenerated]
	public void add_ViewportChangedEvent(Action<Int32, Int32> value) { }

	[CompilerGenerated]
	public Vector2Int get_CurrentRenderSize() { }

	private void OnDestroy() { }

	private void OnRenderResolutionChanged(int width, int height) { }

	[IteratorStateMachine(typeof(<RedrawCoroutine>d__18))]
	private IEnumerator RedrawCoroutine() { }

	[CompilerGenerated]
	public void remove_RedrawFrameCompleteEvent(Action value) { }

	[CompilerGenerated]
	public void remove_ViewportChangedEvent(Action<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_CurrentRenderSize(Vector2Int value) { }

	private void SetOpacity(float opacity) { }

	[IteratorStateMachine(typeof(<Start>d__12))]
	private IEnumerator Start() { }

	public void StartRedraw(int width, int height) { }

	private void StopRedraw() { }

}
