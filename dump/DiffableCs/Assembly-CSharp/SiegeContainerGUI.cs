//Type is in global namespace

public class SiegeContainerGUI : MonoBehaviour
{
	public UISprite progressSprite; //Field offset: 0x20
	public UISprite[] colorSprites; //Field offset: 0x28
	public UISprite[] inverseColorSprites; //Field offset: 0x30
	public UISprite fortBackground; //Field offset: 0x38
	public UIWidget lastProgress; //Field offset: 0x40
	public GameObject backwardArrow; //Field offset: 0x48
	public GameObject[] forwardArrows; //Field offset: 0x50
	public UILabel myTeamScore; //Field offset: 0x58
	public UILabel enemyTeamScore; //Field offset: 0x60
	public GameObject checkpointObj; //Field offset: 0x68
	private UISprite[] 丑不三丁丄丈且丒丏; //Field offset: 0x70
	public float barWidth; //Field offset: 0x78
	public float progressWidth; //Field offset: 0x7C
	private bool 七丕丗丏万丅丛丗丁; //Field offset: 0x80
	private bool 七丕下丒丒东丈丕丆; //Field offset: 0x81
	private bool 丘丙上专丈丛丝丙三; //Field offset: 0x82
	private Color 丏与丆三一七七万上; //Field offset: 0x84
	private Color 丕丈丛丒一丂与与丏; //Field offset: 0x94
	public TweenColor fortHitTween; //Field offset: 0xA8
	[SerializeField]
	private UILabel _place; //Field offset: 0xB0
	[SerializeField]
	private GameObject _progress; //Field offset: 0xB8

	public SiegeContainerGUI() { }

	private void Awake() { }

	public void SetCheckpointCount(int 且丌丑丟丟一世不丙) { }

	public void SetTramMoveSpeed(int 下丒丄且丙丘专上三, bool 丆丄下世丄世丈丕丆) { }

	public void ShowFortHit() { }

	public void UpdateProgress(万丗丐业丝丞丕且且 丈丟丌丞丕丛东丛丄) { }

	public void UpdateTeam(bool 丒下世三专专七丟丝) { }

	public void UpdateUI(bool 丛一上与丛丑上世一, int 与丐不业丒丕丛丒一, int 丐丕丗丁丂丅七丆丐, 万丗丐业丝丞丕且且 丞丐三丒丅七业专东) { }

	internal void 不丌丅七丆万丄丝不(bool 丘丄丌丂丒与丟万下) { }

	private void 不东丛丁业丂丌七丟(bool 丟丗丗东丟丁东且丝, 万丗丐业丝丞丕且且 丈丟丌丞丕丛东丛丄) { }

	private string 业丛且丂万丏丑丅丕() { }

}
