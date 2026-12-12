//Type is in global namespace

internal sealed class PlayerTaskImposterMode : PGBehaviour
{
	public enum 丌三且丗三万丁上丌 : int
	{
		None = 0,
		NumSequence = 1,
		CodePanel = 2,
		EmergencyButton = 3,
		RepeatSequence = 4,
		TransferData = 5,
		Scan = 6,
		AlignThruster = 7,
		Calibration = 8,
		ClearOxygenFilter = 9,
		Ropes = 10,
		ShieldRepair = 11,
		ClearSection = 12,
		StabilizeControls = 13,
		ExploreSample = 14,
		FillCanister = 15,
		RefuelEngine = 16,
		EnergySliders = 17,
		ClearLayRoute = 18,
	}

	[CompilerGenerated]
	private sealed class 与与下丛丐丏东业丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterMode <>4__this; //Field offset: 0x20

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
		public 与与下丛丐丏东业丞(int <>1__state) { }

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

	private GameObject 丄丁丞丁丐丞丟丗丅; //Field offset: 0x50
	internal bool 丄丐丌专万丅丛丆七; //Field offset: 0x58
	[SerializeField]
	private ImposterRoomLocalization _roomLocalization; //Field offset: 0x60
	[SerializeField]
	internal GameObject hightlightObject; //Field offset: 0x68
	[SerializeField]
	internal 丌三且丗三万丁上丌 taskType; //Field offset: 0x70
	[SerializeField]
	private string taskLocalization; //Field offset: 0x78
	[SerializeField]
	internal string taskDescription; //Field offset: 0x80
	[SerializeField]
	internal bool dontFollow; //Field offset: 0x88
	internal Action<Int32> 丅丏丒丕丙与丂丆丝; //Field offset: 0x90
	private int 丏上与万丈丂丈专丄; //Field offset: 0x98
	private 丑丑丗丂丝丗丕三专 丟世丑丗丁丟七丟东; //Field offset: 0x9C
	[SerializeField]
	private ParticleSystem particlesEffect; //Field offset: 0xA8

	internal Vector3 丁丛不丑丏丛世丙万
	{
		internal get { } //Length: 71
	}

	public ImposterRoomLocalization 万丕丆丐业且丂东丗
	{
		 get { } //Length: 5
	}

	internal int 三七丕丒丑丐且丁与
	{
		internal get { } //Length: 14
		internal set { } //Length: 33
	}

	internal Transform 丞上丛丏丏丒丏丑丕
	{
		internal get { } //Length: 7
	}

	public PlayerTaskImposterMode() { }

	private void Awake() { }

	public ImposterRoomLocalization get_RoomLocalization() { }

	private void Update() { }

	internal Transform 丄丒丈丞丝丌专丌丑() { }

	internal void 丆东三丙丏三不丐丗(int 丞丟丙丅下万丒丙七) { }

	internal void 丈一万丅且专丛丕与() { }

	internal void 下下丝丏下不丆丐丕() { }

	internal Vector3 不丟丟丟丆世世上七() { }

	internal void 丐下丝丐东三丌丏丕() { }

	internal void 丕丌丄丏一丐丗丝丐(Action<Int32> 与丑丘丌七不专丕丏, int 七丌一专不丅丐下丁 = -1) { }

	internal int 丛丄业七丛丆且丒丟() { }

	[IteratorStateMachine(typeof(与与下丛丐丏东业丞))]
	private IEnumerator 东七丗丛丆丏丆一三() { }

	internal void 丝且万丈丏且丕丅一() { }

}
