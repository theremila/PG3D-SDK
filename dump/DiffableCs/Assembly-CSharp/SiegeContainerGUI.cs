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
	private UISprite[] 三专丐且世上丄丛丅; //Field offset: 0x70
	public float barWidth; //Field offset: 0x78
	public float progressWidth; //Field offset: 0x7C
	private bool 丝丆下丆丑丘且下丟; //Field offset: 0x80
	private bool 七丞丌丈不与丆丑丐; //Field offset: 0x81
	private bool 丂丂丂丄七丁丐且丑; //Field offset: 0x82
	private Color 专专上业丘业丛丈与; //Field offset: 0x84
	private Color 丌丘丄丆丏丁丒世丛; //Field offset: 0x94
	public TweenColor fortHitTween; //Field offset: 0xA8
	[SerializeField]
	private UILabel _place; //Field offset: 0xB0
	[SerializeField]
	private GameObject _progress; //Field offset: 0xB8

	public SiegeContainerGUI() { }

	private void Awake() { }

	public void SetCheckpointCount(int 丗丟世下不不丂丄丁) { }

	public void SetTramMoveSpeed(int 丘业七丙丏丙东下三, bool 七上不丕丕丈一万丕) { }

	public void ShowFortHit() { }

	public void UpdateProgress(丏丏丒丘丙丞下万下 丈丞上万丈丁东专丐) { }

	public void UpdateTeam(bool 不七丑丟丞丟丞东七) { }

	public void UpdateUI(bool 七丕丁丆丑七丙丑丅, int 七万丘丈丛丂丒丑丏, int 下丕丙丁丑且丆下丘, 丏丏丒丘丙丞下万下 丗丄专丐丌专且万丈) { }

	internal void 丆丛且上下七丘上丌(bool 丄三与丕丄且丑丐专) { }

	private string 丒丝东丞丂一丁丅丒() { }

	private void 丟与丙下丐万专丏专(bool 丏且一丞下与丙丈丈, 丏丏丒丘丙丞下万下 丈丞上万丈丁东专丐) { }

}
