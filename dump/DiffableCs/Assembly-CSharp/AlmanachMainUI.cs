//Type is in global namespace

public class AlmanachMainUI : BannerWindow, 丞且世东丟世万丒东
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<AlmanachWeaponSet> <>9__70_0; //Field offset: 0x8
		public static Comparison<且七丗丑丒万业丒业> <>9__74_0; //Field offset: 0x10
		public static Func<且七丗丑丒万业丒业, CategoryNames> <>9__74_1; //Field offset: 0x18
		public static Func<且七丗丑丒万业丒业, Int32> <>9__74_2; //Field offset: 0x20
		public static Predicate<且七丗丑丒万业丒业> <>9__74_3; //Field offset: 0x28
		public static Comparison<且七丗丑丒万业丒业> <>9__74_4; //Field offset: 0x30
		public static Action<Boolean> <>9__106_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal bool 丁丂业不丘东丕丞丘(且七丗丑丒万业丒业 x) { }

		internal CategoryNames 丂丄东万丕丄丅万一(且七丗丑丒万业丒业 x) { }

		internal void 丂丅丞丛丘丆一东一(bool e) { }

		internal int 丆丑一丕丅丐丕丂丘(且七丗丑丒万业丒业 x, 且七丗丑丒万业丒业 y) { }

		internal bool 上丌丞不丐丌丈七万(AlmanachWeaponSet set) { }

		internal int 丛且丅丂东丅丄东丏(且七丗丑丒万业丒业 x) { }

		internal int 丝一丂丂一下业丐世(且七丗丑丒万业丒业 x, 且七丗丑丒万业丒业 y) { }

	}

	internal class WeaponSetsScrollSettings
	{
		public 丁丞丗丐丟丛丂丅丟 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14
		public int hightFixer; //Field offset: 0x18

		public WeaponSetsScrollSettings() { }

	}

	internal class WeaponsScrollSettings
	{
		public 丁丞丗丐丟丛丂丅丟 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public WeaponsScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丄万丆丂丟三丗东专
	{
		public string id; //Field offset: 0x10

		public 丄万丆丂丟三丗东专() { }

		internal bool 丛丙丗东丌丈丂丂丆(EndlessScrollCell x) { }

	}

	[CompilerGenerated]
	private sealed class 丅丆丛丕丞丗下丞丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丅丆丛丕丞丗下丞丝(int <>1__state) { }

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
	private sealed class 丈一与丅一丈丟丐丄
	{
		public string id; //Field offset: 0x10

		public 丈一与丅一丈丟丐丄() { }

		internal bool 丘丙丛万七丟业东丕(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 上与上万丟丆七丏丒
	{
		public int weaponId; //Field offset: 0x10

		public 上与上万丟丆七丏丒() { }

		internal bool 丛丙与丙丙东丈专东(且七丗丑丒万业丒业 x) { }

	}

	internal enum 丐丄丈丌七丝东下丑 : int
	{
		None = 0,
		Number = 1,
		Category = 2,
		Purchased = 3,
	}

	internal enum 丞三东丟丌专一下七 : int
	{
		None = 0,
		Weapons = 1,
		WeaponSets = 2,
	}

	public static AlmanachMainUI instance; //Field offset: 0x0
	internal static int 东丄丗丛万一下一丟; //Field offset: 0x8
	internal static bool 丆丆一丌七专丐丆丐; //Field offset: 0xC
	[CompilerGenerated]
	private static Action<丞三东丟丌专一下七, 丐丄丈丌七丝东下丑> 世下丑世丂丛丝万业; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 丒丂丅丕丒丙专专业; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<且七丗丑丒万业丒业> 丈不丆丏丝下丙七丒; //Field offset: 0x20
	private static bool 一且专万下丂丄丟专; //Field offset: 0x28
	private static bool 丁丑丞专丙七与丏丕; //Field offset: 0x29
	[SerializeField]
	private UIButton arButton; //Field offset: 0x1A0
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x1A8
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x1B0
	private 丞三东丟丌专一下七 丏丂丟丐丑上专不下; //Field offset: 0x1B8
	private 丐丄丈丌七丝东下丑 丂丏丑丘丏东丝丟丐; //Field offset: 0x1BC
	[SerializeField]
	public GameObject holder; //Field offset: 0x1C0
	[SerializeField]
	private AlmanachCategorySelectorUI almanachCtegorySelectorUI; //Field offset: 0x1C8
	[SerializeField]
	private AlmanachWeaponInfoUI almanachWeaponInfoUI; //Field offset: 0x1D0
	[SerializeField]
	public AlmanachMigrationUI almanachMigrationUI; //Field offset: 0x1D8
	[SerializeField]
	private AlmanachTutorialManager almanachTutorialManager; //Field offset: 0x1E0
	[SerializeField]
	private UIWidget weaponScrollHolder; //Field offset: 0x1E8
	[SerializeField]
	private EndlessScroll weaponScroll; //Field offset: 0x1F0
	[SerializeField]
	private UIWidget weaponSetsScrollHolder; //Field offset: 0x1F8
	[SerializeField]
	private EndlessScrollDynamic weaponSetsScroll; //Field offset: 0x200
	[SerializeField]
	private AlmanachCollectWeaponsStepUI almanachCollectWeaponsStepUI; //Field offset: 0x208
	[SerializeField]
	private GameObject toStartButton; //Field offset: 0x210
	[SerializeField]
	private GameObject toEndButton; //Field offset: 0x218
	[SerializeField]
	private GameObject toNextRewardButton; //Field offset: 0x220
	[SerializeField]
	private OfferItemView nextRewardUI; //Field offset: 0x228
	[SerializeField]
	private GameObject almanachHelpUI; //Field offset: 0x230
	[SerializeField]
	private UILabel collectedWeaponsCount; //Field offset: 0x238
	[SerializeField]
	private UILabel collectedWeaponSetsCount; //Field offset: 0x240
	private 且七丗丑丒万业丒业 丟一世丐丌丒专丘丘; //Field offset: 0x248
	private List<且七丗丑丒万业丒业> 丂万丂万丙丘不丌专; //Field offset: 0x250
	private Color 丟丂丛丐丐丏业丕丟; //Field offset: 0x258
	private bool 丘丞丝三上且且七丐; //Field offset: 0x268
	private Coroutine 丄不与专丒丌一一丙; //Field offset: 0x270
	private IDisposable 一三丂丁专一丄丞丌; //Field offset: 0x278
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0x280
	[SerializeField]
	public List<UIRect> weaponSetRectsToUpdate; //Field offset: 0x288
	private WeaponsScrollSettings 七业东丛丞丁万三丟; //Field offset: 0x290
	private WeaponsScrollSettings 丏上丏丘丒下丕丂丞; //Field offset: 0x298
	private WeaponSetsScrollSettings 丑丈东丅与丝丁三不; //Field offset: 0x2A0
	private WeaponSetsScrollSettings 下业下丕丒丛丑丒丛; //Field offset: 0x2A8
	private IDisposable 东专丝一丂丅专丌万; //Field offset: 0x2B0

	internal static event Action<且七丗丑丒万业丒业> 丈不丆丏丝下丙七丒
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丒丂丅丕丒丙专专业
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<丞三东丟丌专一下七, 丐丄丈丌七丝东下丑> 世下丑世丂丛丝万业
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static bool 丒下丐丌丁且丄丑丒
	{
		internal get { } //Length: 206
	}

	internal 且七丗丑丒万业丒业 丗七三万丘丕万丂丙
	{
		internal get { } //Length: 8
	}

	private List<且七丗丑丒万业丒业> 世不三丗下与专丕丟
	{
		private get { } //Length: 8
	}

	private static AlmanachMainUI() { }

	public AlmanachMainUI() { }

	public void AlmanachCategorySelected(丞三东丟丌专一下七 丗一专丁不丘下丞东, 丐丄丈丌七丝东下丑 丒东七且不丈丈七丂) { }

	public void ARButtonPressed() { }

	protected virtual void Awake() { }

	public override float GetDelayTurnOff() { }

	public AlmanachEndlessScrollCell GetWeaponCell(string 三丄丛丛丌丂三丂丏) { }

	public AlmanachWeaponSetCell GetWeaponSetCell(string 三丄丛丛丌丂三丂丏) { }

	public WeaponSetsScrollSettings GetWeaponSetsUISettings() { }

	public WeaponsScrollSettings GetWeaponsUISettings() { }

	public virtual void Hide() { }

	public void HideAlmanachHelpUI() { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	public bool NeedUpdateWeaponRects() { }

	public bool NeedUpdateWeaponSetsRects() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void Refresh() { }

	public virtual void Show() { }

	public void ShowAlmanach(丞三东丟丌专一下七 丐不丙丈丞丑丆三丐, 丐丄丈丌七丝东下丑 上丐丒东丐丒七丁丏, int 丂不七丄世万丁丆世, bool 丌丛且丄东丟丐丌东 = true) { }

	public void ShowAlmanachHelpUI() { }

	public void ToEnd() { }

	public void ToNextReward() { }

	public void ToStart() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_Back() { }

	private void Update() { }

	public void UpdateCollectWeaponsStepUI() { }

	public void UpdateView() { }

	public void UpdateWeaponRects() { }

	public void UpdateWeaponSetRects() { }

	private void 一东丙丞东丆下丙一(int 世丂东上一三丈与不) { }

	private List<且七丗丑丒万业丒业> 丂丁丗三丟丘丞下丏() { }

	private void 丂与东业丈三丈丛丅(WeaponSetsScrollSettings 丘上世丟万且丙丝万) { }

	private void 丂丑丘丏丌丌丗三与() { }

	private void 丂丘与丞丒丙丁东世(丐丄丈丌七丝东下丑 上丐丒东丐丒七丁丏, int 丂丑丐丙不丒丂丑万, bool 丌丛且丄东丟丐丌东 = true) { }

	private List<且七丗丑丒万业丒业> 丂丞上丕丌丒下丌与(丐丄丈丌七丝东下丑 上丐丒东丐丒七丁丏) { }

	private void 丄丛丄业业丝丛下东() { }

	private void 丅丄业丆三不丝下丑(EndlessScrollCellDynamic 丗丞丏与万业丘专业) { }

	[CompilerGenerated]
	internal static void 丅三东丝丆万丘丝丆(Action 丞丟丙丅下万丒丙七) { }

	private void 万丘万丈丕丂七上丘() { }

	internal static void 万丙业丑丟丈丒三丁(bool 东七七丙世不丙丑丗) { }

	private void 三丅丑丑丛丌丑丆一(int 世丂东上一三丈与不) { }

	private void 三丐丞丁丐丒丅丙丗() { }

	[CompilerGenerated]
	internal static void 上丁且丘丅丏丐专丝(Action<丞三东丟丌专一下七, 丐丄丈丌七丝东下丑> 丞丟丙丅下万丒丙七) { }

	private void 下东丈专丌三七专丄(int 万下专丌丈上丁业一, bool 丌丛且丄东丟丐丌东 = true) { }

	internal void 丌丄丛下丞万丐丕业(bool 丞丟丙丅下万丒丙七) { }

	internal static bool 不七三与丅丐专与丗() { }

	[CompilerGenerated]
	internal static void 与不专丂丏丄丑丗丟(Action<且七丗丑丒万业丒业> 丞丟丙丅下万丒丙七) { }

	private void 丏丌业丕丞丑世专丐() { }

	private void 丐丆丄上一丐与丐不(EndlessScrollCell 丗丞丏与万业丘专业) { }

	private void 丒万下上丕丒三丙专() { }

	private bool 且东丂万丙丞丁丁丁() { }

	internal 且七丗丑丒万业丒业 且丟上丞专丄丈丂丗() { }

	private void 且丟丙丁丗丏与七丒() { }

	private void 丕与世丒下丑下东丞() { }

	private void 世与丂丏丂丁不与丁() { }

	private void 业丆世丘丈丁丑世丟() { }

	private void 业丗丘丘丐三丅专丛() { }

	internal void 丛丆七上下上丛业三(且七丗丑丒万业丒业 丞丌丐丑丟与丈丟三) { }

	[CompilerGenerated]
	internal static void 丛世且丏丆丒不丗七(Action<丞三东丟丌专一下七, 丐丄丈丌七丝东下丑> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 东丆与丒世丟上业专(Action<且七丗丑丒万业丒业> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丞一丗丟丒丒一且专(Action 丞丟丙丅下万丒丙七) { }

	private void 丞丙下丐上丁世万业(WeaponsScrollSettings 丘上世丟万且丙丝万) { }

	[IteratorStateMachine(typeof(丅丆丛丕丞丗下丞丝))]
	internal static IEnumerator 丟丌丟丕万丅与且丛() { }

}
