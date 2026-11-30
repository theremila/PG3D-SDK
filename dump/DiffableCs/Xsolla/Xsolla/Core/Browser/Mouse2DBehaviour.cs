namespace Xsolla.Core.Browser;

internal class Mouse2DBehaviour : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IScrollHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Vector2> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick>b__10_0(Vector2 pos) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public Vector2 lastPosition; //Field offset: 0x10
		public Action<Vector2> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal void <MouseMovementCoroutine>b__0(Vector2 pos) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Action<Vector2> callback; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal void <MouseMovementCoroutine>b__0(Vector2 pos) { }

	}

	[CompilerGenerated]
	private sealed class <Display2DInitializationCoroutine>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Mouse2DBehaviour <>4__this; //Field offset: 0x20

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
		public <Display2DInitializationCoroutine>d__13(int <>1__state) { }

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
	private sealed class <MouseMovementCoroutine>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Mouse2DBehaviour <>4__this; //Field offset: 0x20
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
		public <MouseMovementCoroutine>d__12(int <>1__state) { }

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
	private sealed class <MouseMovementCoroutine>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<Vector2> callback; //Field offset: 0x20
		public Vector2 mousePosition; //Field offset: 0x28
		public Vector2 lastPosition; //Field offset: 0x30
		public Mouse2DBehaviour <>4__this; //Field offset: 0x38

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
		public <MouseMovementCoroutine>d__14(int <>1__state) { }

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

	private Canvas canvas; //Field offset: 0x20
	private RectTransform selfRectTransform; //Field offset: 0x28
	private IXsollaBrowserKeyboardInput browserKeyboard; //Field offset: 0x30
	private IXsollaBrowserMouseInput browserMouse; //Field offset: 0x38
	private Display2DBehaviour displayBehaviour; //Field offset: 0x40
	private Coroutine mouseMovementCoroutine; //Field offset: 0x48

	public Mouse2DBehaviour() { }

	[CompilerGenerated]
	private bool <Display2DInitializationCoroutine>b__13_0() { }

	private void Awake() { }

	private Vector2 CalculateBrowserMousePosition(Vector3 inputMousePosition) { }

	[IteratorStateMachine(typeof(<Display2DInitializationCoroutine>d__13))]
	private IEnumerator Display2DInitializationCoroutine() { }

	[IteratorStateMachine(typeof(<MouseMovementCoroutine>d__12))]
	private IEnumerator MouseMovementCoroutine() { }

	[IteratorStateMachine(typeof(<MouseMovementCoroutine>d__14))]
	private IEnumerator MouseMovementCoroutine(Vector2 lastPosition, Vector2 mousePosition, Action<Vector2> callback = null) { }

	private void OnDestroy() { }

	private override void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IScrollHandler.OnScroll(PointerEventData eventData) { }

}
