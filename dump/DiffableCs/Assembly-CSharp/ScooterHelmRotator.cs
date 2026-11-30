//Type is in global namespace

public class ScooterHelmRotator : MonoBehaviour
{
	[SerializeField]
	private Transform helmBone; //Field offset: 0x20
	[SerializeField]
	private float maxRotation; //Field offset: 0x28
	[SerializeField]
	private float rotationModifier; //Field offset: 0x2C

	public ScooterHelmRotator() { }

	private void LateUpdate() { }

}
