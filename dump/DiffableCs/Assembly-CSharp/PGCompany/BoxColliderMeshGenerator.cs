namespace PGCompany;

[ExecuteInEditMode]
public class BoxColliderMeshGenerator : MonoBehaviour
{
	public MeshRenderer mRen; //Field offset: 0x20
	public MeshFilter mF; //Field offset: 0x28
	public BoxCollider bCol; //Field offset: 0x30

	public BoxColliderMeshGenerator() { }

}
