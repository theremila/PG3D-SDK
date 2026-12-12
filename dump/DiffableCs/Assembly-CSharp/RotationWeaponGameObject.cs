//Type is in global namespace

public class RotationWeaponGameObject : MonoBehaviour
{
	internal enum 且丒下七丛下丒与三 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public 且丒下七丛下丒与三 axis; //Field offset: 0x20
	public float min; //Field offset: 0x24
	public float max; //Field offset: 0x28
	[SerializeField]
	private FirstPersonControlSharp firstPersonControlToUpdateRotations; //Field offset: 0x30
	private Transform 丐世上丕万丝上丐世; //Field offset: 0x38
	private Vector3 万万一丘丆丁丁丟丝; //Field offset: 0x40
	private Quaternion 丆东七丐东三一专丘; //Field offset: 0x4C
	private Quaternion 丄东三丈上丕丒丁丂; //Field offset: 0x5C
	private float 丌丈丈丑丗三且三丂; //Field offset: 0x6C

	public RotationWeaponGameObject() { }

	private void LateUpdate() { }

	private void SetActiveFalse() { }

	private void Start() { }

}
