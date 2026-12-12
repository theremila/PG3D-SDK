//Type is in global namespace

internal sealed class GMHTournamentPodiumView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丞丟丛丗丛丝丅专丈, Boolean> <>9__55_0; //Field offset: 0x8
		public static Func<丞丟丛丗丛丝丅专丈, String> <>9__55_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 丅丐世丟丙丅丂上七(丞丟丛丗丛丝丅专丈 e) { }

		internal bool 丝东丐七丌丏三三且(丞丟丛丗丛丝丅专丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丅丘丆丒丏丟丁七且
	{
		public RaycastHit hit; //Field offset: 0x10

		public 丅丘丆丒丏丟丁七且() { }

		internal bool 丞万世丞三丛且丄丘(东丝丑丂丞丝丙世丂 l) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丟上东丈东且丒
	{
		public GMHTournamentPodiumView <>4__this; //Field offset: 0x10
		public 东丝丑丂丞丝丙世丂 leader; //Field offset: 0x18

		public 丌丐丟上东丈东且丒() { }

		internal void 丒丑三丗丌丕万丗不(GameObject _) { }

	}

	[CompilerGenerated]
	private sealed class 且丞丙丅丌丑丞丙丏
	{
		public HashSet<String> ids; //Field offset: 0x10
		public Func<String, Boolean> <>9__2; //Field offset: 0x18

		public 且丞丙丅丌丑丞丙丏() { }

		internal bool 丒丗下丛丅丈丈世业(string id) { }

	}

	private sealed class 东丝丑丂丞丝丙世丂
	{
		internal GameObject 丒丌丕丕世丁丙丛丐; //Field offset: 0x10
		internal CharacterView 丟七且丛丘一丞不三; //Field offset: 0x18
		internal Collider 东丌东丘丂丈丕丐丆; //Field offset: 0x20
		[CanBeNull]
		internal UILabel 下上一一丞丒丏丞下; //Field offset: 0x28
		[CanBeNull]
		internal GameObject 丛丝下丁三丅丙丅万; //Field offset: 0x30
		[CanBeNull]
		internal UISprite 丌丟七上丈丌且丂丑; //Field offset: 0x38
		[CanBeNull]
		internal UIKitPriceBadgeApplier 丐丆丘丟上下丂丂丑; //Field offset: 0x40
		[CanBeNull]
		internal UISprite 丙与下业业与业丅丏; //Field offset: 0x48
		[CanBeNull]
		internal Renderer[] 丅丑丂丏丅业世且世; //Field offset: 0x50
		[CanBeNull]
		internal 丞丟丛丗丛丝丅专丈 三丞丒下东丐丙不丕; //Field offset: 0x58
		[CanBeNull]
		internal string 万丝且丌丞丗三七上; //Field offset: 0x60
		internal Nullable<Single> 业且下丕业丐世世世; //Field offset: 0x68
		internal float 万万与丕丕丕上丏七; //Field offset: 0x70
		internal bool 丘丞丑丟丌专且丐丏; //Field offset: 0x74
		[CanBeNull]
		internal Animation 丟丘世七丒丞丅不与; //Field offset: 0x78
		internal int 丁业丛丛下丑丘丅世; //Field offset: 0x80

		public 东丝丑丂丞丝丙世丂() { }

	}

	[SerializeField]
	private StoreCharacterHelper _character; //Field offset: 0x50
	[SerializeField]
	private GameObject[] _hiddenWhenActive; //Field offset: 0x58
	[SerializeField]
	private Camera _characterCamera; //Field offset: 0x60
	[SerializeField]
	private Transform _placePoint; //Field offset: 0x68
	[SerializeField]
	private UIWidget _standAnchor; //Field offset: 0x70
	[SerializeField]
	private Vector2 _standOffset; //Field offset: 0x78
	[SerializeField]
	private UILabel _nicknameLabel; //Field offset: 0x80
	[SerializeField]
	private float _nicknameOffset; //Field offset: 0x88
	[SerializeField]
	private float _nicknameGap; //Field offset: 0x8C
	[SerializeField]
	private GameObject _stand; //Field offset: 0x90
	[SerializeField]
	private GameObject[] _standHiddenWhenActive; //Field offset: 0x98
	[SerializeField]
	private UISprite _leagueIconTemplate; //Field offset: 0xA0
	[SerializeField]
	private UIKitPriceBadgeApplier _cupsTemplate; //Field offset: 0xA8
	[SerializeField]
	private UIAtlas _addFriendAtlas; //Field offset: 0xB0
	[SerializeField]
	private string _addFriendSprite; //Field offset: 0xB8
	[SerializeField]
	private int _leagueIconSize; //Field offset: 0xC0
	[SerializeField]
	private int _addFriendSize; //Field offset: 0xC4
	[SerializeField]
	private float _infoGap; //Field offset: 0xC8
	[SerializeField]
	private float _addFriendGap; //Field offset: 0xCC
	private readonly 东丝丑丂丞丝丙世丂[] 丙七丐世万丈一丆丕; //Field offset: 0xD0
	private readonly HashSet<String> 丒丅丝丅不与且丝丗; //Field offset: 0xD8
	[CanBeNull]
	private UIWidget 丙且丝丟丞丛世下且; //Field offset: 0xE0
	[CanBeNull]
	private Collider 业一丏丙丘丂下万丈; //Field offset: 0xE8
	private Vector3 七丝丆上丛丅一丑丝; //Field offset: 0xF0
	private Rect 世下丞下上丆东下丟; //Field offset: 0xFC
	private Vector3 丑丙丏丆丂业丈丒丁; //Field offset: 0x10C
	private int 万七丆丟东下专业三; //Field offset: 0x118
	private int 丏一丟丒丕丏且一且; //Field offset: 0x11C
	private float 丕丙丒丏丆丄业世七; //Field offset: 0x120
	[CanBeNull]
	private RenderTexture 且丄万丏丕丒业丑丑; //Field offset: 0x128
	[CanBeNull]
	private GMHCustomViewTournament 丒不东上业专丂丞丝; //Field offset: 0x130
	[CanBeNull]
	private UIWidget 丆丒丆七丌丄下丏丐; //Field offset: 0x138
	private bool 万业丙丆东业丛丄丝; //Field offset: 0x140
	private bool 不丑丆世丌东丟七丄; //Field offset: 0x141
	private 丐丗一丑丞丞下丑丏 不丘丘且世专三丙专; //Field offset: 0x144

	public GMHTournamentPodiumView() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static Vector3 一丁一丞丝业万丙丕(UILabel 丛一不三丅丞丐与丒, float 丂丒不下丂丞丗丂一) { }

	private void 一丝东丅丆丛一世三() { }

	private float 丂丙下下丗丒专丝丁() { }

	private void 七专丂丟上丂丄丒丒() { }

	private void 七专丕丝丅下一丟丆(bool 丛丝丄丄丅万一不与) { }

	private bool 丆与与业丝丞丅丛七() { }

	private static void 丆丒丞世丌丂三丁丏(UILabel 丛一不三丅丞丐与丒) { }

	private bool 万丘一丕丝万万丞丅() { }

	private void 丈上一丂不下丈专丈(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	[CanBeNull]
	private static Animation 丈且丏且丘东一丘丙(CharacterInterfaceV2 丙丘丈丂丈丈丄世丄) { }

	private void 三丞丞专丁与丄丝三(丅一下三三三丈丄丝 丐丂丑丁且上一三丟) { }

	private static void 上上业上丑万丆三丟(Animation 下七丒三丗丏丟丈丏, float 不丄且业丗七一丟下) { }

	private void 丌丁丙上丘万丘与丒(string 三丄丛丛丌丂三丂丏) { }

	private void 丌下丁丐丝丛丟三专(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private static bool 不丅丒丛丅与丅丂丗(GameObject[] 与万丒东东丗丕下丑) { }

	private void 不丗七三一且丟丙世(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private void 与丌丛七丐与丟世丈(丞丟丛丗丛丝丅专丈[] 与一专与丁丝东丆丝) { }

	private void 与丑丄丌丏专丘业丑(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private static bool 与丒丑与世与丏世丆(int 丘专丝丄一三不丁丂) { }

	private void 丑七丒丟丙且东世上() { }

	private static void 丑丞不与丁丟一世万(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private static bool 丒丐丕丑丕七丅丝丈() { }

	[CanBeNull]
	private 东丝丑丂丞丝丙世丂 专丁丂且丗丟三丑丈(Vector2 丆与丛丟丞丒丅丐丈) { }

	private void 专丕下丑丟丙丙一丆(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private void 丗下七丁一东丟丛丆() { }

	private void 丗业丈丄丒丕丆丞丐(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private void 且不丄万丈七一丁东(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private void 丕万丝丙丛万丈业丄(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private static bool 世丑丑丕上丌丅与丏() { }

	[CanBeNull]
	private static 丞丟丛丗丛丝丅专丈 世丟丑丐不与丆下丂(丙丁丐丐丌万丛丆一 一丐丈世丐世丙丙一) { }

	private static void 丘下丘专丘专一丞丕(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private void 丙丌丌丝丐丂万世业() { }

	private void 业丆丏下丗丐上丘丄() { }

	private float 丛万七丈下丙丛一世(UILabel 丛一不三丅丞丐与丒) { }

	private void 丛丌专不丞下丕世且(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private void 丛丗丏丕丝丒丑专上(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	private float 丛丛丏丏丗丑丑万丈(东丝丑丂丞丝丙世丂 丕丘丞三丐丗丒丂七) { }

	private void 丛东不丞丈一丕上下() { }

	private void 丝一丗万丘丝丁上丐() { }

	[CanBeNull]
	private UILabel 丞丆与丁与丟丆丟丙() { }

	private void 丟不三与丈万世丛不() { }

	private void 丟丙丙丌世丁丐丟专(GameObject 丂丄丝丂业一丝丆丟) { }

}
