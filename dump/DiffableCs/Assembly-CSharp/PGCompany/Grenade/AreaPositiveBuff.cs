namespace PGCompany.Grenade;

public class AreaPositiveBuff : MonoBehaviour
{
	private enum 丒一丆丝且丞东丞丈 : int
	{
		BonusSpeed = 0,
		BonusAttack = 1,
	}

	[Header("Settings effects")]
	[SerializeField]
	private 丒一丆丝且丞东丞丈[] arrayAreaPositiveEffec; //Field offset: 0x20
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
	private Player_move_c 丘不不上丝丘丛世不; //Field offset: 0x40
	private bool 丆丕丅丑丏丈丁丘丌; //Field offset: 0x48
	private float 东且专丁丄丐丁上且; //Field offset: 0x4C
	private int 专丛一丅丌一业丈七; //Field offset: 0x50
	private List<Transform> 上东与丌丆世下丕丝; //Field offset: 0x58
	private Transform 丄下万丗世丑丐世丟; //Field offset: 0x60
	private bool 丂丑上一丆七丕且万; //Field offset: 0x68
	private bool 丏丌丙丑业丞世丑丞; //Field offset: 0x69

	public AreaPositiveBuff() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	private void 七丏丞丄三万丟下丛() { }

	private void 丒不丅丙丛丗丐丄丗(Transform 下丑丞丛丛丏世丐丆) { }

	internal void 丗与一丏万丟三丘丅(int 丟丑东不丟万丒三下) { }

	private void 且下丄一丆丂丟丂且(Transform 下丑丞丛丛丏世丐丆) { }

	internal void 世丞万丘丞三丌与七(Player_move_c 丂丒丁丂丕丈丑丞丝) { }

}
