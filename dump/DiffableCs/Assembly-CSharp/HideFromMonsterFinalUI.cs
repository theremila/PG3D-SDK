//Type is in global namespace

public class HideFromMonsterFinalUI : MonoBehaviour
{
	public enum 丟丄东丑丘丞丟丅东 : int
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
	private bool 世业丌丛丌丈丌万丈; //Field offset: 0xB0
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0xB8
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0xC0
	private Dictionary<丟丄东丑丘丞丟丅东, String> 丕不丑丞丛业丝丄上; //Field offset: 0xC8
	private float 丞丙上七丂七丆三丌; //Field offset: 0xD0
	private float 万丒不丆丝丂一丗丙; //Field offset: 0xD4

	public HideFromMonsterFinalUI() { }

	private void LateUpdate() { }

	private void Start() { }

	private void 丆丌丅专三丗丗丘三(bool 丆丅与丄丟万一上丗) { }

	internal void 丈丞丟丂丘丆业七丐(float 丛东业且上专上七且) { }

	internal void 丐且世万丏世丘一丌(丟丄东丑丘丞丟丅东 丑丛世万丁与丁丄丆, bool 丆丅与丄丟万一上丗, bool 丞业丐丄专专且七丛, List<丆不一专万丒下上丅> 东七且丏七丅与丘七) { }

	internal void 丟丏一丘东丒业丈丟() { }

}
