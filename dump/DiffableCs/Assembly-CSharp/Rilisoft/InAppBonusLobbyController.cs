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

		internal bool 一丒丅丁丛丛丘丝三() { }

		internal bool 丂且三且丁丕三丞丑(Dictionary<String, Object> b) { }

		internal bool 七丆不丌丑丝丑丝丝() { }

		internal bool 万丐丄七与业丁丈丌(Dictionary<String, Object> b) { }

		internal bool 上一丐上丞不丈丗下(Dictionary<String, Object> bonus) { }

		internal bool 丌丛丒下丛七丗专丟() { }

		internal bool 与丄丝业业丞专且万() { }

		internal InAppBonusLobbyScrollView 与丞下上丘且丁丅丌(KeyValuePair<String, InAppBonusLobbyScrollView> kv) { }

		internal bool 丏万一不丝丌丟丏丞() { }

		internal bool 丒丙上世且丗丞业且(Dictionary<String, Object> bonus) { }

		internal bool 专丛东丝丂下与丁一() { }

		internal bool 丗丑一三丂丅一丌上() { }

		internal bool 丗业丑丙丞丙丟丏上() { }

		internal bool 丙业丅丝业丞三丗世() { }

		internal bool 丞丞丑丕丙业丐东不() { }

	}

	private const string 丅丐丆与丆丆且丝丌; //Field offset: 0x0
	private const string 东丞丁丕丈三一不一; //Field offset: 0x0
	private static int 下一丞丂丏丏丅丂丄; //Field offset: 0x0
	[CompilerGenerated]
	private static InAppBonusLobbyController <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x8
	private readonly Dictionary<String, InAppBonusLobbyButtonView> 丒三三丐丅七专丁丐; //Field offset: 0x20
	private readonly Dictionary<String, InAppBonusLobbyScrollView> 与与丞丐东万丆丟业; //Field offset: 0x28
	private readonly Dictionary<String, InAppBonusLobbyTopView> 丁三丌丝丏世丙丙丘; //Field offset: 0x30
	private 丒东丅丗万丕丛东丏 七丈丝丐丅丂丆下丈; //Field offset: 0x38
	private 丙世业一下且丕丁丙 丙世上下丐丆与丝不; //Field offset: 0x40
	private 丒东丅丗万丕丛东丏 丁丗丛三万丞丞且七; //Field offset: 0x48
	private 丒东丅丗万丕丛东丏 丌七丁万业业丑丐万; //Field offset: 0x50
	private 丒东丅丗万丕丛东丏 丞丞丙万不丑丕丄丟; //Field offset: 0x58
	private 丒东丅丗万丕丛东丏 丑丛丞丞下与七丙丗; //Field offset: 0x60
	private 丒东丅丗万丕丛东丏 丞丑不万丐且三专不; //Field offset: 0x68
	private 丒东丅丗万丕丛东丏 专与丌丆丐且下丐上; //Field offset: 0x70
	private 丒东丅丗万丕丛东丏 丕丞丈丞丒丙三丝丙; //Field offset: 0x78
	private 丘丂丒丛丅丕丏与丕 丗业丁丛丑丌丌三丂; //Field offset: 0x80
	private 丒东丅丗万丕丛东丏 丙上丒业不丈丈丑一; //Field offset: 0x88
	private 且丙世丙丂丛上丈与 丗丈丁丘世七东下三; //Field offset: 0x90
	private 且丄世不丝三一万丞 丞丄丌丏丏七丂丌万; //Field offset: 0x98
	private List<Dictionary`2<String, Object>> 丁丅不专世丆下丞万; //Field offset: 0xA0
	[SerializeField]
	private UICenterOnChild _centerOnChild; //Field offset: 0xA8
	private bool 丛万丂丅七万丞丄上; //Field offset: 0xB0
	[SerializeField]
	private GameObject _frameObj; //Field offset: 0xB8
	[SerializeField]
	private List<GameEventPlayerGot> _gotNotifications; //Field offset: 0xC0
	private bool 丐丘丑丝一丆世三丏; //Field offset: 0xC8
	[Header("[ left grid settings ]")]
	[SerializeField]
	private PrefabHandler _leftButtonViewPrefabHandler; //Field offset: 0xD0
	[SerializeField]
	private BasicGrid _leftGrid; //Field offset: 0xD8
	private float 丘上丁丁丛丂丏丁丄; //Field offset: 0xE0
	private float 业丛上丝且东丑丘丏; //Field offset: 0xE4
	private float 丕丞与丝不三丝与世; //Field offset: 0xE8
	[SerializeField]
	private float _rotateDelay; //Field offset: 0xEC
	private float 丄丘下丕上丂七丌丗; //Field offset: 0xF0
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0xF8
	private Vector3 一丕七丘丄丘丂丑不; //Field offset: 0x100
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
	private bool 丕丒东专丑世丁丗万; //Field offset: 0x130
	[CompilerGenerated]
	private EventHandler<丄七东丙丆上丈业三> 且与与丁且业与业丕; //Field offset: 0x138

	internal event EventHandler<丄七东丙丆上丈业三> 且与与丁且业与业丕
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	public bool 丌丏不上丐世丅丏丝
	{
		 get { } //Length: 8
		 set { } //Length: 1313
	}

	public bool 丏丏丑下下业专丙丑
	{
		 get { } //Length: 100
	}

	internal static InAppBonusLobbyController 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal float 丑丘一丈世丗丐丈丟
	{
		internal get { } //Length: 9
	}

	public InAppBonusLobbyController() { }

	private void Awake() { }

	public void Click() { }

	public bool get_CanShowEventNotification() { }

	public bool get_Enabled() { }

	public Transform GetOfferButtonPositionByOfferId(string 丁丗业丑丗万东丁丙) { }

	public InAppBonusLobbyViewBase GetScrollViewForEvent(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟) { }

	public InAppBonusLobbyViewBase GetTopViewForEvent(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void set_Enabled(bool 丞丟丙丅下万丒丙七) { }

	public void ShowAsTryGun(BonusData 丄丝丁业且丙丛丈丐) { }

	private void Start() { }

	private void Update() { }

	internal static void 一丒丗且丁丒一东世() { }

	private void 丁丈丆丁且丅专丛丑() { }

	private void 丁不丅丟丒丑丐七三(IEnumerable<Dictionary`2<String, Object>> 丘上与业丆七业丌不) { }

	[CompilerGenerated]
	internal void 七丛丁且丈丄丏丐七(EventHandler<丄七东丙丆上丈业三> 丞丟丙丅下万丒丙七) { }

	private void 上丁上丂丛下丞丄丐() { }

	private static int 上专一丏不丘下丕丏(Dictionary<String, Object> 一一业丏万三丟丆不, Dictionary<String, Object> 丙丒丂丆丛专丟丟专) { }

	internal OfferModule 上且丒丘丗丛不且丆() { }

	private void 丌丂东丆上万丙丛丂() { }

	[CompilerGenerated]
	internal static InAppBonusLobbyController 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(InAppBonusLobbyController 丞丟丙丅下万丒丙七) { }

	private static int 专上丆专丄与丅丕丗(Dictionary<String, Object> 一一业丏万三丟丆不, Dictionary<String, Object> 丙丒丂丆丛专丟丟专) { }

	private void 丗丕与丕丞丁与丏七(InAppBonusLobbyScrollView 丕丗丈丗丛丌且丒丆) { }

	private void 且三丈世丕丗丑丛丙(List<Dictionary`2<String, Object>> 丘上与业丆七业丌不) { }

	private void 丙不下丗丈且丞下上(List<Dictionary`2<String, Object>> 丘上与业丆七业丌不) { }

	private static int 丙业丈不丂丟丌丌专(string 不丘东丁且专七且丅) { }

	private List<Dictionary`2<String, Object>> 业一丟丞一丗丂丑丟() { }

	[CompilerGenerated]
	internal void 丝专丟丐上不丌下一(EventHandler<丄七东丙丆上丈业三> 丞丟丙丅下万丒丙七) { }

	private static void 丝丙丅丆丕不与专且(List<Dictionary`2<String, Object>> 上丗丝万七丅丏万且, int 丁业七万东东与丛丁) { }

	internal float 丞丂三丌上万丌丆上() { }

	private static int 丞丘三丟上上丌丆丆(string 不丘东丁且专七且丅) { }

	private void 丟丐丟上与与丂专丙() { }

}
