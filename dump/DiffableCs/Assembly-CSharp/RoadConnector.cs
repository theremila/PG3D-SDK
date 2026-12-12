//Type is in global namespace

[ExecuteInEditMode]
public class RoadConnector : MonoBehaviour
{
	public static List<RoadConnector> connectors; //Field offset: 0x0
	public static Mesh mesh; //Field offset: 0x8
	public Transform[] connections; //Field offset: 0x20
	public int currentConnection; //Field offset: 0x28
	public int currentRoad; //Field offset: 0x2C
	public MeshFilter mf; //Field offset: 0x30
	private float 上丆丄丛丌七丒上丞; //Field offset: 0x38

	private static RoadConnector() { }

	public RoadConnector() { }

	public static RoadConnector ClosestConnection(Vector3 丆丝七上丗丕丘丟丞) { }

	public void Connect(Waipoint 丆丟与丈丄丅与且下, bool 丗丑万丂不丈丅三丙) { }

	private void OnDisable() { }

	private void OnDrawGizmos() { }

	private void OnEnable() { }

	private void 丛丑丆与丝东丒丞丏() { }

}
