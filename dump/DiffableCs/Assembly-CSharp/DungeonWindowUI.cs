//Type is in global namespace

public class DungeonWindowUI : MonoBehaviour
{
	internal struct 下丝丘丐丑丛专丁丗
	{
		public 丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄; //Field offset: 0x0
		public ModuleType 丐丄丈业丆七丆不丕; //Field offset: 0x4

		public 下丝丘丐丑丛专丁丗(丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄, ModuleType 丐丄丈业丆七丆不丕) { }

	}

	[CompilerGenerated]
	private sealed class 与丕且丏丘丕丆丄专
	{
		public Nullable<三丝丕专丛丂丘七丙> chestType; //Field offset: 0x10

		public 与丕且丏丘丕丆丄专() { }

		internal bool 丄丗丈丛三丛丈七东(ModuleChestData x) { }

	}

	internal struct 东丆上丏丗万一上丅
	{
		public int 丁丆不丛下丘丑三与; //Field offset: 0x0
		public 下丝丘丐丑丛专丁丗[] 丘业七专上丝丛丂与; //Field offset: 0x8
		public 下丝丘丐丑丛专丁丗[] 上且丏业丞专丂丕丒; //Field offset: 0x10
		public int 与丂丗且丄丆丏丏七; //Field offset: 0x18
		public int 七丕下与七丈丄丕不; //Field offset: 0x1C
		public int 丆东且丟东丈七丗专; //Field offset: 0x20
		public int 丂丄上一丅丟七七且; //Field offset: 0x24
		public int 丐七丙业丅丕丟上七; //Field offset: 0x28
		public int 且丟丟东丙丒丌丂丛; //Field offset: 0x2C
		public string 丕专且七东丝丅万且; //Field offset: 0x30
		public string 上东丘丂世一丗且三; //Field offset: 0x38

		public 东丆上丏丗万一上丅(int 丁丆不丛下丘丑三与, 下丝丘丐丑丛专丁丗[] 丘业七专上丝丛丂与, 下丝丘丐丑丛专丁丗[] 上且丏业丞专丂丕丒, string 丕专且七东丝丅万且, string 上东丘丂世一丗且三, int 与丂丗且丄丆丏丏七, int 七丕下与七丈丄丕不, int 丆东且丟东丈七丗专, int 丂丄上一丅丟七七且, int 丐七丙业丅丕丟上七, int 且丟丟东丙丒丌丂丛) { }

		internal bool 丄下七与万丞上丂且(int 丈丞上万丈丁东专丐, 丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄) { }

		internal bool 丈丕丟丕丆世丌上丗(Int32[] 丒丝东丕一丏业丘丘, 丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄) { }

		internal int 丐丒丏不丘丑丄丞丝(丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄) { }

		private bool 丙七丂丐丆丐丙七丝(Int32[] 丒丝东丕一丏业丘丘, 丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄, 下丝丘丐丑丛专丁丗[] 丁下丈丑东七丄丁丟) { }

		public int 丟丛下丈丞与丕丄上(丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄) { }

	}

	public static Dictionary<Int32, 东丆上丏丗万一上丅> dungeonsInfo; //Field offset: 0x0
	public static Dictionary<Int32, ModuleType[]> dungeonsCheckModulesParams; //Field offset: 0x8
	public static String[] mobModuleTypeLocalizations; //Field offset: 0x10
	private static Int32[] 丄三丏不丝业丛丈丐; //Field offset: 0x18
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
	private 丙东三丙丁七丂专丏 七且万万丙七且丗丗; //Field offset: 0x130
	private bool 丐丙丅专下丁丄丟丒; //Field offset: 0x134
	private bool 业丌丌东丛上丈上丘; //Field offset: 0x135
	private int 丁丆不丛下丘丑三与; //Field offset: 0x138
	internal bool 丙丑丄且业丒丏丄业; //Field offset: 0x13C
	public bool squadInstance; //Field offset: 0x13D

	private static DungeonWindowUI() { }

	public DungeonWindowUI() { }

	private void Awake() { }

	public void HandleGoBtnClick() { }

	private void LateUpdate() { }

	public void OnHardSelectionValueChanged() { }

	public void SetDifficulty(丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄) { }

	private void 丁丐上丕丏上一丛七() { }

	internal static 丟七世丄一世一丘上 丆一丞丄专东世下丑(丙东三丙丁七丂专丏 丙丏丟丝丟丝上丂丄) { }

	internal bool 丈丕丟丕丆世丌上丗(东丆上丏丗万一上丅 丄丞专且世丞丗丘万) { }

	private void 丌不丑世丒丌东万丌() { }

	internal static Int32[] 与且丑丒丑丂丒一专() { }

	internal void 丐且世万丏世丘一丌(int 丁丆不丛下丘丑三与, Texture 丝不丗丁丄丒丂丂下) { }

	internal void 丐且世万丏世丘一丌(丒下一世丗丕与丅万 万万世丕世丅丑万东) { }

	internal void 丐且世万丏世丘一丌(MapPreviewController 万万世丕世丅丑万东) { }

	private void 丙三丅丄丒丗丑丅东() { }

	private void 业丛丗丄丄丆世三业() { }

	internal void 东丌上丑丒下上不丁(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

}
