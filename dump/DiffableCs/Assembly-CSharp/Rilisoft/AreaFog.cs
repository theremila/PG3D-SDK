namespace Rilisoft;

public class AreaFog : AreaBase
{
	[CompilerGenerated]
	private sealed class 丞丘丟丂丁丟上三丞 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丞丘丟丂丁丟上三丞(int <>1__state) { }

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
	[丐丂丅东东丂丂丄丆]
	private FogSettings _prevSettings; //Field offset: 0x60
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private SkySettings _prevSkySettings; //Field offset: 0x68
	[SerializeField]
	private FogSettings _settings; //Field offset: 0x70
	[SerializeField]
	private SkySettings _skySettings; //Field offset: 0x78
	private CancellationTokenSource 一一一丈丄七丙与专; //Field offset: 0x80
	[SerializeField]
	private float animationTime; //Field offset: 0x88
	[SerializeField]
	private bool changeSky; //Field offset: 0x8C

	private bool 丗丕丟丌丁万不丒上
	{
		private get { } //Length: 67
	}

	public AreaFog() { }

	protected virtual void Awake() { }

	public virtual void CheckIn(GameObject 丌丆丆丘丞丁一丘且) { }

	public virtual void CheckOut(GameObject 且丆丑不丄且丂东与) { }

	[IteratorStateMachine(typeof(丞丘丟丂丁丟上三丞))]
	private IEnumerator 与丕与下专万丝丙丙(FogSettings 七下丒丅上三业丝不, SkySettings 三一丅万丕七丑丌丏, float 丏一丒上丛丝丏三丌, CancellationToken 世丙上丙与不三上且) { }

	private bool 世丆丛七下东七丒丅() { }

}
