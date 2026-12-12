namespace Rilisoft;

internal abstract class AbstractGameEventGui : MonoBehaviour, 丝一丐丛丂丝丒丑丒<丝丒七不丟丄丕下丄>, 一七丒丗丄丈世丙与<丝丒七不丟丄丕下丄>, 丛丘不丐丑丆丒专下, 丐万丈丝丆上丈丈与, 丅上丗丝且丄万丑丘, 丞且世东丟世万丒东
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemData, 上丕丂业丈丐七丆上> <>9__59_0; //Field offset: 0x8
		public static Func<GameEventItemData, 上丕丂业丈丐七丆上> <>9__59_1; //Field offset: 0x10
		public static Func<GameEventItemContainer, IEnumerable`1<GameEventItem>> <>9__60_1; //Field offset: 0x18
		public static Func<GameEventItem, Boolean> <>9__60_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 七上丛下丛丗丆与丁(GameEventItem it) { }

		internal 上丕丂业丈丐七丆上 万与丂丑丗不丒丝丅(GameEventItemData it) { }

		internal IEnumerable<GameEventItem> 丒丕专丒七丑专丘丙(GameEventItemContainer container) { }

		internal 上丕丂业丈丐七丆上 丗丞上且丄丑丙丙丅(GameEventItemData it) { }

	}

	[CompilerGenerated]
	private sealed class 丄丌丁丝丟不不业丆
	{
		public 丙丁丁丗丌丗丁丘丝 chest; //Field offset: 0x10
		public Func<GameEventItemData, 上丕丂业丈丐七丆上> itemOf; //Field offset: 0x18
		public Func<GameEventItem, 上丕丂业丈丐七丆上> <>9__3; //Field offset: 0x20

		public 丄丌丁丝丟不不业丆() { }

		internal 上丕丂业丈丐七丆上 丗丂丂丕上业丑丕丁(GameEventItem it) { }

		internal bool 丞丈下不丘丟丙业丒(丙丁丁丗丌丗丁丘丝 c) { }

	}

	[CompilerGenerated]
	private sealed class 丈业业丞且丛丏丌丒
	{
		public GameEventItem item; //Field offset: 0x10

		public 丈业业丞且丛丏丌丒() { }

		internal bool 丅丆丂丈丏丟丌业丐(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 丗上丟丒丒下丈丞上(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丌丗七丗丒三东万一
	{
		public GameEventItem item; //Field offset: 0x10

		public 丌丗七丗丒三东万一() { }

		internal bool 不丝丁丞丏丒万丕七(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 丗业丅东丂万丏丕下(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 世丂上丂东且世一丁
	{
		public GameEventItem droppedItem; //Field offset: 0x10

		public 世丂上丂东且世一丁() { }

		internal bool 不丝丁丞丏丒万丕七(且丄丅丑丟丂一丅丆 it) { }

	}

	internal static Nullable<Vector3> 丒丞丑丐丙业丘丑丁; //Field offset: 0x0
	internal static int 丙丐丄丆丁丂丆七丈; //Field offset: 0x10
	[CompilerGenerated]
	private static AbstractGameEventGui <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static DroppedItemData <东七万专丗上丆三丂>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<丈世丌丄专丐万丌丏> 丙东丑丛世与一丈丒; //Field offset: 0x28
	[SerializeField]
	private SubscribeToBloggerBanner subscribeToBloggerBanner; //Field offset: 0x20
	public GameEventEndingBanner GameEventEndingBanner; //Field offset: 0x28
	private List<DroppedItemData> 万丕三丄专丌与丛一; //Field offset: 0x30
	private WindowAnimator 丄专丂不丂七万丝丒; //Field offset: 0x38
	private ConnectionControl 世东丒丟万丅丑丆丆; //Field offset: 0x40
	[CompilerGenerated]
	private 丝丒七不丟丄丕下丄 <三丛上万丗丆专与七>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Action<丈世丌丄专丐万丌丏> 丅三七丏上丂不与丙; //Field offset: 0x50
	private UIPanel 东世世下丛丙一丐丐; //Field offset: 0x58
	private UIPanel 与丛丆丌与丞丂丗丐; //Field offset: 0x60
	private GameEventBuyCurrencyView 丌丟丆丙一丂丗下丆; //Field offset: 0x68
	[SerializeField]
	protected GameObject _purchaseTouchBlocker; //Field offset: 0x70
	[SerializeField]
	protected GameObject _invisibleTouchBlocker; //Field offset: 0x78
	[SerializeField]
	protected AudioClip _buySpinClip; //Field offset: 0x80
	private List<GameEventPlayerGot> 与三东丞丅丛下世一; //Field offset: 0x88

	public override event Action<丈世丌丄专丐万丌丏> 丅三七丏上丂不与丙
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public static event Action<丈世丌丄专丐万丌丏> 丙东丑丛世与一丈丒
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	protected GameEventBuyCurrencyView 丆丅业上东丂业下丞
	{
		 get { } //Length: 231
	}

	internal bool 万丑丏丌丁丁丟丈丈
	{
		internal get { } //Length: 140
	}

	internal static DroppedItemData 丐丏一丞丒与专丗丕
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal static AbstractGameEventGui 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal bool 世业且上丞丆丑丝丏
	{
		internal get { } //Length: 140
	}

	public static bool 丙丌丟丑不与丁上丐
	{
		 get { } //Length: 538
	}

	public 丝丒七不丟丄丕下丄 东三丕东丟万世专丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected List<GameEventPlayerGot> 丝七丝丏丂丒丆上下
	{
		 get { } //Length: 146
	}

	public override bool 丝丈丌丞一丆下丄丑
	{
		 get { } //Length: 7
	}

	protected AbstractGameEventGui() { }

	[CompilerGenerated]
	public static void add_OnGuiVisibilityChanged(Action<丈世丌丄专丐万丌丏> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void add_OnVisibilityChanged(Action<丈世丌丄专丐万丌丏> 丞丟丙丅下万丒丙七) { }

	protected override void Awake() { }

	internal override void BackRequest() { }

	public override bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public 丝丒七不丟丄丕下丄 get_Context() { }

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
	public static void remove_OnGuiVisibilityChanged(Action<丈世丌丄专丐万丌丏> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void remove_OnVisibilityChanged(Action<丈世丌丄专丐万丌丏> 丞丟丙丅下万丒丙七) { }

	public override void SetContext(丝丒七不丟丄丕下丄 丁丝七丟丅丑丁丛丌) { }

	public override void ShowBuyCurrencyGui(string 丕丑丂丛业丅东丐丙) { }

	public abstract void ShowWindow(丝丒七不丟丄丕下丄 丁丝七丟丅丑丁丛丌 = null) { }

	public abstract void Spin(int 一丐丘丅丛丑丆丈丞) { }

	protected override void Start() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_GoBattle() { }

	public void U_ShowBank() { }

	protected override void Update() { }

	[CompilerGenerated]
	private void 一丆丘与不丌万丈东() { }

	[CompilerGenerated]
	protected void 丁丘丈丝丐丗下七丕(丝丒七不丟丄丕下丄 丞丟丙丅下万丒丙七) { }

	protected override void 丂丁上且丙专丌丂丌(bool 丌丞丏丕业丏丂上上, 一下下下与丈丅业七 下上专丟专丐丅丅丐) { }

	private static GameEventItem 丅丒丞丅丄世不下东(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, Dictionary<String, Object> 丙与三丗业三一丌丈, out bool 丛丝万与丅下丘丘丒) { }

	private static GameEventItem 丅丒丞丅丄世不下东(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, Dictionary<String, Object> 丙与三丗业三一丌丈, Func<GameEventItemData, 上丕丂业丈丐七丆上> 七丐不丕丕丙丁与一) { }

	protected List<DroppedItemData> 丈丄丑东业丟丌上丅(List<GameEventItem> 与万丒东东丗丕下丑, bool 丆万丘世丆上丏一丒) { }

	internal static List<DroppedItemData> 丈丄丑东业丟丌上丅(int 一丐丘丅丛丑丆丈丞, bool 丕七丗丆世三丝丆丗, 丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, bool 丟丈丞世且一下上丘) { }

	private void 三且与万三与丕专丄() { }

	private static void 三东丌丗且丝丘丞丙(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, List<DroppedItemData> 丟不丑丐下丏丂丝不) { }

	private void 三丞万丌丆丗丌丑丒(bool 东七七丙世不丙丑丗) { }

	private void 上丆丕与下丘上丛专() { }

	[CompilerGenerated]
	internal static AbstractGameEventGui 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(AbstractGameEventGui 丞丟丙丅下万丒丙七) { }

	internal static void 与丒万下丛丞丝且世() { }

	protected bool 与丒丘丙丐专丁三丝(int 一丐丘丅丛丑丆丈丞) { }

	private void 丏丗丂丂丟丙丌丄且() { }

	[CompilerGenerated]
	private void 丏丝丘丙世与丐丘三() { }

	internal bool 丐丆万丟丈东丙丙丗() { }

	protected List<GameEventPlayerGot> 丒丄一世丂且业丗东() { }

	[CompilerGenerated]
	internal static DroppedItemData 丒不三丘丝世丒不专() { }

	internal static List<DroppedItemData> 专丙一一丙丒世丄丁(且丐丟丕丕万世丄丂 丛丁丐丈不下丑丈丈, 丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, bool 丟丈丞世且一下上丘) { }

	internal bool 丗丙下不一不世七丁() { }

	private void 且丟丙丁丗丏与七丒() { }

	internal void 世丘专三丟丝丈不丄() { }

	internal override void 业丛丒丂东万东丈丏(object 丞一专下丝业丐下丒) { }

	private void 丛世丏不三丛丟丕丗(GameCurrencyData 丙丌丟丙且丙下丟丆) { }

	private void 东且丝与下丏下丛且() { }

	[CompilerGenerated]
	private static void 东丕且一丄世丒世丟(DroppedItemData 丞丟丙丅下万丒丙七) { }

	protected GameEventBuyCurrencyView 丞丁丙丆七丙丙上三() { }

}
