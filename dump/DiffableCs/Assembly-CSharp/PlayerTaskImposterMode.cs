//Type is in global namespace

internal sealed class PlayerTaskImposterMode : PGBehaviour
{
	public enum 专东丈丞丒东丂丗丟 : int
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
	private sealed class 业丙七丛上丞且丕与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丙七丛上丞且丕与(int <>1__state) { }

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

	private GameObject 一三丞丞七丁丅且丒; //Field offset: 0x50
	internal bool 一丄一丘丑下丛丗业; //Field offset: 0x58
	[SerializeField]
	private ImposterRoomLocalization _roomLocalization; //Field offset: 0x60
	[SerializeField]
	internal GameObject hightlightObject; //Field offset: 0x68
	[SerializeField]
	internal 专东丈丞丒东丂丗丟 taskType; //Field offset: 0x70
	[SerializeField]
	private string taskLocalization; //Field offset: 0x78
	[SerializeField]
	internal string taskDescription; //Field offset: 0x80
	[SerializeField]
	internal bool dontFollow; //Field offset: 0x88
	internal Action<Int32> 丏丛且东不丝丗丑丆; //Field offset: 0x90
	private int 丗世丄丁不丌丈专万; //Field offset: 0x98
	private 丁丕三丟业丟七专不 丁丕丑丞万丒专万丒; //Field offset: 0x9C
	[SerializeField]
	private ParticleSystem particlesEffect; //Field offset: 0xA8

	internal Vector3 丁三丆不丝万丁且丅
	{
		internal get { } //Length: 71
	}

	internal Transform 丄丏丒丝丄丙丙三丗
	{
		internal get { } //Length: 7
	}

	public ImposterRoomLocalization 上丌丂东万丁上丘丌
	{
		 get { } //Length: 5
	}

	internal int 东丁且三丑一丒万丝
	{
		internal get { } //Length: 14
		internal set { } //Length: 33
	}

	public PlayerTaskImposterMode() { }

	private void Awake() { }

	public ImposterRoomLocalization get_RoomLocalization() { }

	private void Update() { }

	internal int 丆丑不世丕丕丌丁丛() { }

	internal Vector3 丈丝一与上丅专上万() { }

	internal void 上丏万世丙七丌东世() { }

	internal void 下丕丒且丝丐丆不一(int 丞丟丟上七丗不下丐) { }

	internal void 丌丕东丕丁东丕丗丂() { }

	internal void 且丟且丟丗丌与丁丙() { }

	internal void 丕丑东世与丘丝丑丐(Action<Int32> 丌丂万丈丄下三世专, int 丌丘七七不丒业丝丆 = -1) { }

	[IteratorStateMachine(typeof(业丙七丛上丞且丕与))]
	private IEnumerator 业丙下万丈下丅一不() { }

	internal Transform 丝丁丂丕丁丕下丆丕() { }

	internal void 丟丏丙万丙专一丟上() { }

}
