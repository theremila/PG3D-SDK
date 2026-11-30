//Type is in global namespace

[CreateAssetMenu(fileName = "GEHalper", menuName = "Rilisoft/SO/GameEventsHalper")]
public class GameEventsHalper : ScriptableObject
{
	public class AnimationSettings
	{
		[Header("Roulettes")]
		[Header("Dice")]
		[SerializeField]
		[Space(10)]
		internal float diceStep; //Field offset: 0x10
		[SerializeField]
		internal float diceLapBlink; //Field offset: 0x14
		[SerializeField]
		internal float diceDelay_1; //Field offset: 0x18
		[SerializeField]
		internal float diceDelay_2; //Field offset: 0x1C
		[Header("Spin")]
		[SerializeField]
		[Space(5)]
		internal float spinStep; //Field offset: 0x20
		[SerializeField]
		internal float spinBlink; //Field offset: 0x24
		[Header("Tap")]
		[SerializeField]
		[Space(5)]
		internal float tapMoveTime; //Field offset: 0x28
		[SerializeField]
		internal float tapDaly_1; //Field offset: 0x2C
		[SerializeField]
		internal float tapDaly_2; //Field offset: 0x30
		[SerializeField]
		internal float tapDaly_3; //Field offset: 0x34
		[SerializeField]
		internal float tapDaly_4; //Field offset: 0x38

		public AnimationSettings() { }

	}

	private static GameEventsHalper _instance; //Field offset: 0x0
	public const string DefaultRouletteBundleName; //Field offset: 0x0
	public const string DefaultChestsHubBundleName; //Field offset: 0x0
	public const string DefaultChestsBundleName; //Field offset: 0x0
	public const string DefaultBundleName; //Field offset: 0x0
	internal const string DefaultResourcesPath; //Field offset: 0x0
	public const string DefaultRouletteHubBundleName; //Field offset: 0x0
	private static List<EventGuiSettings> _geGuiSettingsList; //Field offset: 0x8
	private static Dictionary<String, EventGuiSettings> _geGuiSettingsDict; //Field offset: 0x10
	public int maxCount; //Field offset: 0x18
	public int topOffset_CurrencyList; //Field offset: 0x1C
	public int oneLineOffset_CurrencyList; //Field offset: 0x20
	public bool needShowWarStartBanner; //Field offset: 0x24
	public List<ResouceElement> gmhCategorySettings; //Field offset: 0x28
	public int lootBoxAllItemsCount; //Field offset: 0x30
	public int lootBoxRewardItemsCount; //Field offset: 0x34
	public int count; //Field offset: 0x38
	[Header("Animation Settings")]
	[SerializeField]
	internal AnimationSettings animation; //Field offset: 0x40

	private static List<EventGuiSettings> geGuiSettingsList
	{
		private get { } //Length: 601
	}

	internal static GameEventsHalper Instance
	{
		internal get { } //Length: 311
	}

	private static GameEventsHalper() { }

	public GameEventsHalper() { }

	private static List<EventGuiSettings> get_geGuiSettingsList() { }

	internal static GameEventsHalper get_Instance() { }

	internal static string 一丌世一丂丂丁丏下(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一) { }

	internal static string 一丌世一丂丂丁丏下(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, string 丐下丄丆丏世丁一一) { }

	internal static Material 一丏丏丈且上丈东丆(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一) { }

	internal static Material 一丏丏丈且上丈东丆(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, string 丐下丄丆丏世丁一一) { }

	internal static void 丂丐世不丂丟一且世(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一, Color 下三东上丆三丘丟丈) { }

	internal static Color 丄丈丟万且一且丅三(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一) { }

	internal static Color 丄丈丟万且一且丅三(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, string 丐下丄丆丏世丁一一) { }

	public static void 丄业丛丅丘业丄与丗() { }

	public static EventGuiSettings 丅上丂丂东丘丄下东(string 上三丗业丟上丆三丌) { }

	internal static void 丈丆丘万丏丝丕世三(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一, string 丏丄东东丈世丒业丒) { }

	internal static void 下世与专不丘东三丅(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一, string 不丟丅上丒丄丛丐丆) { }

	internal static T 与丗丈丑丛专专一丕(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一) { }

	internal static Texture 丏丘且丟上丗丗丕丄(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, string 丐下丄丆丏世丁一一) { }

	internal static Texture 丏丘且丟上丗丗丕丄(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一) { }

	internal static string 丑业丞丘与丙丅丘丑(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, string 丐下丄丆丏世丁一一) { }

	internal static string 丒业与丕业万丛丑丆(GameEventType 上丂下丄丁且丄丈东) { }

	internal static string 丒业与丕业万丛丑丆(丘丌丑专七专七世丈 丘下丘丘一上丌且丕) { }

	internal static T 专丝不丆一三世丁下(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, string 丐下丄丆丏世丁一一, Transform 三业丆丁丞下丒丌万, bool 丒与丐丐丁不丁且东) { }

	internal static T 专丝不丆一三世丁下(string 丕丁丞丐丛丛且丒与, string 丐下丄丆丏世丁一一, Transform 三业丆丁丞下丒丌万, bool 丒与丐丐丁不丁且东) { }

	internal static string 丗丘丕丞丞丆丒丄丕(string 丄丏且三丘一丛丁丄, string 丐下丄丆丏世丁一一) { }

	internal static T 且丑东与丂丁丛丂丂(string 丄丏且三丘一丛丁丄, string 丐下丄丆丏世丁一一, bool 丏丄丂上丒丅下世三 = false) { }

	internal static string 且丘丐下丗丘丏丏丘(string 丐下丄丆丏世丁一一) { }

	internal static void 丙上丆东三业丑丄业(string 上三丗业丟上丆三丌, string 丐下丄丆丏世丁一一, string 三一丕丐丞与丈丕三) { }

}
