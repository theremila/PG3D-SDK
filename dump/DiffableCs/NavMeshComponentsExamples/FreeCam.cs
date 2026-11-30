//Type is in global namespace

public class FreeCam : MonoBehaviour
{
	internal enum RotationAxes : int
	{
		MouseXAndY = 0,
		MouseX = 1,
		MouseY = 2,
	}

	public RotationAxes axes; //Field offset: 0x20
	public float sensitivityX; //Field offset: 0x24
	public float sensitivityY; //Field offset: 0x28
	public float minimumX; //Field offset: 0x2C
	public float maximumX; //Field offset: 0x30
	public float minimumY; //Field offset: 0x34
	public float maximumY; //Field offset: 0x38
	public float moveSpeed; //Field offset: 0x3C
	public bool lockHeight; //Field offset: 0x40
	private float rotationY; //Field offset: 0x44

	public FreeCam() { }

	private void Update() { }

}
