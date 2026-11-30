namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
public sealed class Face
{
	[FormerlySerializedAs("_indices")]
	[SerializeField]
	private Int32[] m_Indexes; //Field offset: 0x10
	[FormerlySerializedAs("_smoothingGroup")]
	[SerializeField]
	private int m_SmoothingGroup; //Field offset: 0x18
	[FormerlySerializedAs("_uv")]
	[SerializeField]
	private AutoUnwrapSettings m_Uv; //Field offset: 0x1C
	[FormerlySerializedAs("_mat")]
	[SerializeField]
	private Material m_Material; //Field offset: 0x40
	[SerializeField]
	private int m_SubmeshIndex; //Field offset: 0x48
	[FormerlySerializedAs("manualUV")]
	[SerializeField]
	private bool m_ManualUV; //Field offset: 0x4C
	[SerializeField]
	internal int elementGroup; //Field offset: 0x50
	[SerializeField]
	private int m_TextureGroup; //Field offset: 0x54
	private Int32[] m_DistinctIndexes; //Field offset: 0x58
	private Edge[] m_Edges; //Field offset: 0x60

	public ReadOnlyCollection<Int32> distinctIndexes
	{
		 get { } //Length: 113
	}

	internal Int32[] distinctIndexesInternal
	{
		internal get { } //Length: 143
	}

	public ReadOnlyCollection<Edge> edges
	{
		 get { } //Length: 126
	}

	internal Edge[] edgesInternal
	{
		internal get { } //Length: 19
	}

	internal Int32[] indexesInternal
	{
		internal get { } //Length: 5
	}

	public bool manualUV
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[Obsolete("Face.material is deprecated. Please use submeshIndex instead.")]
	public Material material
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int smoothingGroup
	{
		 get { } //Length: 4
	}

	public int submeshIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int textureGroup
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public AutoUnwrapSettings uv
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Face(Face other) { }

	internal Face(IEnumerable<Int32> triangles, int submeshIndex, AutoUnwrapSettings u, int smoothing, int texture, int element, bool manualUVs) { }

	public Face() { }

	private Int32[] CacheDistinctIndexes() { }

	private Edge[] CacheEdges() { }

	public void CopyFrom(Face other) { }

	public ReadOnlyCollection<Int32> get_distinctIndexes() { }

	internal Int32[] get_distinctIndexesInternal() { }

	public ReadOnlyCollection<Edge> get_edges() { }

	internal Edge[] get_edgesInternal() { }

	internal Int32[] get_indexesInternal() { }

	public bool get_manualUV() { }

	public Material get_material() { }

	public int get_smoothingGroup() { }

	public int get_submeshIndex() { }

	public int get_textureGroup() { }

	public AutoUnwrapSettings get_uv() { }

	internal void InvalidateCache() { }

	public bool IsQuad() { }

	public void set_manualUV(bool value) { }

	public void set_material(Material value) { }

	public void set_submeshIndex(int value) { }

	public void set_textureGroup(int value) { }

	public void set_uv(AutoUnwrapSettings value) { }

	public void SetIndexes(IEnumerable<Int32> indices) { }

	public Int32[] ToQuad() { }

	public virtual string ToString() { }

}
