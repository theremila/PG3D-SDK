namespace UnityEngine.ProBuilder;

public sealed class Vertex : IEquatable<Vertex>
{
	[SerializeField]
	private Vector3 m_Position; //Field offset: 0x10
	[SerializeField]
	private Color m_Color; //Field offset: 0x1C
	[SerializeField]
	private Vector3 m_Normal; //Field offset: 0x2C
	[SerializeField]
	private Vector4 m_Tangent; //Field offset: 0x38
	[SerializeField]
	private Vector2 m_UV0; //Field offset: 0x48
	[SerializeField]
	private Vector2 m_UV2; //Field offset: 0x50
	[SerializeField]
	private Vector4 m_UV3; //Field offset: 0x58
	[SerializeField]
	private Vector4 m_UV4; //Field offset: 0x68
	[SerializeField]
	private MeshArrays m_Attributes; //Field offset: 0x78

	public Color color
	{
		 set { } //Length: 30
	}

	private bool hasColor
	{
		private get { } //Length: 9
		private set { } //Length: 43
	}

	private bool hasNormal
	{
		private get { } //Length: 9
		private set { } //Length: 43
	}

	private bool hasPosition
	{
		private get { } //Length: 7
		private set { } //Length: 43
	}

	private bool hasTangent
	{
		private get { } //Length: 9
		private set { } //Length: 45
	}

	private bool hasUV0
	{
		private get { } //Length: 8
		private set { } //Length: 43
	}

	private bool hasUV2
	{
		private get { } //Length: 9
		private set { } //Length: 43
	}

	private bool hasUV3
	{
		private get { } //Length: 9
		private set { } //Length: 43
	}

	private bool hasUV4
	{
		private get { } //Length: 9
		private set { } //Length: 43
	}

	public Vector3 normal
	{
		 get { } //Length: 19
		 set { } //Length: 38
	}

	public Vector3 position
	{
		 get { } //Length: 19
		 set { } //Length: 38
	}

	public Vector4 tangent
	{
		 set { } //Length: 33
	}

	public Vector2 uv0
	{
		 get { } //Length: 19
		 set { } //Length: 27
	}

	public Vector2 uv2
	{
		 set { } //Length: 27
	}

	public Vector4 uv3
	{
		 set { } //Length: 30
	}

	public Vector4 uv4
	{
		 set { } //Length: 30
	}

	public Vertex() { }

	public override bool Equals(Vertex other) { }

	public virtual bool Equals(object obj) { }

	private bool get_hasColor() { }

	private bool get_hasNormal() { }

	private bool get_hasPosition() { }

	private bool get_hasTangent() { }

	private bool get_hasUV0() { }

	private bool get_hasUV2() { }

	private bool get_hasUV3() { }

	private bool get_hasUV4() { }

	public Vector3 get_normal() { }

	public Vector3 get_position() { }

	public Vector2 get_uv0() { }

	public static void GetArrays(IList<Vertex> vertices, out Vector3[] position, out Color[] color, out Vector2[] uv0, out Vector3[] normal, out Vector4[] tangent, out Vector2[] uv2, out List<Vector4>& uv3, out List<Vector4>& uv4) { }

	public static void GetArrays(IList<Vertex> vertices, out Vector3[] position, out Color[] color, out Vector2[] uv0, out Vector3[] normal, out Vector4[] tangent, out Vector2[] uv2, out List<Vector4>& uv3, out List<Vector4>& uv4, MeshArrays attributes) { }

	public virtual int GetHashCode() { }

	public bool HasArrays(MeshArrays attribute) { }

	public static bool op_Equality(Vertex a, Vertex b) { }

	public void set_color(Color value) { }

	private void set_hasColor(bool value) { }

	private void set_hasNormal(bool value) { }

	private void set_hasPosition(bool value) { }

	private void set_hasTangent(bool value) { }

	private void set_hasUV0(bool value) { }

	private void set_hasUV2(bool value) { }

	private void set_hasUV3(bool value) { }

	private void set_hasUV4(bool value) { }

	public void set_normal(Vector3 value) { }

	public void set_position(Vector3 value) { }

	public void set_tangent(Vector4 value) { }

	public void set_uv0(Vector2 value) { }

	public void set_uv2(Vector2 value) { }

	public void set_uv3(Vector4 value) { }

	public void set_uv4(Vector4 value) { }

}
