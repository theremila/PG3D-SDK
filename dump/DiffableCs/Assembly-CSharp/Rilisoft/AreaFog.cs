namespace Rilisoft;

public class AreaFog : AreaBase
{
	[CompilerGenerated]
	private sealed class 业丈丞万丅丁专丛与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public AreaFog <>4__this; //Field offset: 0x28
		public FogSettings toFog; //Field offset: 0x30
		public SkySettings toSky; //Field offset: 0x38
		public float time; //Field offset: 0x40
		private FogSettings <fromFog>5__2; //Field offset: 0x48
		private SkySettings <fromSky>5__3; //Field offset: 0x50
		private Material <SkyMat>5__4; //Field offset: 0x58
		private float <elapsed>5__5; //Field offset: 0x60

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
		public 业丈丞万丅丁专丛与(int <>1__state) { }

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
	[七世与丄专丌丁七东]
	private FogSettings _prevSettings; //Field offset: 0x60
	[SerializeField]
	[七世与丄专丌丁七东]
	private SkySettings _prevSkySettings; //Field offset: 0x68
	[SerializeField]
	private FogSettings _settings; //Field offset: 0x70
	[SerializeField]
	private SkySettings _skySettings; //Field offset: 0x78
	private CancellationTokenSource 丒丒丆不三一丆丌业; //Field offset: 0x80
	[SerializeField]
	private float animationTime; //Field offset: 0x88
	[SerializeField]
	private bool changeSky; //Field offset: 0x8C

	private bool 丁丌万丝丌丑丟丙丌
	{
		private get { } //Length: 67
	}

	public AreaFog() { }

	protected virtual void Awake() { }

	public virtual void CheckIn(GameObject 丄丗丈万丆丅丅丏不) { }

	public virtual void CheckOut(GameObject 七丆业专丒丌丌丏丄) { }

	private bool 上七丕业丏丁丑且丕() { }

	[IteratorStateMachine(typeof(业丈丞万丅丁专丛与))]
	private IEnumerator 丟丌丘七下丐丐丒丆(FogSettings 丝上丄丁一丈七丂丏, SkySettings 丐上丐丕丛专丘与丌, float 与丒丘一丌不万万丘, CancellationToken 丙三丏与丞三三东丌) { }

}
