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

		internal ModulesSetGadgetsStorage 丌七不一丁丒丌丐上() { }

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

	private static 世丟七丐丕上专万丘<ModulesSetGadgetsStorage> _instance; //Field offset: 0x0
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

	internal float 丂不业不丏丁丆万丄(string 丆万七世丈丕丏世丒, GadgetProperty 丌丞丄丙丑三丌三丝) { }

	internal static float 七丘丂丆丘专丆世万(string 丑七丆东万丂丛丏不) { }

	internal static float 丄上丄丐丗丌三丒丑(string 丏且与丈丝下业世丁) { }

	internal string 丄东丏丒业丅丑丏一(GadgetProperty 丌丞丄丙丑三丌三丝) { }

	internal static float 三东丝世丐世丏丑不(string 丏且与丈丝下业世丁) { }

	internal string 上丆业丝一且丛丛与(GadgetProperty 丌丞丄丙丑三丌三丝) { }

	internal string 丌丘丑不专与万一丂(GadgetProperty 丌丞丄丙丑三丌三丝) { }

	internal static bool 与丌丏东丕丗上不丏(string 丝世丘丕一丆丅丆一) { }

	internal static float 业丐不丞丂专丂世丘(string 丏且与丈丝下业世丁) { }

	internal static bool 业专丗东万与世丗万(GadgetModuleType 专万丁丌且丌万丟丘) { }

	internal static 世丈专三丑专下下世 业丕丌丕丑丟丝丅丌(string 东丆丏东三丁下专丕, ModuleGadgetRecord 不下丁丆丑与上丘丘) { }

	private void 丛丏丗丈丐不丟丗丑() { }

	internal static void 丝丒不东丅七丈丛丆(string 丝世丘丕一丆丅丆一) { }

	internal string 丝丕丑丆丅万丐与丕(string 丆万七世丈丕丏世丒, GadgetProperty 丌丞丄丙丑三丌三丝) { }

	internal static float 丞与丟丒且丝万丈丛(string 丏且与丈丝下业世丁) { }

	internal ModuleGadgetRecord 丞丙丟三丛不丁丈丝(string 丆万七世丈丕丏世丒) { }

}
