namespace Edelweiss.DecalSystem;

public abstract class GenericDecalsMeshBase
{
	protected List<Vector2> m_UVs; //Field offset: 0x10
	protected List<Vector2> m_UV2s; //Field offset: 0x18
	protected List<Vector3> m_Vertices; //Field offset: 0x20
	protected List<Vector3> m_Normals; //Field offset: 0x28
	protected List<Vector4> m_Tangents; //Field offset: 0x30
	protected List<Int32> m_Triangles; //Field offset: 0x38
	internal RemovedIndices m_RemovedIndices; //Field offset: 0x40

	public List<Vector3> Normals
	{
		 get { } //Length: 5
	}

	public List<Vector4> Tangents
	{
		 get { } //Length: 38
	}

	public List<Int32> Triangles
	{
		 get { } //Length: 5
	}

	public List<Vector2> UV2s
	{
		 get { } //Length: 199
	}

	public List<Vector2> UVs
	{
		 get { } //Length: 38
	}

	public List<Vector3> Vertices
	{
		 get { } //Length: 5
	}

	protected GenericDecalsMeshBase() { }

	public List<Vector3> get_Normals() { }

	public List<Vector4> get_Tangents() { }

	public List<Int32> get_Triangles() { }

	public List<Vector2> get_UV2s() { }

	public List<Vector2> get_UVs() { }

	public List<Vector3> get_Vertices() { }

	protected abstract bool HasUV2LightmappingMode() { }

	protected abstract void RecalculateTangents() { }

	protected abstract void RecalculateUV2s() { }

	protected abstract void RecalculateUVs() { }

}
