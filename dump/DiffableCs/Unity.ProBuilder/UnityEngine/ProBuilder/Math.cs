namespace UnityEngine.ProBuilder;

[Extension]
public static class Math
{

	[Extension]
	internal static bool Approx(float a, float b, float delta = 0.0001) { }

	[Extension]
	internal static bool Approx2(Vector2 a, Vector2 b, float delta = 0.0001) { }

	[Extension]
	internal static bool Approx3(Vector3 a, Vector3 b, float delta = 0.0001) { }

	[Extension]
	internal static bool Approx4(Vector4 a, Vector4 b, float delta = 0.0001) { }

	[Extension]
	internal static bool ApproxC(Color a, Color b, float delta = 0.0001) { }

	public static int Clamp(int value, int lowerBound, int upperBound) { }

	[Extension]
	internal static Vector2 DivideBy(Vector2 v, Vector2 o) { }

	internal static Vector3 EnsureUnitVector(Vector3 value) { }

	internal static Vector2 LargestVector2(Vector2[] v, IList<Int32> indexes) { }

	public static Vector3 Normal(Vector3 p0, Vector3 p1, Vector3 p2) { }

	public static Vector3 Normal(ProBuilderMesh mesh, Face face) { }

	[Extension]
	internal static Vector2 RotateAroundPoint(Vector2 v, Vector2 origin, float theta) { }

	[Extension]
	public static Vector2 ScaleAroundPoint(Vector2 v, Vector2 origin, Vector2 scale) { }

	internal static Vector2 SmallestVector2(Vector2[] v, IList<Int32> indexes) { }

}
