namespace HexTiles;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class HexChunk : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SidePieceInfo, SidePiece> <>9__25_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal SidePiece 一丁不业世丟丆专丘(SidePieceInfo sideInfo) { }

	}

	private struct SidePieceInfo
	{
		public SidePiece side; //Field offset: 0x0
		public HexCoords hex; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 下丅东丕丟丈丁丘丒
	{
		public HexPosition tile; //Field offset: 0x10
		public HexChunk <>4__this; //Field offset: 0x18

		public 下丅东丕丟丈丁丘丒() { }

		internal bool 丁丙丗丝万丞丐七业(SidePieceInfo sideInfo) { }

		internal Vector3 专东上业丅丁丗一不(Vector3 vert) { }

	}

	[CompilerGenerated]
	private sealed class 丏丂且丕丈下丐下下
	{
		public int startingTriIndex; //Field offset: 0x10

		public 丏丂且丕丈下丐下下() { }

		internal int 丒丞万丟丑业丘丐丛(int index) { }

	}

	[CompilerGenerated]
	private sealed class 丒丁上丕下丘丕丅七
	{
		public HexCoords coords; //Field offset: 0x10

		public 丒丁上丕下丘丕丅七() { }

		internal bool 业三丝下业且世丗且(HexPosition tile) { }

	}

	[CompilerGenerated]
	private sealed class 丙丆不丘东丞不丒丅
	{
		public HexCoords tile; //Field offset: 0x10
		public int sideIndex; //Field offset: 0x18

		public 丙丆不丘东丞不丒丅() { }

		internal bool 丄丑丙与丞丂丙东丙(SidePieceInfo sidePieceInfo) { }

		internal bool 与与丗丁万业丕丙丁(SidePieceInfo sidePieceInfo) { }

	}

	[HideInInspector]
	public HexCoords upperBounds; //Field offset: 0x20
	[HideInInspector]
	public HexCoords lowerBounds; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private float tileDiameter; //Field offset: 0x30
	private MeshFilter 丘丑一丌上上业且上; //Field offset: 0x38
	private MeshCollider 丝七丟丟万丛丐业丘; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<SidePieceInfo> sidePieces; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private List<HexPosition> tiles; //Field offset: 0x50
	[CompilerGenerated]
	private bool <与丈丝七丏丆下东丆>k__BackingField; //Field offset: 0x58

	public IList<HexPosition> 万丛丄丗万不丏丒丈
	{
		 get { } //Length: 5
	}

	public Material 专丑丗丂丐上与丐东
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public private bool 且与丛丄丌上万三丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MeshFilter 世丄三与丕三丄丞丅
	{
		 get { } //Length: 141
	}

	public MeshCollider 丘一且丌丅且丟且丂
	{
		 get { } //Length: 141
	}

	public float 业且业丄丄上丆丁且
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public HexChunk() { }

	public void GenerateMesh(GameObject 丛丘丗丛万上丗下丛) { }

	[CompilerGenerated]
	public bool get_Dirty() { }

	public Material get_Material() { }

	public MeshCollider get_MeshCollider() { }

	public MeshFilter get_MeshFilter() { }

	public float get_TileDiameter() { }

	public IList<HexPosition> get_Tiles() { }

	public void set_Material(Material 丞丟丟上七丗不下丐) { }

	public void set_TileDiameter(float 丞丟丟上七丗不下丐) { }

	internal void 丄上丞一丟丐七丞三(HexCoords 丕丑丈丗七东业与下) { }

	internal void 下丛丑与丁丐丏世丟(HexCoords 丆丌不下丑丌上业丌, HexCoords 丐一与丞丈丕丞上丏, float 丂丈丛世丒丟丐一不) { }

	internal void 不丅丟专丙丆丒三丗(HexPosition 三三丟丝丕丝上丕专) { }

	internal void 不丒上丙丌丗丅丏丒() { }

	internal void 丗丁丂一丒丄丐丕世(HexCoords 丆丌不下丑丌上业丌, HexCoords 丐一与丞丈丕丞上丏) { }

	[CompilerGenerated]
	private void 丛丒丌丌上丕专丗丘(bool 丞丟丟上七丗不下丐) { }

}
