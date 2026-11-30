//Type is in global namespace

[ExecuteInEditMode]
internal sealed class FlipbookAngleMeshHider : PGBehaviour
{
	[SerializeField]
	private Transform leftPos; //Field offset: 0x50
	[SerializeField]
	private Transform rightPos; //Field offset: 0x58
	[SerializeField]
	private Transform hiderPlane; //Field offset: 0x60
	[SerializeField]
	private Vector3 localNormal; //Field offset: 0x68

	public FlipbookAngleMeshHider() { }

	private void Update() { }

}
