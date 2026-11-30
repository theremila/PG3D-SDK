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

		internal void 丄丙丛丏丞丈东丕丞(GameObject child) { }

		internal HexCoords 丑丅七下且丌丘丆丝(HexPosition pos) { }

		internal IEnumerable<HexTileData> 业丕一丞丞丞丞丌万(HexChunk chunk) { }

	}

	[CompilerGenerated]
	private sealed class 丈丏与不三丄丝丝丄
	{
		public HexCoords position; //Field offset: 0x10

		public 丈丏与不三丄丝丝丄() { }

		internal bool 且丈与与丑一丌世丞(HexChunk c) { }

	}

	internal enum 上专丌丑丗丂丅丄不 : int
	{
		Axial = 0,
		OffsetOddQ = 1,
		WorldSpacePosition = 2,
	}

	[CompilerGenerated]
	private sealed class 上且丌丆丆丁丂三丘
	{
		public HexChunk chunk; //Field offset: 0x10

		public 上且丌丆丆丁丂三丘() { }

		internal HexTileData 丆世且丘万一与丗丛(HexPosition tile) { }

	}

	[CompilerGenerated]
	private sealed class 不丅丁丒丁丘不下与
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Material material; //Field offset: 0x18

		public 不丅丁丒丁丘不下与() { }

		internal bool 七万下丂丅丙七丄丙(HexChunk c) { }

		internal bool 丞三丁丄丞丁丘与下(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 丏丝丄且丆丑丝丂丘
	{
		public HexCoords coordinates; //Field offset: 0x10
		public Func<HexPosition, Boolean> <>9__1; //Field offset: 0x18

		public 丏丝丄且丆丑丝丂丘() { }

		internal bool 丈丐专丕业专丗丄丙(HexPosition tile) { }

		internal bool 专丒世丅丌不丕丟丒(HexChunk c) { }

	}

	[CompilerGenerated]
	private sealed class 且丘东不专七丒丕下
	{
		public HexTileMap <>4__this; //Field offset: 0x10
		public Vector3 position; //Field offset: 0x18

		public 且丘东不专七丒丕下() { }

		internal Vector4 专丈丈世东上丛不丂(Vector3 v) { }

	}

	[CompilerGenerated]
	private sealed class 丘丄不丘专专丗三丕
	{
		public HexCoords coords; //Field offset: 0x10

		public 丘丄不丘专专丗三丕() { }

		internal bool 丘且丂丌丒与丝丕丅(HexTileData t) { }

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
	private 上专丌丑丗丂丅丄不 <丗丗三丙与丁丆丙丕>k__BackingField; //Field offset: 0x3C
	private IList<HexChunk> 一丂业丏丌丈且丈三; //Field offset: 0x40
	[SerializeField]
	private Material currentMaterial; //Field offset: 0x48
	private HexCoords 丙丟丅丛丗丏丐丒丝; //Field offset: 0x50
	[CompilerGenerated]
	private IEnumerable<HexPosition> <业丕丙丕丕丆丛丑东>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IEnumerable<HexPosition> <丑丆专丌丆丁七丐不>k__BackingField; //Field offset: 0x60

	public bool 丁三丁下丙丌且丟丘
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private IEnumerable<HexTileData> 万丛丄丗万不丏丒丈
	{
		private get { } //Length: 288
	}

	public Material 三丂丆丅丗与丅丄丂
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public IEnumerable<HexPosition> 三丝丏三丑上丒丆丑
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private IList<HexChunk> 上丆三丈丙丗丞丌丛
	{
		private get { } //Length: 436
	}

	public 上专丌丑丗丂丅丄不 不丒丟上丙丌丁丂丛
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public HexCoords 丏不下三丈丐七丕丘
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int 专丗丕三丆不且丐丛
	{
		 get { } //Length: 6
		 set { } //Length: 127
	}

	public GameObject 世丌丗专丛丘丏万与
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool 丙丈万丅丕丑丂不东
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public IEnumerable<HexPosition> 丝丟且丏七下业丗丅
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public HexTileMap() { }

	public void ClearAllTiles() { }

	public void ClearChunkCache() { }

	public bool ContainsTile(HexCoords 东七丛且丒三东下丛) { }

	public 七业与下万丂业丌三 CreateAndAddTile(HexPosition 三三丟丝丕丝上丕专, Material 丒丐丘丞七丅丁丙丛) { }

	public HexChunk FindChunkForCoordinates(HexCoords 业丌丈七东丅丒丂世) { }

	public HexChunk FindChunkForCoordinatesAndMaterial(HexCoords 业丌丈七东丅丒丂世, Material 丒丐丘丞七丅丁丙丛) { }

	public int get_ChunkSize() { }

	public Material get_CurrentMaterial() { }

	public bool get_DrawHexPositionHandles() { }

	public bool get_DrawWireframeWhenSelected() { }

	[CompilerGenerated]
	public 上专丌丑丗丂丅丄不 get_HexPositionHandleFormat() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_HighlightedTiles() { }

	[CompilerGenerated]
	public IEnumerable<HexPosition> get_NextTilePositions() { }

	public HexCoords get_SelectedTile() { }

	public GameObject get_TilePrefab() { }

	public IEnumerable<HexTileData> GetAllTiles() { }

	public Vector3 HexPositionToWorldPosition(HexPosition 三三丟丝丕丝上丕专) { }

	private void OnDrawGizmosSelected() { }

	public Vector3 QuantizePositionToHexGrid(Vector3 业丒专万三东丟丄七) { }

	public HexCoords QuantizeVector3ToHexCoords(Vector3 业丒专万三东丟丄七) { }

	public IEnumerable<七业与下万丂业丌三> RegenerateAllTiles() { }

	public 七业与下万丂业丌三 ReplaceMaterialOnTile(HexCoords 东七丛且丒三东下丛, Material 丒丐丘丞七丅丁丙丛) { }

	public void set_ChunkSize(int 丞丟丟上七丗不下丐) { }

	public void set_CurrentMaterial(Material 丞丟丟上七丗不下丐) { }

	public void set_DrawHexPositionHandles(bool 丞丟丟上七丗不下丐) { }

	public void set_DrawWireframeWhenSelected(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_HexPositionHandleFormat(上专丌丑丗丂丅丄不 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_HighlightedTiles(IEnumerable<HexPosition> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_NextTilePositions(IEnumerable<HexPosition> 丞丟丟上七丗不下丐) { }

	public void set_SelectedTile(HexCoords 丞丟丟上七丗不下丐) { }

	public void set_TilePrefab(GameObject 丞丟丟上七丗不下丐) { }

	public bool TryGetTile(HexCoords 东七丛且丒三东下丛, out HexTileData 丗不专下丒丗丞丝丄) { }

	public bool TryRemovingTile(HexCoords 三三丟丝丕丝上丕专) { }

	public bool UpdateTileChunks() { }

	private HexChunk 丅丛专丕三丛丂丄丂(HexCoords 丟且万业丑丞丞丐丅, HexCoords 一下东不丛一万万一, Material 丒丐丘丞七丅丁丙丛) { }

	private GameObject 丆一三丕与丛不丄丄(HexPosition 三三丟丝丕丝上丕专) { }

	private static int 下丁不丏丈不与丑与(int 丁丌万丑丁且三丁丒, int 三下一丗丘丌丞丂丈) { }

	private void 下丄丙丞丑上丁丝丝(Vector3 三三丟丝丕丝上丕专, Color 下三东上丆三丘丟丈) { }

	private HexChunk 下丕丙丌三丒世上丗(HexCoords 业丌丈七东丅丒丂世, Material 丒丐丘丞七丅丁丙丛) { }

	private HexTileData 丌丛七丒丕丑业业丈(HexCoords 丕丑丈丗七东业与下) { }

	[CompilerGenerated]
	private 七业与下万丂业丌三 丏丒丁上专丂丒丈丑(HexTileData 丆丌不下丑丌上业丌) { }

	private void 丐丅东与上东专丆上(HexCoords 三三丟丝丕丝上丕专, HexChunk 丌丟下三丆与丗上丟) { }

	private IList<HexChunk> 专与七不丁一与丙丁() { }

	private IEnumerable<HexTileData> 丕丅丗丏且业丂一丟() { }

}
