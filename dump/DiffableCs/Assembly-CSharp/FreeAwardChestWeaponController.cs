//Type is in global namespace

internal sealed class FreeAwardChestWeaponController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void 丑丗七丝丘丄业丕丄(bool <p0>) { }

	}

	[CompilerGenerated]
	private sealed class 七一万不丁丐与丕三
	{
		private sealed class <<ShowWeapon>g__ShowWeaponCoroutine|0>d : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			private 丌东丛丏丐一丘世三 <>8__1; //Field offset: 0x20
			public 七一万不丁丐与丕三 <>4__this; //Field offset: 0x28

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

		public 七一万不丁丐与丕三() { }

		[IteratorStateMachine(typeof(<<ShowWeapon>g__ShowWeaponCoroutine|0>d))]
		internal IEnumerator 世一丑丅专专三东一() { }

	}

	[CompilerGenerated]
	private sealed class 丌东丛丏丐一丘世三
	{
		public GameObject weapon; //Field offset: 0x10
		public Transform parent; //Field offset: 0x18
		public int layer; //Field offset: 0x20

		public 丌东丛丏丐一丘世三() { }

		internal void 丑东一丏业丁丞丅世(GameObject loaded) { }

		internal void 丟万丐丑丒且世东丈(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

	}

	[CompilerGenerated]
	private static Action<Boolean> 与丞不丈丕丄丌丙丟; //Field offset: 0x0
	private const float 丆万丒丐丒与丆世三; //Field offset: 0x0
	[SerializeField]
	private GameObject _chest; //Field offset: 0x50
	[SerializeField]
	private Animation _weaponAnimation; //Field offset: 0x58
	[SerializeField]
	private Transform _weaponParent; //Field offset: 0x60
	private int 专丗丝三东专丒丟丙; //Field offset: 0x68
	private float 上不丏丗一丕丝丝丝; //Field offset: 0x6C
	private Coroutine 丒丅与丙丄丛不丐丌; //Field offset: 0x70

	internal static event Action<Boolean> 与丞不丈丕丄丌丙丟
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private static bool 丄世丒不与丆丂三一
	{
		private get { } //Length: 64
	}

	internal static bool 东业三上下丙丗七丌
	{
		internal get { } //Length: 295
	}

	private static FreeAwardChestWeaponController() { }

	public FreeAwardChestWeaponController() { }

	private void OnDestroy() { }

	private void Update() { }

	private void 丂不丈丅丝业专丄业() { }

	[CompilerGenerated]
	internal static void 上丏七丘丘三下丘东(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private static bool 下世丝丘与丞丁丐丄() { }

	internal static bool 与丒且丑丁丆三且丙() { }

	[CompilerGenerated]
	internal static void 丕上上丈丘丕一上丙(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private void 丝万不丘丟丞丒丁世() { }

	private void 丟上世业丘且丅丂丟() { }

}
