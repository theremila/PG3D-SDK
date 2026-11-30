namespace UnityEngine.AI;

[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
public sealed class NavMeshData : object
{

	internal NavMeshBuildSettings buildSettings
	{
		internal get { } //Length: 154
	}

	internal bool hasHeightMeshData
	{
		[NativeMethod("HasHeightMeshData")]
		internal get { } //Length: 118
	}

	public Vector3 position
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public Quaternion rotation
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public Bounds sourceBounds
	{
		 get { } //Length: 148
	}

	public NavMeshData() { }

	public NavMeshData(int agentTypeID) { }

	internal NavMeshBuildSettings get_buildSettings() { }

	private static void get_buildSettings_Injected(IntPtr _unity_self, out NavMeshBuildSettings ret) { }

	[NativeMethod("HasHeightMeshData")]
	internal bool get_hasHeightMeshData() { }

	private static bool get_hasHeightMeshData_Injected(IntPtr _unity_self) { }

	public Vector3 get_position() { }

	private static void get_position_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Quaternion get_rotation() { }

	private static void get_rotation_Injected(IntPtr _unity_self, out Quaternion ret) { }

	public Bounds get_sourceBounds() { }

	private static void get_sourceBounds_Injected(IntPtr _unity_self, out Bounds ret) { }

	[StaticAccessor("NavMeshDataBindings", StaticAccessorType::DoubleColon (2))]
	private static void Internal_Create(NavMeshData mono, int agentTypeID) { }

	public void set_position(Vector3 value) { }

	private static void set_position_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_rotation(Quaternion value) { }

	private static void set_rotation_Injected(IntPtr _unity_self, in Quaternion value) { }

}
