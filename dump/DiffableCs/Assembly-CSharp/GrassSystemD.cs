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
	private List<Boolean> 丒丙与丞丄与丂世上; //Field offset: 0x48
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
	private Node[] 丑丐东一一丂丕丑一; //Field offset: 0x78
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
	private Vector3 与业丟丌丗丗上丒业; //Field offset: 0xA4
	private bool 一丝丘业上丌丌丗业; //Field offset: 0xB0
	[SerializeField]
	private float cullingDistance; //Field offset: 0xB4
	private int 七不业丂不专丞丐丁; //Field offset: 0xB8
	private int 丝丏丂且七丝丗七丑; //Field offset: 0xBC
	private float 世专丌万丗东丒丛丐; //Field offset: 0xC0
	private Vector3 丌与东一丁不万丟东; //Field offset: 0xC4
	[SerializeField]
	private float trashHold; //Field offset: 0xD0
	[SerializeField]
	private bool debug; //Field offset: 0xD4

	private bool 专业丌三丒丅三不丛
	{
		private get { } //Length: 494
	}

	public GrassSystemD() { }

	private void OnDrawGizmos() { }

	private void Start() { }

	private void Update() { }

	private void 丁丐丛丆丒上丕丝丏() { }

	private void 七丕丟丞丟下丁丕下(Node 丂丁三万丗万东七丞) { }

	private int 七丟七丌且且丌东世(int 丛丟丆丅丆丞丟丗丁, int 世下业丈东丟万丝丂) { }

	private bool 丅丂与一丅上丕丒一(int 丛丟丆丅丆丞丟丗丁, int 世下业丈东丟万丝丂) { }

	private void 丅丐丝丕丕丒丗一万() { }

	private bool 丆丒丗一丈丟丝丒专() { }

	private void 下七丕丕万丅丅丟丑() { }

	private void 世且丛专上丈东丐丂() { }

	private void 丛上丄丙丗丘丑丆丐() { }

	private void 丞世丄丝丈万下七下(Node 丂丁三万丗万东七丞) { }

}
