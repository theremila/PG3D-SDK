//Type is in global namespace

public class InGameGUIPart_FortAttack : InGameGUIPartContainer
{
	public static InGameGUIPart_FortAttack instance; //Field offset: 0x0
	[SerializeField]
	internal SiegeContainerGUI containerUI; //Field offset: 0x28
	public UILabel tankHealthLabel; //Field offset: 0x30
	public UISprite tankRepairProgress; //Field offset: 0x38
	public Color defaultTankRepairColor; //Field offset: 0x40
	public FortKilledByUI killedByUI; //Field offset: 0x50
	[SerializeField]
	private ProgressBarUI _progressBar; //Field offset: 0x58
	[SerializeField]
	private GameObject _injuryPanel; //Field offset: 0x60
	[SerializeField]
	private GameStageEvent _fortDefenceMainLabel; //Field offset: 0x68
	[SerializeField]
	private ButtonHandler _respawnNowButton; //Field offset: 0x70
	private float 丗专一丅丝万世下丏; //Field offset: 0x78
	[SerializeField]
	private float grayBlinkDelay; //Field offset: 0x7C
	[SerializeField]
	private float colorBlinkDelay; //Field offset: 0x80
	private bool 丙七丌不丂不丕丗上; //Field offset: 0x84

	internal GameObject 一丂丑丅丅丙东七丘
	{
		internal get { } //Length: 5
	}

	internal ButtonHandler 丆丝不且丟丟丘丄丑
	{
		internal get { } //Length: 5
	}

	internal ProgressBarUI 专三七下东三丕业世
	{
		internal get { } //Length: 5
	}

	internal GameStageEvent 丙丐世丈业七丟丐丂
	{
		internal get { } //Length: 5
	}

	public InGameGUIPart_FortAttack() { }

	private void Awake() { }

	public void TankDestroyedBlink(Color 丅丕丗业丄与上七丞) { }

	private void Update() { }

	private void 丄业丈丏万丁丐业丛() { }

	internal ProgressBarUI 丈丅丁一丒东不上一() { }

	internal ButtonHandler 上与丌世丗丗丈下一() { }

	internal GameObject 丌丐丑丘业丞丝业与() { }

	internal GameStageEvent 丝丏丑丌世七丂专一() { }

	private void 丞丆丈下丌专丒三不(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

}
