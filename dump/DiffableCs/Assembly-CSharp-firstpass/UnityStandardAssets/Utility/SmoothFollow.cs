namespace UnityStandardAssets.Utility;

public class SmoothFollow : MonoBehaviour
{
	[SerializeField]
	private Transform target; //Field offset: 0x20
	[SerializeField]
	private float distance; //Field offset: 0x28
	[SerializeField]
	private float height; //Field offset: 0x2C
	[SerializeField]
	private float rotationDamping; //Field offset: 0x30
	[SerializeField]
	private float heightDamping; //Field offset: 0x34

	public SmoothFollow() { }

	private void LateUpdate() { }

	private void Start() { }

}
