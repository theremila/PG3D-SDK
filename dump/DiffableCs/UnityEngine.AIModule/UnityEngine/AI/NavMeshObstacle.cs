namespace UnityEngine.AI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshObstacle.html")]
[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/Components/NavMeshObstacle.bindings.h")]
public sealed class NavMeshObstacle : Behaviour
{

	public bool carveOnlyStationary
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool carving
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[NativeProperty("MoveThreshold")]
	public float carvingMoveThreshold
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[NativeProperty("TimeToStationary")]
	public float carvingTimeToStationary
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Vector3 center
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public float height
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float radius
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public NavMeshObstacleShape shape
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Vector3 size
	{
		[FreeFunction("NavMeshObstacleScriptBindings::GetSize", HasExplicitThis = True)]
		 get { } //Length: 144
		[FreeFunction("NavMeshObstacleScriptBindings::SetSize", HasExplicitThis = True)]
		 set { } //Length: 133
	}

	public Vector3 velocity
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public NavMeshObstacle() { }

	[FreeFunction("NavMeshObstacleScriptBindings::FitExtents", HasExplicitThis = True)]
	internal void FitExtents() { }

	private static void FitExtents_Injected(IntPtr _unity_self) { }

	public bool get_carveOnlyStationary() { }

	private static bool get_carveOnlyStationary_Injected(IntPtr _unity_self) { }

	public bool get_carving() { }

	private static bool get_carving_Injected(IntPtr _unity_self) { }

	public float get_carvingMoveThreshold() { }

	private static float get_carvingMoveThreshold_Injected(IntPtr _unity_self) { }

	public float get_carvingTimeToStationary() { }

	private static float get_carvingTimeToStationary_Injected(IntPtr _unity_self) { }

	public Vector3 get_center() { }

	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public float get_height() { }

	private static float get_height_Injected(IntPtr _unity_self) { }

	public float get_radius() { }

	private static float get_radius_Injected(IntPtr _unity_self) { }

	public NavMeshObstacleShape get_shape() { }

	private static NavMeshObstacleShape get_shape_Injected(IntPtr _unity_self) { }

	[FreeFunction("NavMeshObstacleScriptBindings::GetSize", HasExplicitThis = True)]
	public Vector3 get_size() { }

	private static void get_size_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Vector3 get_velocity() { }

	private static void get_velocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public void set_carveOnlyStationary(bool value) { }

	private static void set_carveOnlyStationary_Injected(IntPtr _unity_self, bool value) { }

	public void set_carving(bool value) { }

	private static void set_carving_Injected(IntPtr _unity_self, bool value) { }

	public void set_carvingMoveThreshold(float value) { }

	private static void set_carvingMoveThreshold_Injected(IntPtr _unity_self, float value) { }

	public void set_carvingTimeToStationary(float value) { }

	private static void set_carvingTimeToStationary_Injected(IntPtr _unity_self, float value) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_height(float value) { }

	private static void set_height_Injected(IntPtr _unity_self, float value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(IntPtr _unity_self, float value) { }

	public void set_shape(NavMeshObstacleShape value) { }

	private static void set_shape_Injected(IntPtr _unity_self, NavMeshObstacleShape value) { }

	[FreeFunction("NavMeshObstacleScriptBindings::SetSize", HasExplicitThis = True)]
	public void set_size(Vector3 value) { }

	private static void set_size_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_velocity(Vector3 value) { }

	private static void set_velocity_Injected(IntPtr _unity_self, in Vector3 value) { }

}
