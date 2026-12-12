//Type is in global namespace

internal sealed class InGameGUIPart_PlantTheBomb : InGameGUIPartContainer
{
	private enum 三丙七丑七丟丕丄与 : int
	{
		NotVisible = 0,
		Plant = 1,
		Defuse = 2,
	}

	private enum 丘丙丝且丄丕与一万 : int
	{
		Bomb = 0,
		Cutters = 1,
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
	private 三丙七丑七丟丕丄与 丕不丌三业丐一丌丞; //Field offset: 0xAC
	private float 丅丄丕丛丈下上不丏; //Field offset: 0xB0

	public InGameGUIPart_PlantTheBomb() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	internal void 丂七丟丟丄丅且丌丏(bool 丞丟丙丅下万丒丙七, bool 丞丁世不丙丗且丐丑 = false) { }

	internal void 丆丁丘丈上一业下丒(PlantingZone 丈业东丞丑且一丆丗) { }

	internal void 丆丛七业丛丄丄丝丁() { }

	internal void 三丆与丟丌七丈丝丌(PlantedBomb 下万丒丘下丘与丆且) { }

	internal void 三丟丆丟丝丅七东丅() { }

	private void 丏丙东且丅丆一丅丒() { }

	private void 丒东丏三丄东丈万专() { }

	internal void 专丂且七专丐上丞丙(bool 丞丟丙丅下万丒丙七) { }

	private void 丘丙丌专丒丝丛业上(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

	private void 业专且一丁上万一丂(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal void 丛不专丞一丆丌丕七(bool 专丙丏丒不三三三与, bool 下万丒丘下丘与丆且 = true) { }

	internal void 东丟业丏丄丕丟下丐() { }

	private void 丝丟丛万丈丛丏丘世(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

}
