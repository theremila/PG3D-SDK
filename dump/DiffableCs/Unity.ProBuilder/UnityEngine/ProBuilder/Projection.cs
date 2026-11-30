namespace UnityEngine.ProBuilder;

public static class Projection
{

	public static Plane FindBestPlane(IList<Vector3> points, IList<Int32> indexes = null) { }

	internal static Vector3 GetTangentToAxis(ProjectionAxis axis) { }

	internal static void PlanarProject(ProBuilderMesh mesh, int textureGroup, AutoUnwrapSettings unwrapSettings) { }

	internal static void PlanarProject(ProBuilderMesh mesh, Face face, Vector3 projection = null) { }

	internal static ProjectionAxis VectorToProjectionAxis(Vector3 direction) { }

}
