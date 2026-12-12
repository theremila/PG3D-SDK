//Type is in global namespace

[CreateAssetMenu(fileName = "ModulesSetGadgetsSO", menuName = "Rilisoft/SO/ModulesSetGadgetsStorage")]
internal class ModulesSetGadgetsStorage : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ModulesSetGadgetsStorage 丌且七丛一丞丝世丟() { }

	}

	internal enum GadgetModuleType : int
	{
		TurboCharger = 0,
		PiercingShells = 1,
		Oracle = 2,
		Fortune = 3,
		Disguise = 4,
		EnergyShield = 5,
		StoneSkin = 6,
		LuckyShot = 7,
		ChainLightning = 8,
		LuckyCase = 9,
		LastWord = 10,
		BloodThirst = 11,
		SteelHands = 12,
		ExplosiveAmmunition = 13,
		Minefield = 14,
		Shock = 15,
		HomingRocket = 16,
		Vampire = 17,
		TurtleShell = 18,
	}

	internal enum GadgetProperty : int
	{
		Duaration = 0,
		ScatterReduction = 1,
		Chance = 2,
		PercentageOfClip = 3,
		DamageMultiplier = 4,
		PercentageOfHealth = 5,
		Damage = 6,
		Slowdown = 7,
		Acceleration = 8,
	}

	internal class ModuleGadgetRecord
	{
		public string gadgetID; //Field offset: 0x10
		public List<String> gadgetUps; //Field offset: 0x18
		public string nameLocalizationKey; //Field offset: 0x20
		public string descriptionLocalizationKey; //Field offset: 0x28
		public List<GadgetProperty> properties; //Field offset: 0x30
		public GadgetModuleType type; //Field offset: 0x38
		public Texture icon; //Field offset: 0x40
		public AudioClip soundOnUse; //Field offset: 0x48

		public AudioClip SoundOnUse
		{
			 get { } //Length: 255
		}

		public ModuleGadgetRecord() { }

		public AudioClip get_SoundOnUse() { }

	}

	internal struct PropertyLocalization
	{
		public GadgetProperty property; //Field offset: 0x0
		public string localizationKey; //Field offset: 0x8
		public string iconName; //Field offset: 0x10

	}

	private static 丅专丈万七丝下东专<ModulesSetGadgetsStorage> _instance; //Field offset: 0x0
	private static bool _initialized; //Field offset: 0x8
	public AudioClip defaultSoundOnUseGadget; //Field offset: 0x18
	[SerializeField]
	private List<ModuleGadgetRecord> _listRecords; //Field offset: 0x20
	[SerializeField]
	private List<PropertyLocalization> propertiesLocalizations; //Field offset: 0x28
	[Header("Test gadget")]
	public string testGadgetID; //Field offset: 0x30
	public string testGadgetUp; //Field offset: 0x38
	public bool testMode; //Field offset: 0x40
	private Dictionary<String, ModuleGadgetRecord> _moduleGadgets; //Field offset: 0x48
	private Dictionary<GadgetProperty, PropertyLocalization> _propertiesDependencies; //Field offset: 0x50

	internal static ModulesSetGadgetsStorage Instance
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, ModuleGadgetRecord> ModuleGadgets
	{
		internal get { } //Length: 143
	}

	internal Dictionary<GadgetProperty, PropertyLocalization> PropertiesDependencies
	{
		internal get { } //Length: 143
	}

	private static ModulesSetGadgetsStorage() { }

	public ModulesSetGadgetsStorage() { }

	internal static ModulesSetGadgetsStorage get_Instance() { }

	internal Dictionary<String, ModuleGadgetRecord> get_ModuleGadgets() { }

	internal Dictionary<GadgetProperty, PropertyLocalization> get_PropertiesDependencies() { }

	internal string 一丛丆丐一丟业丅丁(GadgetProperty 丙丄丄且丈与七东丁) { }

	private void 七七丞丅丐一丏丐丁() { }

	internal static void 万且下丅丗一丆丞三(string 丙丙丆下丛一丂丂世) { }

	internal static float 三丁丂丁不下丝丅不(string 丝丗丗丛东丏丗丙丌) { }

	internal static float 三东丗且下丟丗丄丄(string 丝丗丗丛东丏丗丙丌) { }

	internal float 上丅三丙丛丘丒丈丂(string 丕业丈丟丈与丛上丁, GadgetProperty 丙丄丄且丈与七东丁) { }

	internal string 上丌下不丗一业丏不(string 丕业丈丟丈与丛上丁, GadgetProperty 丙丄丄且丈与七东丁) { }

	internal static bool 上丞不三丁东丈与丕(GadgetModuleType 丐丄丈业丆七丆不丕) { }

	internal static float 丌丕丌东丒业丑一丁(string 且丞丙丗丙三丟三且) { }

	internal ModuleGadgetRecord 不丘下丟世七下业丆(string 丕业丈丟丈与丛上丁) { }

	internal string 专丈丟与丑丟丏丗丁(GadgetProperty 丙丄丄且丈与七东丁) { }

	internal string 专丒一三丙与世东丘(GadgetProperty 丙丄丄且丈与七东丁) { }

	internal static float 且丞世丞丌丅丘丈丐(string 丝丗丗丛东丏丗丙丌) { }

	internal static 丒下世世丆丑丑丗丟 丘丈业东丈业三丗丂(string 丂丂不专丙丞一丘东, ModuleGadgetRecord 丌丒丟一丗丐丑丞丙) { }

	internal static float 业丄丛丐业三世丁与(string 丝丗丗丛东丏丗丙丌) { }

	internal static bool 丛丈丁万丝丆丐专丘(string 丙丙丆下丛一丂丂世) { }

}
