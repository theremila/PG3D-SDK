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
	private float 丛丌丙丟东一丏丞丞; //Field offset: 0x78
	[SerializeField]
	private float grayBlinkDelay; //Field offset: 0x7C
	[SerializeField]
	private float colorBlinkDelay; //Field offset: 0x80
	private bool 世业丂丆丅万东丑丘; //Field offset: 0x84

	internal ButtonHandler 七丏丛丞下丐七且与
	{
		internal get { } //Length: 5
	}

	internal GameObject 丏丌丈一与丅丕丌丐
	{
		internal get { } //Length: 5
	}

	internal GameStageEvent 丗丅丐下业丙丂丙下
	{
		internal get { } //Length: 5
	}

	internal ProgressBarUI 丝丕丟丕七丄三丛与
	{
		internal get { } //Length: 5
	}

	public InGameGUIPart_FortAttack() { }

	private void Awake() { }

	public void TankDestroyedBlink(Color 丅且丘丆世丑丙丁丂) { }

	private void Update() { }

	private void 一丛三东下下丘上世(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 七一丕不丒丏丄丐且() { }

	internal GameStageEvent 丕丅七七丌丑世专丗() { }

	internal ProgressBarUI 丙丌丆与一丆丄不丑() { }

	internal ButtonHandler 业丙丕丄一上丑丝专() { }

	internal GameObject 丟丑七业丘与丄不且() { }

}
