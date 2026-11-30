namespace UnityEngine.AI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshAgent.html")]
[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
[NativeHeader("Modules/AI/Components/NavMeshAgent.bindings.h")]
public sealed class NavMeshAgent : Behaviour
{

	public float acceleration
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public int agentTypeID
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public float angularSpeed
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public int areaMask
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public bool autoBraking
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool autoRepath
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool autoTraverseOffMeshLink
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public int avoidancePriority
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public float baseOffset
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public OffMeshLinkData currentOffMeshLinkData
	{
		 get { } //Length: 186
	}

	public Vector3 desiredVelocity
	{
		 get { } //Length: 144
	}

	public Vector3 destination
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public bool hasPath
	{
		[NativeName("HasPath")]
		 get { } //Length: 118
	}

	public float height
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool isOnNavMesh
	{
		[NativeName("InCrowdSystem")]
		 get { } //Length: 118
	}

	public bool isOnOffMeshLink
	{
		[NativeName("IsOnOffMeshLink")]
		 get { } //Length: 118
	}

	public bool isPathStale
	{
		[NativeName("IsPathStale")]
		 get { } //Length: 118
	}

	public bool isStopped
	{
		[FreeFunction("NavMeshAgentScriptBindings::GetIsStopped", HasExplicitThis = True)]
		 get { } //Length: 118
		[FreeFunction("NavMeshAgentScriptBindings::SetIsStopped", HasExplicitThis = True)]
		 set { } //Length: 134
	}

	public object navMeshOwner
	{
		 get { } //Length: 144
	}

	public OffMeshLinkData nextOffMeshLinkData
	{
		 get { } //Length: 186
	}

	[NativeProperty("Position")]
	public Vector3 nextPosition
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public ObstacleAvoidanceType obstacleAvoidanceType
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public NavMeshPath path
	{
		 get { } //Length: 262
		 set { } //Length: 242
	}

	[NativeProperty("EndPositionOfCurrentPath")]
	public Vector3 pathEndPosition
	{
		 get { } //Length: 144
	}

	public bool pathPending
	{
		[NativeName("PathPending")]
		 get { } //Length: 118
	}

	public NavMeshPathStatus pathStatus
	{
		 get { } //Length: 118
	}

	public float radius
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float remainingDistance
	{
		 get { } //Length: 118
	}

	public float speed
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Vector3 steeringTarget
	{
		 get { } //Length: 144
	}

	public float stoppingDistance
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool updatePosition
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool updateRotation
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool updateUpAxis
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Vector3 velocity
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	[Obsolete("Use areaMask instead.")]
	public int walkableMask
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public NavMeshAgent() { }

	public void ActivateCurrentOffMeshLink(bool activated) { }

	private static void ActivateCurrentOffMeshLink_Injected(IntPtr _unity_self, bool activated) { }

	public bool CalculatePath(Vector3 targetPosition, NavMeshPath path) { }

	[FreeFunction("NavMeshAgentScriptBindings::CalculatePathInternal", HasExplicitThis = True)]
	private bool CalculatePathInternal(Vector3 targetPosition, NavMeshPath path) { }

	private static bool CalculatePathInternal_Injected(IntPtr _unity_self, in Vector3 targetPosition, IntPtr path) { }

	public void CompleteOffMeshLink() { }

	private static void CompleteOffMeshLink_Injected(IntPtr _unity_self) { }

	[NativeMethod("CopyPath")]
	internal void CopyPathTo(NavMeshPath path) { }

	private static void CopyPathTo_Injected(IntPtr _unity_self, IntPtr path) { }

	[NativeName("DistanceToEdge")]
	public bool FindClosestEdge(out NavMeshHit hit) { }

	private static bool FindClosestEdge_Injected(IntPtr _unity_self, out NavMeshHit hit) { }

	public float get_acceleration() { }

	private static float get_acceleration_Injected(IntPtr _unity_self) { }

	public int get_agentTypeID() { }

	private static int get_agentTypeID_Injected(IntPtr _unity_self) { }

	public float get_angularSpeed() { }

	private static float get_angularSpeed_Injected(IntPtr _unity_self) { }

	public int get_areaMask() { }

	private static int get_areaMask_Injected(IntPtr _unity_self) { }

	public bool get_autoBraking() { }

	private static bool get_autoBraking_Injected(IntPtr _unity_self) { }

	public bool get_autoRepath() { }

	private static bool get_autoRepath_Injected(IntPtr _unity_self) { }

	public bool get_autoTraverseOffMeshLink() { }

	private static bool get_autoTraverseOffMeshLink_Injected(IntPtr _unity_self) { }

	public int get_avoidancePriority() { }

	private static int get_avoidancePriority_Injected(IntPtr _unity_self) { }

	public float get_baseOffset() { }

	private static float get_baseOffset_Injected(IntPtr _unity_self) { }

	public OffMeshLinkData get_currentOffMeshLinkData() { }

	public Vector3 get_desiredVelocity() { }

	private static void get_desiredVelocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Vector3 get_destination() { }

	private static void get_destination_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[NativeName("HasPath")]
	public bool get_hasPath() { }

	private static bool get_hasPath_Injected(IntPtr _unity_self) { }

	public float get_height() { }

	private static float get_height_Injected(IntPtr _unity_self) { }

	[NativeName("InCrowdSystem")]
	public bool get_isOnNavMesh() { }

	private static bool get_isOnNavMesh_Injected(IntPtr _unity_self) { }

	[NativeName("IsOnOffMeshLink")]
	public bool get_isOnOffMeshLink() { }

	private static bool get_isOnOffMeshLink_Injected(IntPtr _unity_self) { }

	[NativeName("IsPathStale")]
	public bool get_isPathStale() { }

	private static bool get_isPathStale_Injected(IntPtr _unity_self) { }

	[FreeFunction("NavMeshAgentScriptBindings::GetIsStopped", HasExplicitThis = True)]
	public bool get_isStopped() { }

	private static bool get_isStopped_Injected(IntPtr _unity_self) { }

	public object get_navMeshOwner() { }

	public OffMeshLinkData get_nextOffMeshLinkData() { }

	public Vector3 get_nextPosition() { }

	private static void get_nextPosition_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public ObstacleAvoidanceType get_obstacleAvoidanceType() { }

	private static ObstacleAvoidanceType get_obstacleAvoidanceType_Injected(IntPtr _unity_self) { }

	public NavMeshPath get_path() { }

	public Vector3 get_pathEndPosition() { }

	private static void get_pathEndPosition_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[NativeName("PathPending")]
	public bool get_pathPending() { }

	private static bool get_pathPending_Injected(IntPtr _unity_self) { }

	public NavMeshPathStatus get_pathStatus() { }

	private static NavMeshPathStatus get_pathStatus_Injected(IntPtr _unity_self) { }

	public float get_radius() { }

	private static float get_radius_Injected(IntPtr _unity_self) { }

	public float get_remainingDistance() { }

	private static float get_remainingDistance_Injected(IntPtr _unity_self) { }

	public float get_speed() { }

	private static float get_speed_Injected(IntPtr _unity_self) { }

	public Vector3 get_steeringTarget() { }

	private static void get_steeringTarget_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public float get_stoppingDistance() { }

	private static float get_stoppingDistance_Injected(IntPtr _unity_self) { }

	public bool get_updatePosition() { }

	private static bool get_updatePosition_Injected(IntPtr _unity_self) { }

	public bool get_updateRotation() { }

	private static bool get_updateRotation_Injected(IntPtr _unity_self) { }

	public bool get_updateUpAxis() { }

	private static bool get_updateUpAxis_Injected(IntPtr _unity_self) { }

	public Vector3 get_velocity() { }

	private static void get_velocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public int get_walkableMask() { }

	public float GetAreaCost(int areaIndex) { }

	private static float GetAreaCost_Injected(IntPtr _unity_self, int areaIndex) { }

	[FreeFunction("NavMeshAgentScriptBindings::GetCurrentOffMeshLinkDataInternal", HasExplicitThis = True)]
	internal OffMeshLinkData GetCurrentOffMeshLinkDataInternal() { }

	private static void GetCurrentOffMeshLinkDataInternal_Injected(IntPtr _unity_self, out OffMeshLinkData ret) { }

	[NativeMethod("GetAreaCost")]
	[Obsolete("Use GetAreaCost instead.")]
	public float GetLayerCost(int layer) { }

	private static float GetLayerCost_Injected(IntPtr _unity_self, int layer) { }

	[FreeFunction("NavMeshAgentScriptBindings::GetNextOffMeshLinkDataInternal", HasExplicitThis = True)]
	internal OffMeshLinkData GetNextOffMeshLinkDataInternal() { }

	private static void GetNextOffMeshLinkDataInternal_Injected(IntPtr _unity_self, out OffMeshLinkData ret) { }

	[NativeName("GetCurrentPolygonOwner")]
	private object GetOwnerInternal() { }

	private static IntPtr GetOwnerInternal_Injected(IntPtr _unity_self) { }

	public void Move(Vector3 offset) { }

	private static void Move_Injected(IntPtr _unity_self, in Vector3 offset) { }

	public bool Raycast(Vector3 targetPosition, out NavMeshHit hit) { }

	private static bool Raycast_Injected(IntPtr _unity_self, in Vector3 targetPosition, out NavMeshHit hit) { }

	public void ResetPath() { }

	private static void ResetPath_Injected(IntPtr _unity_self) { }

	[Obsolete("Set isStopped to false instead.")]
	public void Resume() { }

	private static void Resume_Injected(IntPtr _unity_self) { }

	public bool SamplePathPosition(int areaMask, float maxDistance, out NavMeshHit hit) { }

	private static bool SamplePathPosition_Injected(IntPtr _unity_self, int areaMask, float maxDistance, out NavMeshHit hit) { }

	public void set_acceleration(float value) { }

	private static void set_acceleration_Injected(IntPtr _unity_self, float value) { }

	public void set_agentTypeID(int value) { }

	private static void set_agentTypeID_Injected(IntPtr _unity_self, int value) { }

	public void set_angularSpeed(float value) { }

	private static void set_angularSpeed_Injected(IntPtr _unity_self, float value) { }

	public void set_areaMask(int value) { }

	private static void set_areaMask_Injected(IntPtr _unity_self, int value) { }

	public void set_autoBraking(bool value) { }

	private static void set_autoBraking_Injected(IntPtr _unity_self, bool value) { }

	public void set_autoRepath(bool value) { }

	private static void set_autoRepath_Injected(IntPtr _unity_self, bool value) { }

	public void set_autoTraverseOffMeshLink(bool value) { }

	private static void set_autoTraverseOffMeshLink_Injected(IntPtr _unity_self, bool value) { }

	public void set_avoidancePriority(int value) { }

	private static void set_avoidancePriority_Injected(IntPtr _unity_self, int value) { }

	public void set_baseOffset(float value) { }

	private static void set_baseOffset_Injected(IntPtr _unity_self, float value) { }

	public void set_destination(Vector3 value) { }

	private static void set_destination_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_height(float value) { }

	private static void set_height_Injected(IntPtr _unity_self, float value) { }

	[FreeFunction("NavMeshAgentScriptBindings::SetIsStopped", HasExplicitThis = True)]
	public void set_isStopped(bool value) { }

	private static void set_isStopped_Injected(IntPtr _unity_self, bool value) { }

	public void set_nextPosition(Vector3 value) { }

	private static void set_nextPosition_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_obstacleAvoidanceType(ObstacleAvoidanceType value) { }

	private static void set_obstacleAvoidanceType_Injected(IntPtr _unity_self, ObstacleAvoidanceType value) { }

	public void set_path(NavMeshPath value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(IntPtr _unity_self, float value) { }

	public void set_speed(float value) { }

	private static void set_speed_Injected(IntPtr _unity_self, float value) { }

	public void set_stoppingDistance(float value) { }

	private static void set_stoppingDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_updatePosition(bool value) { }

	private static void set_updatePosition_Injected(IntPtr _unity_self, bool value) { }

	public void set_updateRotation(bool value) { }

	private static void set_updateRotation_Injected(IntPtr _unity_self, bool value) { }

	public void set_updateUpAxis(bool value) { }

	private static void set_updateUpAxis_Injected(IntPtr _unity_self, bool value) { }

	public void set_velocity(Vector3 value) { }

	private static void set_velocity_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_walkableMask(int value) { }

	public void SetAreaCost(int areaIndex, float areaCost) { }

	private static void SetAreaCost_Injected(IntPtr _unity_self, int areaIndex, float areaCost) { }

	public bool SetDestination(Vector3 target) { }

	private static bool SetDestination_Injected(IntPtr _unity_self, in Vector3 target) { }

	[NativeMethod("SetAreaCost")]
	[Obsolete("Use SetAreaCost instead.")]
	public void SetLayerCost(int layer, float cost) { }

	private static void SetLayerCost_Injected(IntPtr _unity_self, int layer, float cost) { }

	public bool SetPath(NavMeshPath path) { }

	private static bool SetPath_Injected(IntPtr _unity_self, IntPtr path) { }

	[Obsolete("Set isStopped to true instead.")]
	public void Stop(bool stopUpdates) { }

	[Obsolete("Set isStopped to true instead.")]
	public void Stop() { }

	private static void Stop_Injected(IntPtr _unity_self) { }

	public bool Warp(Vector3 newPosition) { }

	private static bool Warp_Injected(IntPtr _unity_self, in Vector3 newPosition) { }

}
