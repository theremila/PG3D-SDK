namespace UnityEngine.ProBuilder;

internal static class UvUnwrapping
{
	public struct UVTransform
	{
		public Vector2 translation; //Field offset: 0x0
		public float rotation; //Field offset: 0x8
		public Vector2 scale; //Field offset: 0xC

		public virtual string ToString() { }

	}

	private static List<Vector2> s_UVTransformProjectionBuffer; //Field offset: 0x0
	private static Vector2 s_TempVector2; //Field offset: 0x8
	private static readonly List<Int32> s_IndexBuffer; //Field offset: 0x10

	private static UvUnwrapping() { }

	private static void ApplyUVAnchor(Vector2[] uvs, IList<Int32> indexes, Anchor anchor) { }

	private static void ApplyUVSettings(Vector2[] uvs, IList<Int32> indexes, AutoUnwrapSettings uvSettings) { }

	internal static UVTransform CalculateDelta(IList<Vector2> src, IList<Int32> srcIndices, IList<Vector2> dst, IList<Int32> dstIndices) { }

	private static int GetIndex(IList<Int32> collection, int index) { }

	private static Vector2 GetRotatedSize(IList<Vector2> points, IList<Int32> indices, Vector2 center, float rotation) { }

	internal static void ProjectTextureGroup(ProBuilderMesh mesh, int group, AutoUnwrapSettings unwrapSettings) { }

	private static void ScaleUVs(Vector2[] uvs, IList<Int32> indexes, Vector2 scale, Bounds2D bounds) { }

	internal static void Unwrap(ProBuilderMesh mesh, Face face, Vector3 projection = null) { }

	internal static void UpgradeAutoUVScaleOffset(ProBuilderMesh mesh) { }

}
