//Type is in global namespace

public class AlmanachMainUI : BannerWindow, 三一丈七东丆丙丟丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<AlmanachWeaponSet> <>9__70_0; //Field offset: 0x8
		public static Comparison<丑万丌丟七丙丈丕万> <>9__74_0; //Field offset: 0x10
		public static Func<丑万丌丟七丙丈丕万, CategoryNames> <>9__74_1; //Field offset: 0x18
		public static Func<丑万丌丟七丙丈丕万, Int32> <>9__74_2; //Field offset: 0x20
		public static Predicate<丑万丌丟七丙丈丕万> <>9__74_3; //Field offset: 0x28
		public static Comparison<丑万丌丟七丙丈丕万> <>9__74_4; //Field offset: 0x30
		public static Action<Boolean> <>9__106_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal int 七丐三世丒丄丑丒世(丑万丌丟七丙丈丕万 x) { }

		internal bool 丌丈丅七丝不上丛世(丑万丌丟七丙丈丕万 x) { }

		internal bool 不丄三丟三丆世世业(AlmanachWeaponSet set) { }

		internal int 丑丅丙丙下万不丞丒(丑万丌丟七丙丈丕万 x, 丑万丌丟七丙丈丕万 y) { }

		internal void 世下丙丆且专丂世丏(bool e) { }

		internal int 丙世丌丌丟丒丗业丗(丑万丌丟七丙丈丕万 x, 丑万丌丟七丙丈丕万 y) { }

		internal CategoryNames 丟丏七丘丌上丌一丞(丑万丌丟七丙丈丕万 x) { }

	}

	internal class WeaponSetsScrollSettings
	{
		public 丘丑丘万丟万丂丏丘 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14
		public int hightFixer; //Field offset: 0x18

		public WeaponSetsScrollSettings() { }

	}

	internal class WeaponsScrollSettings
	{
		public 丘丑丘万丟万丂丏丘 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public WeaponsScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 上世丂丆丟一上三万
	{
		public string id; //Field offset: 0x10

		public 上世丂丆丟一上三万() { }

		internal bool 丕三丕丗不业万东丒(EndlessScrollCell x) { }

	}

	internal enum 下不丈丙丆专丗与丐 : int
	{
		None = 0,
		Number = 1,
		Category = 2,
		Purchased = 3,
	}

	[CompilerGenerated]
	private sealed class 下世丐且万丁下丝丅
	{
		public int weaponId; //Field offset: 0x10

		public 下世丐且万丁下丝丅() { }

		internal bool 丄与东丆三一丅且丁(丑万丌丟七丙丈丕万 x) { }

	}

	[CompilerGenerated]
	private sealed class 丌世丐丝丕丗东业丒
	{
		public string id; //Field offset: 0x10

		public 丌世丐丝丕丗东业丒() { }

		internal bool 不丅丏专丆丏业上丘(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 丐丌世东丑丂且不一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐丌世东丑丂且不一(int <>1__state) { }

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

	internal enum 丒丟一丌丘丒万不不 : int
	{
		None = 0,
		Weapons = 1,
		WeaponSets = 2,
	}

	public static AlmanachMainUI instance; //Field offset: 0x0
	internal static int 丑业丘上丏一业丄七; //Field offset: 0x8
	internal static bool 世专专丌丘三丝丄丅; //Field offset: 0xC
	[CompilerGenerated]
	private static Action<丒丟一丌丘丒万不不, 下不丈丙丆专丗与丐> 万丝丛丙丙丙丝专丈; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 与业万丙丝与丑业丑; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<丑万丌丟七丙丈丕万> 丁丏下丒业业不丑上; //Field offset: 0x20
	private static bool 丟丕上丗丄一丌与七; //Field offset: 0x28
	private static bool 万不丘丝丝丒丞一且; //Field offset: 0x29
	[SerializeField]
	private UIButton arButton; //Field offset: 0x1A0
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x1A8
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x1B0
	private 丒丟一丌丘丒万不不 七丈丂丏丌丄丒丄专; //Field offset: 0x1B8
	private 下不丈丙丆专丗与丐 东与丝丝丅万丛丄万; //Field offset: 0x1BC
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
	private 丑万丌丟七丙丈丕万 丛丅丈三丌三丘丒与; //Field offset: 0x248
	private List<丑万丌丟七丙丈丕万> 不万业专丄与下业不; //Field offset: 0x250
	private Color 丌下万万丒上丅上丛; //Field offset: 0x258
	private bool 与不七与丅丁丘业与; //Field offset: 0x268
	private Coroutine 丈丞丙丘七与七丝丕; //Field offset: 0x270
	private IDisposable 专丟丅丆七业专丑丏; //Field offset: 0x278
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0x280
	[SerializeField]
	public List<UIRect> weaponSetRectsToUpdate; //Field offset: 0x288
	private WeaponsScrollSettings 丅丈丁且丈与丟万丏; //Field offset: 0x290
	private WeaponsScrollSettings 东丈丕丟下丘丐万丛; //Field offset: 0x298
	private WeaponSetsScrollSettings 丗丏一业业丂一上三; //Field offset: 0x2A0
	private WeaponSetsScrollSettings 丞一不丁丞丗专丑丅; //Field offset: 0x2A8
	private IDisposable 东上丐丑丅上丘东丌; //Field offset: 0x2B0

	internal static event Action<丑万丌丟七丙丈丕万> 丁丏下丒业业不丑上
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<丒丟一丌丘丒万不不, 下不丈丙丆专丗与丐> 万丝丛丙丙丙丝专丈
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 与业万丙丝与丑业丑
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal 丑万丌丟七丙丈丕万 丂丆丄丒丏丌下专丄
	{
		internal get { } //Length: 8
	}

	private List<丑万丌丟七丙丈丕万> 丑丏丘丕上丞丘专三
	{
		private get { } //Length: 8
	}

	internal static bool 丝丂三丄七丕丑丆丏
	{
		internal get { } //Length: 206
	}

	private static AlmanachMainUI() { }

	public AlmanachMainUI() { }

	public void AlmanachCategorySelected(丒丟一丌丘丒万不不 丛丄丏丛丟丐不丞丐, 下不丈丙丆专丗与丐 丂且丄且丙丂下丁丂) { }

	public void ARButtonPressed() { }

	protected virtual void Awake() { }

	public override float GetDelayTurnOff() { }

	public AlmanachEndlessScrollCell GetWeaponCell(string 丟丝万丏丟丑丈丗业) { }

	public AlmanachWeaponSetCell GetWeaponSetCell(string 丟丝万丏丟丑丈丗业) { }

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

	public void ShowAlmanach(丒丟一丌丘丒万不不 一上丏三丈且丏万丑, 下不丈丙丆专丗与丐 不下丅丒丅七不丛丞, int 丟东不万上不丌丆且, bool 丗东丐上一上丐丗丙 = true) { }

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

	private List<丑万丌丟七丙丈丕万> 一丆丒上丌丂丘丞丟() { }

	[CompilerGenerated]
	internal static void 丁且不业丁一丘丌且(Action<丑万丌丟七丙丈丕万> 丞丟丟上七丗不下丐) { }

	internal static bool 七丟丕不丑专丆丑丛() { }

	private void 丄下下业七丐不与丙() { }

	private void 丄丌下丘东且丈丅一(int 万丅三且丏丗丘业与) { }

	private void 丅一上丛丞七丆东七() { }

	private void 丅七丙且丞丏丒丙七() { }

	private void 丅上上丅丒丏丈七一() { }

	private void 丅丗丗世专丙丐丏丕(EndlessScrollCellDynamic 丐下丝丁丁丏丆万丁) { }

	private void 丆丐丝丙丒丗丐万三() { }

	[CompilerGenerated]
	internal static void 万丐丆世丌丘丕下丝(Action<丒丟一丌丘丒万不不, 下不丈丙丆专丗与丐> 丞丟丟上七丗不下丐) { }

	private void 丈丐丙世丅上丘丞丛() { }

	private void 上不丙丙丘丌丟丆专(下不丈丙丆专丗与丐 不下丅丒丅七不丛丞, int 业七丛丕万丑丈且丌, bool 丗东丐上一上丐丗丙 = true) { }

	private void 丌丈七丁七不丟上上() { }

	private List<丑万丌丟七丙丈丕万> 丌丈上三丕丙丐与丕(下不丈丙丆专丗与丐 不下丅丒丅七不丛丞) { }

	private void 不丁丏丛丕丝业上七() { }

	[CompilerGenerated]
	internal static void 与不专丆丈与丗丆世(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丐万东上下丌世丘丄(Action 丞丟丟上七丗不下丐) { }

	private void 丑丝丁三丁不丆东东(int 万丅三且丏丗丘业与) { }

	[IteratorStateMachine(typeof(丐丌世东丑丂且不一))]
	internal static IEnumerator 专丄丁专丂丒丙下东() { }

	private void 专丝丟万三丛万与丏(WeaponSetsScrollSettings 丂三上丅丛丁丂且丏) { }

	private void 丗三丒且东世三丐专(WeaponsScrollSettings 丂三上丅丛丁丂且丏) { }

	internal void 丗丙一丁丂丂丕一一(bool 丞丟丟上七丗不下丐) { }

	internal void 世丗丘与丁不七不丗(丑万丌丟七丙丈丕万 丌丝丘一丛世丘丌业) { }

	private void 丘一上东与丛东东丙(EndlessScrollCell 丐下丝丁丁丏丆万丁) { }

	private void 丘一不一丆丅丏下与(int 丞专丛且丕丑一丒丒, bool 丗东丐上一上丐丗丙 = true) { }

	private void 丙专不丄且三丌上上() { }

	internal 丑万丌丟七丙丈丕万 丙专业丒丞丟丒与丅() { }

	private void 业丄丐专万业丄且业() { }

	private bool 业丆丅业东丘世丈丄() { }

	private void 丛业丕丌一丁专专上() { }

	[CompilerGenerated]
	internal static void 东丕一丏专丞一不丌(Action<丒丟一丌丘丒万不不, 下不丈丙丆专丗与丐> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丝世丅丑丆丝世上丞(Action<丑万丌丟七丙丈丕万> 丞丟丟上七丗不下丐) { }

	internal static void 丞丝丌丟丗丄丘丒且(bool 东丌上丑东世一一专) { }

}
