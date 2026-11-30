//Type is in global namespace

internal sealed class InGameGUIPart_PlantTheBomb : InGameGUIPartContainer
{
	private enum 上丌丝一东丗丝丟丏 : int
	{
		Bomb = 0,
		Cutters = 1,
	}

	private enum 丕与丄丘世丕不丞万 : int
	{
		NotVisible = 0,
		Plant = 1,
		Defuse = 2,
	}

	[Header("Buttons")]
	[SerializeField]
	private PlantingButton plantButton; //Field offset: 0x28
	[SerializeField]
	private PlantingButton defuseButton; //Field offset: 0x30
	[SerializeField]
	private Color colBlue; //Field offset: 0x38
	[SerializeField]
	private Color colRed; //Field offset: 0x48
	[SerializeField]
	private Color colOrange; //Field offset: 0x58
	[SerializeField]
	private Color colWhite; //Field offset: 0x68
	public PlantTheBombScoresPanel scoresPanel; //Field offset: 0x78
	public PlantTheBombNotificationsSystem notificationsSystem; //Field offset: 0x80
	[SerializeField]
	private GameObject goalsContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject goalIconBomb; //Field offset: 0x90
	[SerializeField]
	private GameObject goalIconCutters; //Field offset: 0x98
	[SerializeField]
	public GameObject enableOnSuccessfulCompletion; //Field offset: 0xA0
	public bool needShowBombTween; //Field offset: 0xA8
	private 丕与丄丘世丕不丞万 业东丄丛丏上三丅七; //Field offset: 0xAC
	private float 丂丝丌东丑上七丛三; //Field offset: 0xB0

	public InGameGUIPart_PlantTheBomb() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	internal void 一与丁世丘丏丑丛丟(PlantedBomb 万不且专一丝业丙一) { }

	private void 丄丙与丏丌丟不丂下(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal void 丄丝丟丅丆丕丕丏一(bool 且三丆丈丙丏东丏业, bool 万不且专一丝业丙一 = true) { }

	private void 三丅上上一丟丕丙丘(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

	internal void 三丝丗丏丏丏丐万不() { }

	internal void 上万上且上万上万丙(bool 丞丟丟上七丗不下丐) { }

	internal void 与丆不与一下丙不丐() { }

	internal void 专业丆丙七不丂丝丑(bool 丞丟丟上七丗不下丐, bool 上丛东一三专丟不丈 = false) { }

	internal void 丗丘丐东丈丙东丙丛(PlantingZone 丒丁丞万丅丏万且丘) { }

	internal void 世丑丘丐丝一下丝丞() { }

	private void 丛丞上专丈万丟丄丈() { }

	private void 丟一丝三东丙上丂七(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丟丏一世不丑一丛丅() { }

}
