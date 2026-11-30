//Type is in global namespace

internal sealed class FreeAwardChestWeaponController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void 丒丁且下七东世丈丄(bool <p0>) { }

	}

	[CompilerGenerated]
	private sealed class 上万一丝丐丛丒业丅
	{
		public GameObject weapon; //Field offset: 0x10
		public Transform parent; //Field offset: 0x18
		public int layer; //Field offset: 0x20

		public 上万一丝丐丛丒业丅() { }

		internal void 丒且丟且丆丄不丝丈(GameObject loaded) { }

		internal void 丛上丙丌丆东丒丙丈(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

	}

	[CompilerGenerated]
	private sealed class 丏丙丆东丏专丐不不
	{
		private sealed class <<ShowWeapon>g__ShowWeaponCoroutine|0>d : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			private 上万一丝丐丛丒业丅 <>8__1; //Field offset: 0x20
			public 丏丙丆东丏专丐不不 <>4__this; //Field offset: 0x28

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
			public <<ShowWeapon>g__ShowWeaponCoroutine|0>d(int <>1__state) { }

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

		public FreeAwardChestWeaponController <>4__this; //Field offset: 0x10
		public ItemRecord rec; //Field offset: 0x18

		public 丏丙丆东丏专丐不不() { }

		[IteratorStateMachine(typeof(<<ShowWeapon>g__ShowWeaponCoroutine|0>d))]
		internal IEnumerator 丐丁丈与丈丝丌三一() { }

	}

	[CompilerGenerated]
	private static Action<Boolean> 丕且丐丂世丒丌丕丝; //Field offset: 0x0
	private const float 丄上且丂丙不且丂万; //Field offset: 0x0
	[SerializeField]
	private GameObject _chest; //Field offset: 0x50
	[SerializeField]
	private Animation _weaponAnimation; //Field offset: 0x58
	[SerializeField]
	private Transform _weaponParent; //Field offset: 0x60
	private int 丁丟丅下东且业丌丆; //Field offset: 0x68
	private float 三东丄丂一丛不与丟; //Field offset: 0x6C
	private Coroutine 丙丐下专丞丛丙丌丑; //Field offset: 0x70

	internal static event Action<Boolean> 丕且丐丂世丒丌丕丝
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal static bool 三一丐业丛专世丆丗
	{
		internal get { } //Length: 295
	}

	private static bool 丕丄丌丟丘丙丞上丂
	{
		private get { } //Length: 64
	}

	private static FreeAwardChestWeaponController() { }

	public FreeAwardChestWeaponController() { }

	private void OnDestroy() { }

	private void Update() { }

	internal static bool 丄丕丗上丂丒东丌丝() { }

	[CompilerGenerated]
	internal static void 丌且丌不丟七三东上(Action<Boolean> 丞丟丟上七丗不下丐) { }

	private static bool 不丌世丘丂丅丕丙专() { }

	private void 丏丞三与丌丟丌专丙() { }

	private void 丘丁丁丙丑丆东丆丗() { }

	private void 业丝丐七三不与丑东() { }

	[CompilerGenerated]
	internal static void 丟丑丆丆丛丄专丒丙(Action<Boolean> 丞丟丟上七丗不下丐) { }

}
