namespace PlayerBot;

internal class AIBotController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁丂丁世丑丆丝丏丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁丂丁世丑丆丝丏丝(int <>1__state) { }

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
	private sealed class 丈与丌丝世丛丏与丐 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丈与丌丝世丛丏与丐(int <>1__state) { }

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
	private sealed class 丗丌下丘丌东丆三丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗丌下丘丌东丆三丗(int <>1__state) { }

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
	private static readonly LinkedList<AIBotController> 万丑丗丌丑丞丘丆下; //Field offset: 0x0
	private static int 不下业丐丝丆丟世业; //Field offset: 0x8
	[CanBeNull]
	private static AIBotController 丗东丞丘丗丐丈三丑; //Field offset: 0x10
	[Header("Test")]
	[SerializeField]
	internal bool useTestBehavior; //Field offset: 0x20
	private Vector3 丞专不上丂丛丐且且; //Field offset: 0x24
	[SerializeField]
	[Space(10)]
	private 上丈业不东下丑下丟 _initialBehavior; //Field offset: 0x30
	[SerializeField]
	private NavMeshAgentController _agentController; //Field offset: 0x38
	[SerializeField]
	private AIBotTargetDetector _targetDetector; //Field offset: 0x40
	public PlayerBotController playerBotController; //Field offset: 0x48
	public PlayerBotEntity myPlayerBotEntity; //Field offset: 0x50
	[SerializeField]
	[Space(10)]
	private 上丈业不东下丑下丟 currentBehaviorType; //Field offset: 0x58
	private 丈一丌丞丞丁丅丅丂 丆丏丐丞丘丕丂专丏; //Field offset: 0x60
	private Coroutine 丘丑丅丟万丏不上上; //Field offset: 0x68
	private Coroutine 万一下上丛丛丏丕一; //Field offset: 0x70
	private Coroutine 丒丁世丌丘丝丒丌东; //Field offset: 0x78
	internal bool 三业丌业丒与丑丛丙; //Field offset: 0x80
	private bool 丛三不与东丐丕且丌; //Field offset: 0x81
	private int 丏丘丛丑丐丙万不丄; //Field offset: 0x84
	[Space(10)]
	public float meleeSqrRange; //Field offset: 0x88
	public float cycleTime; //Field offset: 0x8C
	public float shootcCycleTiime; //Field offset: 0x90
	public float rotationSpeedMin; //Field offset: 0x94
	public float rotationSpeedMax; //Field offset: 0x98
	private bool 丅三丌业业丑世丈丄; //Field offset: 0x9C
	private bool 丟上丗与三丟丘丄丆; //Field offset: 0x9D
	private float 丝丏一丟丕三上上丝; //Field offset: 0xA0
	private float 丞丏不丌丑丛且三不; //Field offset: 0xA4
	private float 与丆丗丄丝丒丏上专; //Field offset: 0xA8
	public float timerForChangeWeaponFromMelee; //Field offset: 0xAC
	private float 七丅业七东且丄丂丁; //Field offset: 0xB0
	private float 丒丗东且丗丟丘三丏; //Field offset: 0xB4
	private Vector3 业世丕丞丆一丙一世; //Field offset: 0xB8
	private float 丒上丄业丛丂丁丟专; //Field offset: 0xC4
	[Header("Walking")]
	[Space(10)]
	public float maxMoveDistance; //Field offset: 0xC8
	[Header("Skirmish")]
	public float dodgingTime; //Field offset: 0xCC
	public float dodgingSpeed; //Field offset: 0xD0
	private float 万三一与丒世与业丂; //Field offset: 0xD4
	private float 丅世丛三且万七下丄; //Field offset: 0xD8
	private float 丄丂丌丟丏丕不丑丙; //Field offset: 0xDC
	private float 丈丗三东丈丘丈七丘; //Field offset: 0xE0
	private float 丝丒丙万三丐丆丒丅; //Field offset: 0xE4
	private Vector3 丏专丞丌丅一丙丒丂; //Field offset: 0xE8
	private float 与丐丂不万世丌丅丌; //Field offset: 0xF4
	private float 丅七东丂不丑丂东丆; //Field offset: 0xF8
	private float 丝丆丝丁丘三丞丐且; //Field offset: 0xFC
	private float 三丑万丟东丙丏世下; //Field offset: 0x100
	public float tepmFixPrediction; //Field offset: 0x104
	private float 专不下下东丅丏丟下; //Field offset: 0x108
	private float 丗丆丁上且且丈一七; //Field offset: 0x10C
	private float 与专丙不丞三业三丆; //Field offset: 0x110
	private List<Int32> 丏一丛下不丟丁丂丌; //Field offset: 0x118

	private bool 一丒丛丗丑与不丌丈
	{
		private get { } //Length: 83
	}

	public float 一丗丑丑丑丏丈且世
	{
		 get { } //Length: 7
	}

	public 上丈业不东下丑下丟 丁业丅丁三丘且一丂
	{
		 get { } //Length: 4
	}

	internal bool 丂丝丏不丕三且丘七
	{
		internal get { } //Length: 3
	}

	internal 与七丗丐丛丅万丛丌 七丆专下丝上且东万
	{
		internal get { } //Length: 27
	}

	internal PlayerBotMovement 七万丕一丏一丞丑下
	{
		internal get { } //Length: 27
	}

	internal 丅丂丈丟丙丛世丄丟 丅丂丈丟丙丛世丄丟
	{
		internal get { } //Length: 38
	}

	internal int 万丁与丘业丞丐业丒
	{
		internal get { } //Length: 7
		internal set { } //Length: 17
	}

	public float 万东丙丞丌专一与世
	{
		 get { } //Length: 7
	}

	private float 丈丒丐世七丈丙业丌
	{
		private get { } //Length: 7
	}

	public 丈一丌丞丞丁丅丅丂 三丄三东下丑丛万业
	{
		 get { } //Length: 5
	}

	private float 下且上丞丗且丟丅东
	{
		private get { } //Length: 178
	}

	internal bool 丌丐上丟三丐丛丕丛
	{
		internal get { } //Length: 38
	}

	public float 丏丙丐丕丒万丛丙丈
	{
		 get { } //Length: 166
	}

	internal bool 丒丘丏丄丑丙丞一世
	{
		internal get { } //Length: 167
	}

	private bool 世丌丒与丈丞七丁丂
	{
		private get { } //Length: 7
	}

	private float 丘丟不且三业丛丑丅
	{
		private get { } //Length: 7
	}

	public float 丛丌万不丌东丗专世
	{
		 get { } //Length: 167
	}

	private int 东上丑丏丟下三专一
	{
		private get { } //Length: 84
	}

	internal Vector3 东且丞不丒一丛上丞
	{
		internal get { } //Length: 70
	}

	internal NavMeshAgentController 丟丁东上丝与且下且
	{
		internal get { } //Length: 5
	}

	private static AIBotController() { }

	public AIBotController() { }

	private void Awake() { }

	public void CancelTarget() { }

	public 丈一丌丞丞丁丅丅丂 get_CurrentBehavior() { }

	public 上丈业不东下丑下丟 get_CurrentBehaviorType() { }

	public float get_maxRandomValueForAim() { }

	public float get_maxTimeInThisState() { }

	public float get_MinRandomValueForAim() { }

	public float get_moveSpeed() { }

	[CanBeNull]
	public AIBotController GetBotToUpdateInCurrentFrame() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Update() { }

	internal bool 一东丞东七丟与世丙() { }

	internal bool 一丞且丕丑丗一丝丈() { }

	private float 丁丅丈丐丏一丛丐丝(float 丑丏丗丙丄丏丁不且) { }

	private 上丈业不东下丑下丟 丁且丂丑世丟丟丂世() { }

	private void 丁丙丑丏东丂丘丁丛() { }

	internal float 丁丛七丟丑专业丁下() { }

	internal 与七丗丐丛丅万丛丌 丂丈三上与丛丘七丑() { }

	internal bool 丂上丅上丝不丕丅且() { }

	internal void 七七丏一一丝丄三三(float 上上东丅丐丕三万丆) { }

	private 上丈业不东下丑下丟 丄丄丐丝下专且专三() { }

	private float 丅丁丄业丑万一丟丆() { }

	internal bool 丅丆下丟丛一下丝且() { }

	internal void 丆丂丝与且丞三丞七(float 丗丆丁上且且丈一七, float 与专丙不丞三业三丆) { }

	internal void 丆丗丅丕且丟不丘丏(int 丒且丙丝丑丑七丞且) { }

	internal int 丆丕上丏东丈不丙丟() { }

	private void 万丟丏上七东丘专专() { }

	internal void 丈丈丑万万世与丗丗(与七丗丐丛丅万丛丌 丌万万丅丒东一与丙) { }

	internal bool 丈丌与丏丐丏下丈丅() { }

	internal bool 丈业丛丛丝业且丟丏() { }

	internal void 丈丛丛丗丞丂丂丝且(float 上上东丅丐丕三万丆) { }

	private bool 三万丆丏专丅专业三() { }

	private 上丈业不东下丑下丟 三东七丝上世丒丂下() { }

	private int 下丞万三专万丟丒丘() { }

	[IteratorStateMachine(typeof(丗丌下丘丌东丆三丗))]
	private IEnumerator 丌与丗丐专丂与丆丂() { }

	internal float 不丂丛一丝七世丙上() { }

	internal void 不丟丄不与七丂丘丘(float 上上东丅丐丕三万丆) { }

	internal float 与七与丈丅丘丞七丑() { }

	internal List<String> 与丗丆丝专丐丄三丂() { }

	internal float 与丙三丂丁万不不万() { }

	internal int 与丞一丏丕丂丑上丕() { }

	internal bool 丏丙丆业丛丑丈丏丗() { }

	private bool 丐专丌丟不上丙上丛() { }

	[IteratorStateMachine(typeof(丈与丌丝世丛丏与丐))]
	private IEnumerator 丑丌下丄下丟三丈且() { }

	private void 丒专丞丘东丒业一三() { }

	internal Vector3 丒且专丝丟丐丅丐丗() { }

	internal bool 丗丄丂丌丂丏丅丅丟() { }

	internal void 丗专丕且丞丐世一下(List<Int32> 丏一丛下不丟丁丂丌) { }

	internal float 丗丟丕且丄不且丒下() { }

	internal void 且丂世丕东不丘丕专() { }

	internal void 且丗丐丈丐丛东下七() { }

	internal void 且丛三丈丟丑丝万且(上丈业不东下丑下丟 专业世丆丅东上丗丐) { }

	private float 丕丟丒丆下丘丘丛丄() { }

	internal bool 世上丒丝丁丈世不三() { }

	internal float 世丕不业七丌一丂万() { }

	private void 世丝丏丑下业丆丞丒() { }

	[IteratorStateMachine(typeof(丁丂丁世丑丆丝丏丝))]
	private IEnumerator 丘丄丄丌丁丄丛且丞() { }

	internal NavMeshAgentController 丘上丕下丄丆下丙丕() { }

	internal void 丘丏丞丘丌丐丌丘丑(int 丞丟丟上七丗不下丐) { }

	internal float 丘丞丂丐一上不丈丈() { }

	internal int 丙万丑丞丄丄丅三丈() { }

	internal void 丙丞丈丆丞丗不丅一() { }

	internal bool 业丏丏七业且丞丗丝() { }

	internal bool 丛丕丂业不七一丏丅() { }

	internal bool 丛世不丌不一丞一与() { }

	internal List<String> 东丁丆丏丘东专一丐() { }

	internal bool 东上世丑下丑丄丂丂(out 丛丈丐万丄丝丟七上 丘不丏丌丂七丂丙丄) { }

	internal bool 东下万丛七丂丟丏丘(bool 且丝丄三丂丝与丟丆) { }

	private float 东丐丅丏七业丞丈丈() { }

	private float 东丐业丟丛丂丛一世() { }

	internal bool 东世丈专丑且业下丌() { }

	internal bool 东丘不丐丟丏丘丄丝() { }

	private Vector3 东丛丆与丌丒丌丛东(Vector3 丒丄一下丄丒丄丐业, float 丘丝三业丑丝丛丏丗) { }

	internal PlayerBotMovement 东丝上丆丟丌万世上() { }

	internal 丅丂丈丟丙丛世丄丟 丝万丐万丁丙丈丛与() { }

	private Vector3 丝与丂世下丟丕丂丁() { }

	internal int 丝丐丌专丂一丁丏丒() { }

	internal bool 丞万丝丕丏丘业一丌() { }

	internal bool 丟不丐丛专东下丄一() { }

	internal Vector3 丟专三丁不丛不丂专() { }

	internal bool 丟东专丟一丅丞丘下() { }

}
