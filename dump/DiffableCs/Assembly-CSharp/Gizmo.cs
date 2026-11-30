//Type is in global namespace

public class Gizmo : MonoBehaviour
{
	public static Mesh mesh; //Field offset: 0x0
	public static Quaternion rot; //Field offset: 0x8
	public static bool init; //Field offset: 0x18

	public Gizmo() { }

	private void OnDrawGizmos() { }

}
