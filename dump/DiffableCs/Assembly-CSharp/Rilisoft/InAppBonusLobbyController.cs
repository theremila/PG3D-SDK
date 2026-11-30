namespace Rilisoft;

public class InAppBonusLobbyController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__51_0; //Field offset: 0x8
		public static Func<Dictionary`2<String, Object>, Boolean> <>9__64_0; //Field offset: 0x10
		public static Func<Dictionary`2<String, Object>, Boolean> <>9__70_0; //Field offset: 0x18
		public static Func<Dictionary`2<String, Object>, Boolean> <>9__72_0; //Field offset: 0x20
		public static Func<Dictionary`2<String, Object>, Boolean> <>9__73_0; //Field offset: 0x28
		public static Func<KeyValuePair`2<String, InAppBonusLobbyScrollView>, InAppBonusLobbyScrollView> <>9__76_0; //Field offset: 0x30
		public static Func<Boolean> <>9__79_0; //Field offset: 0x38
		public static Func<Boolean> <>9__79_1; //Field offset: 0x40
		public static Func<Boolean> <>9__79_2; //Field offset: 0x48
		public static Func<Boolean> <>9__79_3; //Field offset: 0x50
		public static Func<Boolean> <>9__79_4; //Field offset: 0x58
		public static Func<Boolean> <>9__79_5; //Field offset: 0x60
		public static Func<Boolean> <>9__79_6; //Field offset: 0x68
		public static Func<Boolean> <>9__79_7; //Field offset: 0x70
		public static Func<Boolean> <>9__79_8; //Field offset: 0x78

		private static <>c() { }

		public <>c() { }

		internal InAppBonusLobbyScrollView 丁上不丆丏丒七丈万(KeyValuePair<String, InAppBonusLobbyScrollView> kv) { }

		internal bool 丁专万七上丁丗不丘(Dictionary<String, Object> bonus) { }

		internal bool 丂丈七且丂东且丗业() { }

		internal bool 丆丂丑与专丁丌丟下() { }

		internal bool 万丈世丈万业七与世() { }

		internal bool 丌业七且丐专丕与丆(Dictionary<String, Object> b) { }

		internal bool 丏丄丌丕丒丒丞万丟(Dictionary<String, Object> b) { }

		internal bool 丏丙一七上下且与上() { }

		internal bool 专东丂丏丄一丟与不() { }

		internal bool 且丏专业世丌与下丞() { }

		internal bool 世世丒丐丙不丅丛不() { }

		internal bool 业丐丈丒一且万丟丈() { }

		internal bool 东丌与丞丏丈上丞丒() { }

		internal bool 丝世万丅丛与丒不丞() { }

		internal bool 丟下三专下下丏丗东(Dictionary<String, Object> bonus) { }

	}

	private const string 东丆上丐下东丕丈丌; //Field offset: 0x0
	private const string 东丆东丑丗与丛丏丁; //Field offset: 0x0
	private static int 东专丂上一一下丒丞; //Field offset: 0x0
	[CompilerGenerated]
	private static InAppBonusLobbyController <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x8
	private readonly Dictionary<String, InAppBonusLobbyButtonView> 丑丆与且丁丌不丁丙; //Field offset: 0x20
	private readonly Dictionary<String, InAppBonusLobbyScrollView> 与丅丙丌丆丘与丄与; //Field offset: 0x28
	private readonly Dictionary<String, InAppBonusLobbyTopView> 七丄丘丕丝丞世上丑; //Field offset: 0x30
	private 丁专丒丅丈世世上上 三丁丆与丝且三上丟; //Field offset: 0x38
	private 三丅丘业丕丐世下世 丑万三丆丄七东丐世; //Field offset: 0x40
	private 丁专丒丅丈世世上上 丞东丑七七丝业丈丑; //Field offset: 0x48
	private 丁专丒丅丈世世上上 世丗丞且丟丏专丞丈; //Field offset: 0x50
	private 丁专丒丅丈世世上上 丛丄丅丗丝丂东丛上; //Field offset: 0x58
	private 丁专丒丅丈世世上上 丞丟丟东业七丟一不; //Field offset: 0x60
	private 丁专丒丅丈世世上上 与丗丐业丗丌专与与; //Field offset: 0x68
	private 丁专丒丅丈世世上上 丑丟一七世且丛丟与; //Field offset: 0x70
	private 丁专丒丅丈世世上上 世丅丄东丏丑丐丒丞; //Field offset: 0x78
	private 专丙丁丗世丑万丏业 上丛专业专丄与丘丄; //Field offset: 0x80
	private 丁专丒丅丈世世上上 丞丁与三上丞丆不丞; //Field offset: 0x88
	private 丟一业三丞业不丘丕 与丐丁世丕专万丝与; //Field offset: 0x90
	private 三不丁七丌丗专丁丒 丐丒丆丁且丒丕专与; //Field offset: 0x98
	private List<Dictionary`2<String, Object>> 丞专丙丕一丝三丌丗; //Field offset: 0xA0
	[SerializeField]
	private UICenterOnChild _centerOnChild; //Field offset: 0xA8
	private bool 上丟丅丅且丛丏东且; //Field offset: 0xB0
	[SerializeField]
	private GameObject _frameObj; //Field offset: 0xB8
	[SerializeField]
	private List<GameEventPlayerGot> _gotNotifications; //Field offset: 0xC0
	private bool 丟丙上丅丌丌丅丘丙; //Field offset: 0xC8
	[Header("[ left grid settings ]")]
	[SerializeField]
	private PrefabHandler _leftButtonViewPrefabHandler; //Field offset: 0xD0
	[SerializeField]
	private BasicGrid _leftGrid; //Field offset: 0xD8
	private float 丅与丁丒丐与一丆下; //Field offset: 0xE0
	private float 丟上丌丙丆与不万丛; //Field offset: 0xE4
	private float 七丙丛一丌丕一丐丝; //Field offset: 0xE8
	[SerializeField]
	private float _rotateDelay; //Field offset: 0xEC
	private float 且丂丙丂万丛丑丏丈; //Field offset: 0xF0
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0xF8
	private Vector3 一七七丙丌丘一丈丗; //Field offset: 0x100
	[Header("[ scroll settings ]")]
	[SerializeField]
	private PrefabHandler _scrollViewPrefabHandler; //Field offset: 0x110
	[SerializeField]
	private UIWrapContent _scrollViewsRoot; //Field offset: 0x118
	[Header("[ top grid settings ]")]
	[SerializeField]
	private PrefabHandler _topButtonViewPrefabHandler; //Field offset: 0x120
	[SerializeField]
	private BasicGrid _topGrid; //Field offset: 0x128
	private bool 丑丝丗丞丄一丌丟专; //Field offset: 0x130
	[CompilerGenerated]
	private EventHandler<丙下丘下上丞丗丐丆> 丘丛丘丗上专丘七丒; //Field offset: 0x138

	internal event EventHandler<丙下丘下上丞丗丐丆> 丘丛丘丗上专丘七丒
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	public bool 下丙下丑丛丕东丏丂
	{
		 get { } //Length: 100
	}

	public bool 与丘丝上丈丕丐丌且
	{
		 get { } //Length: 8
		 set { } //Length: 1313
	}

	internal static InAppBonusLobbyController 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal float 丕业丈丑丆业且丄万
	{
		internal get { } //Length: 9
	}

	public InAppBonusLobbyController() { }

	private void Awake() { }

	public void Click() { }

	public bool get_CanShowEventNotification() { }

	public bool get_Enabled() { }

	public Transform GetOfferButtonPositionByOfferId(string 与丗下丗丑丏世与丏) { }

	public InAppBonusLobbyViewBase GetScrollViewForEvent(丘丌丑专七专七世丈 丘下丘丘一上丌且丕) { }

	public InAppBonusLobbyViewBase GetTopViewForEvent(丘丌丑专七专七世丈 丘下丘丘一上丌且丕) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void set_Enabled(bool 丞丟丟上七丗不下丐) { }

	public void ShowAsTryGun(BonusData 丂丘丙丏世丟丂丅丕) { }

	private void Start() { }

	private void Update() { }

	private static int 一丄丕丈丁上丟三三(Dictionary<String, Object> 丅且丗世丕丒丕业丆, Dictionary<String, Object> 一丆丐丗丈丗丂一与) { }

	internal static void 丄丝丄专丅与一丛丐() { }

	private void 丅且丒丁丐丑七专不() { }

	internal OfferModule 丈上丟丞且三七丌丏() { }

	private void 丈丏丘业丒一下丛东() { }

	private void 三专丄七丐丄丏丙丗(InAppBonusLobbyScrollView 业一万丙七世与丛丟) { }

	private void 上丛丌丌且与世丑丟() { }

	private void 下丅丞丈丒丏丄丂丁(List<Dictionary`2<String, Object>> 丒丗东丁下丘七丑一) { }

	internal float 丌且丄丁丅丂丞丆丛() { }

	[CompilerGenerated]
	internal void 不丘丘丑丗丁丛丈与(EventHandler<丙下丘下上丞丗丐丆> 丞丟丟上七丗不下丐) { }

	private static int 不丞丑丂业丑专七丄(string 七丞丌丛丛丟且万丐) { }

	private void 丏万丗丒丑一七与丙(IEnumerable<Dictionary`2<String, Object>> 丒丗东丁下丘七丑一) { }

	private static int 丐丙丆万一丞丄上世(string 七丞丌丛丛丟且万丐) { }

	private List<Dictionary`2<String, Object>> 丐丞丁与世丄不丌丒() { }

	[CompilerGenerated]
	internal static InAppBonusLobbyController 丑下与丕一丈丅丁丛() { }

	private void 丑丑丆三专丏上业丈(List<Dictionary`2<String, Object>> 丒丗东丁下丘七丑一) { }

	private static void 丗与丙丟且丈丂丙丗(List<Dictionary`2<String, Object>> 丗不专下丒丗丞丝丄, int 丛且七业丛丏万世丈) { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(InAppBonusLobbyController 丞丟丟上七丗不下丐) { }

	private static int 丘七丘万与一万丆世(Dictionary<String, Object> 丅且丗世丕丒丕业丆, Dictionary<String, Object> 一丆丐丗丈丗丂一与) { }

	[CompilerGenerated]
	internal void 东万东丛且丟丄下上(EventHandler<丙下丘下上丞丗丐丆> 丞丟丟上七丗不下丐) { }

	private void 丟七世丌三丛且丘世() { }

}
