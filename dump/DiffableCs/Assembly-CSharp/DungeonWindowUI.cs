//Type is in global namespace

public class DungeonWindowUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丂丗一且不丌业与丕
	{
		public Nullable<丛专上东业丐与丐丙> chestType; //Field offset: 0x10

		public 丂丗一且不丌业与丕() { }

		internal bool 与万专丂丗丈丏业丝(ModuleChestData x) { }

	}

	internal struct 七丆三万丁丙丛丏下
	{
		public int 丗七丄丈丌丁万丒七; //Field offset: 0x0
		public 丆下丈丌不下不且丛[] 丑世丝世丑七丐丌丗; //Field offset: 0x8
		public 丆下丈丌不下不且丛[] 丟万丐丒丑丅世丆丏; //Field offset: 0x10
		public int 丝丝丞丆世丆一不丁; //Field offset: 0x18
		public int 丕丅丞丟上七不不万; //Field offset: 0x1C
		public int 一业丈丄且丑丑三不; //Field offset: 0x20
		public int 丈丈丕东与丂丈丐七; //Field offset: 0x24
		public int 专丅与丛丕三丙七丞; //Field offset: 0x28
		public int 下且三丐且丕七丄一; //Field offset: 0x2C
		public string 丌七丑丛丕丘丄丈世; //Field offset: 0x30
		public string 丌丛丆丌丁丟世丆丗; //Field offset: 0x38

		public 七丆三万丁丙丛丏下(int 丗七丄丈丌丁万丒七, 丆下丈丌不下不且丛[] 丑世丝世丑七丐丌丗, 丆下丈丌不下不且丛[] 丟万丐丒丑丅世丆丏, string 丌七丑丛丕丘丄丈世, string 丌丛丆丌丁丟世丆丗, int 丝丝丞丆世丆一不丁, int 丕丅丞丟上七不不万, int 一业丈丄且丑丑三不, int 丈丈丕东与丂丈丐七, int 专丅与丛丕三丙七丞, int 下且三丐且丕七丄一) { }

		public int 一丄三不丝丂丝不丒(上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛) { }

		internal int 与丘业丐丑丄专七下(上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛) { }

		private bool 专丛丞丏且丘业丞丘(Int32[] 不业丆丆丁丗丘下专, 上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛, 丆下丈丌不下不且丛[] 丗丐丁七丏丛专不丘) { }

		internal bool 丗丑丆世丟专丆丅一(int 丈丟丌丞丕丛东丛丄, 上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛) { }

		internal bool 且丛不丄一丄东丙丁(Int32[] 不业丆丆丁丗丘下专, 上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛) { }

	}

	internal struct 丆下丈丌不下不且丛
	{
		public 上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛; //Field offset: 0x0
		public ModuleType 专万丁丌且丌万丟丘; //Field offset: 0x4

		public 丆下丈丌不下不且丛(上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛, ModuleType 专万丁丌且丌万丟丘) { }

	}

	public static Dictionary<Int32, 七丆三万丁丙丛丏下> dungeonsInfo; //Field offset: 0x0
	public static Dictionary<Int32, ModuleType[]> dungeonsCheckModulesParams; //Field offset: 0x8
	public static String[] mobModuleTypeLocalizations; //Field offset: 0x10
	private static Int32[] 一世丗丂与万一万丗; //Field offset: 0x18
	public Texture[] mobModuleTypeIcons; //Field offset: 0x20
	public ButtonHandler backBtn; //Field offset: 0x28
	public GameObject easyLock; //Field offset: 0x30
	public GameObject mediumLock; //Field offset: 0x38
	public GameObject hardLock; //Field offset: 0x40
	public GameObject easyToggleLabel; //Field offset: 0x48
	public GameObject mediumToggleLabel; //Field offset: 0x50
	public GameObject hardToggleLabel; //Field offset: 0x58
	public UILabel easyLockLevel; //Field offset: 0x60
	public UILabel mediumLockLevel; //Field offset: 0x68
	public UILabel hardLockLevel; //Field offset: 0x70
	public UIButton easyToggleBtn; //Field offset: 0x78
	public UIButton mediumToggleBtn; //Field offset: 0x80
	public UIButton hardToggleBtn; //Field offset: 0x88
	public UIToggle easyToggle; //Field offset: 0x90
	public UIToggle mediumToggle; //Field offset: 0x98
	public UIToggle hardToggle; //Field offset: 0xA0
	public GameObject easyToggledObj; //Field offset: 0xA8
	public GameObject mediumToggledObj; //Field offset: 0xB0
	public GameObject hardToggledObj; //Field offset: 0xB8
	public GameObject goBattleObj; //Field offset: 0xC0
	public GameObject goBattleDisabledObj; //Field offset: 0xC8
	public UITable monsterTypeTable; //Field offset: 0xD0
	public UITexture[] monsterTypes; //Field offset: 0xD8
	public UILabel[] monsterTypesLevels; //Field offset: 0xE0
	public UITexture[] bossTypes; //Field offset: 0xE8
	public UILabel[] bossTypesLevels; //Field offset: 0xF0
	public UITexture dungeonIcon; //Field offset: 0xF8
	public UILabel[] headerLabel; //Field offset: 0x100
	public UILabel descLabel; //Field offset: 0x108
	public DungeonWindowRewardItem[] rewardItems; //Field offset: 0x110
	public DungeonWindowRewardItem[] specRewardItems; //Field offset: 0x118
	public UIGrid rewardGrid; //Field offset: 0x120
	public UIGrid specRewardGrid; //Field offset: 0x128
	private 上业七东一丘丞丄丄 七丘七上丌三七丆丈; //Field offset: 0x130
	private bool 丂丝丞丈上丒丙丟上; //Field offset: 0x134
	private bool 丕丐丒三丛丈丏丑丁; //Field offset: 0x135
	private int 丗七丄丈丌丁万丒七; //Field offset: 0x138
	internal bool 世一丅丘丟丙三丄丗; //Field offset: 0x13C
	public bool squadInstance; //Field offset: 0x13D

	private static DungeonWindowUI() { }

	public DungeonWindowUI() { }

	private void Awake() { }

	public void HandleGoBtnClick() { }

	private void LateUpdate() { }

	public void OnHardSelectionValueChanged() { }

	public void SetDifficulty(上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛) { }

	private void 丂丌丑不丝丄丑三专() { }

	internal static 丆东丛万七一丗与七 七一丂丐丅丙丒丂丝(上业七东一丘丞丄丄 丘一丈丄丗丌一丟丛) { }

	private void 万丄万丂丛七与专丙() { }

	internal void 上丂三丁丘上丌丁丅(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 专丝丁丙丗不丂丞丟() { }

	internal bool 且丛不丄一丄东丙丁(七丆三万丁丙丛丏下 世丐丗丙丙丒丒丏丄) { }

	internal void 业丁丞上丅丕专三丄(int 丗七丄丈丌丁万丒七, Texture 丟丈业上丏丗万七丝) { }

	internal void 业丁丞上丅丕专三丄(不丕丏丞世七东丁丘 丞下丟丁三下丂丄与) { }

	internal void 业丁丞上丅丕专三丄(MapPreviewController 丞下丟丁三下丂丄与) { }

	private void 业丐丒东丆丄一业万() { }

	internal static Int32[] 丝丒丘丑丛丑丌丈丏() { }

}
