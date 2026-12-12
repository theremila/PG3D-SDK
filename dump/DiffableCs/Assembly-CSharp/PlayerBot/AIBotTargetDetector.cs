namespace PlayerBot;

internal class AIBotTargetDetector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丑丌丒丘丅丞丄丘丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotTargetDetector <>4__this; //Field offset: 0x20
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
		public 丑丌丒丘丅丞丄丘丟(int <>1__state) { }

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
	private sealed class 业丞丐丟丘专七丕三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotTargetDetector <>4__this; //Field offset: 0x20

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
		public 业丞丐丟丘专七丕三(int <>1__state) { }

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
	private Transform eyeTransform; //Field offset: 0x20
	[SerializeField]
	private AIBotController controller; //Field offset: 0x28
	private 丄丈上丞丑丅丘与东 且七丙一丗一丑丛丂; //Field offset: 0x30
	internal bool 丈业丞丝丘与丟与丑; //Field offset: 0x38
	private List<Vector3> 丞上丅丁丄上丘丟下; //Field offset: 0x40
	private Vector3 东与东丂丟与专万万; //Field offset: 0x48
	private float 万且世三丁丈不丟丛; //Field offset: 0x54
	public float timeBetweenTargetChecksIfEngaging; //Field offset: 0x58
	public float timeBetweenTargetChecksIfNotEngaging; //Field offset: 0x5C
	public float timeBetweenLOSChecks; //Field offset: 0x60
	public float effectiveFov; //Field offset: 0x64
	public float maxDistToNoticeTarget; //Field offset: 0x68
	public float forwardDistToTarget; //Field offset: 0x6C
	public float sideDistToTarget; //Field offset: 0x70
	public float aroundDistToTarget; //Field offset: 0x74
	public float forwardFov; //Field offset: 0x78
	public float sideFov; //Field offset: 0x7C
	public float aroundFov; //Field offset: 0x80
	public float distanceToLoseAwarness; //Field offset: 0x84

	private Vector3 一丑丘丒丌东七丘丒
	{
		private get { } //Length: 608
		private set { } //Length: 16
	}

	internal 丄丈上丞丑丅丘与东 丈丏丄丂丐丙丏不业
	{
		internal get { } //Length: 5
		internal set { } //Length: 305
	}

	internal 丄丈上丞丑丅丘与东 上且七丆丌丂丆专万
	{
		internal get { } //Length: 45
	}

	public AIBotTargetDetector() { }

	private void Awake() { }

	public void CancelTarget() { }

	private void Update() { }

	private Vector3 丂丗丙世丒丒丛丈丘() { }

	private void 丄丙丛丄丆丕丟下丒(Vector3 丞丟丙丅下万丒丙七) { }

	private bool 丄丞与下丙丘与不丗(丄丈上丞丑丅丘与东 上世业且丁丝且丆丘) { }

	internal void 丅丞丛丈且七丐丈专(丄丈上丞丑丅丘与东 丞丟丙丅下万丒丙七) { }

	internal 丄丈上丞丑丅丘与东 万丁与丁世东丄世丂() { }

	[IteratorStateMachine(typeof(业丞丐丟丘专七丕三))]
	private IEnumerator 丈与丑丙丕且下丘一() { }

	internal Vector3 上七丛丏丐丐丈丅丟() { }

	[IteratorStateMachine(typeof(丑丌丒丘丅丞丄丘丟))]
	private IEnumerator 下一丒与丈丅丌丁丙() { }

	internal void 不下丏丌万丛丒且丟(丄丈上丞丑丅丘与东 上世业且丁丝且丆丘) { }

	internal void 不下丏丌万丛丒且丟(bool 万丛丟丅与丏与丆丞) { }

	internal void 丐丆丄丏丂丄丌丞七() { }

	private void 且丆丄丂丛丂丘丁丅(List<丄丈上丞丑丅丘与东> 世丑万丕业丘七丒世) { }

	private void 且丑与下丕丝丟丘丆(List<ValueTuple`2<丄丈上丞丑丅丘与东, Single>> 世丑万丕业丘七丒世) { }

	internal 丄丈上丞丑丅丘与东 丕业一丛下丝专专丂() { }

	internal bool 丙三丅且丕丗万丑丐() { }

	private Ray 丛不且丑丅不专东丛(Vector3 丂万丑丑不丛丄丗丟) { }

}
