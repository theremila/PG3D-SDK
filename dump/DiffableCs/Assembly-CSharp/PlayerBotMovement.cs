//Type is in global namespace

internal class PlayerBotMovement : VTableHolder
{
	[CompilerGenerated]
	private sealed class 一下丘丄三不丗丒与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一下丘丄三不丗丒与(int <>1__state) { }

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
	private sealed class 丁丏三丕一丏七丁丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁丏三丕一丏七丁丑(int <>1__state) { }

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

	private enum 丅丁丈丘丞丌且一专 : int
	{
		Once = 0,
		RepeatSingle = 1,
		Walking = 2,
	}

	[CompilerGenerated]
	private sealed class 与丌丟东且丈丌丕下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与丌丟东且丈丌丕下(int <>1__state) { }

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

	internal static float 丂丗七与丑丒不东业; //Field offset: 0x0
	private static List<PlayerBotPath> 丝东丗下丁丅一丞万; //Field offset: 0x8
	[SerializeField]
	private PlayerBotController playerBotController; //Field offset: 0x30
	internal FirstPersonControlSharp 丟下丘丐丐丝丄丄与; //Field offset: 0x38
	internal PlayerSynchStream 丑丕丏三丑七东丈丏; //Field offset: 0x40
	private 万万丐专世丟七丝丏 丒与业丘专与丂七丅; //Field offset: 0x48
	private 万万丐专世丟七丝丏 丏丈丄丛上丁丙丏与; //Field offset: 0x50
	private PhotonView 丞万下且丄与上且丙; //Field offset: 0x58
	private Vector3 丐丞业丈丐丟丝万专; //Field offset: 0x60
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
	private bool 七丄丂不且三丟三东; //Field offset: 0x84
	private float 且丄下业世业丞下丛; //Field offset: 0x88
	private float 丗丑丙丕且丝丂丌下; //Field offset: 0x8C
	private float 丙丏丞丏丂丛丏上丂; //Field offset: 0x90
	private bool 下与丝丕丟且丆丙业; //Field offset: 0x94
	private PlayerBotEntity 一丞丌且丒上丕丐丌; //Field offset: 0x98
	private bool 丐丛丝丌世丞上一且; //Field offset: 0xA0
	private bool 东不专丛丙与不丒丙; //Field offset: 0xA1
	private Vector2 丆丛世业上丂上不丙; //Field offset: 0xA4
	private bool 丝丌丒三丝七丛丗丐; //Field offset: 0xAC
	private float 丟丅丞丐上丌丗万与; //Field offset: 0xB0
	private Vector2 万不不七与丗丗丑下; //Field offset: 0xB4
	private float 丑丆下丞三丁丑丘业; //Field offset: 0xBC
	private bool 丁丒万丂不丙不丘丒; //Field offset: 0xC0
	private float 万丒丅专丐不丗丒七; //Field offset: 0xC4
	private bool 世丒下丌丌丘丟丈丐; //Field offset: 0xC8
	[Header("Paths testing")]
	[SerializeField]
	private PlayerBotPath currentPath; //Field offset: 0xD0
	[SerializeField]
	private bool pathsTestingEnabled; //Field offset: 0xD8
	[SerializeField]
	private 丅丁丈丘丞丌且一专 repeatType; //Field offset: 0xDC
	[SerializeField]
	private float pointReachedDistance; //Field offset: 0xE0
	private bool 丑与丐丏丟丘丛世与; //Field offset: 0xE4
	private int 七且三丐丐丁不上丕; //Field offset: 0xE8
	private float 一下丝丛一与丌丌一; //Field offset: 0xEC
	private PlayerBotPathWayPoint 不丟丁世不丑丗七万; //Field offset: 0xF0

	private bool 丈丟丆丕丗丌丐且丈
	{
		private get { } //Length: 95
	}

	internal Vector3 三丛业一不丐且专七
	{
		internal get { } //Length: 371
		internal set { } //Length: 234
	}

	private static PlayerBotMovement() { }

	internal PlayerBotMovement() { }

	private void Awake() { }

	private void FixedUpdate() { }

	private void OnMasterClientSwitched(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	private void Update() { }

	internal void 一丐丗七七三三丅丕() { }

	internal Vector3 丁丅丒丐丛丌丄一三() { }

	internal void 丂丙下丒丆上丕丑丅(PlayerSynchStream 丑丕丏三丑七东丈丏) { }

	internal void 丈丈丝丟东下丝东丈() { }

	private void 三丛丁下不丟丌丐七(PlayerBotPath 丘丞丟丂丛一丝业丒) { }

	[IteratorStateMachine(typeof(与丌丟东且丈丌丕下))]
	private IEnumerator 不万丟丂且丏丞三丅(NavMeshAgent 丙上丛东丑不丅与丙) { }

	internal void 与丗丐上丞丟丂且业(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅) { }

	private void 丏丗丐丗业丅上专专() { }

	private void 丐丗丄丄三丆专世三() { }

	private void 丑下不下业丌丂且丙() { }

	private bool 丑丗丈丄丕不丙丂丝() { }

	internal void 专且丄丕专丛丏丁丏(Vector3 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(一下丘丄三不丗丒与))]
	private IEnumerator 丗专丞三丄丈万上丝() { }

	internal void 且七丗丁丐丏丈丟丑(FirstPersonControlSharp 丟下丘丐丐丝丄丄与) { }

	private PlayerBotPath 且丟万上上东东丁东(PlayerBotPathWayPoint 丌丏七丑丙业上东丘, PlayerBotPathWayPoint 不丟丁世不丑丗七万) { }

	private void 丕下一丑丕东丁丏七() { }

	internal void 世丅丁丛丒丙丙万七() { }

	private void 丙丐丝丄丆丑上专东(NavMeshAgent 丙上丛东丑不丅与丙) { }

	private void 丛不丁丞丒丙丌世丑(Object[] 丆丗丂丈丝丗丟丕且) { }

	internal void 东丈三丙丒丞丕且与() { }

	[IteratorStateMachine(typeof(丁丏三丕一丏七丁丑))]
	private IEnumerator 东丟丗专丆不世丞丌() { }

	internal void 丟丑丂丕丑丂东与丙(float 丄一丅丒业丂丅丟丏) { }

}
