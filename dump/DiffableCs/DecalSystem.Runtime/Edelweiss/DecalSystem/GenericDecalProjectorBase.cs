namespace Edelweiss.DecalSystem;

public abstract class GenericDecalProjectorBase
{
	private int m_DecalsMeshLowerVertexIndex; //Field offset: 0x10
	private int m_DecalsMeshUpperVertexIndex; //Field offset: 0x14
	private int m_DecalsMeshLowerTriangleIndex; //Field offset: 0x18
	private int m_DecalsMeshUpperTriangleIndex; //Field offset: 0x1C
	private bool m_IsUV1ProjectionCalculated; //Field offset: 0x20
	private bool m_IsUV2ProjectionCalculated; //Field offset: 0x21
	private bool m_IsTangentProjectionCalculated; //Field offset: 0x22

	public int DecalsMeshLowerTriangleIndex
	{
		 get { } //Length: 4
	}

	public int DecalsMeshLowerVertexIndex
	{
		 get { } //Length: 4
	}

	public int DecalsMeshUpperTriangleIndex
	{
		 get { } //Length: 4
	}

	public int DecalsMeshUpperVertexIndex
	{
		 get { } //Length: 4
	}

	public int DecalsMeshVertexCount
	{
		 get { } //Length: 9
	}

	public bool IsTangentProjectionCalculated
	{
		 get { } //Length: 5
	}

	public internal bool IsUV1ProjectionCalculated
	{
		 get { } //Length: 5
		internal set { } //Length: 4
	}

	public internal bool IsUV2ProjectionCalculated
	{
		 get { } //Length: 5
		internal set { } //Length: 4
	}

	public abstract Vector3 Position
	{
		 get { } //Length: 0
	}

	public Matrix4x4 ProjectorToWorldMatrix
	{
		 get { } //Length: 270
	}

	public abstract Quaternion Rotation
	{
		 get { } //Length: 0
	}

	public abstract Vector3 Scale
	{
		 get { } //Length: 0
	}

	public abstract int UV1RectangleIndex
	{
		 get { } //Length: 0
	}

	public abstract int UV2RectangleIndex
	{
		 get { } //Length: 0
	}

	public Matrix4x4 WorldToProjectorMatrix
	{
		 get { } //Length: 356
	}

	public int get_DecalsMeshLowerTriangleIndex() { }

	public int get_DecalsMeshLowerVertexIndex() { }

	public int get_DecalsMeshUpperTriangleIndex() { }

	public int get_DecalsMeshUpperVertexIndex() { }

	public int get_DecalsMeshVertexCount() { }

	public bool get_IsTangentProjectionCalculated() { }

	public bool get_IsUV1ProjectionCalculated() { }

	public bool get_IsUV2ProjectionCalculated() { }

	public abstract Vector3 get_Position() { }

	public Matrix4x4 get_ProjectorToWorldMatrix() { }

	public abstract Quaternion get_Rotation() { }

	public abstract Vector3 get_Scale() { }

	public abstract int get_UV1RectangleIndex() { }

	public abstract int get_UV2RectangleIndex() { }

	public Matrix4x4 get_WorldToProjectorMatrix() { }

	internal void set_IsUV1ProjectionCalculated(bool value) { }

	internal void set_IsUV2ProjectionCalculated(bool value) { }

}
