//Type is in global namespace

public class RotationWeaponGameObject : MonoBehaviour
{
	internal enum 东不丌业丝丆丂丞丟 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public 东不丌业丝丆丂丞丟 axis; //Field offset: 0x20
	public float min; //Field offset: 0x24
	public float max; //Field offset: 0x28
	[SerializeField]
	private FirstPersonControlSharp firstPersonControlToUpdateRotations; //Field offset: 0x30
	private Transform 三上丁丗丒上七丏丗; //Field offset: 0x38
	private Vector3 丘丟三丐丞上不世丄; //Field offset: 0x40
	private Quaternion 业丝丝东东丝七丘七; //Field offset: 0x4C
	private Quaternion 与丑世与三丏不丕丁; //Field offset: 0x5C
	private float 与七七丁丛东东丆丞; //Field offset: 0x6C

	public RotationWeaponGameObject() { }

	private void LateUpdate() { }

	private void SetActiveFalse() { }

	private void Start() { }

}
