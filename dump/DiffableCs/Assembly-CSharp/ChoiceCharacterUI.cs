//Type is in global namespace

internal sealed class ChoiceCharacterUI : MonoBehaviour
{
	private enum 七丑丘丅丘丌业上丆 : byte
	{
		active = 0,
		blocked = 1,
		waiting = 2,
	}

	private enum 丞东丆丗业丘且七丅 : byte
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
	private bool 丞丏丅专丗世丈且专; //Field offset: 0xD0
	private bool 三丘上丒且七丂一丙; //Field offset: 0xD1
	private int 丏丒丘丑丕丈丟业丞; //Field offset: 0xD4
	private CharactersTracker 东业一丂丁一丝丙丙; //Field offset: 0xD8
	private float 丗与丁业丙丌万丆不; //Field offset: 0xE0
	private float 不丕七上专一东丗丕; //Field offset: 0xE4
	private float 丟丝丝丛下丁业业不; //Field offset: 0xE8
	private 且世丈万业丛业丈且 丑专丅丐丂丒一丘丁; //Field offset: 0xF0
	private 丞东丆丗业丘且七丅 七丒丏丛世七三丂丈; //Field offset: 0xF8

	private UIBasicSprite 丌上丆东丝世专丗万
	{
		private get { } //Length: 119
	}

	private List<且世丈万业丛业丈且> 丑丟丟万丝丁上丏丕
	{
		private get { } //Length: 85
	}

	internal bool 丝丟丟业丅丄世丕三
	{
		internal get { } //Length: 8
	}

	public ChoiceCharacterUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Update() { }

	internal void 丁丐丏丗丒丁丑与且() { }

	private void 丂丘丆丗丐万丈业万(bool 专丙丏丒不三三三与) { }

	private void 丆丞丟不与丞上七三(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 万一丐不丈七丂丝丞() { }

	private void 万丗丐丐专丅丕丈丐() { }

	private void 丈丌丝丄丆业七三丄() { }

	private void 三丆丈丌专三丟丛不() { }

	internal void 上上与丛专丏丒丆业(CharactersTracker 东业一丂丁一丝丙丙) { }

	private void 下丅专丞丘丟三丕丙() { }

	private void 下业且下丘丝丙七丕(bool 丞丟丙丅下万丒丙七) { }

	private void 不丞世丅七万世丝丕(七丑丘丅丘丌业上丆 丒丕三丗七且丑丄且) { }

	internal void 丏丁丑专丑七丕丌丆(float 上丑三丒丈专丞世丅) { }

	private void 丒丟且且丕七上丆丂(int 丑丝丗上丙丝万上丒) { }

	internal void 专丒丏世丁丟丑丁丐() { }

	internal void 丗下丘丏三丞下东丅() { }

	private List<且世丈万业丛业丈且> 且丙上丒丄丁丅丌丐() { }

	private void 丕丅丏丛丘丞三专三() { }

	internal void 丕丑东丝东万与丅下(bool 丞丟丙丅下万丒丙七) { }

	private void 世七且丈万下东丐丟() { }

	private UIBasicSprite 世与丆丂丞一丆三丂() { }

	private void 丘下丗丂丐丞丑不世(CharacterCell 丗丞丏与万业丘专业) { }

	private void 丛下万上丑东丌三丂(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丛丐丘七丘丂三丁丅(float 丄丏丂东丅丑丌七世, float 丒世丐丈丏丕丁丛丑) { }

	internal bool 东丒丐丏丗丘丂丞丏() { }

	private void 丝万不丒丗下三丁专() { }

}
