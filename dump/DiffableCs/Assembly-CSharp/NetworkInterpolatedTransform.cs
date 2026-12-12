//Type is in global namespace

internal sealed class NetworkInterpolatedTransform : MonoBehaviour
{
	[SerializeField]
	internal Player_move_c playerMovec; //Field offset: 0x20
	public bool isStartAngel; //Field offset: 0x28
	public Vector3 correctPlayerPos; //Field offset: 0x2C
	public Quaternion correctPlayerRot; //Field offset: 0x38
	private Transform 丙业丝业专丂且与一; //Field offset: 0x48

	public NetworkInterpolatedTransform() { }

	private void Awake() { }

	public void StartAngel() { }

}
