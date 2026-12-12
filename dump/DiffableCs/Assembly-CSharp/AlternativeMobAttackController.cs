//Type is in global namespace

public class AlternativeMobAttackController : MonoBehaviour, 丌三业丗丞与丕下丅
{
	private struct 丁丐丒且万丟不且丑
	{
		public string 丒丘不东万一上业丞; //Field offset: 0x0
		public BaseTriggerAlternativeAttack 业世丏三丕业丁下丆; //Field offset: 0x8
		public 万丘丏丌下万丐丒下 丆丛七万丗与丑七丛; //Field offset: 0x10

	}

	[CompilerGenerated]
	private sealed class 七丛东与丆丒丅且丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public AlternativeMobAttackController <>4__this; //Field offset: 0x28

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
		public 七丛东与丆丒丅且丗(int <>1__state) { }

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
	private Animation _animation; //Field offset: 0x20
	[SerializeField]
	private BotAiController _botController; //Field offset: 0x28
	public AnimationHandler animationHandler; //Field offset: 0x30
	private PhotonView 丕丐丒业下丏丗丌且; //Field offset: 0x38
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private bool _isAlternativeAttackActivate; //Field offset: 0x40
	[SerializeField]
	private List<AlternativeAttackCommonSetting> _listAlternativeAttacks; //Field offset: 0x48
	private List<丁丐丒且万丟不且丑> 丅丏三万丒不专丄万; //Field offset: 0x50
	private Coroutine 丌丝丐丅丛丁丛专丏; //Field offset: 0x58

	internal BotAiController 丏丙业丟丈七三丂一
	{
		internal get { } //Length: 5
	}

	internal bool 业且丑与丏丂且丙不
	{
		internal get { } //Length: 5
		internal set { } //Length: 4
	}

	internal Animation 丟七万丄丏丈丘丗丛
	{
		internal get { } //Length: 5
	}

	public AlternativeMobAttackController() { }

	private void Awake() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void Update() { }

	[IteratorStateMachine(typeof(七丛东与丆丒丅且丗))]
	private IEnumerator 一三七专丟丗与丁一(float 丘丗丙上且三丒丏丛) { }

	private void 一丐丛丙丄丟丏丁丝(string 丒丘不东万一上业丞) { }

	internal Animation 七丏丞丕上专丑丅七() { }

	internal BotAiController 丈下丝上丌丕与一上() { }

	internal string 上丗三三丟丄丌丌丒(万丘丏丌下万丐丒下 丆丛七万丗与丑七丛) { }

	internal void 丏且丝业世专上丙丁(bool 丞丟丙丅下万丒丙七) { }

	internal bool 丐与世丒专丆三三世() { }

	private void 丒不业万丑且上丈丞(万丘丏丌下万丐丒下 且丞与专世丞丛且丗) { }

	private void 丗七专丄不一东三丏() { }

	internal void 且与丒丌丕业丐丞丞(float 丘丗丙上且三丒丏丛) { }

	internal void 丘丒不丟丆丂东与丗() { }

	private void 丙七丗丅三丟丐不丑(万丘丏丌下万丐丒下 且丞与专世丞丛且丗) { }

	internal 万丘丏丌下万丐丒下 业丙不丞丒业丒丒丈(string 丒丘不东万一上业丞) { }

	private void 丟与丞与丘丆丅丄丈(string 丒丘不东万一上业丞, Vector3 丛丘业丗世丝万七上) { }

}
