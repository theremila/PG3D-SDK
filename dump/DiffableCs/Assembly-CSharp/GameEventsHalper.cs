//Type is in global namespace

[CreateAssetMenu(fileName = "GEHalper", menuName = "Rilisoft/SO/GameEventsHalper")]
public class GameEventsHalper : ScriptableObject
{
	public class AnimationSettings
	{
		[Header("Dice")]
		[Header("Roulettes")]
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

	internal static void 丁专世丑业一专万丕(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒, Color 丘东专丑七丗丌业世) { }

	internal static Texture 丂万丁丅万丑且丂丂(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒) { }

	internal static Texture 丂万丁丅万丑且丂丂(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, string 丞七专万丞丐一三丒) { }

	internal static T 丂丗丌丙丗万丝上上(string 丄丁丛七丟丛丗丄丄, string 丞七专万丞丐一三丒, bool 丅丂一丈七不丞丆丟 = false) { }

	internal static Color 七丛丝下丕丐七七丑(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒) { }

	internal static Color 七丛丝下丕丐七七丑(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, string 丞七专万丞丐一三丒) { }

	public static EventGuiSettings 丅丑丂丛丑丒业万丂(string 丙丝不一且一七下丈) { }

	internal static string 丆专业东东丒与丞丈(string 丞七专万丞丐一三丒) { }

	internal static Material 丏丟丛丙丈万万丝万(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, string 丞七专万丞丐一三丒) { }

	internal static Material 丏丟丛丙丈万万丝万(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒) { }

	internal static void 丑万与丙七万东一上(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒, string 丕东丟专且丁丒丁丑) { }

	internal static void 丑业丒且三丞丟丈丌(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒, string 丗上与丕丘丌七丕丐) { }

	internal static T 专丝业丄丂丟丟丒三(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒) { }

	internal static string 且丑丞专丞专丄下丛(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, string 丞七专万丞丐一三丒) { }

	internal static string 且丑丞专丞专丄下丛(丈丄丁丟不不丐万丝 丗丙世丗万东丌丈丆, string 丞七专万丞丐一三丒) { }

	internal static void 丕丛丞三与丄七丝丐(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒, string 丘丐且专业万丙丑丈) { }

	internal static string 业丌上丙下上丞专下(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, string 丞七专万丞丐一三丒) { }

	internal static string 业丌上丙下上丞专下(string 丙丝不一且一七下丈, string 丞七专万丞丐一三丒) { }

	public static void 东七丂丅丕丂三业丑() { }

	internal static string 东丄丄丏丕丕东丐丟(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟) { }

	internal static string 东丄丄丏丕丕东丐丟(GameEventType 世下丘东专丏丏业与) { }

	internal static T 丝丅丞东丁东且下丅(string 丒丝上世丝且三三丗, string 丞七专万丞丐一三丒, Transform 不丘丗世丛丗丈不丏, bool 丘专不丌丘丑丘丄且) { }

	internal static T 丝丅丞东丁东且下丅(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, string 丞七专万丞丐一三丒, Transform 不丘丗世丛丗丈不丏, bool 丘专不丌丘丑丘丄且) { }

	internal static string 丞丌丑丛丞七丂丝丞(string 丄丁丛七丟丛丗丄丄, string 丞七专万丞丐一三丒) { }

}
