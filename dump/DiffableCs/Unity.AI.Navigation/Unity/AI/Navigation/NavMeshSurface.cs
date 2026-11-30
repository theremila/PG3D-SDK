namespace Unity.AI.Navigation;

[AddComponentMenu("Navigation/NavMesh Surface", 30)]
[DefaultExecutionOrder(-102)]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshSurface.html")]
public class NavMeshSurface : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<NavMeshModifierVolume> <>9__86_0; //Field offset: 0x8
		public static Predicate<NavMeshModifier> <>9__87_0; //Field offset: 0x10
		public static Predicate<NavMeshBuildSource> <>9__87_1; //Field offset: 0x18
		public static Predicate<NavMeshBuildSource> <>9__87_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <AppendModifierVolumes>b__86_0(NavMeshModifierVolume x) { }

		internal bool <CollectSources>b__87_0(NavMeshModifier x) { }

		internal bool <CollectSources>b__87_1(NavMeshBuildSource x) { }

		internal bool <CollectSources>b__87_2(NavMeshBuildSource x) { }

	}

	private static readonly List<NavMeshSurface> s_NavMeshSurfaces; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private byte m_SerializedVersion; //Field offset: 0x20
	[SerializeField]
	private int m_AgentTypeID; //Field offset: 0x24
	[SerializeField]
	private CollectObjects m_CollectObjects; //Field offset: 0x28
	[SerializeField]
	private Vector3 m_Size; //Field offset: 0x2C
	[SerializeField]
	private Vector3 m_Center; //Field offset: 0x38
	[SerializeField]
	private LayerMask m_LayerMask; //Field offset: 0x44
	[SerializeField]
	private NavMeshCollectGeometry m_UseGeometry; //Field offset: 0x48
	[SerializeField]
	private int m_DefaultArea; //Field offset: 0x4C
	[SerializeField]
	private bool m_GenerateLinks; //Field offset: 0x50
	[SerializeField]
	private bool m_IgnoreNavMeshAgent; //Field offset: 0x51
	[SerializeField]
	private bool m_IgnoreNavMeshObstacle; //Field offset: 0x52
	[SerializeField]
	private bool m_OverrideTileSize; //Field offset: 0x53
	[SerializeField]
	private int m_TileSize; //Field offset: 0x54
	[SerializeField]
	private bool m_OverrideVoxelSize; //Field offset: 0x58
	[SerializeField]
	private float m_VoxelSize; //Field offset: 0x5C
	[SerializeField]
	private float m_MinRegionArea; //Field offset: 0x60
	[FormerlySerializedAs("m_BakedNavMeshData")]
	[SerializeField]
	private NavMeshData m_NavMeshData; //Field offset: 0x68
	[SerializeField]
	private bool m_BuildHeightMesh; //Field offset: 0x70
	private NavMeshDataInstance m_NavMeshDataInstance; //Field offset: 0x74
	private Vector3 m_LastPosition; //Field offset: 0x78
	private Quaternion m_LastRotation; //Field offset: 0x84

	public static List<NavMeshSurface> activeSurfaces
	{
		 get { } //Length: 78
	}

	public int agentTypeID
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool buildHeightMesh
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public Vector3 center
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public CollectObjects collectObjects
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int defaultArea
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool ignoreNavMeshAgent
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool ignoreNavMeshObstacle
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public LayerMask layerMask
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float minRegionArea
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public NavMeshData navMeshData
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	internal NavMeshDataInstance navMeshDataInstance
	{
		internal get { } //Length: 4
	}

	public bool overrideTileSize
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool overrideVoxelSize
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public Vector3 size
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public int tileSize
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public NavMeshCollectGeometry useGeometry
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float voxelSize
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static NavMeshSurface() { }

	public NavMeshSurface() { }

	private static Vector3 Abs(Vector3 v) { }

	public void AddData() { }

	private void AppendModifierVolumes(ref List<NavMeshBuildSource>& sources) { }

	public void BuildNavMesh() { }

	private Bounds CalculateWorldBounds(List<NavMeshBuildSource> sources) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void ClearNavMeshSurfaces() { }

	private List<NavMeshBuildSource> CollectSources() { }

	private void CollectSourcesInHierarchy(Transform root, int includedLayerMask, NavMeshCollectGeometry geometry, int areaByDefault, bool generateLinksByDefault, List<NavMeshBuildMarkup> markups, bool includeOnlyMarkedObjects, List<NavMeshBuildSource> results) { }

	private void CollectSourcesInVolume(Bounds includedWorldBounds, int includedLayerMask, NavMeshCollectGeometry geometry, int areaByDefault, bool generateLinksByDefault, List<NavMeshBuildMarkup> markups, bool includeOnlyMarkedObjects, List<NavMeshBuildSource> results) { }

	public static List<NavMeshSurface> get_activeSurfaces() { }

	public int get_agentTypeID() { }

	public bool get_buildHeightMesh() { }

	public Vector3 get_center() { }

	public CollectObjects get_collectObjects() { }

	public int get_defaultArea() { }

	public bool get_ignoreNavMeshAgent() { }

	public bool get_ignoreNavMeshObstacle() { }

	public LayerMask get_layerMask() { }

	public float get_minRegionArea() { }

	public NavMeshData get_navMeshData() { }

	internal NavMeshDataInstance get_navMeshDataInstance() { }

	public bool get_overrideTileSize() { }

	public bool get_overrideVoxelSize() { }

	public Vector3 get_size() { }

	public int get_tileSize() { }

	public NavMeshCollectGeometry get_useGeometry() { }

	public float get_voxelSize() { }

	public NavMeshBuildSettings GetBuildSettings() { }

	private Bounds GetInflatedBounds() { }

	private static Bounds GetWorldBounds(Matrix4x4 mat, Bounds bounds) { }

	private bool HasTransformChanged() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static void Register(NavMeshSurface surface) { }

	public void RemoveData() { }

	public void set_agentTypeID(int value) { }

	public void set_buildHeightMesh(bool value) { }

	public void set_center(Vector3 value) { }

	public void set_collectObjects(CollectObjects value) { }

	public void set_defaultArea(int value) { }

	public void set_ignoreNavMeshAgent(bool value) { }

	public void set_ignoreNavMeshObstacle(bool value) { }

	public void set_layerMask(LayerMask value) { }

	public void set_minRegionArea(float value) { }

	public void set_navMeshData(NavMeshData value) { }

	public void set_overrideTileSize(bool value) { }

	public void set_overrideVoxelSize(bool value) { }

	public void set_size(Vector3 value) { }

	public void set_tileSize(int value) { }

	public void set_useGeometry(NavMeshCollectGeometry value) { }

	public void set_voxelSize(float value) { }

	private static void Unregister(NavMeshSurface surface) { }

	private static void UpdateActive() { }

	private void UpdateDataIfTransformChanged() { }

	public AsyncOperation UpdateNavMesh(NavMeshData data) { }

}
