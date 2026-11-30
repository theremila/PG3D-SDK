//Type is in global namespace

internal sealed class LobbyButton : PGBehaviour
{
	public enum 丅丞丙丗业东丌丈丄 : int
	{
		None = 0,
		Active = 1,
		NotActive = 2,
		Locked = 3,
		Disabled = 4,
		LockedByResources = 5,
	}

	public enum 丟丛丕东丅丅丄万不 : int
	{
		None = 0,
		Armory = 1,
		MainStore = 2,
		EventRoulette = 3,
		EventChests = 4,
		Clans = 5,
		Tournament = 6,
		TaskBook = 7,
		Settings = 8,
		MailBox = 9,
		Friends = 10,
		Profile = 11,
		Vip = 12,
		Gems = 13,
		Free = 14,
		GooglePlay = 15,
		ConnectScene = 16,
		DevConsole = 17,
		BattlePass = 18,
		DevEventHub = 19,
		Arena = 20,
		ExtremeRun = 21,
		PixelGun3D = 22,
		Campaign = 23,
		Craft = 24,
		PixelPass = 25,
		AutoTest = 26,
		AssetBundles = 27,
		CardRoulette = 28,
		EventHub = 30,
		ConfrontationEventV2Merch = 31,
		PG3DMerch = 32,
		EventSpace = 33,
		TaskHub = 34,
		Socials = 35,
		ConnectSceneB = 36,
		FastBattleB = 37,
		Aghanim = 38,
	}

	[CompilerGenerated]
	private static Action<丟丛丕东丅丅丄万不> 丞丘一丂下丆丆丐丞; //Field offset: 0x0
	[SerializeField]
	private bool updateViewOnEnable; //Field offset: 0x50
	[SerializeField]
	private GameObject common_Holder; //Field offset: 0x58
	[SerializeField]
	private GameObject state_Active; //Field offset: 0x60
	[SerializeField]
	private GameObject state_NotActive; //Field offset: 0x68
	[SerializeField]
	private GameObject state_Locked; //Field offset: 0x70
	[SerializeField]
	private GameObject state_Disabled; //Field offset: 0x78
	[SerializeField]
	private GameObject state_LockedByResources; //Field offset: 0x80
	[SerializeField]
	private AssetBundlesStateMonitorView resourcesMonitorView; //Field offset: 0x88
	[SerializeField]
	private lockedOnProgressUI lockedUI; //Field offset: 0x90
	[SerializeField]
	private LobbyButtonHint hintUI; //Field offset: 0x98
	[SerializeField]
	private GuiNotification _adsChestGuiNotification; //Field offset: 0xA0
	[SerializeField]
	private UIBasicSprite additinalIcon; //Field offset: 0xA8
	[SerializeField]
	private 丟丛丕东丅丅丄万不 _buttonType; //Field offset: 0xB0
	[SerializeField]
	private GameObject _rewardGameModeContainer; //Field offset: 0xB8
	private 丅丞丙丗业东丌丈丄 丙丙丙东丛丆万丑万; //Field offset: 0xC0
	private 且丘专专丛万丝丐业 丝丌万丙丑七且专丕; //Field offset: 0xC8

	internal static event Action<丟丛丕东丅丅丄万不> 丞丘一丂下丆丆丐丞
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal int 丁东丌丑丗丁丝丄丆
	{
		internal get { } //Length: 45
	}

	internal bool 与丙丐丒丆且且三丆
	{
		internal get { } //Length: 13
	}

	internal 丅丞丙丗业东丌丈丄 丏丅丆万七丑东丞世
	{
		internal get { } //Length: 7
	}

	internal 丟丛丕东丅丅丄万不 丗七丈三东丏丈丒万
	{
		internal get { } //Length: 7
	}

	internal 且丘专专丛万丝丐业 且丘专专丛万丝丐业
	{
		internal get { } //Length: 160
	}

	public LobbyButton() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_Click() { }

	[CompilerGenerated]
	internal static void 七七丏上丐且丏丈丐(Action<丟丛丕东丅丅丄万不> 丞丟丟上七丗不下丐) { }

	private void 七世丅丟不丝丟与下() { }

	[CompilerGenerated]
	internal static void 丄七丈东丄丌东丘丞(Action<丟丛丕东丅丅丄万不> 丞丟丟上七丗不下丐) { }

	internal void 三丄丕丟丕三业丞丝() { }

	private void 丌丞丙丞丌丛丌丝丌() { }

	internal 丟丛丕东丅丅丄万不 不丘一丞丌业一业七() { }

	internal bool 与丒丅丐丝丟不专专() { }

	private void 丗丒丞上东丐丗丕丄() { }

	internal 丅丞丙丗业东丌丈丄 丗丛不与丈丅与下业() { }

	private void 丘丌丗专丑业且万丈(object 丂且一丙丅丄丆丕下, 一丏丏丈东丒且上丂 三丆专丒丆丙丗丕上) { }

	internal bool 丙万丁世世丁业丘丄() { }

	internal int 丙三丆且丏丟丗丈丁() { }

	private void 丙上丙不丟上丗上丈() { }

	private void 业丕丗世与世专与丞() { }

	internal 且丘专专丛万丝丐业 丞一丐不丑不丕丗丄() { }

}
