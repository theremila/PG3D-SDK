//Type is in global namespace

internal sealed class ChoiceCharacterUI : MonoBehaviour
{
	private enum 丏丅丆万七丑东丞世 : byte
	{
		active = 0,
		blocked = 1,
		waiting = 2,
	}

	private enum 专丐丕世丏丗上不上 : byte
	{
		start = 0,
		firstChoice = 1,
		changeCharacter = 2,
	}

	[SerializeField]
	private CharacterCell[] cells; //Field offset: 0x20
	[SerializeField]
	private UIGrid grid; //Field offset: 0x28
	[SerializeField]
	private ButtonHandler chooseButton; //Field offset: 0x30
	[SerializeField]
	private GameObject chooseButtonInactive; //Field offset: 0x38
	[SerializeField]
	private GameObject chooseButtonWaiting; //Field offset: 0x40
	[SerializeField]
	private UILabel characterNameLabel; //Field offset: 0x48
	[SerializeField]
	private UILabel characterDescriptionLabel; //Field offset: 0x50
	[SerializeField]
	private UILabel characterClassLabel; //Field offset: 0x58
	[SerializeField]
	private WeaponCell primaryWeapon; //Field offset: 0x60
	[SerializeField]
	private WeaponCell secondaryWeapon; //Field offset: 0x68
	[SerializeField]
	private WeaponCell gadget; //Field offset: 0x70
	[SerializeField]
	private WeaponCell gadget2; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite classIcon; //Field offset: 0x80
	[SerializeField]
	private GameObject normalTimerContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject redTimerContainer; //Field offset: 0x90
	[SerializeField]
	private GameObject suicidePenalty; //Field offset: 0x98
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel redTimerLabel; //Field offset: 0xA8
	[SerializeField]
	private GameObject limitMessage; //Field offset: 0xB0
	[SerializeField]
	private StoreCharacterHelper characterView; //Field offset: 0xB8
	[SerializeField]
	private UILabel playersReadyLabel; //Field offset: 0xC0
	[SerializeField]
	private UIGrid gadgetsGrid; //Field offset: 0xC8
	private bool 丟丕七世七一三丗丞; //Field offset: 0xD0
	private bool 丕丆丑与丅丑三丌丕; //Field offset: 0xD1
	private int 与丗丕一一丆丕七三; //Field offset: 0xD4
	private CharactersTracker 七丗且丗万丁丄丆丌; //Field offset: 0xD8
	private float 万业丅丐丅丏丞丏下; //Field offset: 0xE0
	private float 下丄业东世丘丘丁丏; //Field offset: 0xE4
	private float 专东与丈丝丄业丈丞; //Field offset: 0xE8
	private 丅丕一丙丙东三丅丞 丈丏丞丘丄丂上丟丕; //Field offset: 0xF0
	private 专丐丕世丏丗上不上 丅不下丕下万与与丆; //Field offset: 0xF8

	internal bool 万不世丘丞一丆世一
	{
		internal get { } //Length: 8
	}

	private UIBasicSprite 丐三七丘丈丞丘下丑
	{
		private get { } //Length: 119
	}

	private List<丅丕一丙丙东三丅丞> 丕丄丗丅丘丞七丞丙
	{
		private get { } //Length: 85
	}

	public ChoiceCharacterUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Update() { }

	private void 一丅丄东一专上丕丞(丏丅丆万七丑东丞世 丗丁丈丒丕三丗东丅) { }

	private void 丄丅上万丛丟丂万下(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丅丒东丛下一七丅下() { }

	private void 万丘丙丝东丙丈丌万() { }

	internal void 丈丂丗丙丆丘万下三(CharactersTracker 七丗且丗万丁丄丆丌) { }

	private void 丈丏上丙一三七丏丁() { }

	private void 三与万上丛与丞丄东(float 专丄丙丆上丑丒且不, float 丗丟丞专万丄东丕丟) { }

	private UIBasicSprite 三丙丆丘上丌丁与丈() { }

	private void 上丏业七与七丞丐丟() { }

	internal void 下七三丝丞丑丂不丟() { }

	private void 下丐丈丛丛丝丏丐丕() { }

	private void 丌丟且丌丅丑世七上(bool 丞丟丟上七丗不下丐) { }

	internal void 丏丂三与丑业丙下丞() { }

	private void 丏下丐三丘下业丒丈() { }

	private List<丅丕一丙丙东三丅丞> 丑丐七三东丘不丙丙() { }

	private void 丒丂七丈丄丑一丅世(CharacterCell 丐下丝丁丁丏丆万丁) { }

	private void 专一东且丆丝丄丒世() { }

	internal void 专东一且丆丑七丘丂(float 丄三丑上与丟丆丟下) { }

	internal void 丗丝丅与丑三丞丅丏(bool 丞丟丟上七丗不下丐) { }

	private void 且下丛丘丒丁丛七丑(int 丏业丄三丝丈丂专丁) { }

	internal void 且世丞世丑且三丈丕() { }

	private void 丘专丟丏丞丛丄东丁(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 业三业丗与下丐丄与() { }

	private void 东丂丈上丘与三且七(bool 且三丆丈丙丏东丏业) { }

	internal bool 丝丛丏丂上万丙丏丂() { }

}
