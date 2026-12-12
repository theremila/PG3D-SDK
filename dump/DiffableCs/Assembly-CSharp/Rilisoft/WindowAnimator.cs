namespace Rilisoft;

public class WindowAnimator : MonoBehaviour
{
	internal enum 一下下下与丈丅业七 : int
	{
		Forward = 0,
		Backward = 1,
	}

	[CompilerGenerated]
	private sealed class 丁丆七丙丙世上与三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimator <>4__this; //Field offset: 0x20
		public Vector3 from; //Field offset: 0x28
		public Vector3 to; //Field offset: 0x34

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
		public 丁丆七丙丙世上与三(int <>1__state) { }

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
	private sealed class 丆丅下丒三丌不七丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimator <>4__this; //Field offset: 0x20
		public bool playForward; //Field offset: 0x28
		private float <tick>5__2; //Field offset: 0x2C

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
		public 丆丅下丒三丌不七丅(int <>1__state) { }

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
	private sealed class 丌丙丌丌丄业丛丞丕
	{
		public bool isPlaying; //Field offset: 0x10

		public 丌丙丌丌丄业丛丞丕() { }

		internal void 丏丛下丐东丒丛丘丝(GameObject o) { }

	}

	private Coroutine 丐丂丄丙七且下丒丌; //Field offset: 0x20
	private Coroutine 丒七丒丘东丈丄三一; //Field offset: 0x28
	private 丛七上专丄七丁与丈[] 丝丕丆三且丘丅东与; //Field offset: 0x30
	[CompilerGenerated]
	private 一下下下与丈丅业七 <丟丙不丙专丙丁丁且>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <丑且丑上一丁丝七丗>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private Action<Boolean, 一下下下与丈丅业七> 下丙丒丒丏丒丄丒业; //Field offset: 0x40
	[SerializeField]
	private float _animationTime; //Field offset: 0x48
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x50
	private GameObject[] 丐丗且业丙丅丙专丝; //Field offset: 0x58

	public event Action<Boolean, 一下下下与丈丅业七> 下丙丒丒丏丒丄丒业
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public bool 丈丘且丘丏七丗丅与
	{
		 get { } //Length: 9
	}

	public private 一下下下与丈丅业七 上七七丑丂丌下丛丌
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float 丗万丄不丞丙专丈丆
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public WindowAnimator() { }

	[CompilerGenerated]
	public void add_OnAnimationStateChanged(Action<Boolean, 一下下下与丈丅业七> 丞丟丙丅下万丒丙七) { }

	public void Animate(Vector3 丌丆丆丘丞丁一丘且, 一下下下与丈丅业七 下上专丟专丐丅丅丐, bool 丄丁丏上七丅丕丒丂 = false) { }

	public void Animate(Vector3 且丆丑不丄且丂东与, Vector3 丌丆丆丘丞丁一丘且, 一下下下与丈丅业七 下上专丟专丐丅丅丐, bool 丄丁丏上七丅丕丒丂 = false) { }

	public bool get_AnimationPlaying() { }

	[CompilerGenerated]
	public 一下下下与丈丅业七 get_Direction() { }

	[CompilerGenerated]
	public float get_PlayProgress() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public void remove_OnAnimationStateChanged(Action<Boolean, 一下下下与丈丅业七> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 一丟一丄七丐丗丙丕(一下下下与丈丅业七 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丁丆七丙丙世上与三))]
	private IEnumerator 丄丁丒丁丂上丏丈丌(Vector3 且丆丑不丄且丂东与, Vector3 丌丆丆丘丞丁一丘且) { }

	[IteratorStateMachine(typeof(丆丅下丒三丌不七丅))]
	private IEnumerator 下七丅丛一与七丝丂(bool 丗丌不丛丅丄丝丈丝) { }

	[CompilerGenerated]
	private void 与丂世丂丈丕丅专丏(float 丞丟丙丅下万丒丙七) { }

	private void 丐丑丝七丟七丞丂七(bool 丕下丈上丁下丁七丟) { }

}
