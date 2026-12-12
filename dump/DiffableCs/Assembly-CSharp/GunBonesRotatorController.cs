//Type is in global namespace

public class GunBonesRotatorController : MonoBehaviour
{
	private enum 丄丁丗丂与丟丄七丕 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	[Header("Gun settings")]
	[SerializeField]
	private Transform[] gunBones; //Field offset: 0x20
	[SerializeField]
	private bool invertRotation; //Field offset: 0x28
	[SerializeField]
	private bool invertRotationDouble; //Field offset: 0x29
	[SerializeField]
	private 丄丁丗丂与丟丄七丕 gunRotationAxis; //Field offset: 0x2C
	[SerializeField]
	private bool rotateRight; //Field offset: 0x30
	[Header("Rotation settings")]
	[SerializeField]
	private float gunMaxRotationSpeed; //Field offset: 0x34
	[SerializeField]
	private float gunSpinUpTime; //Field offset: 0x38
	[SerializeField]
	private float gunSpinDownTime; //Field offset: 0x3C
	private float 丕丄丑丝丒丌不东万; //Field offset: 0x40
	private float 七丄丘且不丑丄丌一; //Field offset: 0x44
	private int 丘一业丒丗丅下丙东; //Field offset: 0x48
	private bool 万丄丆丟下丒丌三丝; //Field offset: 0x4C
	private WeaponSounds 丙丗丛丟丁万丕东世; //Field offset: 0x50
	private float 丞七丌一与业丞且丌; //Field offset: 0x58
	private float 丆业不一丗丏一不专; //Field offset: 0x5C
	internal float 丆不一下丈丞丅七丈; //Field offset: 0x60
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0x64
	public int currentInstantShoot; //Field offset: 0x68
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0x6C
	private bool 丁丏丂丘丁丝丁丗丕; //Field offset: 0x6D

	public GunBonesRotatorController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 丅专与一丐七丏丒上() { }

	internal void 与丟丘且丐丙丆丏丗() { }

	internal void 丕丒丝丞与东下丏丕() { }

	internal void 丘丕与东丂丑丑丕万() { }

	private void 丝丄七一三三丑与七() { }

	private void 丝丄七一三三丑与七(Transform 且丏且七丑专三东丏, bool 七丘丑上一且丌世丘 = false) { }

}
