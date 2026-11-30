//Type is in global namespace

public class ImposterFinalUI : MonoBehaviour
{
	public enum 丝三业丙丒丛丒上一 : int
	{
		AllTasksAreDone = 0,
		AllImpostersAreDead = 1,
		AllImpostersAreLeave = 2,
		SuccessfullSabotage = 3,
		TeamWereDefeted = 4,
	}

	public GameObject outroObject; //Field offset: 0x20
	public GameObject defeatObj; //Field offset: 0x28
	public GameObject winObj; //Field offset: 0x30
	public UILabel reasonLabel; //Field offset: 0x38
	[SerializeField]
	internal UIGrid grid; //Field offset: 0x40
	[SerializeField]
	internal PlayerIconImposterModeUI playerIcon; //Field offset: 0x48
	private List<PlayerIconImposterModeUI> 丏专丆上丟丁丌丏丒; //Field offset: 0x50
	private bool 丌丕丁丑丑专丟丄业; //Field offset: 0x58
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0x60
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0x68
	private Dictionary<丝三业丙丒丛丒上一, String> 丟丄不下丛丟丟专丄; //Field offset: 0x70

	public ImposterFinalUI() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void 且丈丂丈一丌丄丟丂(bool 上三丝丟丄七且丈下) { }

	internal void 业丁丞上丅丕专三丄(丝三业丙丒丛丒上一 丑与万三丙丈一丅丌, bool 上三丝丟丄七且丈下, bool 丞丘丌下业丝丑丆丞, List<丟一丌业丒三东七业> 丆七专丗丘七丛丂丙) { }

}
