namespace UnityEngine.AI;

[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
[NativeHeader("Modules/AI/NavMeshManager.h")]
[StaticAccessor("NavMeshBindings", StaticAccessorType::DoubleColon (2))]
public static class NavMesh
{
	internal sealed class OnNavMeshPreUpdate : MulticastDelegate
	{

		public OnNavMeshPreUpdate(object object, IntPtr method) { }

		public override void Invoke() { }

	}

	public static OnNavMeshPreUpdate onPreUpdate; //Field offset: 0x0

	public static NavMeshLinkInstance AddLink(NavMeshLinkData link, Vector3 position, Quaternion rotation) { }

	[NativeName("AddLink")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static int AddLinkInternal(NavMeshLinkData link, Vector3 position, Quaternion rotation) { }

	private static int AddLinkInternal_Injected(in NavMeshLinkData link, in Vector3 position, in Quaternion rotation) { }

	public static NavMeshDataInstance AddNavMeshData(NavMeshData navMeshData) { }

	public static NavMeshDataInstance AddNavMeshData(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	[NativeName("LoadData")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static int AddNavMeshDataInternal(NavMeshData navMeshData) { }

	private static int AddNavMeshDataInternal_Injected(IntPtr navMeshData) { }

	[NativeName("LoadData")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static int AddNavMeshDataTransformedInternal(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	private static int AddNavMeshDataTransformedInternal_Injected(IntPtr navMeshData, in Vector3 position, in Quaternion rotation) { }

	public static bool CalculatePath(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	private static bool CalculatePathInternal(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	private static bool CalculatePathInternal_Injected(in Vector3 sourcePosition, in Vector3 targetPosition, int areaMask, IntPtr path) { }

	public static NavMeshTriangulation CalculateTriangulation() { }

	private static void CalculateTriangulation_Injected(out NavMeshTriangulation ret) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void ClearPreUpdateListeners() { }

	public static NavMeshBuildSettings GetSettingsByID(int agentTypeID) { }

	private static void GetSettingsByID_Injected(int agentTypeID, out NavMeshBuildSettings ret) { }

	[RequiredByNativeCode]
	private static void Internal_CallOnNavMeshPreUpdate() { }

	[NativeName("SetLinkUserID")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static bool InternalSetLinkOwner(int linkID, EntityId ownerID) { }

	private static bool InternalSetLinkOwner_Injected(int linkID, in EntityId ownerID) { }

	[NativeName("SetSurfaceUserID")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static bool InternalSetOwner(int dataID, EntityId ownerID) { }

	private static bool InternalSetOwner_Injected(int dataID, in EntityId ownerID) { }

	public static bool IsLinkOccupied(NavMeshLinkInstance handle) { }

	public static bool IsLinkValid(NavMeshLinkInstance handle) { }

	[StaticAccessor("GetNavMeshManager()")]
	internal static bool IsOffMeshConnectionOccupied(int handle) { }

	[StaticAccessor("GetNavMeshManager()")]
	internal static bool IsValidLinkHandle(int handle) { }

	[NativeName("IsValidSurfaceID")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static bool IsValidNavMeshDataHandle(int handle) { }

	public static bool Raycast(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int areaMask) { }

	private static bool Raycast_Injected(in Vector3 sourcePosition, in Vector3 targetPosition, out NavMeshHit hit, int areaMask) { }

	public static void RemoveLink(NavMeshLinkInstance handle) { }

	[NativeName("RemoveLink")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static void RemoveLinkInternal(int handle) { }

	[NativeName("UnloadData")]
	[StaticAccessor("GetNavMeshManager()")]
	internal static void RemoveNavMeshDataInternal(int handle) { }

	public static bool SamplePosition(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }

	private static bool SamplePosition_Injected(in Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }

	public static void SetLinkActive(NavMeshLinkInstance handle, bool value) { }

	public static void SetLinkOwner(NavMeshLinkInstance handle, object owner) { }

	[StaticAccessor("GetNavMeshManager()")]
	internal static void SetOffMeshConnectionActive(int linkHandle, bool activated) { }

}
