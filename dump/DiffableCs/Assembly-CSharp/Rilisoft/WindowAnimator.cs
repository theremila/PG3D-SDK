namespace Rilisoft;

public class WindowAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丅丗丏丙业丅万丁丛
	{
		public bool isPlaying; //Field offset: 0x10

		public 丅丗丏丙业丅万丁丛() { }

		internal void 丞丈丌不丅丁丒丄与(GameObject o) { }

	}

	internal enum 丌万专上丅丛丑东丝 : int
	{
		Forward = 0,
		Backward = 1,
	}

	[CompilerGenerated]
	private sealed class 丐东丟丁丟丟下丒丙 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐东丟丁丟丟下丒丙(int <>1__state) { }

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
	private sealed class 且丏不丑世丙丗东丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丏不丑世丙丗东丛(int <>1__state) { }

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

	private Coroutine 丐三三丏万丟丅丑东; //Field offset: 0x20
	private Coroutine 丐丅丐且丈丐一业且; //Field offset: 0x28
	private 丕丘一丅丄且丕下丟[] 七丁一万丏丗专丒万; //Field offset: 0x30
	[CompilerGenerated]
	private 丌万专上丅丛丑东丝 <丐丞下不丞上丈丑丞>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <一丞业业丂且与三丈>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private Action<Boolean, 丌万专上丅丛丑东丝> 丟与东丈丆丏丏东三; //Field offset: 0x40
	[SerializeField]
	private float _animationTime; //Field offset: 0x48
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x50
	private GameObject[] 丅丒丄一丅丟丁丐万; //Field offset: 0x58

	public event Action<Boolean, 丌万专上丅丛丑东丝> 丟与东丈丆丏丏东三
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private 丌万专上丅丛丑东丝 且上丕东丟万东丁业
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float 丕且七丆丞丄东丒世
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public bool 丟丟丄丟上丘丕七与
	{
		 get { } //Length: 9
	}

	public WindowAnimator() { }

	[CompilerGenerated]
	public void add_OnAnimationStateChanged(Action<Boolean, 丌万专上丅丛丑东丝> 丞丟丟上七丗不下丐) { }

	public void Animate(Vector3 丄丗丈万丆丅丅丏不, 丌万专上丅丛丑东丝 丗丏万丝丟丝丄下丑, bool 丈丝上丁世丒丒东丘 = false) { }

	public void Animate(Vector3 七丆业专丒丌丌丏丄, Vector3 丄丗丈万丆丅丅丏不, 丌万专上丅丛丑东丝 丗丏万丝丟丝丄下丑, bool 丈丝上丁世丒丒东丘 = false) { }

	public bool get_AnimationPlaying() { }

	[CompilerGenerated]
	public 丌万专上丅丛丑东丝 get_Direction() { }

	[CompilerGenerated]
	public float get_PlayProgress() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public void remove_OnAnimationStateChanged(Action<Boolean, 丌万专上丅丛丑东丝> 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(且丏不丑世丙丗东丛))]
	private IEnumerator 丄东七丘与丝丁丂一(Vector3 七丆业专丒丌丌丏丄, Vector3 丄丗丈万丆丅丅丏不) { }

	[IteratorStateMachine(typeof(丐东丟丁丟丟下丒丙))]
	private IEnumerator 丅丏丂丐丘丆丘丂丘(bool 与丞丙丌丟七丕一且) { }

	[CompilerGenerated]
	private void 丌世丞丝丛丈一丞丒(float 丞丟丟上七丗不下丐) { }

	private void 丝丟丛丗丙丙一丐下(bool 丏丕与七丅丕万丒万) { }

	[CompilerGenerated]
	private void 丞上七丒丈一丑东丘(丌万专上丅丛丑东丝 丞丟丟上七丗不下丐) { }

}
