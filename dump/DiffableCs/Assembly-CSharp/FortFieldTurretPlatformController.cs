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

		internal Transform 七丝丌丝丈丛丙丈三(GameObject x) { }

		internal bool 且且丝上丈丐丘丅七(GameObject x) { }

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
	private sealed class 七一万不丁丐与丕三
	{
		public List<Transform> itemsTransform; //Field offset: 0x10

		public 七一万不丁丐与丕三() { }

		internal bool 不一丁丆丌三世不丌(Transform x) { }

	}

	[CompilerGenerated]
	private sealed class 丆专业丅丙专丐东丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆专业丅丙专丐东丗(int <>1__state) { }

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
	private sealed class 不丁丟上专丄与丈丞
	{
		public string categoryName; //Field offset: 0x10
		public string subcategoryName; //Field offset: 0x18

		public 不丁丟上专丄与丈丞() { }

		internal bool 与丏丐丙万业丅丑丌(BlinkData x) { }

	}

	public static FortFieldTurretPlatformController instance; //Field offset: 0x0
	private string 与不万下丘丏丁丞与; //Field offset: 0x50
	private string 丞东丌丟丛丗丄丈丙; //Field offset: 0x58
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

	public Vector3 GetNearestPlatfrom(Vector3 上丁丄东专丅丂丏下) { }

	private void Start() { }

	internal void 丅丛丂与丕上世三丙(Vector3 上丁丄东专丅丂丏下) { }

	internal void 上万下下丗丐且丆丏() { }

	internal void 丏上且与世一丄丞且(Vector3 上丁丄东专丅丂丏下, ItemRarity 下丐丆且丆与丝丁上) { }

	internal void 丗丂丗不丘东专专丂(string 丙世丆丄上万专丒丌, string 丝丗一万东三与丟万) { }

	[IteratorStateMachine(typeof(丆专业丅丙专丐东丗))]
	private IEnumerator 世丄下丄丈丛丘七丟(Vector3 上丁丄东专丅丂丏下, ItemRarity 下丐丆且丆与丝丁上) { }

	internal void 丝丄丘东丐丆与丄丏(Vector3 上丁丄东专丅丂丏下, ItemRarity 下丐丆且丆与丝丁上) { }

}
