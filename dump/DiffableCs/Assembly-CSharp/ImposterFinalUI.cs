//Type is in global namespace

public class ImposterFinalUI : MonoBehaviour
{
	public enum 丟丄东丑丘丞丟丅东 : int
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
	private List<PlayerIconImposterModeUI> 业丒丏业丕一丗丄丟; //Field offset: 0x50
	private bool 世业丌丛丌丈丌万丈; //Field offset: 0x58
	[SerializeField]
	private AudioSource impostersWinsSound; //Field offset: 0x60
	[SerializeField]
	private AudioSource crewmenWinSound; //Field offset: 0x68
	private Dictionary<丟丄东丑丘丞丟丅东, String> 丕不丑丞丛业丝丄上; //Field offset: 0x70

	public ImposterFinalUI() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void 丆丌丅专三丗丗丘三(bool 丆丅与丄丟万一上丗) { }

	internal void 丐且世万丏世丘一丌(丟丄东丑丘丞丟丅东 丑丛世万丁与丁丄丆, bool 丆丅与丄丟万一上丗, bool 丞业丐丄专专且七丛, List<丆不一专万丒下上丅> 东七且丏七丅与丘七) { }

}
