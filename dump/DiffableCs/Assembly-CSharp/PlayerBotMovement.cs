//Type is in global namespace

internal class PlayerBotMovement : VTableHolder
{
	[CompilerGenerated]
	private sealed class 丆专丞丆丛丞上丄三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerBotMovement <>4__this; //Field offset: 0x20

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
		public 丆专丞丆丛丞上丄三(int <>1__state) { }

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
	private sealed class 专丗丆七丈丒丙一丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerBotMovement <>4__this; //Field offset: 0x20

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
		public 专丗丆七丈丒丙一丂(int <>1__state) { }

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

	private enum 世下万一丑丐丆丁丄 : int
	{
		Once = 0,
		RepeatSingle = 1,
		Walking = 2,
	}

	[CompilerGenerated]
	private sealed class 业丐丙七丗丕下丑专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		public PlayerBotMovement <>4__this; //Field offset: 0x28
		private Vector3 <startPos>5__2; //Field offset: 0x30
		private Vector3 <endPos>5__3; //Field offset: 0x3C
		private float <normalizedTime>5__4; //Field offset: 0x48
		private float <heightParabola>5__5; //Field offset: 0x4C
		private float <durationParabola>5__6; //Field offset: 0x50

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
		public 业丐丙七丗丕下丑专(int <>1__state) { }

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

	internal static float 三与丙丛丑丐丌业丙; //Field offset: 0x0
	private static List<PlayerBotPath> 丏七与万丈丛丆丘丅; //Field offset: 0x8
	[SerializeField]
	private PlayerBotController playerBotController; //Field offset: 0x30
	internal FirstPersonControlSharp 丈丑丞丌东与且七业; //Field offset: 0x38
	internal PlayerSynchStream 万丕业丆丏上七东世; //Field offset: 0x40
	private 丙丁丗丛丄丙丒七东 与七丕世丐下东三丂; //Field offset: 0x48
	private 丙丁丗丛丄丙丒七东 丏一专丁七世丙三丑; //Field offset: 0x50
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0x58
	private Vector3 丏丌丝不丏世东世丌; //Field offset: 0x60
	[Header("AutoJumping")]
	[SerializeField]
	private float jumpNeededDeltaHeight; //Field offset: 0x6C
	[SerializeField]
	private float jumpPossibleDeltaHeight; //Field offset: 0x70
	[Range(0, 100)]
	[SerializeField]
	private int jumpWhenPossibleChance; //Field offset: 0x74
	[SerializeField]
	private float jumpNeededAngle; //Field offset: 0x78
	[SerializeField]
	private float jumpSpeed; //Field offset: 0x7C
	[SerializeField]
	private float jumpCheckDistance; //Field offset: 0x80
	private bool 专丌丒丆丛丗丂且丄; //Field offset: 0x84
	private float 丐丘丗丅丑七东专丆; //Field offset: 0x88
	private float 丅三下业丗丏丝三与; //Field offset: 0x8C
	private float 丟七丄丗丑业丛丗东; //Field offset: 0x90
	private bool 专东丛丁丏丄万丟下; //Field offset: 0x94
	private PlayerBotEntity 丝与东丗专丙世三丄; //Field offset: 0x98
	private bool 丏万丟万丟与丄万丆; //Field offset: 0xA0
	private bool 丏丗不下世且丛业东; //Field offset: 0xA1
	private Vector2 丂丑丘丄专上与不丕; //Field offset: 0xA4
	private bool 丏下世丕丞丝丐下丆; //Field offset: 0xAC
	private float 丗七万不丘世丄世丁; //Field offset: 0xB0
	private Vector2 丏丞丂丁三世万丕丌; //Field offset: 0xB4
	private float 丏世丒下且丄上一丄; //Field offset: 0xBC
	private bool 丂东业丂丄与上丌丏; //Field offset: 0xC0
	private float 丛丁万丟下丝丕业世; //Field offset: 0xC4
	private bool 丙专丕丒丐丞专与东; //Field offset: 0xC8
	[Header("Paths testing")]
	[SerializeField]
	private PlayerBotPath currentPath; //Field offset: 0xD0
	[SerializeField]
	private bool pathsTestingEnabled; //Field offset: 0xD8
	[SerializeField]
	private 世下万一丑丐丆丁丄 repeatType; //Field offset: 0xDC
	[SerializeField]
	private float pointReachedDistance; //Field offset: 0xE0
	private bool 且丏一万专世丆三丌; //Field offset: 0xE4
	private int 丂业丌丘丝世不一丈; //Field offset: 0xE8
	private float 丅丒七丁世丈丝丆东; //Field offset: 0xEC
	private PlayerBotPathWayPoint 丕丙丘东世丞丘丄丐; //Field offset: 0xF0

	internal Vector3 七丌丗丘丞丝丕丑世
	{
		internal get { } //Length: 371
		internal set { } //Length: 234
	}

	private bool 不不丈丐丐丟丑且万
	{
		private get { } //Length: 95
	}

	private static PlayerBotMovement() { }

	internal PlayerBotMovement() { }

	private void Awake() { }

	private void FixedUpdate() { }

	private void OnMasterClientSwitched(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void Update() { }

	[IteratorStateMachine(typeof(专丗丆七丈丒丙一丂))]
	private IEnumerator 一丆丙上丐丌与上丛() { }

	internal void 丁三丑丝丌丘业丌七() { }

	internal void 丁下丕丁与丌丑下丞() { }

	internal void 丄七丄七丘丛丌与七() { }

	internal Vector3 万丆丌七丌且三丗丑() { }

	private void 万世一丅不丛专丈专() { }

	internal void 万丝丁丝丝丟三丒万(Vector3 丞丟丙丅下万丒丙七) { }

	internal void 三丅业丙且丌一三专(FirstPersonControlSharp 丈丑丞丌东与且七业) { }

	internal void 上丒丟丕东丟丗七万(PlayerSynchStream 万丕业丆丏上七东世) { }

	internal void 丌三丂丌丝万丞丞丙(float 丒丘丈丌丁丟丞丗丆) { }

	private void 与不三丗上世丏丕丐() { }

	internal void 与丛丙丐丟丕丁丐业() { }

	private void 且一丁下东丝丛三下() { }

	private bool 世丗东丗不丐丛一东() { }

	private void 东不丒东七丌丝丞上(NavMeshAgent 丆丙丝业丑业上丞上) { }

	private PlayerBotPath 东丛专七丈丆丗专丆(PlayerBotPathWayPoint 丄丈丕丌丐丞丆东丈, PlayerBotPathWayPoint 丕丙丘东世丞丘丄丐) { }

	[IteratorStateMachine(typeof(丆专丞丆丛丞上丄三))]
	private IEnumerator 丝丅丁七三丗丈专且() { }

	private void 丝丑丆与与丂丙丝丆() { }

	private void 丝丝东丏下丘丐丁丑(PlayerBotPath 三丐丐丑丕丙东专丞) { }

	[IteratorStateMachine(typeof(业丐丙七丗丕下丑专))]
	private IEnumerator 丞丑丆丗三丕东且东(NavMeshAgent 丆丙丝业丑业上丞上) { }

	internal void 丟七不与业丛七丙专(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗) { }

	private void 丟丗丗不万丛丏丅丐(Object[] 三三丝丁丂万丏丆丟) { }

}
