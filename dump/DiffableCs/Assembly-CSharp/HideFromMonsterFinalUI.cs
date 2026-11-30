//Type is in global namespace

public class HideFromMonsterFinalUI : MonoBehaviour
{
	public enum 丝三业丙丒丛丒上一 : int
	{
		AllTasksAreDone = 0,
		AllImpostersAreDead = 1,
		AllImpostersAreLeave = 2,
		SuccessfullSabotage = 3,
		TeamWereDefeted = 4,
		Timer = 5,
	}

	public GameObject containerThreeD; //Field offset: 0x20
	public GameObject containerTwoD; //Field offset: 0x28
	public GameObject containerVictory; //Field offset: 0x30
	public GameObject containerDefeat; //Field offset: 0x38
	public GameObject bgVictory; //Field offset: 0x40
	public GameObject bgDefeat; //Field offset: 0x48
	public GameObject semiHeaderVictoryCrew; //Field offset: 0x50
	public GameObject semiHeaderVictoryMonster; //Field offset: 0x58
	public GameObject semiHeaderDefeatCrew; //Field offset: 0x60
	public GameObject semiHeaderDefeatMonster; //Field offset: 0x68
	public GameObject outroObject; //Field offset: 0x70
	public GameObject defeatObj; //Field offset: 0x78
	public GameObject winObj; //Field offset: 0x80
	public UILabel[] reasonLabel; //Field offset: 0x88
	[SerializeField]
	private GameObject[] teeth; //Field offset: 0x90
	[SerializeField]
	internal HFMCharactersGrid charactersGrid; //Field offset: 0x98
	[SerializeField]
	internal UIGrid grid; //Field offset: 0xA0
	[SerializeField]
	internal PlayerIconImposterModeUI playerIcon; //Field offset: 0xA8
	private bool 丌丕丁丑丑专丟丄业; //Field offset: 0xB0
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0xB8
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0xC0
	private Dictionary<丝三业丙丒丛丒上一, String> 丟丄不下丛丟丟专丄; //Field offset: 0xC8
	private float 丂上丒丄丕丏丅专丁; //Field offset: 0xD0
	private float 下丌专丙丕丝东丄上; //Field offset: 0xD4

	public HideFromMonsterFinalUI() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 丆丅丆业三丒业业与() { }

	private void 且丈丂丈一丌丄丟丂(bool 上三丝丟丄七且丈下) { }

	internal void 丘丝丗丞丅东丝丗一(float 与与丏丟不丞专丁专) { }

	internal void 业丁丞上丅丕专三丄(丝三业丙丒丛丒上一 丑与万三丙丈一丅丌, bool 上三丝丟丄七且丈下, bool 丞丘丌下业丝丑丆丞, List<丟一丌业丒三东七业> 丆七专丗丘七丛丂丙) { }

}
