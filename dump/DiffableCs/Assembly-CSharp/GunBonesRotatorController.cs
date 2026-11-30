//Type is in global namespace

public class GunBonesRotatorController : MonoBehaviour
{
	private enum 丆七丞专丒下丟丅丛 : int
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
	private 丆七丞专丒下丟丅丛 gunRotationAxis; //Field offset: 0x2C
	[SerializeField]
	private bool rotateRight; //Field offset: 0x30
	[Header("Rotation settings")]
	[SerializeField]
	private float gunMaxRotationSpeed; //Field offset: 0x34
	[SerializeField]
	private float gunSpinUpTime; //Field offset: 0x38
	[SerializeField]
	private float gunSpinDownTime; //Field offset: 0x3C
	private float 丆东世丌一丒丛丟丄; //Field offset: 0x40
	private float 丒丗上七丏丅丄丌丛; //Field offset: 0x44
	private int 丕丆不丕业不丙丒丒; //Field offset: 0x48
	private bool 丐世丟丛丁丒三丑东; //Field offset: 0x4C
	private WeaponSounds 丞丙丕丁丄丄丛丅丐; //Field offset: 0x50
	private float 与丑与丕丟丅专三万; //Field offset: 0x58
	private float 丁七七一丌万东丈东; //Field offset: 0x5C
	internal float 上丗丁不丂丘世下丛; //Field offset: 0x60
	[SerializeField]
	internal bool shouldStopRotationForReloading; //Field offset: 0x64
	public int currentInstantShoot; //Field offset: 0x68
	[Header("Затычка для босса кубика")]
	public bool identityRotation; //Field offset: 0x6C
	private bool 丟不丗丏丟丅丄万世; //Field offset: 0x6D

	public GunBonesRotatorController() { }

	private void LateUpdate() { }

	private void Start() { }

	internal void 一世专丏丕万丕专丝() { }

	internal void 丁世丟丟丁丙七东世() { }

	internal void 丄丛东丏丏三丁一与() { }

	private void 且丆丕上丕七丈业丆() { }

	private void 且丆丕上丕七丈业丆(Transform 专一丝下丂一东丐丁, bool 一丒不且不丟七丐丗 = false) { }

	internal void 世业七下且丂东丐丛() { }

}
