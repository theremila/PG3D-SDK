namespace PlayerBot;

internal class AIBotController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 七丌三丕一丗丗丂丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20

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
		public 七丌三丕一丗丗丂丒(int <>1__state) { }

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
	private sealed class 丅丏东七七丕丌一与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20
		private float <timerChangeMelee>5__2; //Field offset: 0x28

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
		public 丅丏东七七丕丌一与(int <>1__state) { }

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
	private sealed class 与不且与丗丄丒丌丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20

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
		public 与不且与丗丄丒丌丛(int <>1__state) { }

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

	[NotNull]
	private static readonly LinkedList<AIBotController> 丏与一丄丘丁丙丙世; //Field offset: 0x0
	private static int 丄东下丞丐一丗丝世; //Field offset: 0x8
	[CanBeNull]
	private static AIBotController 丘丆专丒丄丑丗七丞; //Field offset: 0x10
	[Header("Test")]
	[SerializeField]
	internal bool useTestBehavior; //Field offset: 0x20
	private Vector3 丑且丕丅丐丝世专丒; //Field offset: 0x24
	[SerializeField]
	[Space(10)]
	private 东丕万世下东专丛丐 _initialBehavior; //Field offset: 0x30
	[SerializeField]
	private NavMeshAgentController _agentController; //Field offset: 0x38
	[SerializeField]
	private AIBotTargetDetector _targetDetector; //Field offset: 0x40
	public PlayerBotController playerBotController; //Field offset: 0x48
	public PlayerBotEntity myPlayerBotEntity; //Field offset: 0x50
	[SerializeField]
	[Space(10)]
	private 东丕万世下东专丛丐 currentBehaviorType; //Field offset: 0x58
	private 丛且丘丄不东丄东丒 东一丅下丛丘七丙丂; //Field offset: 0x60
	private Coroutine 丘丑丝丞丈丅丕丅丑; //Field offset: 0x68
	private Coroutine 东丐且丅丝万丗一且; //Field offset: 0x70
	private Coroutine 与丂万丆丑丞一丝业; //Field offset: 0x78
	internal bool 丆下业丏七丗丅东丑; //Field offset: 0x80
	private bool 业下丒不丄丐丄丒丆; //Field offset: 0x81
	private int 丝丐不丗下与丅丏丐; //Field offset: 0x84
	[Space(10)]
	public float meleeSqrRange; //Field offset: 0x88
	public float cycleTime; //Field offset: 0x8C
	public float shootcCycleTiime; //Field offset: 0x90
	public float rotationSpeedMin; //Field offset: 0x94
	public float rotationSpeedMax; //Field offset: 0x98
	private bool 专丐丏丏丌丟东丑专; //Field offset: 0x9C
	private bool 业丟世丒丞丆万丗业; //Field offset: 0x9D
	private float 与丘丂丝东丗丌世丅; //Field offset: 0xA0
	private float 业丌丞世丕万丐丘丑; //Field offset: 0xA4
	private float 丌丂丒与业丏丒丑丙; //Field offset: 0xA8
	public float timerForChangeWeaponFromMelee; //Field offset: 0xAC
	private float 七丁万且丟丄丏丙丌; //Field offset: 0xB0
	private float 上一专丁上丒万丏丆; //Field offset: 0xB4
	private Vector3 且不不专丙丕丆与丏; //Field offset: 0xB8
	private float 丂一丟丑且七丑下丑; //Field offset: 0xC4
	[Header("Walking")]
	[Space(10)]
	public float maxMoveDistance; //Field offset: 0xC8
	[Header("Skirmish")]
	public float dodgingTime; //Field offset: 0xCC
	public float dodgingSpeed; //Field offset: 0xD0
	private float 丂丈上三丈丛丘丘丁; //Field offset: 0xD4
	private float 东七丒下丒七且丌与; //Field offset: 0xD8
	private float 丞专丞且丒三丂丝专; //Field offset: 0xDC
	private float 丄丟丅丅一丗丁丌丘; //Field offset: 0xE0
	private float 专丗专丏万丁且七丈; //Field offset: 0xE4
	private Vector3 丑丟且丝东上丑下且; //Field offset: 0xE8
	private float 丗专业且下丈丕丈丄; //Field offset: 0xF4
	private float 丌丂丅丁上七丕一不; //Field offset: 0xF8
	private float 丒丛丆丂丑丘万东丅; //Field offset: 0xFC
	private float 万丒丟世上丒丅丁丐; //Field offset: 0x100
	public float tepmFixPrediction; //Field offset: 0x104
	private float 丛丝专丘丒丐下丅下; //Field offset: 0x108
	private float 丟上丁丄丙东丒丄丈; //Field offset: 0x10C
	private float 丁专丝丂万七丟丂丈; //Field offset: 0x110
	private List<Int32> 与丙丈丁业丒丞丈专; //Field offset: 0x118

	private float 丁丂丘丟丏丕丐与丆
	{
		private get { } //Length: 7
	}

	internal 丄丈上丞丑丅丘与东 七与丒丞丏业下丂丙
	{
		internal get { } //Length: 27
	}

	internal PlayerBotMovement 上丂专丐丛丟丗万丞
	{
		internal get { } //Length: 27
	}

	public 丛且丘丄不东丄东丒 上且丘丈丑丞万且丁
	{
		 get { } //Length: 5
	}

	public float 下三丕丈丕业丕丂一
	{
		 get { } //Length: 166
	}

	public float 下不七丈丈丗不丑与
	{
		 get { } //Length: 7
	}

	private float 不丑丞三世丅丆丅丌
	{
		private get { } //Length: 178
	}

	internal bool 与丏丘七丙丅丈丝丕
	{
		internal get { } //Length: 3
	}

	private float 丐万一业下万万丄不
	{
		private get { } //Length: 7
	}

	private int 专丈下丝丘万且业丌
	{
		private get { } //Length: 84
	}

	public 东丕万世下东专丛丐 专业三丞丌上下世不
	{
		 get { } //Length: 4
	}

	internal bool 丗丆万一三丟上万丟
	{
		internal get { } //Length: 167
	}

	private bool 丕与世不且丄丛丏三
	{
		private get { } //Length: 7
	}

	internal int 丕东丟丑丘不三丌不
	{
		internal get { } //Length: 7
		internal set { } //Length: 17
	}

	public float 世丗丞丝丝且丘丏丟
	{
		 get { } //Length: 7
	}

	internal bool 丘丌三丝丆丙一专丈
	{
		internal get { } //Length: 38
	}

	internal NavMeshAgentController 丙丘丐丏丞专丄丄七
	{
		internal get { } //Length: 5
	}

	internal 丙业丆不世业一不丏 丙业丆不世业一不丏
	{
		internal get { } //Length: 38
	}

	private bool 业丐丘丌丄七七丒丈
	{
		private get { } //Length: 83
	}

	public float 丛丞丌一丒且丑丛丈
	{
		 get { } //Length: 167
	}

	internal Vector3 丟上丌丕专下丐丝丈
	{
		internal get { } //Length: 70
	}

	private static AIBotController() { }

	public AIBotController() { }

	private void Awake() { }

	public void CancelTarget() { }

	public 丛且丘丄不东丄东丒 get_CurrentBehavior() { }

	public 东丕万世下东专丛丐 get_CurrentBehaviorType() { }

	public float get_maxRandomValueForAim() { }

	public float get_maxTimeInThisState() { }

	public float get_MinRandomValueForAim() { }

	public float get_moveSpeed() { }

	[CanBeNull]
	public AIBotController GetBotToUpdateInCurrentFrame() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Update() { }

	internal 丄丈上丞丑丅丘与东 一一与上丙下一丆三() { }

	private int 一丝东万丟丙丙丗丌() { }

	internal int 丁世丞专丅丛丂七丐() { }

	internal Vector3 丂下丕丕与丏丙丐丈() { }

	internal int 丂丝丄丆丙丏东丆丗() { }

	private 东丕万世下东专丛丐 七上三世丂丐三丌丐() { }

	internal bool 七不丞丕丒丙专丙丂() { }

	internal bool 丄万丒丄丗丅且丗与() { }

	private 东丕万世下东专丛丐 丄与东丗丞一世丗七() { }

	internal void 丄丝且且丏与世丅丌(丄丈上丞丑丅丘与东 世丗丕丈丛丝三丙下) { }

	private Vector3 丅丅上丆丕东专丝丙() { }

	internal NavMeshAgentController 丅丗七不东丅下且丅() { }

	private bool 丅且丒丈万丂七丌丐() { }

	internal bool 丅丘丘丆丘丙下一丝() { }

	private bool 丅丝丞且丒丏东一与() { }

	internal List<String> 丆下丈丙丆丒世丅丒() { }

	internal void 丆丒丅丛丏丛丒不世(float 丝丘且世丌丐丘下丌) { }

	internal bool 丆且七与丏丌丙丏万() { }

	internal void 万七丄丞不丟上丛丗(int 丞丟丙丅下万丒丙七) { }

	internal PlayerBotMovement 万下三丕丆东丟丄七() { }

	private void 三一丗丁且东丘丅丗() { }

	internal List<String> 三丘丙丌丗丒丝专丞() { }

	internal Vector3 上七丛丏丐丐丈丅丟() { }

	internal void 上丆丒万丝丈上丆世(东丕万世下东专丛丐 七三丌丙不丆丆丅三) { }

	internal float 上丈丟丝万丐不东与() { }

	internal bool 上上一丞丈丂专丈与() { }

	internal float 上丘丒业丆世丙三上() { }

	private float 下与丐丈丁丏丄一专() { }

	private void 丌丒丅丏七且丅丗世() { }

	internal bool 丌丗丏下丑丕丟丘上(bool 不七丕东丗与丛一丌) { }

	internal int 不不上万丛丆丒丄丘() { }

	private float 与丝丒三丙丕丒东七() { }

	private 东丕万世下东专丛丐 丏丄七东三丆下丏丙() { }

	internal bool 丏丘丈丅丑丒专丌丌() { }

	[IteratorStateMachine(typeof(与不且与丗丄丒丌丛))]
	private IEnumerator 丐丕丑与丆丒三且丝() { }

	internal bool 丐丝丌东东丂丂丑丝() { }

	internal float 丑七丆丒一与丞丟世() { }

	internal bool 丑丅丏丏丅丛丞丙七() { }

	internal float 丑上东丝丙丙丟丞丛() { }

	private Vector3 丑专丌丏丂丘七丕丝(Vector3 丛丝丗七丅下丗丂丕, float 丙万丒丝丘七丅丝丛) { }

	internal void 丑丞七且不丛三丕丗() { }

	internal bool 丒不且且上七丗丕丅() { }

	internal int 丒丕丘下丙丞专一丐() { }

	internal bool 专一丟丝丏业丅丆丅() { }

	private void 专万不丟一丛下丄一() { }

	internal void 专下丈丆丐丙东下丈(int 丘丗丟丙七丙丏丑丗) { }

	internal 丙业丆不世业一不丏 且不下丙专丛丒丆丏() { }

	internal float 且业丑丆丗丗万且万() { }

	private float 且丝七东丏三业丏与() { }

	internal bool 丕丐一且丙且与上丘() { }

	internal bool 丕丕丛丘丑丄丒上与() { }

	internal bool 世丈丏丄丐丄七丐丐() { }

	internal void 世丝丏专丐三世丞丟() { }

	internal void 世丟丛万丌丆丁丈丈(float 丝丘且世丌丐丘下丌) { }

	internal void 丘丒丌丅丕且丄上丈(List<Int32> 与丙丈丁业丒丞丈专) { }

	private float 丙七万且丐上丘万丘() { }

	internal bool 丙丅上与丛丂七丅万() { }

	internal bool 丙三丅且丕丗万丑丐() { }

	internal bool 丙下专丗丈七七丌丌() { }

	[IteratorStateMachine(typeof(丅丏东七七丕丌一与))]
	private IEnumerator 丙丟丈丑丌丅万专丗() { }

	internal float 业丂下丑下万丈丄丐() { }

	internal void 业丄丟丕丙丈丆下丄(float 丝丘且世丌丐丘下丌) { }

	internal bool 业丕丏七丅丂丑丂丄() { }

	private void 业世丌业三上丄丕丗() { }

	internal float 业丘下丘丟丑丈不七() { }

	internal void 东丟丕丏丏丒专与业(float 丟上丁丄丙东丒丄丈, float 丁专丝丂万七丟丂丈) { }

	private float 丝与专丄世不三下七(float 丅不七丛丁丒丗丄丅) { }

	internal void 丞一七下世丄丘丄丐() { }

	[IteratorStateMachine(typeof(七丌三丕一丗丗丂丒))]
	private IEnumerator 丞世业业专丄东丛丒() { }

	internal bool 丟丟丝专世万丕丝七(out 且丂丄且丈丂丂丆丒 丈丝丁丒万万丗不一) { }

}
