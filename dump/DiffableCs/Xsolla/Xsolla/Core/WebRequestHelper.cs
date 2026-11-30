namespace Xsolla.Core;

public class WebRequestHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UnityWebRequest> <>9__74_0; //Field offset: 0x8
		public static Func<WebRequestHeader, Boolean> <>9__83_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <AttachHeadersToRequest>b__83_0(WebRequestHeader header) { }

		internal void <OnDestroy>b__74_0(UnityWebRequest r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public Action<Sprite> onComplete; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal void <PerformImage>b__0(Texture2D texture) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass77_0
	{
		public UnityWebRequest webRequest; //Field offset: 0x10
		public Action onComplete; //Field offset: 0x18
		public Action<Error> onError; //Field offset: 0x20
		public ErrorGroup errorsToCheck; //Field offset: 0x28

		public <>c__DisplayClass77_0() { }

		internal void <PerformWebRequest>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		public UnityWebRequest webRequest; //Field offset: 0x10
		public Action<Int32> onComplete; //Field offset: 0x18
		public Action<Error> onError; //Field offset: 0x20
		public ErrorGroup errorsToCheck; //Field offset: 0x28

		public <>c__DisplayClass78_0() { }

		internal void <PerformWebRequest>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		public UnityWebRequest webRequest; //Field offset: 0x10
		public Action<UnityWebRequest> onComplete; //Field offset: 0x18
		public Action<Error> onError; //Field offset: 0x20
		public ErrorGroup errorsToCheck; //Field offset: 0x28

		public <>c__DisplayClass79_0() { }

		internal void <PerformWebRequest>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass80_0
	{
		public UnityWebRequest webRequest; //Field offset: 0x10
		public Action<String> onComplete; //Field offset: 0x18
		public Action<Error> onError; //Field offset: 0x20
		public ErrorGroup errorsToCheck; //Field offset: 0x28

		public <>c__DisplayClass80_0() { }

		internal void <PerformWebRequest>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass81_0
	{
		public UnityWebRequest webRequest; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

		public <>c__DisplayClass81_0`1() { }

		internal void <PerformWebRequest>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		public UnityWebRequest webRequest; //Field offset: 0x10
		public Action<Texture2D> onComplete; //Field offset: 0x18
		public Action<Error> onError; //Field offset: 0x20

		public <>c__DisplayClass82_0() { }

		internal void <PerformWebRequest>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <InternalPerformWebRequest>d__75 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest webRequest; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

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
		public <InternalPerformWebRequest>d__75(int <>1__state) { }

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
	private sealed class <PerformDelete>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public SdkType sdkType; //Field offset: 0x30
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x38
		public Action onComplete; //Field offset: 0x40
		public Action<Error> onError; //Field offset: 0x48
		public ErrorGroup errorsToCheck; //Field offset: 0x50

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
		public <PerformDelete>d__10(int <>1__state) { }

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
	private sealed class <PerformGet>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0
		public SdkType sdkType; //Field offset: 0x0
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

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
		public <PerformGet>d__15`1(int <>1__state) { }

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
	private sealed class <PerformGet>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public SdkType sdkType; //Field offset: 0x30
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x38
		public Action onComplete; //Field offset: 0x40
		public Action<Error> onError; //Field offset: 0x48
		public ErrorGroup errorsToCheck; //Field offset: 0x50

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
		public <PerformGet>d__16(int <>1__state) { }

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
	private sealed class <PerformImage>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<Sprite> onComplete; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public string url; //Field offset: 0x30
		public Action<Error> onError; //Field offset: 0x38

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
		public <PerformImage>d__18(int <>1__state) { }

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
	private sealed class <PerformImage>d__19 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public Action<Texture2D> onComplete; //Field offset: 0x30
		public Action<Error> onError; //Field offset: 0x38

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
		public <PerformImage>d__19(int <>1__state) { }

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
	private sealed class <PerformPatch>d__21 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0
		public SdkType sdkType; //Field offset: 0x0
		public D jsonObject; //Field offset: 0x0
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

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
		public <PerformPatch>d__21`2(int <>1__state) { }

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
	private sealed class <PerformWebRequest>d__77 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest webRequest; //Field offset: 0x20
		public Action onComplete; //Field offset: 0x28
		public Action<Error> onError; //Field offset: 0x30
		public ErrorGroup errorsToCheck; //Field offset: 0x38
		public WebRequestHelper <>4__this; //Field offset: 0x40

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
		public <PerformWebRequest>d__77(int <>1__state) { }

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
	private sealed class <PerformWebRequest>d__78 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest webRequest; //Field offset: 0x20
		public Action<Int32> onComplete; //Field offset: 0x28
		public Action<Error> onError; //Field offset: 0x30
		public ErrorGroup errorsToCheck; //Field offset: 0x38
		public WebRequestHelper <>4__this; //Field offset: 0x40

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
		public <PerformWebRequest>d__78(int <>1__state) { }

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
	private sealed class <PerformWebRequest>d__79 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest webRequest; //Field offset: 0x20
		public Action<UnityWebRequest> onComplete; //Field offset: 0x28
		public Action<Error> onError; //Field offset: 0x30
		public ErrorGroup errorsToCheck; //Field offset: 0x38
		public WebRequestHelper <>4__this; //Field offset: 0x40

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
		public <PerformWebRequest>d__79(int <>1__state) { }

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
	private sealed class <PerformWebRequest>d__80 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest webRequest; //Field offset: 0x20
		public Action<String> onComplete; //Field offset: 0x28
		public Action<Error> onError; //Field offset: 0x30
		public ErrorGroup errorsToCheck; //Field offset: 0x38
		public WebRequestHelper <>4__this; //Field offset: 0x40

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
		public <PerformWebRequest>d__80(int <>1__state) { }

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
	private sealed class <PerformWebRequest>d__81 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public UnityWebRequest webRequest; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0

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
		public <PerformWebRequest>d__81`1(int <>1__state) { }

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
	private sealed class <PerformWebRequest>d__82 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest webRequest; //Field offset: 0x20
		public Action<Texture2D> onComplete; //Field offset: 0x28
		public Action<Error> onError; //Field offset: 0x30
		public WebRequestHelper <>4__this; //Field offset: 0x38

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
		public <PerformWebRequest>d__82(int <>1__state) { }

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
	private sealed class <PostRequestCor>d__42 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public SdkType sdkType; //Field offset: 0x30
		public object jsonObject; //Field offset: 0x38
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x40
		public Action onComplete; //Field offset: 0x48
		public Action<Error> onError; //Field offset: 0x50
		public ErrorGroup errorsToCheck; //Field offset: 0x58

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
		public <PostRequestCor>d__42(int <>1__state) { }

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
	private sealed class <PostRequestCor>d__43 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public SdkType sdkType; //Field offset: 0x30
		public object jsonObject; //Field offset: 0x38
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x40
		public Action<Int32> onComplete; //Field offset: 0x48
		public Action<Error> onError; //Field offset: 0x50
		public ErrorGroup errorsToCheck; //Field offset: 0x58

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
		public <PostRequestCor>d__43(int <>1__state) { }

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
	private sealed class <PostRequestCor>d__44 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public SdkType sdkType; //Field offset: 0x30
		public object jsonObject; //Field offset: 0x38
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x40
		public Action<UnityWebRequest> onComplete; //Field offset: 0x48
		public Action<Error> onError; //Field offset: 0x50
		public ErrorGroup errorsToCheck; //Field offset: 0x58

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
		public <PostRequestCor>d__44(int <>1__state) { }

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
	private sealed class <PostRequestCor>d__45 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0
		public SdkType sdkType; //Field offset: 0x0
		public object jsonObject; //Field offset: 0x0
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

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
		public <PostRequestCor>d__45`1(int <>1__state) { }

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
	private sealed class <PostRequestCor>d__48 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0
		public SdkType sdkType; //Field offset: 0x0
		public WWWForm data; //Field offset: 0x0
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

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
		public <PostRequestCor>d__48`1(int <>1__state) { }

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
	private sealed class <PostUploadRequestCor>d__46 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0
		public SdkType sdkType; //Field offset: 0x0
		public string pathToFile; //Field offset: 0x0
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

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
		public <PostUploadRequestCor>d__46`1(int <>1__state) { }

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
	private sealed class <PostUploadRequestCor>d__47 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public SdkType sdkType; //Field offset: 0x30
		public Byte[] fileData; //Field offset: 0x38
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x40
		public Action<String> onComplete; //Field offset: 0x48
		public Action<Error> onError; //Field offset: 0x50
		public ErrorGroup errorsToCheck; //Field offset: 0x58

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
		public <PostUploadRequestCor>d__47(int <>1__state) { }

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
	private sealed class <PutRequestCor>d__57 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public WebRequestHelper <>4__this; //Field offset: 0x28
		public SdkType sdkType; //Field offset: 0x30
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x38
		public Action onComplete; //Field offset: 0x40
		public Action<Error> onError; //Field offset: 0x48
		public ErrorGroup errorsToCheck; //Field offset: 0x50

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
		public <PutRequestCor>d__57(int <>1__state) { }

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
	private sealed class <PutRequestCor>d__58 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0
		public SdkType sdkType; //Field offset: 0x0
		public T jsonObject; //Field offset: 0x0
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x0
		public Action onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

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
		public <PutRequestCor>d__58`1(int <>1__state) { }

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
	private sealed class <PutRequestCor>d__59 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public string url; //Field offset: 0x0
		public WebRequestHelper <>4__this; //Field offset: 0x0
		public SdkType sdkType; //Field offset: 0x0
		public D jsonObject; //Field offset: 0x0
		public List<WebRequestHeader> requestHeaders; //Field offset: 0x0
		public Action<T> onComplete; //Field offset: 0x0
		public Action<Error> onError; //Field offset: 0x0
		public ErrorGroup errorsToCheck; //Field offset: 0x0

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
		public <PutRequestCor>d__59`2(int <>1__state) { }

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
	private sealed class <SendWebRequest>d__76 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest webRequest; //Field offset: 0x20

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
		public <SendWebRequest>d__76(int <>1__state) { }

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

	private const string ANALYTICS_URL_TEMPLATE; //Field offset: 0x0
	private static WebRequestHelper _instance; //Field offset: 0x0
	private Nullable<KeyValuePair`2<String, String>> _referralAnalytics; //Field offset: 0x20
	private readonly List<UnityWebRequest> Requests; //Field offset: 0x38

	public static WebRequestHelper Instance
	{
		 get { } //Length: 257
	}

	public WebRequestHelper() { }

	public List<WebRequestHeader> AppendAnalyticHeaders(SdkType analyticsType, List<WebRequestHeader> headers) { }

	public List<WebRequestHeader> AppendAnalyticHeaders(SdkType analyticsType, WebRequestHeader header) { }

	public string AppendAnalyticsToUrl(SdkType analyticsType, string url) { }

	public static void AttachBodyToRequest(UnityWebRequest webRequest, object data) { }

	private void AttachFileToUploadRequest(UnityWebRequest webRequest, string pathToFile) { }

	private static void AttachHeadersToPatchRequest(UnityWebRequest webRequest, List<WebRequestHeader> requestHeaders, bool withContentType = true) { }

	private void AttachHeadersToPostRequest(UnityWebRequest webRequest, List<WebRequestHeader> requestHeaders, bool withContentType = true) { }

	private void AttachHeadersToPutRequest(UnityWebRequest webRequest, List<WebRequestHeader> requestHeaders) { }

	public static void AttachHeadersToRequest(UnityWebRequest webRequest, List<WebRequestHeader> requestHeaders) { }

	private void Awake() { }

	public static bool CheckNoErrors(UnityWebRequest webRequest, ErrorGroup errorsToCheck, out Error error, bool log = true) { }

	public void DeleteRequest(SdkType sdkType, string url, WebRequestHeader requestHeader, Action onComplete, Action<Error> onError, ErrorGroup errorsToCheck = 0) { }

	public static WebRequestHelper get_Instance() { }

	private List<WebRequestHeader> GetAnalyticHeaders(SdkType analyticsType) { }

	public void GetRequest(SdkType sdkType, string url, List<WebRequestHeader> requestHeaders, Action<T> onComplete, Action<Error> onError, ErrorGroup errorsToCheck = 0) { }

	public void GetRequest(SdkType sdkType, string url, WebRequestHeader requestHeader, Action<T> onComplete, Action<Error> onError, ErrorGroup errorsToCheck = 0) { }

	public void GetRequest(SdkType sdkType, string url, Action<T> onComplete, Action<Error> onError, ErrorGroup errorsToCheck = 0) { }

	public void GetRequest(SdkType sdkType, string url, WebRequestHeader requestHeader, Action onComplete, Action<Error> onError, ErrorGroup errorsToCheck = 0) { }

	private void GetUnityParameters(bool toUpper, out string engineVersion, out string buildPlatform) { }

	private void GetXsollaSdkParameters(SdkType analyticsType, bool toUpper, out string sdkType, out string sdkVersion) { }

	public void ImageRequest(string url, Action<Sprite> onComplete, Action<Error> onError) { }

	[IteratorStateMachine(typeof(<InternalPerformWebRequest>d__75))]
	private IEnumerator InternalPerformWebRequest(UnityWebRequest webRequest, Action onComplete) { }

	public bool IsBusy() { }

	private void OnDestroy() { }

	public void PatchRequest(SdkType sdkType, string url, D jsonObject, WebRequestHeader requestHeader, Action<T> onComplete, Action<Error> onError, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PerformDelete>d__10))]
	private IEnumerator PerformDelete(SdkType sdkType, string url, List<WebRequestHeader> requestHeaders, Action onComplete, Action<Error> onError, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PerformGet>d__16))]
	private IEnumerator PerformGet(SdkType sdkType, string url, Action onComplete, Action<Error> onError, List<WebRequestHeader> requestHeaders, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PerformGet>d__15`1))]
	private IEnumerator PerformGet(SdkType sdkType, string url, Action<T> onComplete, Action<Error> onError, List<WebRequestHeader> requestHeaders, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PerformImage>d__19))]
	private IEnumerator PerformImage(string url, Action<Texture2D> onComplete, Action<Error> onError) { }

	[IteratorStateMachine(typeof(<PerformImage>d__18))]
	private IEnumerator PerformImage(string url, Action<Sprite> onComplete, Action<Error> onError) { }

	[IteratorStateMachine(typeof(<PerformPatch>d__21`2))]
	private IEnumerator PerformPatch(SdkType sdkType, string url, D jsonObject, Action<T> onComplete, Action<Error> onError, List<WebRequestHeader> requestHeaders = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PerformWebRequest>d__82))]
	private IEnumerator PerformWebRequest(UnityWebRequest webRequest, Action<Texture2D> onComplete, Action<Error> onError) { }

	[IteratorStateMachine(typeof(<PerformWebRequest>d__77))]
	private IEnumerator PerformWebRequest(UnityWebRequest webRequest, Action onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	[IteratorStateMachine(typeof(<PerformWebRequest>d__78))]
	private IEnumerator PerformWebRequest(UnityWebRequest webRequest, Action<Int32> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	[IteratorStateMachine(typeof(<PerformWebRequest>d__79))]
	private IEnumerator PerformWebRequest(UnityWebRequest webRequest, Action<UnityWebRequest> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	[IteratorStateMachine(typeof(<PerformWebRequest>d__80))]
	private IEnumerator PerformWebRequest(UnityWebRequest webRequest, Action<String> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	[IteratorStateMachine(typeof(<PerformWebRequest>d__81`1))]
	private IEnumerator PerformWebRequest(UnityWebRequest webRequest, Action<T> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject = null, Action<UnityWebRequest> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, WWWForm data, WebRequestHeader requestHeader, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, WWWForm data, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, WebRequestHeader requestHeader, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, List<WebRequestHeader> requestHeaders, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject = null, Action<Int32> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject = null, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject, WebRequestHeader requestHeader, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, WebRequestHeader requestHeader, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject, WebRequestHeader requestHeader, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, WWWForm data, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostRequest(SdkType sdkType, string url, D jsonObject, List<WebRequestHeader> requestHeaders, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PostRequestCor>d__42))]
	private IEnumerator PostRequestCor(SdkType sdkType, string url, object jsonObject, List<WebRequestHeader> requestHeaders, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PostRequestCor>d__44))]
	private IEnumerator PostRequestCor(SdkType sdkType, string url, object jsonObject, List<WebRequestHeader> requestHeaders, Action<UnityWebRequest> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PostRequestCor>d__43))]
	private IEnumerator PostRequestCor(SdkType sdkType, string url, object jsonObject, List<WebRequestHeader> requestHeaders, Action<Int32> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PostRequestCor>d__48`1))]
	private IEnumerator PostRequestCor(SdkType sdkType, string url, WWWForm data, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PostRequestCor>d__45`1))]
	private IEnumerator PostRequestCor(SdkType sdkType, string url, object jsonObject, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostUploadRequest(SdkType sdkType, string url, string pathToFile, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PostUploadRequest(SdkType sdkType, string url, Byte[] fileData, List<WebRequestHeader> requestHeaders, Action<String> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PostUploadRequestCor>d__46`1))]
	private IEnumerator PostUploadRequestCor(SdkType sdkType, string url, string pathToFile, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PostUploadRequestCor>d__47))]
	private IEnumerator PostUploadRequestCor(SdkType sdkType, string url, Byte[] fileData, List<WebRequestHeader> requestHeaders, Action<String> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	private UnityWebRequest PreparePostUploadRequest(string url, string pathToFile, List<WebRequestHeader> requestHeaders) { }

	private UnityWebRequest PreparePostWebRequest(string url, object jsonObject, List<WebRequestHeader> requestHeaders) { }

	private static void ProcessRequest(UnityWebRequest webRequest, Action<Texture2D> onComplete, Action<Error> onError) { }

	private static void ProcessRequest(UnityWebRequest webRequest, Action<String> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	private static void ProcessRequest(UnityWebRequest webRequest, Action<UnityWebRequest> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	private static void ProcessRequest(UnityWebRequest webRequest, Action<Int32> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	private static void ProcessRequest(UnityWebRequest webRequest, Action onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	private static void ProcessRequest(UnityWebRequest webRequest, Action<T> onComplete, Action<Error> onError, ErrorGroup errorsToCheck) { }

	public void PutRequest(SdkType sdkType, string url, T jsonObject, List<WebRequestHeader> requestHeaders, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PutRequest(SdkType sdkType, string url, WebRequestHeader requestHeader, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PutRequest(SdkType sdkType, string url, D jsonObject, WebRequestHeader requestHeader, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	public void PutRequest(SdkType sdkType, string url, T jsonObject, WebRequestHeader requestHeader, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PutRequestCor>d__58`1))]
	private IEnumerator PutRequestCor(SdkType sdkType, string url, T jsonObject, List<WebRequestHeader> requestHeaders, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PutRequestCor>d__57))]
	private IEnumerator PutRequestCor(SdkType sdkType, string url, List<WebRequestHeader> requestHeaders, Action onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<PutRequestCor>d__59`2))]
	private IEnumerator PutRequestCor(SdkType sdkType, string url, D jsonObject, List<WebRequestHeader> requestHeaders, Action<T> onComplete = null, Action<Error> onError = null, ErrorGroup errorsToCheck = 0) { }

	[IteratorStateMachine(typeof(<SendWebRequest>d__76))]
	private static IEnumerator SendWebRequest(UnityWebRequest webRequest) { }

	public void SetReferralAnalytics(string referralPlugin, string referralVersion) { }

}
