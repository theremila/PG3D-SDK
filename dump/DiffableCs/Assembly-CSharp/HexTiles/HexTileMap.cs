namespace HexTiles;

[SelectionBase]
public class HexTileMap : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HexChunk, IEnumerable`1<HexTileData>> <>9__23_0; //Field offset: 0x8
		public static Func<HexPosition, HexCoords> <>9__58_1; //Field offset: 0x10
		public static Action<GameObject> <>9__60_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal HexCoords 丂三下丈三下不丅丆(HexPosition pos) { }

		internal IEnumerable<HexTileData> 下丙丕丈丅丄丏丝丏(HexChunk chunk) { }

		internal void 丕世丏丒丆业丒丕丆(GameObject child) { }

	}

	[CompilerGenerated]
	private sealed class 一丌丏与丄与丄丁丗
	{
		public HexCoords position; //Field offset: 0x10

		public 一丌丏与丄与丄丁丗() { }

		internal bool 不一丘丗丛丑丞丏东(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丈丑丕丐丐专下一丞
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Func<HexPosition, Boolean> <>9__1; //Field offset: 0x18

		public 丈丑丕丐丐专下一丞() { }

		internal bool 一丈丏丗上丗丛不丞(HexPosition tile) { }

		internal bool 世万丘丐丆且三丄丟(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丒丄一丐丘丅丗下丐
	{
		public HexTileMap <>4__this; //Field offset: 0x10
		public Vector3 position; //Field offset: 0x18

		public 丒丄一丐丘丅丗下丐() { }

		internal Vector4 且丘丟与不业丐世丌(Vector3 v) { }

	}

	[CompilerGenerated]
	private sealed class 丒万丁丐三万七丒丌
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Material material; //Field offset: 0x18

		public 丒万丁丐三万七丒丌() { }

		internal bool 世丗丙丈丟丕丛丐丐(HexChunk c) { }

		internal bool 业下丁丌三丁丒下丄(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丗丅一万一上七丐专
	{
		public HexChunk chunk; //Field offset: 0x10

		public 丗丅一万一上七丐专() { }

		internal HexTileData 丏业丒丙丘且上下丂(HexPosition tile) { }

	}

	internal enum 丗丈丐丛丆丑丈丅丆 : int
	{
		Axial = 0,
		OffsetOddQ = 1,
		WorldSpacePosition = 2,
	}

	[CompilerGenerated]
	private sealed class 丛世下丆丑万且丝东
	{
		public HexCoords coords; //Field offset: 0x10

		public 丛世下丆丑万且丝东() { }

		internal bool 丌丛七丘不丒不丈与(HexTileData t) { }

	}

	[FormerlySerializedAs("hexWidth")]
	public float tileDiameter; //Field offset: 0x20
	[SerializeField]
	private bool drawHexPositionGizmos; //Field offset: 0x24
	[SerializeField]
	private int chunkSize; //Field offset: 0x28
	[SerializeField]
	private GameObject _tilePrefab; //Field offset: 0x30
	[SerializeField]
	private bool drawWireframeWhenSelected; //Field offset: 0x38
	[CompilerGenerated]
	private 丗丈丐丛丆丑丈丅丆 <丏且业丅上七丁业丅>k__BackingField; //Field offset: 0x3C
	private IList<HexChunk> 丁世丌丌一三丏丁丛; //Field offset: 0x40
	[SerializeField]
	private Material currentMaterial; //Field offset: 0x48
	private HexCoords 与丟七丄丕业丙丟丅; //Field offset: 0x50
	[CompilerGenerated]
	private IEnumerable<HexPosition> <下丞业丐丑丒丂丒丝>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IEnumerable<HexPosition> <丆丐丐丆丐丑专业丌>k__BackingField; //Field offset: 0x60

	private IList<HexChunk> 丂丆与丅东不丄一丈
	{
		private get { } //Length: 436
	}

	public Material 丄万丛三上丘丙三丌
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public GameObject 丆业丄且且七丏与丘
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public 丗丈丐丛丆丑丈丅丆 万丅业与丅七丙世丕
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IEnumerable<HexPosition> 不下不丟丑不丞七七
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int 丏丙上世丞丌丞丝丒
	{
		 get { } //Length: 6
		 set { } //Length: 127
	}

	private IEnumerable<HexTileData> 丏丙下丄一丆东丂万
	{
		private get { } //Length: 288
	}

	public HexCoords 专丐丘丐业丑丑丙丕
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool 丕下丞丁丏下丘丒丛
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public IEnumerable<HexPosition> 丙丅万丈上丁业丒上
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool 东业专业丄丘丏三专
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public HexTileMap() { }

	public void ClearAllTiles() { }

	public void ClearChunkCache() { }

	public bool ContainsTile(HexCoords 丆专丄丞丙丅业专专) { }

	public 丐丈东三一丙丐万一 CreateAndAddTile(HexPosition 上丁丄东专丅丂丏下, Material 丑业三丛丞丝丑丈三) { }

	public HexChunk FindChunkForCoordinates(HexCoords 丗丟丈丈丟丏不丛三) { }

	public HexChunk FindChunkForCoordinatesAndMaterial(HexCoords 丗丟丈丈丟丏不丛三, Material 丑业三丛丞丝丑丈三) { }

	public int get_ChunkSize() { }

	public Material get_CurrentMaterial() { }

	public bool get_DrawHexPositionHandles() { }

	public bool get_DrawWireframeWhenSelected() { }

	[CompilerGenerated]
	public 丗丈丐丛丆丑丈丅丆 get_HexPositionHandleFormat() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_HighlightedTiles() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_NextTilePositions() { }

	public HexCoords get_SelectedTile() { }

	public GameObject get_TilePrefab() { }

	public IEnumerable<HexTileData> GetAllTiles() { }

	public Vector3 HexPositionToWorldPosition(HexPosition 上丁丄东专丅丂丏下) { }

	private void OnDrawGizmosSelected() { }

	public Vector3 QuantizePositionToHexGrid(Vector3 专业世丝丘不一且丈) { }

	public HexCoords QuantizeVector3ToHexCoords(Vector3 专业世丝丘不一且丈) { }

	public IEnumerable<丐丈东三一丙丐万一> RegenerateAllTiles() { }

	public 丐丈东三一丙丐万一 ReplaceMaterialOnTile(HexCoords 丆专丄丞丙丅业专专, Material 丑业三丛丞丝丑丈三) { }

	public void set_ChunkSize(int 丞丟丙丅下万丒丙七) { }

	public void set_CurrentMaterial(Material 丞丟丙丅下万丒丙七) { }

	public void set_DrawHexPositionHandles(bool 丞丟丙丅下万丒丙七) { }

	public void set_DrawWireframeWhenSelected(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_HexPositionHandleFormat(丗丈丐丛丆丑丈丅丆 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_HighlightedTiles(IEnumerable<HexPosition> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_NextTilePositions(IEnumerable<HexPosition> 丞丟丙丅下万丒丙七) { }

	public void set_SelectedTile(HexCoords 丞丟丙丅下万丒丙七) { }

	public void set_TilePrefab(GameObject 丞丟丙丅下万丒丙七) { }

	public bool TryGetTile(HexCoords 丆专丄丞丙丅业专专, out HexTileData 上丗丝万七丅丏万且) { }

	public bool TryRemovingTile(HexCoords 上丁丄东专丅丂丏下) { }

	public bool UpdateTileChunks() { }

	[CompilerGenerated]
	private 丐丈东三一丙丐万一 丆丅与丈丈丌世不丗(HexTileData 丑丛专不丏丑丆世丆) { }

	private IList<HexChunk> 丆下丑下丝丆丑丗丝() { }

	private GameObject 万三丈丅丂丏丗丐丒(HexPosition 上丁丄东专丅丂丏下) { }

	private HexChunk 上丕丟不丑丈丂丌丑(HexCoords 丗丟丈丈丟丏不丛三, Material 丑业三丛丞丝丑丈三) { }

	private HexTileData 丌一丁业丌丒丑上丅(HexCoords 丟且丐丈丙七丙丟丑) { }

	private static int 与东丆丆与丝一上丘(int 万丐丑丛丘业不上丑, int 下上丈丈下丞丟七七) { }

	private HexChunk 丒丕万且丞丟丆丏丁(HexCoords 丝丟丟丌丟丏东且丌, HexCoords 丑丄丐东丘丕丕东丛, Material 丑业三丛丞丝丑丈三) { }

	private void 丛丈三丁业七不七与(HexCoords 上丁丄东专丅丂丏下, HexChunk 丌东丒丂丈丟七且丂) { }

	private IEnumerable<HexTileData> 东丆丒丑丁上不东丈() { }

	private void 丞丁丙丑世专丘丛丑(Vector3 上丁丄东专丅丂丏下, Color 丘东专丑七丗丌业世) { }

}
