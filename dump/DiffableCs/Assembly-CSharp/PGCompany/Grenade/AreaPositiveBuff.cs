namespace PGCompany.Grenade;

public class AreaPositiveBuff : MonoBehaviour
{
	private enum 业丙丝丅丙丐不丆万 : int
	{
		BonusSpeed = 0,
		BonusAttack = 1,
	}

	[Header("Settings effects")]
	[SerializeField]
	private 业丙丝丅丙丐不丆万[] arrayAreaPositiveEffec; //Field offset: 0x20
	[SerializeField]
	private float radiusDetectTarget; //Field offset: 0x28
	[SerializeField]
	private float oneTimeEffect; //Field offset: 0x2C
	[SerializeField]
	private float bonusSpeedCoeff; //Field offset: 0x30
	[SerializeField]
	private float bonusAttackCoeff; //Field offset: 0x34
	[SerializeField]
	private bool isIncludeOwnPlayer; //Field offset: 0x38
	[SerializeField]
	private bool isIncludeTeammates; //Field offset: 0x39
	[SerializeField]
	private bool isIncludePets; //Field offset: 0x3A
	[SerializeField]
	private bool isIncludeTurrets; //Field offset: 0x3B
	[SerializeField]
	private bool isIncludeVehicles; //Field offset: 0x3C
	[SerializeField]
	private bool isIncludeOwnVehicle; //Field offset: 0x3D
	private Player_move_c 丞丛不且且一丄丞丗; //Field offset: 0x40
	private bool 三一万丟丕业丞丐丟; //Field offset: 0x48
	private float 丒丁专丝丂丕丛世世; //Field offset: 0x4C
	private int 不专不丙丒丏丙专世; //Field offset: 0x50
	private List<Transform> 丄世与上丙东与丙丈; //Field offset: 0x58
	private Transform 丅丈业丐专丝三丆下; //Field offset: 0x60
	private bool 丂丂丅丄丙丂一专丟; //Field offset: 0x68
	private bool 万丆丅丗业丆丈丗丒; //Field offset: 0x69

	public AreaPositiveBuff() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	private void 三丛丟万丛东丌世丅(Transform 上世业且丁丝且丆丘) { }

	internal void 下丛丛七专丏丌丏不(Player_move_c 上下业三下丂丝丕不) { }

	private void 丗东东丈丗丞不与丗(Transform 上世业且丁丝且丆丘) { }

	internal void 丕丝且丝东丞上丌三(int 丐丅丙丗与业丌上丅) { }

	private void 丞下丙丂七丅丁丑丂() { }

}
