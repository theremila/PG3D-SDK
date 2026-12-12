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

		internal SidePiece 丁丗一不丏丘东丕丕(SidePieceInfo sideInfo) { }

	}

	private struct SidePieceInfo
	{
		public SidePiece side; //Field offset: 0x0
		public HexCoords hex; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丏下不与与丝丄丌万
	{
		public HexPosition tile; //Field offset: 0x10
		public HexChunk <>4__this; //Field offset: 0x18

		public 丏下不与与丝丄丌万() { }

		internal Vector3 丈丑一丕万专丒东丙(Vector3 vert) { }

		internal bool 丛丒业世丕业丘丌丌(SidePieceInfo sideInfo) { }

	}

	[CompilerGenerated]
	private sealed class 业丆丝三世与丛与丁
	{
		public HexCoords tile; //Field offset: 0x10
		public int sideIndex; //Field offset: 0x18

		public 业丆丝三世与丛与丁() { }

		internal bool 一丞丁丙丕与且三三(SidePieceInfo sidePieceInfo) { }

		internal bool 丐万丌丕丁丌丗丑丒(SidePieceInfo sidePieceInfo) { }

	}

	[CompilerGenerated]
	private sealed class 丝七专丟丞万丑丛丏
	{
		public int startingTriIndex; //Field offset: 0x10

		public 丝七专丟丞万丑丛丏() { }

		internal int 丙丕业且丈丛丁丐丈(int index) { }

	}

	[CompilerGenerated]
	private sealed class 丟丈丐七丈丁丈丛丅
	{
		public HexCoords coords; //Field offset: 0x10

		public 丟丈丐七丈丁丈丛丅() { }

		internal bool 丌东丝三丌业丟丛丞(HexPosition tile) { }

	}

	[HideInInspector]
	public HexCoords upperBounds; //Field offset: 0x20
	[HideInInspector]
	public HexCoords lowerBounds; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private float tileDiameter; //Field offset: 0x30
	private MeshFilter 丒不丏丅且下不丆丒; //Field offset: 0x38
	private MeshCollider 丈专丅丗丗丅丅丕三; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<SidePieceInfo> sidePieces; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private List<HexPosition> tiles; //Field offset: 0x50
	[CompilerGenerated]
	private bool <丕且丞上丏丙七万丘>k__BackingField; //Field offset: 0x58

	public MeshCollider 一且丘丏丝丕丙丈丏
	{
		 get { } //Length: 141
	}

	public private bool 丄丙万丟下与专不丗
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float 不丄丂下丘业与丛业
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Material 不丘丞丗丛丙丌丗丈
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public IList<HexPosition> 丏丙下丄一丆东丂万
	{
		 get { } //Length: 5
	}

	public MeshFilter 专丅七专世丐丑丛业
	{
		 get { } //Length: 141
	}

	public HexChunk() { }

	public void GenerateMesh(GameObject 丘丘一丕丄一丝七上) { }

	[CompilerGenerated]
	public bool get_Dirty() { }

	public Material get_Material() { }

	public MeshCollider get_MeshCollider() { }

	public MeshFilter get_MeshFilter() { }

	public float get_TileDiameter() { }

	public IList<HexPosition> get_Tiles() { }

	public void set_Material(Material 丞丟丙丅下万丒丙七) { }

	public void set_TileDiameter(float 丞丟丙丅下万丒丙七) { }

	internal void 上丑三丈丅丕与业丈() { }

	internal void 丑丑丙丂丕万丂专不(HexPosition 上丁丄东专丅丂丏下) { }

	internal void 专不丘丐专丛丄丕丁(HexCoords 丑丛专不丏丑丆世丆, HexCoords 丛丒与丁与与与下丐) { }

	internal void 丙专且丆丐丛与丘丛(HexCoords 丟且丐丈丙七丙丟丑) { }

	internal void 业七丁丞世不丘丐丞(HexCoords 丑丛专不丏丑丆世丆, HexCoords 丛丒与丁与与与下丐, float 丟且丗与丙丛七丗万) { }

	[CompilerGenerated]
	private void 丟丟下上一上丏丆东(bool 丞丟丙丅下万丒丙七) { }

}
