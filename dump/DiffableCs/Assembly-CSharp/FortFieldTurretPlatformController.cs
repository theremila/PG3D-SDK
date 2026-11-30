//Type is in global namespace

internal sealed class FortFieldTurretPlatformController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__12_0; //Field offset: 0x8
		public static Func<GameObject, Transform> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Transform 丏丙业世丙丈丘三丙(GameObject x) { }

		internal bool 丞丝丈下丆不专丂且(GameObject x) { }

	}

	public class BlinkData
	{
		[SerializeField]
		internal List<String> categoryName; //Field offset: 0x10
		[SerializeField]
		internal List<FortFieldTurretPlatform> blinkObjects; //Field offset: 0x18
		internal bool nowBlink; //Field offset: 0x20

		public BlinkData() { }

	}

	[CompilerGenerated]
	private sealed class 丏丙丆东丏专丐不不
	{
		public List<Transform> itemsTransform; //Field offset: 0x10

		public 丏丙丆东丏专丐不不() { }

		internal bool 丄且与丈专业丈丐丑(Transform x) { }

	}

	[CompilerGenerated]
	private sealed class 丗丌下上丅丟世丒丛
	{
		public string categoryName; //Field offset: 0x10
		public string subcategoryName; //Field offset: 0x18

		public 丗丌下上丅丟世丒丛() { }

		internal bool 丑丘丛上业万且丂丆(BlinkData x) { }

	}

	[CompilerGenerated]
	private sealed class 世丑业丗丛专一丘丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortFieldTurretPlatformController <>4__this; //Field offset: 0x20
		public Vector3 position; //Field offset: 0x28
		public ItemRarity rarity; //Field offset: 0x34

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
		public 世丑业丗丛专一丘丞(int <>1__state) { }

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

	public static FortFieldTurretPlatformController instance; //Field offset: 0x0
	private string 丛东丒万丘丁世不丝; //Field offset: 0x50
	private string 东与丞与丑下丝一丟; //Field offset: 0x58
	[SerializeField]
	internal List<Transform> turretPlatforms; //Field offset: 0x60
	[SerializeField]
	private float blinkSpeed; //Field offset: 0x68
	[SerializeField]
	private float colorAlpha; //Field offset: 0x6C
	[SerializeField]
	internal List<BlinkData> blinkData; //Field offset: 0x70

	public FortFieldTurretPlatformController() { }

	private void Awake() { }

	public Vector3 GetNearestPlatfrom(Vector3 三三丟丝丕丝上丕专) { }

	private void Start() { }

	[IteratorStateMachine(typeof(世丑业丗丛专一丘丞))]
	private IEnumerator 丆不丘东丏下下丕丆(Vector3 三三丟丝丕丝上丕专, ItemRarity 丟不世丕丗七丟丘丕) { }

	internal void 万丆三丐丆丄上世丂(Vector3 三三丟丝丕丝上丕专, ItemRarity 丟不世丕丗七丟丘丕) { }

	internal void 不丂业丗不丟丏丂丝() { }

	internal void 丘丈丑七丞丒东丏丒(string 丁一三丗一丗三且丂, string 丌丂丗下不丛丆下丕) { }

	internal void 业上丝丂丌丘万丂三(Vector3 三三丟丝丕丝上丕专, ItemRarity 丟不世丕丗七丟丘丕) { }

	internal void 丟七下丌丆七丁丂丂(Vector3 三三丟丝丕丝上丕专) { }

}
