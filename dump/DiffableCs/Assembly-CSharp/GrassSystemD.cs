//Type is in global namespace

public class GrassSystemD : MonoBehaviour
{
	internal class Node
	{
		public bool active; //Field offset: 0x10
		public Vector2 id; //Field offset: 0x14
		public Vector2 pos; //Field offset: 0x1C
		public List<Int32> Ids; //Field offset: 0x28
		public Vector3[] grassPoses; //Field offset: 0x30
		public Vector3[] grassUp; //Field offset: 0x38

		public int grassCount
		{
			 get { } //Length: 26
		}

		public Node() { }

		public int get_grassCount() { }

	}

	[SerializeField]
	private string TerrainName; //Field offset: 0x20
	[SerializeField]
	private Texture2D terrainTex; //Field offset: 0x28
	[SerializeField]
	private GameObject grassObj; //Field offset: 0x30
	public bool rotate; //Field offset: 0x38
	public bool RandomRotation; //Field offset: 0x39
	[SerializeField]
	private List<CustomLod> grassPull; //Field offset: 0x40
	private List<Boolean> 丝下与且丐丏丕丑且; //Field offset: 0x48
	[SerializeField]
	private int pullSize; //Field offset: 0x50
	[SerializeField]
	private int startPullSize; //Field offset: 0x54
	[SerializeField]
	private int maxPullSize; //Field offset: 0x58
	[SerializeField]
	private Transform player; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private Node[] nodes; //Field offset: 0x68
	[SerializeField]
	private Node[] adjacentNodes; //Field offset: 0x70
	private Node[] 世丏丞丌万专丗丏丁; //Field offset: 0x78
	[Header("width of node in meters")]
	[SerializeField]
	private float width; //Field offset: 0x80
	[Header("width and heigth of grid")]
	[SerializeField]
	private int gridWidth; //Field offset: 0x84
	[SerializeField]
	private int grassDensity; //Field offset: 0x88
	[SerializeField]
	private int X; //Field offset: 0x8C
	[SerializeField]
	private int Y; //Field offset: 0x90
	[SerializeField]
	private Vector2 minPos; //Field offset: 0x94
	[SerializeField]
	private Vector2 maxPos; //Field offset: 0x9C
	private Vector3 丗丝丑丛业丟下专丏; //Field offset: 0xA4
	private bool 丝丈万丙丞丒丁丙与; //Field offset: 0xB0
	[SerializeField]
	private float cullingDistance; //Field offset: 0xB4
	private int 丆下丙丂丂丒专丌丈; //Field offset: 0xB8
	private int 丐丏世丟丌丄丂专丙; //Field offset: 0xBC
	private float 不东丁丒三三丂丏丛; //Field offset: 0xC0
	private Vector3 丈丂丄丙丆丟业丞丘; //Field offset: 0xC4
	[SerializeField]
	private float trashHold; //Field offset: 0xD0
	[SerializeField]
	private bool debug; //Field offset: 0xD4

	private bool 一且上丈东丗上丅丝
	{
		private get { } //Length: 494
	}

	public GrassSystemD() { }

	private void OnDrawGizmos() { }

	private void Start() { }

	private void Update() { }

	private void 丄七业丂丞丆丂不下() { }

	private void 丄丄丕丞东丗丂丄与() { }

	private void 丆丟丈丑丄丆丑丘丑() { }

	private void 三七丘业丟丕丗丆东(Node 一万丄与与丟下丕丂) { }

	private void 下丈丆万一丅三丑七() { }

	private int 丒下与丒业世丙万丗(int 丈丞丗丞丞丂世丆丒, int 丅三丟丌不丙丙丆世) { }

	private void 世上丏丄丝丏与三与(Node 一万丄与与丟下丕丂) { }

	private bool 世世丅专业三丒世丐(int 丈丞丗丞丞丂世丆丒, int 丅三丟丌不丙丙丆世) { }

	private void 丘丂丐世万丒世丂业() { }

	private bool 丙丅丟丙丕丛上丐七() { }

}
