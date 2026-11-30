namespace Rilisoft;

internal abstract class AbstractGameEventGui : MonoBehaviour, 丑上世丏下丟丏三丄<丘丌丑专七专七世丈>, 丗丈丟东丝丑与万丂<丘丌丑专七专七世丈>, 丙且丐不丙丐专世丐, 丐丅业丐三丛与东丕, 东且丐万丒不丛丘丅, 三一丈七东丆丙丟丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemData, 丂七丙丟丛东丄丑丑> <>9__59_0; //Field offset: 0x8
		public static Func<GameEventItemData, 丂七丙丟丛东丄丑丑> <>9__59_1; //Field offset: 0x10
		public static Func<GameEventItemContainer, IEnumerable`1<GameEventItem>> <>9__60_1; //Field offset: 0x18
		public static Func<GameEventItem, Boolean> <>9__60_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<GameEventItem> 丂丞丕万丁下丛一与(GameEventItemContainer container) { }

		internal 丂七丙丟丛东丄丑丑 不丄万丐丝不丒丝丏(GameEventItemData it) { }

		internal bool 丕丈丐世与丑丄下丐(GameEventItem it) { }

		internal 丂七丙丟丛东丄丑丑 丛且丌七丂下丒丆与(GameEventItemData it) { }

	}

	[CompilerGenerated]
	private sealed class 万丒丆万丈丅一下丑
	{
		public GameEventItem item; //Field offset: 0x10

		public 万丒丆万丈丅一下丑() { }

		internal bool 丌业三业万丏专丐三(上上世丏丟丁丝一三 c) { }

		internal bool 与丌丂与丛万丅且不(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丈丘专一丏丝不专三
	{
		public GameEventItem item; //Field offset: 0x10

		public 丈丘专一丏丝不专三() { }

		internal bool 下丈丞丑丁东丕世丁(上上世丏丟丁丝一三 c) { }

		internal bool 丑世与三丟丕丁且丛(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丏下丁世东丐万丗东
	{
		public GameEventItem droppedItem; //Field offset: 0x10

		public 丏下丁世东丐万丗东() { }

		internal bool 下丈丞丑丁东丕世丁(丗丟丈万丒丝丙丐丅 it) { }

	}

	[CompilerGenerated]
	private sealed class 专东一东七丝丟丄丘
	{
		public 上上世丏丟丁丝一三 chest; //Field offset: 0x10
		public Func<GameEventItemData, 丂七丙丟丛东丄丑丑> itemOf; //Field offset: 0x18
		public Func<GameEventItem, 丂七丙丟丛东丄丑丑> <>9__3; //Field offset: 0x20

		public 专东一东七丝丟丄丘() { }

		internal 丂七丙丟丛东丄丑丑 丑万东一一丅丝丆与(GameEventItem it) { }

		internal bool 丟丒一丏丏丒丙一且(上上世丏丟丁丝一三 c) { }

	}

	internal static Nullable<Vector3> 丒东上下三丛不丛丟; //Field offset: 0x0
	internal static int 世丝一世东上万丄与; //Field offset: 0x10
	[CompilerGenerated]
	private static AbstractGameEventGui <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static DroppedItemData <丒与丑东丘丒丘丑丙>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<丕业丅丛丒丙不丕世> 丆丈与丝世丈丒丅丞; //Field offset: 0x28
	[SerializeField]
	private SubscribeToBloggerBanner subscribeToBloggerBanner; //Field offset: 0x20
	public GameEventEndingBanner GameEventEndingBanner; //Field offset: 0x28
	private List<DroppedItemData> 世丘丏丕丐丁丑三丕; //Field offset: 0x30
	private WindowAnimator 专七丟世不丄丂丌万; //Field offset: 0x38
	private ConnectionControl 丑三丄三丘与丗世业; //Field offset: 0x40
	[CompilerGenerated]
	private 丘丌丑专七专七世丈 <与丌丄专东业上丐丑>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Action<丕业丅丛丒丙不丕世> 万丝一丘三下万丐丟; //Field offset: 0x50
	private UIPanel 丕丁丟丐下丈丐丐丞; //Field offset: 0x58
	private UIPanel 三丄上丁丛七丝丄丛; //Field offset: 0x60
	private GameEventBuyCurrencyView 东丙一丙丟不世七丒; //Field offset: 0x68
	[SerializeField]
	protected GameObject _purchaseTouchBlocker; //Field offset: 0x70
	[SerializeField]
	protected GameObject _invisibleTouchBlocker; //Field offset: 0x78
	[SerializeField]
	protected AudioClip _buySpinClip; //Field offset: 0x80
	private List<GameEventPlayerGot> 丂不丏丂丈丏世丈丂; //Field offset: 0x88

	public static event Action<丕业丅丛丒丙不丕世> 丆丈与丝世丈丒丅丞
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	public override event Action<丕业丅丛丒丙不丕世> 万丝一丘三下万丐丟
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal static DroppedItemData 丂丌丐丗丏东与丂丄
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	public override bool 七丆丐丂一业丁与上
	{
		 get { } //Length: 7
	}

	protected List<GameEventPlayerGot> 七丙丂丅丞世业丏丂
	{
		 get { } //Length: 146
	}

	public static bool 丄丘丄丈一下专丕丕
	{
		 get { } //Length: 538
	}

	internal bool 万丝丕丈专丙丂与丂
	{
		internal get { } //Length: 140
	}

	public 丘丌丑专七专七世丈 与丐七与下丞丘丘丐
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal static AbstractGameEventGui 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal bool 丙丏与丏丄丝丕业不
	{
		internal get { } //Length: 140
	}

	protected GameEventBuyCurrencyView 丝不丅丟丑上丅丕万
	{
		 get { } //Length: 231
	}

	protected AbstractGameEventGui() { }

	[CompilerGenerated]
	public static void add_OnGuiVisibilityChanged(Action<丕业丅丛丒丙不丕世> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void add_OnVisibilityChanged(Action<丕业丅丛丒丙不丕世> 丞丟丟上七丗不下丐) { }

	protected override void Awake() { }

	internal override void BackRequest() { }

	public override bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public 丘丌丑专七专七世丈 get_Context() { }

	public static bool get_InterfaceEnabled() { }

	public override float GetDelayTurnOff() { }

	public abstract void HideWindow() { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	public override void Kill() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	public static void remove_OnGuiVisibilityChanged(Action<丕业丅丛丒丙不丕世> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void remove_OnVisibilityChanged(Action<丕业丅丛丒丙不丕世> 丞丟丟上七丗不下丐) { }

	public override void SetContext(丘丌丑专七专七世丈 丁与丆丞且丄七下与) { }

	public override void ShowBuyCurrencyGui(string 丞东丙丄丑丈专丝丆) { }

	public abstract void ShowWindow(丘丌丑专七专七世丈 丁与丆丞且丄七下与 = null) { }

	public abstract void Spin(int 东不丅丞丞一与丗一) { }

	protected override void Start() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_GoBattle() { }

	public void U_ShowBank() { }

	protected override void Update() { }

	[CompilerGenerated]
	private void 一丆下与下丌丒丏丟() { }

	internal void 一丈七丌东丗上丘丛() { }

	private static GameEventItem 丁一丟丟专东丆丈丌(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, Dictionary<String, Object> 丆与丑丞东丆丙丆不, Func<GameEventItemData, 丂七丙丟丛东丄丑丑> 丌不丛一专丝丄丞与) { }

	private static GameEventItem 丁一丟丟专东丆丈丌(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, Dictionary<String, Object> 丆与丑丞东丆丙丆不, out bool 丁丘世丈业丒丂丂不) { }

	[CompilerGenerated]
	protected void 丁丐七丂丄丌与不丒(丘丌丑专七专七世丈 丞丟丟上七丗不下丐) { }

	private void 丅上上丅丒丏丈七一() { }

	private void 丆世一东万丅三专世() { }

	protected GameEventBuyCurrencyView 上丂丒丄丌万上丁丘() { }

	private static void 丌丑三丑专丄三三丕(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, List<DroppedItemData> 业上丑万丄丒丌东丈) { }

	protected bool 与丟丙丅专三丒丏丅(int 东不丅丞丞一与丗一) { }

	protected List<DroppedItemData> 丏丂三丄丌三丗丄丘(List<GameEventItem> 丌丆东丒万丝业丛丘, bool 丄丅不不一三丏丒丞) { }

	internal static List<DroppedItemData> 丏丂三丄丌三丗丄丘(int 东不丅丞丞一与丗一, bool 七万丙丏世三丂丄且, 丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, bool 丐与丈丑与丒丆丗世) { }

	internal static List<DroppedItemData> 丐丐业丙丌丏且一丛(丗丏丑丌业不业丅丛 丐丈丗丗丟丟三丅丌, 丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, bool 丐与丈丑与丒丆丗世) { }

	[CompilerGenerated]
	private void 丑七丐丟业丒丅丞业() { }

	protected override void 丑丆世丒丝丙业丘丄(bool 世丝丞东七三丒丑且, 丌万专上丅丛丑东丝 丗丏万丝丟丝丄下丑) { }

	[CompilerGenerated]
	internal static AbstractGameEventGui 丑下与丕一丈丅丁丛() { }

	private void 丒丐丑世丂上下丐上() { }

	internal override void 丒丙丘丐丄丝东丄业(object 世丑丆世丁丌七与专) { }

	internal bool 丗万丘万丙丏丟丌上() { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(AbstractGameEventGui 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static DroppedItemData 丗东丝丒丞丙丏丌丑() { }

	private void 且丁丈世专丅不丙丛(GameCurrencyData 三丘下三丕丐七东丆) { }

	[CompilerGenerated]
	private static void 丕下丟丒丙丌七一丙(DroppedItemData 丞丟丟上七丗不下丐) { }

	private void 丕业丆丞丈丑东丞丐() { }

	private void 世丁丈东业丗上丒东(bool 东丌上丑东世一一专) { }

	protected List<GameEventPlayerGot> 业业丂万丕且万一丄() { }

	internal bool 丝三世丘丕下专丈万() { }

	private void 丟上丟上丛丑业专丙() { }

	internal static void 丟丞一上丁丈且丄业() { }

}
